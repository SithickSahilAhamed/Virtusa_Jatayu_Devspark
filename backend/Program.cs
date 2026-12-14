using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:" + (builder.Configuration["SERVER_PORT"] ?? "8080"));
builder.Services.AddDbContext<InfraDb>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("InfraPulse") ?? @"Server=.\SQLEXPRESS;Database=InfraPulse_Migrated_20261214;Integrated Security=True;TrustServerCertificate=True", sql => sql.UseNetTopologySuite()));
var key = new SymmetricSecurityKey(builder.Configuration["INFRAPULSE_JWT_SECRET"] is string configured
    ? Encoding.UTF8.GetBytes(configured) : RandomNumberGenerator.GetBytes(64));
builder.Services.AddSingleton(key);
builder.Services.AddScoped<IdentityService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<DefectService>();
builder.Services.AddScoped<IntelligenceOrchestration>();
builder.Services.AddScoped<SchedulingService>();
builder.Services.AddHttpClient("Vision", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["AI_SERVICE_URL"] ?? "http://127.0.0.1:8014");
    c.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)
.ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = c =>
{
    var errors = c.ModelState.Where(p => p.Value?.Errors.Count > 0).ToDictionary(p => System.Text.Json.JsonNamingPolicy.CamelCase.ConvertName(p.Key), p => p.Value!.Errors.Last().ErrorMessage);
    return new BadRequestObjectResult(errors.Keys.Any(k => k.StartsWith('$')) ? Envelope.Error("Malformed JSON request payload or unreadable input") : Envelope.Error("Validation failed", errors));
});
builder.Services.AddCors(x => x.AddDefaultPolicy(p => p.WithOrigins((builder.Configuration["CORS_ALLOWED_ORIGINS"] ?? "http://localhost:3000,http://localhost:5173").Split(',')).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,
        ValidateAudience = false,
        ValidateIssuer = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
    o.Events = new()
    {
        OnTokenValidated = async c =>
        {
            var db = c.HttpContext.RequestServices.GetRequiredService<InfraDb>();
            var id = c.Principal?.FindFirstValue("sub");
            var u = await db.Users.FindAsync(id);
            if (u is null || u.Status != "ACTIVE" || !Permissions.ByRole.TryGetValue(u.Role, out var permissions))
            {
                c.Fail("Invalid user");
                return;
            }
            var claims = new ClaimsIdentity("Bearer");
            claims.AddClaim(new(ClaimTypes.NameIdentifier, u.Id));
            claims.AddClaim(new(ClaimTypes.Role, u.Role));
            foreach (var p in permissions)
                claims.AddClaim(new("permission", p));
            c.Principal = new(claims);
        },
        OnChallenge = c => { c.HandleResponse(); c.Response.StatusCode = 401; return c.Response.WriteAsJsonAsync(Envelope.Error("Authentication required: Full authentication is required to access this resource")); },
        OnForbidden = c => c.Response.WriteAsJsonAsync(Envelope.Error("Access denied: You do not possess the required permissions to access this resource."))
    };
});
builder.Services.AddAuthorization(options =>
{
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
        await next();
    }
    catch (ApiFailure e) when (!ctx.Response.HasStarted) { ctx.Response.StatusCode = e.Status; await ctx.Response.WriteAsJsonAsync(Envelope.Error(e.Message, e.Errors)); }
    catch (Exception e) when (!ctx.Response.HasStarted) { app.Logger.LogError(e, "Request failed"); ctx.Response.StatusCode = 500; await ctx.Response.WriteAsJsonAsync(Envelope.Error("An unexpected error occurred")); }
});
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
await Bootstrap.Accounts(app.Services, builder.Configuration);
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