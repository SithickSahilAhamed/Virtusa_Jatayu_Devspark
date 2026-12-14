using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var qa = builder.Environment.IsEnvironment("QA");
if (!Bootstrap.Valid(builder.Configuration, builder.Environment.EnvironmentName))
{
    Console.Error.WriteLine("SETUP_INVALID. Check SQL, JWT, environment and service settings in SETUP.md.");
    Environment.ExitCode = 2;
    return;
}
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.None);
builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
builder.WebHost.UseUrls("http://127.0.0.1:" + (builder.Configuration["SERVER_PORT"] ?? "8080"));
builder.Services.AddDbContext<InfraDb>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("InfraPulse"), sql => sql.UseNetTopologySuite()));
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["INFRAPULSE_JWT_SECRET"]!));
builder.Services.AddSingleton(key);
builder.Services.AddScoped<IdentityService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<DefectService>();
builder.Services.AddScoped<IntelligenceOrchestration>();
builder.Services.AddScoped<SchedulingService>();
builder.Services.AddHttpClient("Vision", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["AI_SERVICE_URL"] ?? "http://127.0.0.1:8014");
    c.Timeout = TimeSpan.FromSeconds(30);
});
if (qa) builder.Services.AddSingleton<IVerificationFactor, SandboxFactor>();
else builder.Services.AddSingleton<IVerificationFactor, UnavailableFactor>();
builder.Services.AddHostedService<Reconciliation>();
builder.Services.AddControllers(o=>o.Filters.Add<DecisionGuard>()).AddJsonOptions(o => o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)
.ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = c =>
{
    var errors = c.ModelState.Where(p => p.Value?.Errors.Count > 0).ToDictionary(p => System.Text.Json.JsonNamingPolicy.CamelCase.ConvertName(p.Key), p => p.Value!.Errors.Last().ErrorMessage);
    return new BadRequestObjectResult(errors.Keys.Any(k => k.StartsWith('$')) ? Envelope.Error("Malformed JSON request payload or unreadable input") : Envelope.Error("Validation failed", errors));
});
builder.Services.AddCors(x => x.AddDefaultPolicy(p => p.WithOrigins((builder.Configuration["CORS_ALLOWED_ORIGINS"] ?? "http://localhost:3000,http://127.0.0.1:3000").Split(',')).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,
        ValidateAudience = false,
        ValidateIssuer = true,
        ValidIssuer = "InfraPulse AI",
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
    o.Events = new()
    {
        OnTokenValidated = async c =>
        {
            var db = c.HttpContext.RequestServices.GetRequiredService<InfraDb>();
            var id = c.Principal?.FindFirstValue("sub");
            var sid = c.Principal?.FindFirstValue("sid");
            var u = await db.Users.FindAsync(id);
            if (u is null || u.Status != "ACTIVE" || !Permissions.ByRole.ContainsKey(u.Role)
                || !await db.RefreshTokens.AnyAsync(t=>t.UserId==id && t.Id==sid && t.RevokedAt==null && t.ExpiresAt>DateTimeOffset.UtcNow))
            {
                c.Fail("Invalid user");
                return;
            }
            var claims = new ClaimsIdentity("Bearer");
            claims.AddClaim(new(ClaimTypes.NameIdentifier, u.Id));
            claims.AddClaim(new(ClaimTypes.Role, u.Role));
            claims.AddClaim(new("sid", sid!));
            foreach (var p in await ScopePolicy.PermissionsFor(db,u))
                claims.AddClaim(new("permission", p));
            c.Principal = new(claims);
        },
        OnChallenge = c => { c.HandleResponse(); c.Response.StatusCode = 401; return c.Response.WriteAsJsonAsync(Envelope.Error("Authentication required: Full authentication is required to access this resource")); },
        OnForbidden = c => c.Response.WriteAsJsonAsync(Envelope.Error(
            c.Request.Path.Value?.EndsWith("/review",StringComparison.OrdinalIgnoreCase)==true ? ScopePolicy.Lost : "Access denied"))
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ManageDelegations", p=>p.RequireClaim("permission","MANAGE_DELEGATIONS"));
    options.AddPolicy("QualityRead", p => p.RequireClaim("permission", "VIEW_ASSIGNED_WORK", "WORK_ASSIGNMENT_VIEW", "REVIEW_EVIDENCE", "APPROVE_QUALITY_REVIEW"));
    options.AddPolicy("Inspect", p => p.RequireClaim("permission", "REVIEW_EVIDENCE", "APPROVE_QUALITY_REVIEW"));
    options.AddPolicy("Rework", p => p.RequireClaim("permission", "REVIEW_EVIDENCE", "APPROVE_QUALITY_REVIEW", "SUBMIT_EVIDENCE"));
    options.AddPolicy("ValidateAssignment", p => p.RequireClaim("permission", "WORK_ASSIGNMENT_VIEW", "WORK_ASSIGNMENT_CREATE", "ALLOCATE_WORK", "DEPENDENCY_VIEW"));
    options.AddPolicy("ReadZone", p => p.RequireAssertion(c => c.User.IsInRole("VENDOR") || c.User.IsInRole("PROJECT_MANAGER") || c.User.IsInRole("FIELD_ENGINEER") || c.User.HasClaim("permission", "WORK_ZONE_VIEW") || c.User.HasClaim("permission", "VIEW_WORK_ZONES")));
    options.AddPolicy("AssignmentRead", p => p.RequireClaim("permission", "WORK_ASSIGNMENT_VIEW", "VIEW_ASSIGNED_WORK"));
    options.AddPolicy("AssignmentCreate", p => p.RequireClaim("permission", "WORK_ASSIGNMENT_CREATE", "ALLOCATE_WORK"));
    options.AddPolicy("AssignmentStatus", p => p.RequireClaim("permission", "WORK_ASSIGNMENT_UPDATE", "WORK_ASSIGNMENT_ACCEPT", "WORK_ASSIGNMENT_REJECT", "WORK_ASSIGNMENT_START"));
    options.AddPolicy("VisionRead", p => p.RequireClaim("permission", "VIEW_ASSIGNED_WORK", "WORK_ASSIGNMENT_VIEW", "SUBMIT_EVIDENCE", "REVIEW_EVIDENCE"));
    options.AddPolicy("VisionWrite", p => p.RequireClaim("permission", "SUBMIT_EVIDENCE", "REVIEW_EVIDENCE"));
    foreach (var p in Permissions.ByRole["PLATFORM_ADMIN"])
        options.AddPolicy(p, b => b.RequireClaim("permission", p));
});
var app = builder.Build();
app.Use(async (ctx, next) =>
{
    try
    {
        if(ctx.Request.HasJsonContentType()) ctx.Request.EnableBuffering();
        ctx.Response.Headers["X-Correlation-ID"]=ctx.TraceIdentifier;
        ctx.Response.Headers.CacheControl = "no-store";
        await next();
    }
    catch (ApiFailure e) when (!ctx.Response.HasStarted)
    {
        if (e.Status is 401 or 403 or 404 or 409)
            app.Logger.LogWarning("Denied {Status} {Reference}",e.Status,ctx.TraceIdentifier);
        ctx.Response.StatusCode=e.Status;
        await ctx.Response.WriteAsJsonAsync(Envelope.Error(e.Message,e.Errors));
    }
    catch (DbUpdateException e) when (!ctx.Response.HasStarted && e.GetBaseException() is Microsoft.Data.SqlClient.SqlException {Number:2601 or 2627})
    {
        ctx.Response.StatusCode=409;
        await ctx.Response.WriteAsJsonAsync(Envelope.Error("Duplicate reference. Reload the register."));
    }
    catch (DbUpdateConcurrencyException) when (!ctx.Response.HasStarted)
    {
        ctx.Response.StatusCode=409;
        await ctx.Response.WriteAsJsonAsync(Envelope.Error("Stale decision"));
    }
    catch (Exception e) when (!ctx.Response.HasStarted && e.GetBaseException() is Microsoft.Data.SqlClient.SqlException { Number: -2 or 53 or 1205 or 1222 or 4060 })
    {
        ctx.Response.StatusCode=503;
        await ctx.Response.WriteAsJsonAsync(Envelope.Error("Database temporarily unavailable. Retry the same operation."));
    }
    catch (Exception e) when (!ctx.Response.HasStarted) { var cause=e.GetBaseException();
        app.Logger.LogError("Request {Reference} failed ({Type} at {Method}, {Code})", ctx.TraceIdentifier,
            cause.GetType().Name,cause.TargetSite?.Name,cause is Microsoft.Data.SqlClient.SqlException sql ? sql.Number : 0); ctx.Response.StatusCode = 500; await ctx.Response.WriteAsJsonAsync(Envelope.Error("An unexpected error occurred")); }
});
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
if(args.Contains("--inventory"))
{
    foreach(var endpoint in ((IEndpointRouteBuilder)app).DataSources.SelectMany(s=>s.Endpoints).OfType<RouteEndpoint>())
    {
        var descriptor=endpoint.Metadata.GetMetadata<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>();
        if(descriptor==null) continue;
        foreach(var verb in endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods)
            Console.WriteLine($"ROUTE|{verb}|/{endpoint.RoutePattern.RawText?.TrimStart('/')}|{descriptor.ControllerName}|{descriptor.ActionName}");
    }
    return;
}
if (qa || args.Contains("--provision") || args.Contains("--dry-run"))
{
    try
    {
        if (!qa) throw new InvalidOperationException();
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<InfraDb>();
        var provision = args.Contains("--provision");
        var dry = args.Contains("--dry-run");
        await Bootstrap.Target(db, provision, dry);
        if (args.Contains("--rehearse-new"))
        {
            await QaFixture.RehearseNew(db);
            return;
        }
        if(args.Contains("--s03-rollback")){
            await QaFixture.RollbackScenario(db,scope.ServiceProvider.GetRequiredService<AuditService>());return;
        }
        if(args.Contains("--s03-fixture")){
            await QaFixture.CorridorScenario(db);return;
        }
        if(args.Contains("--s02-check")){
            await PolicyChecks.Assurance(db,scope.ServiceProvider.GetRequiredService<AuditService>());return;
        }
        if (args.Contains("--policy-check"))
        {
            await PolicyChecks.Run(db,Environment.GetEnvironmentVariable("S01_RUN")??"",args.Contains("--verify"));
            return;
        }
        if (dry || provision)
        {
            if (!dry) await QaFixture.Install(db, args.Contains("--rehearse"));
            Console.WriteLine(dry ? "QA target verified. Dry run only." : "QA fixture S01-v1 verified.");
            return;
        }
    }
    catch (Exception e)
    {
        Console.Error.WriteLine($"QA_SETUP_FAILED ({e.GetType().Name}). Check operator selection, live identity, marker and migration history.");
        Environment.ExitCode = 3;
        return;
    }
}
if (args.Contains("--validate")) return;
app.Run();
public sealed class ApiFailure(string message, int status = 400, object? errors = null) : Exception(message)
{
    public object? Errors => errors; public int Status => status;
}
public record Envelope(bool Success, string Message, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] object? Data, DateTime Timestamp)
{
    public static Envelope Ok(object? data, string message = "Operation successful") => new(true, message, data, DateTime.UtcNow);
    public static Envelope Error(string message, object? data = null) => new(false, message, data, DateTime.UtcNow);
}