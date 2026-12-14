using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

public static class SortOrder
{
    public static IQueryable<T> Sort<T>(this IQueryable<T> query, string order) where T : class
    {
        var prop = typeof(T).GetProperties().FirstOrDefault(p => p.Name.Equals(order.Split(',')[0].Trim(), StringComparison.OrdinalIgnoreCase))?.Name ?? "CreatedAt";
        return order.EndsWith(",asc", StringComparison.OrdinalIgnoreCase) ? query.OrderBy(x => EF.Property<object>(x, prop)) : query.OrderByDescending(x => EF.Property<object>(x, prop));
    }
}
[ApiController, Authorize]
public abstract class Operations(InfraDb context, AuditService auditService) : ControllerBase
{
    protected readonly AuditService audit = auditService; protected readonly InfraDb db = context;
    protected string Actor => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    protected string Role => User.FindFirstValue(ClaimTypes.Role)!;
    protected static string NewId() => Guid.NewGuid().ToString();
    protected async Task<UsersRow> Current() => (await db.Users.FindAsync(Actor))!;
    protected bool Manages(ProjectsRow p) => Role == "PLATFORM_ADMIN" || Role == "PROJECT_MANAGER" && p.ProjectManagerId == Actor;
    protected IQueryable<string> Associated => from pv in db.ProjectVendors join v in db.Vendors on pv.VendorId equals v.Id where v.UserId == Actor && pv.AssociationStatus == "ACTIVE" select pv.ProjectId;
    protected IQueryable<object> Trail(string type, string id) => db.AuditEvents.Where(e => e.EntityType == type && e.EntityId == id).OrderByDescending(e => e.CreatedAt).Select(e => new { e.Id, e.ActorId, e.EventType, e.EntityType, e.EntityId, e.Summary, e.Reason, e.CreatedAt });
    protected async Task Save(string type, string entity, string id, string summary, string? reason = null)
    {
        var actor = await Current();
        await using var tx = db.Database.CurrentTransaction == null ? await db.Database.BeginTransactionAsync() : null;
        await db.SaveChangesAsync();
        await audit.Record(actor, new()
        {
            EventType = type,
            EntityType = entity,
            EntityId = id,
            Summary = summary,
            Reason = reason,
            EventCategory = AuditService.DeduceCategory(type)
        }, !entity.StartsWith("WORKER") && entity != "SITE_ACCESS" && entity is not ("PROJECT" or "VENDOR" or "MILESTONE" or "VENDOR_AGREEMENT" or "PAYMENT_REQUEST" or "PAYMENT_AUTHORIZATION"));
        if (tx != null)
            await tx.CommitAsync();
    }
}
[Route("api/v1/projects"), Route("api/projects")]
public class ProjectController(InfraDb context, AuditService audit) : Operations(context, audit)
{
    async Task<ProjectsRow> Find(string id) => await db.Projects.FirstOrDefaultAsync(p => p.Id == id || p.ProjectCode == id) ?? throw new ApiFailure("Project not found with id: " + id, 404);
    async Task<UsersRow> Manager(string id)
    {
        var u = await db.Users.FindAsync(id) ?? throw new ApiFailure("Project manager user not found with id: " + id);
        if (u.Role != "PROJECT_MANAGER")
            throw new ApiFailure("Assigned user must have the PROJECT_MANAGER role");
        if (u.Status != "ACTIVE")
            throw new ApiFailure("Cannot assign inactive user as project manager");
        return u;
    }
    IQueryable<ProjectDto> View(IQueryable<ProjectsRow> q) => q.Select(p => new ProjectDto(p.Id, p.ProjectCode, p.ProjectName, p.Description, p.ProjectType, p.ClientName, p.Region, p.State, p.District, p.PrimaryPincode, p.StartDate, p.TargetEndDate, p.ActualEndDate, db.PrivateFunding.Contains(p.Id)?null:p.Budget, p.Status,
       db.Users.Where(u => u.Id == p.ProjectManagerId).Select(u => new { u.Id, u.FullName, u.Email, u.Role }).FirstOrDefault(),
       db.Users.Where(u => u.Id == p.CreatedBy).Select(u => new { u.Id, u.FullName, u.Email, u.Role }).FirstOrDefault(), p.CreatedAt, p.UpdatedAt, db.ProjectVendors.Count(v => v.ProjectId == p.Id && v.AssociationStatus == "ACTIVE"), 0.0));
    public record ProjectDto(string Id, string ProjectCode, string ProjectName, string? Description, string ProjectType, string ClientName, string Region, string State, string District, string PrimaryPincode, DateOnly StartDate, DateOnly TargetEndDate, DateOnly? ActualEndDate, decimal? Budget, string Status, object? ProjectManager, object? CreatedBy, DateTimeOffset? CreatedAt, DateTimeOffset? UpdatedAt, int AssociatedVendorsCount, double ProgressPercentage)
    {
        public object? AssociatedVendors
        {
            get; set;
        }
        public object? ManagerAssignments
        {
            get; set;
        }
        public object? AuditTrail
        {
            get; set;
        }
    }
    Task<ProjectDto> Dto(string id) => View(db.Projects.Where(p => p.Id == id)).SingleAsync();
    IQueryable<object> Associations(string id, string? linkId = null) => from a in db.ProjectVendors
                                                                         join v in db.Vendors on a.VendorId equals v.Id
                                                                         join u in db.Users on a.AssociatedBy equals u.Id
                                                                         where a.ProjectId == id && (linkId == null || a.Id == linkId)
                                                                         select new
                                                                         {
                                                                             a.Id,
                                                                             a.VendorId,
                                                                             v.VendorCode,
                                                                             v.CompanyName,
                                                                             v.ContactPerson,
                                                                             v.Email,
                                                                             v.PhoneNumber,
                                                                             v.City,
                                                                             v.State,
                                                                             v.Status,
                                                                             serviceCategories = db.VendorServiceCategories.Where(c => c.VendorId == v.Id).Select(c => c.ServiceCategory).ToList(),
                                                                             a.AssociationStatus,
                                                                             a.AssociatedAt,
                                                                             a.DeactivatedAt,
                                                                             associatedByName = u.FullName,
                                                                             a.Notes
                                                                         };
    [HttpGet, Authorize(Policy = "VIEW_PROJECTS")]
    public Task<Envelope> List(string? search, string? status, string? projectType, string? region, int page = 0, int size = 10, string sort = "createdAt,desc")
    {
        var q = db.Projects.AsQueryable();
        if (Role == "VENDOR")
        {
            var allowed = Associated;
            q = q.Where(p => allowed.Contains(p.Id));
        }
        else
        {
            if (Role == "PROJECT_MANAGER")
                q = q.Where(p => p.ProjectManagerId == Actor);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = "%" + search.Trim() + "%";
                q = q.Where(p => EF.Functions.Like(p.ProjectName, pattern) || EF.Functions.Like(p.ProjectCode, pattern) || EF.Functions.Like(p.ClientName, pattern) || EF.Functions.Like(p.District, pattern));
            }
            if (status != null)
                q = q.Where(p => p.Status == status);
            if (projectType != null)
                q = q.Where(p => p.ProjectType == projectType);
            if (!string.IsNullOrWhiteSpace(region))
                q = q.Where(p => p.Region == region.Trim());
        }
        return Pages.Of(View(q.Sort(sort)), page, size);
    }
    [HttpGet("{id}"), Authorize(Policy = "VIEW_PROJECTS")]
    public async Task<Envelope> Detail(string id)
    {
        var p = await Find(id);
        if (Role == "PROJECT_MANAGER" && !Manages(p))
            throw new ApiFailure("Access denied: you can only view projects assigned to you", 403);
        if (Role == "VENDOR" && !await Associated.ContainsAsync(p.Id))
            throw new ApiFailure("Access denied: your company is not associated with this project", 403);
        var dto = await Dto(p.Id);
        dto.AssociatedVendors = await Associations(p.Id).ToListAsync();
        dto.ManagerAssignments = await (from a in db.ProjectManagerAssignments join m in db.Users on a.ManagerId equals m.Id join byUser in db.Users on a.AssignedBy equals byUser.Id where a.ProjectId == p.Id orderby a.AssignedAt descending select new { a.Id, a.ManagerId, managerName = m.FullName, managerEmail = m.Email, a.AssignedAt, assignedByName = byUser.FullName, a.Active }).ToListAsync();
        dto.AuditTrail = await Trail("PROJECT", p.Id).ToListAsync();
        return Envelope.Ok(dto);
    }
    static void Apply(ProjectsRow p, UpdateProjectRequest r)
    {
        if (r.TargetEndDate < r.StartDate)
            throw new ApiFailure("Target completion date must not be before start date");
        if (r.Budget <= 0)
            throw new ApiFailure("Project budget must be greater than zero");
        p.ProjectName = r.ProjectName.Trim();
        p.Description = r.Description;
        p.ProjectType = r.ProjectType;
        p.ClientName = r.ClientName.Trim();
        p.Region = r.Region.Trim();
        p.State = r.State.Trim();
        p.District = r.District.Trim();
        p.PrimaryPincode = r.PrimaryPincode.Trim();
        p.StartDate = r.StartDate!.Value;
        p.TargetEndDate = r.TargetEndDate!.Value;
        p.Budget = r.Budget!.Value;
        p.UpdatedAt = DateTimeOffset.UtcNow;
    }
    void Assign(ProjectsRow p, UsersRow manager)
    {
        p.ProjectManagerId = manager.Id;
        p.UpdatedAt = DateTimeOffset.UtcNow;
        db.ProjectManagerAssignments.Add(new()
        {
            Id = NewId(),
            ProjectId = p.Id,
            ManagerId = manager.Id,
            AssignedBy = Actor,
            AssignedAt = DateTimeOffset.UtcNow,
            Active = true
        });
    }
    [HttpPost, Authorize(Roles = "PLATFORM_ADMIN")]
    public async Task<IActionResult> Create(CreateProjectRequest r)
    {
        var p = new ProjectsRow { Id = NewId(), CreatedBy = Actor, CreatedAt = DateTimeOffset.UtcNow, Status = "PLANNED" };
        Apply(p, new(r.ProjectName, r.Description, r.ProjectType, r.ClientName, r.Region, r.State, r.District, r.PrimaryPincode, r.StartDate, r.TargetEndDate, r.Budget));
        string region = Regex.Replace(p.Region, "[^A-Za-z]", "").ToUpperInvariant();
        string prefix = region.Length >= 3 ? "PRJ-" + region[..3] : "PRJ";
        int attempts = 0;
        do
        {
            p.ProjectCode = ++attempts > 50 ? "PRJ-" + NewId()[..6].ToUpperInvariant() : prefix + "-" + Random.Shared.Next(100, 1000);
        } while (await db.Projects.AnyAsync(x => x.ProjectCode == p.ProjectCode));
        db.Projects.Add(p);
        if (!string.IsNullOrWhiteSpace(r.ProjectManagerId))
            Assign(p, await Manager(r.ProjectManagerId));
        await Save("PROJECT_CREATED", "PROJECT", p.Id, $"Project {p.ProjectName} ({p.ProjectCode}) created in PLANNED status");
        return StatusCode(201, Envelope.Ok(await Dto(p.Id), "Project created successfully"));
    }
    [HttpPut("{id}"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER")]
    public async Task<Envelope> Update(string id, UpdateProjectRequest r)
    {
        var p = await Find(id);
        if (!Manages(p))
            throw new ApiFailure("You do not have permission to update this project", 403);
        if(await db.Programmes.AnyAsync(f=>f.ProjectId==p.Id) || r.Budget!=p.Budget || r.StartDate!=p.StartDate || r.TargetEndDate!=p.TargetEndDate)
            throw new ApiFailure("Use the controlled programme for budget or schedule changes.",422);
        Apply(p, r);
        await Save("PROJECT_UPDATED", "PROJECT", p.Id, $"Project {p.ProjectName} updated by {(await Current()).FullName}");
        return Envelope.Ok(await Dto(p.Id), "Project updated successfully");
    }
    [HttpPatch("{id}/status"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER")]
    public async Task<Envelope> Status(string id, UpdateProjectStatusRequest r)
    {
        var p = await Find(id);
        if (!Manages(p))
            throw new ApiFailure("You do not have permission to change this project's status", 403);
        if(r.Status!=p.Status && (r.Status!="ON_HOLD" || await db.Programmes.AnyAsync(f=>f.ProjectId==p.Id)))
            throw new ApiFailure("Use the sanction, transfer and closure workflow.",422);
        var old = p.Status;
        if (old != r.Status && !(old switch
        {
            "PLANNED" => r.Status is "ACTIVE" or "ON_HOLD" or "CANCELLED",
            "ACTIVE" => r.Status is "ON_HOLD" or "COMPLETED" or "CANCELLED",
            "ON_HOLD" => r.Status is "ACTIVE" or "CANCELLED",
            _ => false
        }))
            throw new ApiFailure($"Invalid status transition from {old} to {r.Status}");
        p.Status = r.Status;
        p.UpdatedAt = DateTimeOffset.UtcNow;
        string reason = r.Reason?.Trim() ?? "No reason provided";
        await Save("PROJECT_STATUS_CHANGED", "PROJECT", p.Id, $"Project status transitioned from {old} to {p.Status}. Reason: {reason}", reason);
        return Envelope.Ok(await Dto(p.Id), "Project status updated successfully");
    }
    [HttpPut("{id}/manager"), Authorize(Roles = "PLATFORM_ADMIN")]
    public async Task<Envelope> Reassign(string id, AssignProjectManagerRequest r)
    {
        var p = await Find(id);
        if(await db.Programmes.AnyAsync(f=>f.ProjectId==p.Id)) throw new ApiFailure("This programme requires controlled reassignment.",422);
        var manager = await Manager(r.ManagerId);
        var old = await db.ProjectManagerAssignments.FirstOrDefaultAsync(a => a.ProjectId == p.Id && a.Active);
        if (old != null)
            old.Active = false;
        Assign(p, manager);
        await Save("PROJECT_MANAGER_ASSIGNED", "PROJECT", p.Id, $"Assigned {manager.FullName} as Project Manager for project {p.ProjectName}");
        return Envelope.Ok(await Dto(p.Id), "Project manager assigned successfully");
    }
    [HttpPost("{projectId}/vendors"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER")]
    public async Task<IActionResult> Associate(string projectId, AssociateVendorRequest r)
    {
        var p = await Find(projectId);
        if (!Manages(p))
            throw new ApiFailure("Only platform admins or assigned project managers can associate vendors", 403);
        var v = await db.Vendors.FindAsync(r.VendorId) ?? throw new ApiFailure("Vendor not found with id: " + r.VendorId, 404);
        if (v.Status != "ACTIVE")
            throw new ApiFailure($"Vendor cannot be associated because status is {v.Status}. Only ACTIVE vendors can be associated.");
        if (await db.ProjectVendors.AnyAsync(a => a.ProjectId == projectId && a.VendorId == v.Id && a.AssociationStatus == "ACTIVE"))
            throw new ApiFailure("Vendor is already actively associated with this project", 409);
        var link = new ProjectVendorsRow { Id = NewId(), ProjectId = p.Id, VendorId = v.Id, AssociationStatus = "ACTIVE", AssociatedAt = DateTimeOffset.UtcNow, AssociatedBy = Actor, Notes = r.Notes };
        db.ProjectVendors.Add(link);
        await Save("VENDOR_ASSOCIATED", "PROJECT", p.Id, $"Associated vendor {v.CompanyName} ({v.VendorCode}) with project {p.ProjectName}", r.Notes);
        var result = await Associations(p.Id, link.Id).SingleAsync();
        return StatusCode(201, Envelope.Ok(result, "Vendor associated with project successfully"));
    }
    [HttpDelete("{projectId}/vendors/{vendorId}"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER")]
    public async Task<Envelope> Remove(string projectId, string vendorId)
    {
        var p = await Find(projectId);
        if (!Manages(p))
            throw new ApiFailure("Only platform admins or assigned project managers can remove vendor associations", 403);
        var link = await db.ProjectVendors.FirstOrDefaultAsync(a => a.ProjectId == projectId && a.VendorId == vendorId && a.AssociationStatus == "ACTIVE") ?? throw new ApiFailure("Active association not found between project and vendor", 404);
        link.AssociationStatus = "DEACTIVATED";
        link.DeactivatedAt = DateTimeOffset.UtcNow;
        await Save("VENDOR_ASSOCIATION_DEACTIVATED", "PROJECT", p.Id, $"Deactivated vendor association for {(await db.Vendors.FindAsync(vendorId))!.CompanyName} on project {p.ProjectName}");
        return Envelope.Ok(null, "Vendor association deactivated successfully");
    }
}