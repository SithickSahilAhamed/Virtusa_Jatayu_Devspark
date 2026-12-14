using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Text.Json;
[Route("api/v1/intelligence/defects"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER")]
public class DefectIntelligenceController(InfraDb context, AuditService recorder, DefectService defects) : IntelligenceOps(context, recorder)
{
    async Task<InfrastructureDefectsRow> Find(string id) => await db.InfrastructureDefects.FindAsync(id) ?? throw new ApiFailure("Defect not found: " + id);
    async Task<object> Dto(InfrastructureDefectsRow d)
    {
        var e = await db.WorkEvidence.FindAsync(d.EvidenceId);
        return new
        {
            d.Id,
            d.DefectCode,
            d.EvidenceId,
            evidenceCode = e?.EvidenceCode,
            evidenceThumbnailUrl = Preview(e),
            d.AssignmentId,
            assignmentCode = (await db.WorkAssignments.FindAsync(d.AssignmentId))?.AssignmentCode,
            d.ProjectId,
            (await Project(d.ProjectId)).ProjectName,
            d.WorkZoneId,
            workZoneName = (await db.WorkZones.FindAsync(d.WorkZoneId))?.ZoneName,
            d.VendorId,
            vendorName = (await db.Vendors.FindAsync(d.VendorId))?.CompanyName,
            d.Category,
            d.Severity,
            d.Status,
            d.Confidence,
            d.BoundingBoxJson,
            d.ModelId,
            d.ModelVersion,
            d.Description,
            recurring = d.IsRecurring,
            d.RecurringClusterId,
            d.RecurrenceCount,
            d.InitialDetectedAt,
            d.ResolvedAt,
            reviewedById = d.ReviewedBy,
            reviewedByName = (await db.Users.FindAsync(d.ReviewedBy))?.FullName,
            d.ReviewNotes,
            d.CreatedAt
        };
    }
    [HttpPost, Authorize("DEFECT_MANAGE")]
    public async Task<IActionResult> Create(CreateDefectRequest x)
    {
        var d = await defects.Create(x, await Current());
        return StatusCode(201, Envelope.Ok(await Dto(d), "Defect recorded successfully"));
    }
    [HttpGet]
    public Task<Envelope> List(string? projectId, string? vendorId, string? category, string? status, bool? recurring, int page = 0, int size = 20) => Pages.Map(db.InfrastructureDefects.Where(d => (projectId == null || d.ProjectId == projectId) && (vendorId == null || d.VendorId == vendorId) && (category == null || d.Category == category) && (status == null || d.Status == status) && (recurring == null || d.IsRecurring == recurring)), page, size, Dto, "Defects retrieved");
    [HttpGet("{id}")]
    public async Task<Envelope> Get(string id) => Envelope.Ok(await Dto(await Find(id)), "Defect details retrieved");
    [HttpGet("{id}/recurrence-candidates")]
    public async Task<Envelope> Candidates(string id) => Envelope.Ok(await (from c in db.DefectSimilarityCandidates join d in db.InfrastructureDefects on c.CandidateDefectId equals d.Id where c.DefectId == id orderby c.SimilarityScore descending select new { c.Id, c.CandidateDefectId, candidateDefectCode = d.DefectCode, candidateCategory = d.Category, candidateSeverity = d.Severity, candidateStatus = d.Status, c.SimilarityScore, c.SpatialDistanceMeters, c.TemporalDistanceDays, c.ComparisonBasis, c.HumanConfirmed, c.CreatedAt }).ToListAsync(), "Recurrence similarity candidates retrieved");
    [HttpPatch("{id}/status"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER,FIELD_ENGINEER,VENDOR")]
    public async Task<Envelope> Update(string id, DefectStatusUpdateRequest x)
    {
        var d = await Find(id);
        var old = d.Status;
        d.Status = x.NewStatus;
        d.ReviewedBy = Actor;
        d.ReviewNotes = x.ReviewNotes;
        d.UpdatedAt = Now;
        if (d.Status == "RESOLVED")
            d.ResolvedAt ??= Now;
        defects.History(await Current(), d, old, x.ActionTaken ?? "LIFECYCLE_TRANSITION", x.ReviewNotes ?? "Status updated to " + x.NewStatus);
        await db.SaveChangesAsync();
        return Envelope.Ok(await Dto(d), "Defect status updated successfully");
    }
    [HttpPost("recurrence/{candidateId}/confirm"), Authorize("DEFECT_MANAGE")]
    public async Task<Envelope> Confirm(string candidateId, bool confirmed = true)
    {
        var candidate = await db.DefectSimilarityCandidates.FindAsync(candidateId) ?? throw new ApiFailure("Recurrence candidate not found: " + candidateId);
        candidate.HumanConfirmed = confirmed;
        if (confirmed)
        {
            var d = await Find(candidate.DefectId);
            d.IsRecurring = true;
            d.RecurringClusterId ??= candidate.CandidateDefectId;
            d.RecurrenceCount = Math.Max(d.RecurrenceCount ?? 0, 1);
            d.UpdatedAt = Now;
            defects.History(await Current(), d, d.Status, "HUMAN_RECURRENCE_CONFIRMATION", "Human reviewer confirmed recurrence with defect: " + (await Find(candidate.CandidateDefectId)).DefectCode);
        }
        await db.SaveChangesAsync();
        return Envelope.Ok(null, confirmed ? "Recurrence confirmed" : "Recurrence rejected");
    }
    [HttpGet("summary")]
    public async Task<Envelope> Summary(string? projectId)
    {
        var p = await Pick(projectId);
        var id = p?.Id ?? projectId ?? "none";
        var defects = await db.InfrastructureDefects.Where(d => d.ProjectId == id).ToListAsync();
        var recurring = defects.Count(d => d.IsRecurring);
        var zones = await (from d in db.InfrastructureDefects join z in db.WorkZones on d.WorkZoneId equals z.Id where d.ProjectId == id select z.ZoneName).ToListAsync();
        return Envelope.Ok(new
        {
            projectId = id,
            projectName = p?.ProjectName ?? "No Project Available",
            totalDefects = defects.Count,
            openDefects = defects.Count(d => d.Status is "DETECTED" or "UNDER_REVIEW"),
            confirmedDefects = defects.Count(d => d.Status == "CONFIRMED"),
            recurringDefects = recurring,
            resolvedDefects = defects.Count(d => d.Status == "RESOLVED"),
            correctiveActionsPending = defects.Count(d => d.Status == "CORRECTIVE_ACTION_REQUIRED"),
            recurringPercentage = Ratio(recurring, defects.Count),
            defectsByCategory = Counts(defects.Select(d => d.Category)),
            defectsBySeverity = Counts(defects.Select(d => d.Severity)),
            defectsByZone = Counts(zones)
        }, "Defect dashboard summary retrieved");
    }
    [HttpGet("vendor-scorecard/{vendorId}")]
    public async Task<Envelope> Scorecard(string vendorId)
    {
        var v = await db.Vendors.FindAsync(vendorId) ?? throw new ApiFailure("Vendor not found: " + vendorId);
        var ds = await db.InfrastructureDefects.Where(d => d.VendorId == vendorId).ToListAsync();
        var totalAssignments = await db.WorkAssignments.CountAsync(a => a.VendorId == vendorId);
        var totalInspections = Math.Max(totalAssignments, ds.Count);
        var firstPassApprovals = totalInspections - ds.Count;
        var recurring = ds.Count(d => d.IsRecurring);
        var times = ds.Where(d => d.ResolvedAt != null).Select(d => (long)(d.ResolvedAt!.Value - d.InitialDetectedAt!.Value).TotalHours / 24d).ToList();
        return Envelope.Ok(new
        {
            vendorId,
            vendorName = v.CompanyName,
            totalAssignments,
            totalInspections,
            firstPassApprovals,
            firstPassApprovalRate = totalInspections == 0 ? 100 : Ratio(firstPassApprovals, totalInspections),
            totalDefectsReported = ds.Count,
            confirmedDefects = ds.Count(d => d.Status is "CONFIRMED" or "CORRECTIVE_ACTION_REQUIRED" or "RESOLVED"),
            recurringDefectsCount = recurring,
            recurringDefectRate = Ratio(recurring, ds.Count),
            resolvedDefects = ds.Count(d => d.Status == "RESOLVED"),
            averageResolutionDays = times.Count == 0 ? 0 : Math.Round(times.Average(), 1, MidpointRounding.AwayFromZero),
            defectsByCategory = Counts(ds.Select(d => d.Category))
        }, "Vendor defect scorecard retrieved");
    }
}