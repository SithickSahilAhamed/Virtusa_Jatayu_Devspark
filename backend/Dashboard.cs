using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using A = WorkAssignmentsRow;

[Route("api/v1/dashboard")]
public class DashboardController(InfraDb context, AuditService audit, SchedulingService schedule) : Operations(context, audit)
{
    static bool Active(A a) => a.Status is "ASSIGNED" or "ACCEPTED" or "IN_PROGRESS";
    static bool Closed(A a) => a.Status is "COMPLETED" or "CANCELLED";
    static bool Rejected(A a) => a.Status == "REJECTED" || a.ReleaseStatus == "REJECTED";
    static bool Ready(A a) => a.Status is "ASSIGNED" or "ACCEPTED" or "DRAFT";
    static double Percent(int count, int total) => total > 0 ? Math.Floor(count * 1000.0 / total + .5) / 10 : 0;
    static string Title(string type) => string.Join(" ", type.Split('_').Select(x => x.Length == 0 ? "" : x[..1] + x[1..].ToLowerInvariant()));
    static bool Filter(string? id) => !string.IsNullOrWhiteSpace(id) && !id.Equals("ALL", StringComparison.OrdinalIgnoreCase);
    IQueryable<ProjectsRow> Projects(string? id)
    {
        var q = db.Projects.AsNoTracking();
        if (Role == "PROJECT_MANAGER")
            q = q.Where(p => p.ProjectManagerId == Actor);
        if (Role == "VENDOR")
            q = q.Where(p => db.WorkAssignments.Any(a => a.ProjectId == p.Id && db.Vendors.Any(v => v.Id == a.VendorId && v.UserId == Actor)));
        if (Filter(id))
            q = q.Where(p => p.Id == id!.Trim() || p.ProjectCode == id.Trim());
        return q;
    }
    public record Filters(string? ProjectId, string? Pincode, string? WorkZoneId, string? VendorId, string? WorkType, DateOnly? StartDate, DateOnly? EndDate);
    IQueryable<A> Assignments(Filters f)
    {
        var ps = Projects(f.ProjectId);
        var q = db.WorkAssignments.AsNoTracking().Where(a => ps.Any(p => p.Id == a.ProjectId));
        if (Role == "VENDOR")
            q = q.Where(a => db.Vendors.Any(v => v.Id == a.VendorId && v.UserId == Actor));
        if (!string.IsNullOrWhiteSpace(f.Pincode))
            q = q.Where(a => db.WorkZones.Any(z => z.Id == a.WorkZoneId && z.Pincode == f.Pincode.Trim()));
        if (!string.IsNullOrWhiteSpace(f.WorkZoneId))
            q = q.Where(a => a.WorkZoneId == f.WorkZoneId.Trim());
        if (!string.IsNullOrWhiteSpace(f.VendorId))
            q = q.Where(a => a.VendorId == f.VendorId.Trim());
        if (f.WorkType != null)
            q = q.Where(a => a.WorkType == f.WorkType);
        if (f.StartDate != null)
            q = q.Where(a => a.PlannedStartDate >= f.StartDate);
        if (f.EndDate != null)
            q = q.Where(a => a.PlannedStartDate <= f.EndDate);
        return q;
    }
    async Task<List<Blocked>> Blockers(A a)
    {
        var z = (await db.WorkZones.FindAsync(a.WorkZoneId))!;
        if (Rejected(a))
            return [new("N/A", "Release / Assignment Rejected", a.AssignmentCode, a.Status, a.ReleaseStatus, z.Id, z.ZoneName, (await db.Vendors.FindAsync(a.VendorId))?.CompanyName, a.RejectionReason ?? a.ReleaseNotes ?? "Prerequisite rejected.", "Resolve defect, perform rework, and request quality clearance review.")];
        return (await schedule.Evaluate(z, a.WorkType, null, null)).Item1;
    }
    async Task<int> CountBlocked(List<A> items)
    {
        int n = 0;
        foreach (var a in items)
        if (!Closed(a) && (await Blockers(a)).Count > 0)
            n++;
        return n;
    }
    [HttpGet("summary")]
    public async Task<Envelope> Summary([FromQuery] Filters f)
    {
        var rows = await Assignments(f).ToListAsync();
        int dependencyBlocked = 0, readyForNextStage = 0;
        foreach (var a in rows.Where(a => !Closed(a)))
        {
            if ((await Blockers(a)).Count > 0)
                dependencyBlocked++;
            else if (Ready(a))
                readyForNextStage++;
        }
        return Envelope.Ok(new
        {
            totalProjects = await Projects(f.ProjectId).CountAsync(),
            activeAssignments = rows.Count(Active),
            pendingAcceptance = rows.Count(a => a.Status == "ASSIGNED"),
            inProgress = rows.Count(a => a.Status == "IN_PROGRESS"),
            awaitingReview = rows.Count(a => a.Status == "SUBMITTED_FOR_REVIEW"),
            dependencyBlocked,
            readyForNextStage,
            completedAssignments = rows.Count(a => a.Status == "COMPLETED"),
            totalAssignments = rows.Count
        });
    }
    [HttpGet("assignment-distribution")]
    public async Task<Envelope> Distribution([FromQuery] Filters f)
    {
        var values = await Assignments(f).GroupBy(a => a.Status).Select(g => new { g.Key, n = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.n);
        var total = values.Values.Sum();
        string[] statuses = ["DRAFT", "ASSIGNED", "ACCEPTED", "IN_PROGRESS", "SUBMITTED_FOR_REVIEW", "COMPLETED", "REJECTED", "CANCELLED"];
        return Envelope.Ok(new
        {
            distribution = statuses.Select(status => new { status, statusDisplayName = Title(status), count = values.GetValueOrDefault(status), percentage = Percent(values.GetValueOrDefault(status), total) }),
            total
        });
    }
    [HttpGet("project-progress")]
    public async Task<Envelope> Progress(string? projectId)
    {
        List<object> projects = [];
        foreach (var p in await Projects(projectId).ToListAsync())
        {
            var list = await db.WorkAssignments.Where(a => a.ProjectId == p.Id).ToListAsync();
            int completed = list.Count(a => a.Status == "COMPLETED");
            projects.Add(new
            {
                projectId = p.Id,
                p.ProjectCode,
                p.ProjectName,
                location = p.District + ", " + p.State,
                projectManagerName = p.ProjectManagerId == null ? "Unassigned" : (await db.Users.FindAsync(p.ProjectManagerId))?.FullName,
                totalAssignments = list.Count,
                completedAssignments = completed,
                inProgressAssignments = list.Count(a => a.Status == "IN_PROGRESS"),
                blockedAssignments = await CountBlocked(list),
                completionPercentage = Percent(completed, list.Count(a => a.Status != "CANCELLED")),
                projectStatus = p.Status
            });
        }
        return Envelope.Ok(new
        {
            projects
        });
    }
    [HttpGet("work-zones"), Authorize(Policy = "VIEW_OVERVIEW")]
    public async Task<Envelope> Zones(string? projectId, string? pincode, string? workZoneId, string? vendorId, string? workType, string? status, int page = 0, int size = 20, string sort = "zoneName,asc")
    {
        var projects = await Projects(projectId).ToDictionaryAsync(p => p.Id);
        var ids = projects.Keys.ToArray();
        var q = db.WorkZones.Where(z => ids.Contains(z.ProjectId));
        if (!string.IsNullOrWhiteSpace(pincode))
            q = q.Where(z => z.Pincode == pincode.Trim());
        if (!string.IsNullOrWhiteSpace(workZoneId))
            q = q.Where(z => z.Id == workZoneId.Trim());
        var totalElements = await q.CountAsync();
        size = Math.Clamp(size, 1, 2000);
        page = Math.Max(0, page);
        List<object> workZones = [];
        foreach (var z in await q.Sort(sort).Skip(page * size).Take(size).ToListAsync())
        {
            var p = projects[z.ProjectId];
            var items = db.WorkAssignments.Where(a => a.WorkZoneId == z.Id);
            if (!string.IsNullOrWhiteSpace(vendorId))
                items = items.Where(a => a.VendorId == vendorId.Trim());
            if (workType != null)
                items = items.Where(a => a.WorkType == workType);
            if (status != null)
                items = items.Where(a => a.Status == status);
            var rows = await items.ToListAsync();
            var activeWork = rows.Count(Active);
            var blockedWork = await CountBlocked(rows);
            workZones.Add(new
            {
                workZoneId = z.Id,
                z.ZoneCode,
                z.ZoneName,
                z.Pincode,
                z.Locality,
                z.District,
                z.State,
                z.ProjectId,
                p.ProjectCode,
                p.ProjectName,
                z.CenterLatitude,
                z.CenterLongitude,
                totalAssignments = rows.Count,
                activeWork,
                blockedWork,
                completedWork = rows.Count(a => a.Status == "COMPLETED"),
                operationalStatus = blockedWork > 0 ? "BLOCKED" : activeWork > 0 ? "ACTIVE" : z.Status
            });
        }
        return Envelope.Ok(new
        {
            workZones,
            page,
            size,
            totalElements,
            totalPages = (totalElements + size - 1) / size
        });
    }
    [HttpGet("dependency-monitoring")]
    public async Task<Envelope> Dependencies(string? projectId, string? workZoneId)
    {
        List<object> blockedAssignments = [], readyAssignments = [];
        foreach (var a in await Assignments(new(projectId, null, workZoneId, null, null, null, null)).ToListAsync())
        {
            if (Closed(a))
                continue;
            var p = (await db.Projects.FindAsync(a.ProjectId))!;
            var z = (await db.WorkZones.FindAsync(a.WorkZoneId))!;
            var assignedVendorName = (await db.Vendors.FindAsync(a.VendorId))?.CompanyName ?? "Unassigned";
            var workTypeDisplayName = SchedulingService.Name(a.WorkType);
            var blockers = await Blockers(a);
            foreach (var b in blockers)
                blockedAssignments.Add(new
                {
                    assignmentId = a.Id,
                    a.AssignmentCode,
                    a.Title,
                    a.WorkType,
                    workTypeDisplayName,
                    a.ProjectId,
                    p.ProjectCode,
                    p.ProjectName,
                    a.WorkZoneId,
                    workZoneName = z.ZoneName,
                    z.Pincode,
                    assignedVendorName,
                    requiredPredecessorWorkType = b.PredecessorWorkType,
                    requiredPredecessorWorkTypeDisplayName = b.PredecessorWorkTypeDisplayName,
                    predecessorAssignmentCode = b.AssignmentCode ?? "NONE",
                    predecessorVendorName = b.AssignedVendorName ?? "Unassigned",
                    predecessorStatus = b.AssignmentStatus ?? "NOT_STARTED",
                    releaseStatus = b.ReleaseStatus ?? "PENDING_RELEASE",
                    blockingReason = b.Reason,
                    b.RequiredAction
                });
            if (blockers.Count == 0 && Ready(a))
                readyAssignments.Add(new
                {
                    assignmentId = a.Id,
                    a.AssignmentCode,
                    a.Title,
                    a.WorkType,
                    workTypeDisplayName,
                    a.ProjectId,
                    p.ProjectCode,
                    p.ProjectName,
                    a.WorkZoneId,
                    workZoneName = z.ZoneName,
                    z.Pincode,
                    assignedVendorName,
                    currentStatus = a.Status,
                    a.ReleaseStatus,
                    action = a.Status switch
                    {
                        "ASSIGNED" => "Awaiting vendor acceptance to commence field mobilization.",
                        "ACCEPTED" => "All dependencies cleared. Vendor authorized to start physical work.",
                        _ => "Dependencies satisfied. Ready for assignment allocation."
                    }
                });
        }
        return Envelope.Ok(new
        {
            blockedAssignments,
            readyAssignments,
            totalBlocked = blockedAssignments.Count,
            totalReady = readyAssignments.Count
        });
    }
    [HttpGet("vendor-workload")]
    public async Task<Envelope> Workload(string? projectId)
    {
        var q = db.Vendors.AsQueryable();
        if (Role == "VENDOR")
            q = q.Where(v => v.UserId == Actor);
        if (Role == "PROJECT_MANAGER")
        {
            var ps = Projects(projectId);
            q = q.Where(v => db.WorkAssignments.Any(a => a.VendorId == v.Id && ps.Any(p => p.Id == a.ProjectId)));
        }
        List<object> vendors = [];
        foreach (var v in await q.ToListAsync())
        {
            var items = db.WorkAssignments.Where(a => a.VendorId == v.Id);
            if (Filter(projectId))
                items = items.Where(a => a.ProjectId == projectId!.Trim());
            var rows = await items.ToListAsync();
            int active = rows.Count(Active);
            vendors.Add(new
            {
                vendorId = v.Id,
                v.VendorCode,
                v.CompanyName,
                v.ContactPerson,
                v.Status,
                activeAssignments = active,
                completedAssignments = rows.Count(a => a.Status == "COMPLETED"),
                pendingAcceptance = rows.Count(a => a.Status == "ASSIGNED"),
                blockedAssignments = await CountBlocked(rows),
                rejectedAssignments = rows.Count(Rejected),
                currentWorkload = active,
                serviceCategories = await db.VendorServiceCategories.Where(c => c.VendorId == v.Id).Select(c => c.ServiceCategory).ToListAsync()
            });
        }
        return Envelope.Ok(new
        {
            vendors
        });
    }
    static string EventTitle(string type) => type switch
    {
        "WORK_ASSIGNMENT_CREATED" => "Work Assignment Allocated",
        "VENDOR_ACCEPTED_ASSIGNMENT" => "Vendor Accepted Assignment",
        "VENDOR_REJECTED_ASSIGNMENT" => "Vendor Declined Assignment",
        "WORK_STARTED" => "Field Execution Started",
        "WORK_SUBMITTED_FOR_REVIEW" => "Work Submitted for Review",
        "WORK_COMPLETED" => "Assignment Completed",
        "PREREQUISITE_RELEASED" => "Prerequisite Cleared & Released",
        "PREREQUISITE_RELEASE_REJECTED" => "Prerequisite Release Rejected",
        "ASSIGNMENT_VALIDATION_BLOCKED" => "Dependency Validation Blocked",
        "SCHEDULING_CONFLICT_DETECTED" => "Scheduling Conflict Detected",
        "DEPENDENCY_RULE_CREATED" => "New Dependency Rule Configured",
        "PROJECT_CREATED" => "Infrastructure Project Created",
        "WORK_ZONE_CREATED" => "Work Zone Operationalized",
        "VENDOR_ASSOCIATED" => "Vendor Project Onboarding",
        _ => Title(type)
    };
    [HttpGet("recent-activity")]
    public async Task<Envelope> Activity(string? projectId, int page = 0, int size = 15)
    {
        var q = db.AuditEvents.AsQueryable();
        if (Role == "VENDOR")
        {
            var v = await db.Vendors.FirstOrDefaultAsync(x => x.UserId == Actor);
            if (v == null)
                return Envelope.Ok(new
                {
                    events = Array.Empty<object>(),
                    page,
                    size,
                    totalElements = 0,
                    totalPages = 0
                });
            q = q.Where(e => e.EntityId == v.Id || db.WorkAssignments.Any(a => a.Id == e.EntityId && a.VendorId == v.Id));
        }
        else if (Filter(projectId))
            q = q.Where(e => e.EntityId == projectId!.Trim() || db.WorkAssignments.Any(a => a.Id == e.EntityId && a.ProjectId == projectId.Trim()));
        int totalElements = await q.CountAsync();
        size = Math.Clamp(size, 1, 2000);
        page = Math.Max(0, page);
        List<object> events = [];
        HashSet<string> actors = [];
        foreach (var e in await q.OrderByDescending(x => x.CreatedAt).Skip(page * size).Take(size).ToListAsync())
        {
            var user = e.ActorId == null ? null : await db.Users.FindAsync(e.ActorId);
            var a = e.EntityType == "WORK_ASSIGNMENT" ? await db.WorkAssignments.FindAsync(e.EntityId) : null;
            var z = a != null ? await db.WorkZones.FindAsync(a.WorkZoneId) : e.EntityType == "WORK_ZONE" ? await db.WorkZones.FindAsync(e.EntityId) : null;
            var p = z != null ? await db.Projects.FindAsync(z.ProjectId) : e.EntityType == "PROJECT" ? await db.Projects.FindAsync(e.EntityId) : null;
            events.Add(new
            {
                e.Id,
                e.EventType,
                eventTitle = EventTitle(e.EventType),
                e.EntityType,
                e.EntityId,
                e.Summary,
                e.Reason,
                e.ActorId,
                actorName = user?.FullName ?? "System",
                actorRole = user != null && actors.Add(user.Id) ? user.Role : "AUTOMATED",
                projectReference = p?.ProjectCode,
                workZoneReference = z?.ZoneCode,
                assignmentCode = a?.AssignmentCode,
                timestamp = e.CreatedAt
            });
        }
        return Envelope.Ok(new
        {
            events,
            page,
            size,
            totalElements,
            totalPages = (totalElements + size - 1) / size
        });
    }
    [HttpGet("search")]
    public async Task<Envelope> Search(string? q, string? search)
    {
        var term = (string.IsNullOrWhiteSpace(q) ? search : q)?.Trim();
        List<object> results = [];
        if (term?.Length >= 2)
        {
            var pattern = "%" + term + "%";
            var projects = await Projects(null).ToDictionaryAsync(p => p.Id);
            var ids = projects.Keys.ToArray();
            var assns = Assignments(new(null, null, null, null, null, null, null));
            var matches = from a in assns join z in db.WorkZones on a.WorkZoneId equals z.Id join v in db.Vendors on a.VendorId equals v.Id where EF.Functions.Like(a.AssignmentCode, pattern) || EF.Functions.Like(a.Title, pattern) || EF.Functions.Like(v.CompanyName, pattern) || EF.Functions.Like(z.ZoneName, pattern) || EF.Functions.Like(z.Pincode, pattern) select new { a.Id, type = "ASSIGNMENT", code = a.AssignmentCode, a.Title, subtitle = z.ZoneName + " (" + z.Pincode + ") • " + v.CompanyName, a.Status, link = "/work-assignments/" + a.Id };
            results.AddRange(await matches.Take(10).ToListAsync());
            foreach (var z in await db.WorkZones.Where(z => ids.Contains(z.ProjectId) && (EF.Functions.Like(z.ZoneCode, pattern) || EF.Functions.Like(z.ZoneName, pattern) || EF.Functions.Like(z.Pincode, pattern) || EF.Functions.Like(z.Locality, pattern))).Take(5).ToListAsync())
                results.Add(new
                {
                    z.Id,
                    type = "ZONE",
                    code = z.ZoneCode,
                    title = z.ZoneName + " (PIN: " + z.Pincode + ")",
                    subtitle = projects[z.ProjectId].ProjectName + " • " + z.Locality,
                    z.Status,
                    link = "/work-zones"
                });
            if (Role != "VENDOR")
            foreach (var v in await db.Vendors.Where(v => EF.Functions.Like(v.VendorCode, pattern) || EF.Functions.Like(v.CompanyName, pattern) || EF.Functions.Like(v.ContactPerson, pattern)).Take(5).ToListAsync())
                results.Add(new
                {
                    v.Id,
                    type = "VENDOR",
                    code = v.VendorCode,
                    title = v.CompanyName,
                    subtitle = v.ContactPerson + " • " + v.City + ", " + v.State,
                    v.Status,
                    link = "/vendors/" + v.Id
                });
            foreach (var p in projects.Values.Where(p => p.ProjectCode.Contains(term, StringComparison.OrdinalIgnoreCase) || p.ProjectName.Contains(term, StringComparison.OrdinalIgnoreCase)))
                results.Add(new
                {
                    p.Id,
                    type = "PROJECT",
                    code = p.ProjectCode,
                    title = p.ProjectName,
                    subtitle = p.ClientName + " • " + p.District + ", " + p.State,
                    p.Status,
                    link = "/projects/" + p.Id
                });
        }
        return Envelope.Ok(new
        {
            results,
            total = results.Count
        });
    }
}