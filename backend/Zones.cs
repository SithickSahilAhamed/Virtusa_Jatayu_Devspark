using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/v1/work-zones")]
public class WorkZoneController(InfraDb context, AuditService audit) : Operations(context, audit)
{
    async Task<WorkZonesRow> Find(string id) => await db.WorkZones.FindAsync(id) ?? throw new ApiFailure("Work zone not found with ID: " + id, 404, new { id = "Work zone does not exist" });
    IQueryable<object> View(IQueryable<WorkZonesRow> zones) => zones.Select(z => new { z.Id, z.ZoneCode, z.ProjectId, projectName = db.Projects.Where(p => p.Id == z.ProjectId).Select(p => p.ProjectName).Single(), z.ZoneName, z.Description, z.Pincode, z.Locality, z.District, z.State, z.CenterLatitude, z.CenterLongitude, z.Status, activeAssignmentsCount = db.WorkAssignments.Count(a => a.WorkZoneId == z.Id && (a.Status == "ASSIGNED" || a.Status == "ACCEPTED" || a.Status == "IN_PROGRESS")), z.CreatedAt, z.UpdatedAt });
    Task<object> Dto(string id) => View(db.WorkZones.Where(z => z.Id == id)).SingleAsync();
    IQueryable<WorkZonesRow> Accessible()
    {
        var q = db.WorkZones.AsQueryable();
        if (Role == "VENDOR")
        {
            var allowed = Associated;
            return q.Where(z => allowed.Contains(z.ProjectId));
        }
        if (Role == "PROJECT_MANAGER")
            return q.Where(z => db.Projects.Any(p => p.Id == z.ProjectId && p.ProjectManagerId == Actor));
        return q;
    }
    [HttpGet, Authorize(Policy = "ReadZone")]
    public Task<Envelope> List(string? projectId, string? pincode, string? status, string? locality, string? search, int page = 0, int size = 10, string sort = "createdAt,desc")
    {
        var q = Accessible();
        if (!string.IsNullOrWhiteSpace(projectId) && !projectId.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            q = q.Where(z => z.ProjectId == projectId || db.Projects.Any(p => p.Id == z.ProjectId && p.ProjectCode == projectId));
        if (!string.IsNullOrWhiteSpace(pincode))
            q = q.Where(z => z.Pincode == pincode.Trim());
        if (status != null)
            q = q.Where(z => z.Status == status);
        if (!string.IsNullOrWhiteSpace(locality))
            q = q.Where(z => EF.Functions.Like(z.Locality, "%" + locality.Trim() + "%"));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = "%" + search.Trim() + "%";
            q = q.Where(z => EF.Functions.Like(z.ZoneName, pattern) || EF.Functions.Like(z.ZoneCode, pattern) || EF.Functions.Like(z.Pincode, pattern) || EF.Functions.Like(z.Locality, pattern));
        }
        return Pages.Of(View(q.Sort(sort)), page, size);
    }
    [HttpGet("{id}"), Authorize(Policy = "ReadZone")]
    public async Task<Envelope> Detail(string id)
    {
        await Find(id);
        if (!await Accessible().AnyAsync(z => z.Id == id))
            throw new ApiFailure("Access denied: You do not have permission to view this work zone.", 403, new
            {
                project = "Access denied"
            });
        return Envelope.Ok(await Dto(id));
    }
    async Task<ProjectsRow> Manage(string id)
    {
        var project = await db.Projects.FindAsync(id) ?? throw new ApiFailure("Project not found with ID: " + id, 404, new
        {
            projectId = "Project does not exist"
        });
        if (!Manages(project))
            throw new ApiFailure("Access denied: You do not have permission to manage work zones for this project.", 403, new
            {
                project = "Access restricted to assigned project managers and platform administrators"
            });
        return project;
    }
    static void Apply(WorkZonesRow z, UpdateWorkZoneRequest r)
    {
        Dictionary<string, string> errors = [];
        if (r.CenterLatitude is < -90 or > 90)
            errors["centerLatitude"] = r.CenterLatitude < 0 ? "Latitude must be >= -90.0" : "Latitude must be <= 90.0";
        if (r.CenterLongitude is < -180 or > 180)
            errors["centerLongitude"] = r.CenterLongitude < 0 ? "Longitude must be >= -180.0" : "Longitude must be <= 180.0";
        if (errors.Count > 0)
            throw new ApiFailure("Validation failed", 400, errors);
        z.ZoneName = r.ZoneName.Trim();
        z.Description = r.Description;
        z.Locality = r.Locality.Trim();
        z.District = r.District.Trim();
        z.State = r.State.Trim();
        z.CenterLatitude = r.CenterLatitude;
        z.CenterLongitude = r.CenterLongitude;
        z.UpdatedAt = DateTimeOffset.UtcNow;
    }
    [HttpPost, Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER")]
    public async Task<IActionResult> Create(CreateWorkZoneRequest r)
    {
        var p = await Manage(r.ProjectId);
        if (p.Status is "COMPLETED" or "CANCELLED")
            throw new ApiFailure($"Cannot create work zone: Project {p.ProjectCode} is {p.Status}", 409, new
            {
                project = "Project is " + p.Status
            });
        var n = await db.WorkZones.CountAsync() + 1;
        string code;
        do
        {
            code = $"WZ-{r.Pincode}-{n++:D3}";
        } while (await db.WorkZones.AnyAsync(w => w.ZoneCode == code));
        var z = new WorkZonesRow { Id = NewId(), ZoneCode = code, ProjectId = p.Id, Pincode = r.Pincode.Trim(), Status = "AVAILABLE", CreatedBy = Actor, CreatedAt = DateTimeOffset.UtcNow, GeofenceRadiusMeters = 500 };
        Apply(z, new(r.ZoneName, r.Description, r.Locality, r.District, r.State, r.CenterLatitude, r.CenterLongitude));
        db.WorkZones.Add(z);
        await Save("WORK_ZONE_CREATED", "WORK_ZONE", z.Id, $"Created spatial work zone '{z.ZoneName}' ({code}) under project {p.ProjectCode}");
        return StatusCode(201, Envelope.Ok(await Dto(z.Id), "Work zone created successfully"));
    }
    [HttpPut("{id}"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER")]
    public async Task<Envelope> Update(string id, UpdateWorkZoneRequest r)
    {
        var z = await Find(id);
        if(await db.Extents.AnyAsync(m=>m.ZoneId==id)) throw new ApiFailure("Use the versioned extent review.",422);
        await Manage(z.ProjectId);
        Apply(z, r);
        await Save("WORK_ZONE_UPDATED", "WORK_ZONE", id, "Updated work zone details for " + z.ZoneCode);
        return Envelope.Ok(await Dto(id), "Work zone updated successfully");
    }
    [HttpPatch("{id}/status"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER")]
    public async Task<Envelope> Status(string id, UpdateZoneStatusRequest r)
    {
        var z = await Find(id);
        if(await db.Extents.AnyAsync(m=>m.ZoneId==id)) throw new ApiFailure("Use the versioned extent review.",422);
        await Manage(z.ProjectId);
        if (r.Status == "INACTIVE")
        {
            var count = await db.WorkAssignments.CountAsync(a => a.WorkZoneId == id && (a.Status == "ASSIGNED" || a.Status == "ACCEPTED" || a.Status == "IN_PROGRESS" || a.Status == "SUBMITTED_FOR_REVIEW"));
            if (count > 0)
                throw new ApiFailure($"Cannot deactivate work zone: {count} active work assignment(s) are currently in progress.", 409, new
                {
                    status = "Active assignments exist in this zone"
                });
        }
        var old = z.Status;
        z.Status = r.Status;
        z.UpdatedAt = DateTimeOffset.UtcNow;
        await Save("WORK_ZONE_STATUS_CHANGED", "WORK_ZONE", id, $"Changed work zone {z.ZoneCode} status from {old} to {z.Status}", r.Reason);
        return Envelope.Ok(await Dto(id), "Work zone status updated successfully");
    }
}