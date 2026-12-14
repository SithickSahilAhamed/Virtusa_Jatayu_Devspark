using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/v1/intelligence/risk"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER")]
public class PredictiveRiskController(InfraDb context, AuditService recorder) : IntelligenceOps(context, recorder)
{
    async Task<ProjectRiskAlertsRow> Alert(string id) => await db.ProjectRiskAlerts.FindAsync(id) ?? throw new ApiFailure("Risk alert not found: " + id);
    async Task<object> AlertDto(ProjectRiskAlertsRow a) => new { a.Id, a.AssessmentId, a.ProjectId, (await Project(a.ProjectId)).ProjectName, a.WorkZoneId, workZoneName = (await db.WorkZones.FindAsync(a.WorkZoneId))?.ZoneName, a.VendorId, vendorName = (await db.Vendors.FindAsync(a.VendorId))?.CompanyName, a.WorkAssignmentId, workAssignmentCode = (await db.WorkAssignments.FindAsync(a.WorkAssignmentId))?.AssignmentCode, a.RiskCategory, a.RiskLevel, a.Title, a.ProblemStatement, a.SupportingEvidenceData, a.RootCauseReason, a.OperationalImpact, a.RecommendedAction, a.MissingDataNotes, a.AlertStatus, resolvedById = a.ResolvedBy, resolvedByName = (await db.Users.FindAsync(a.ResolvedBy))?.FullName, a.ResolutionNotes, a.ResolvedAt, a.CreatedAt };
    async Task<object> Assessment(ProjectRiskAssessmentsRow a) => new { a.Id, a.AssessmentCode, a.ProjectId, (await Project(a.ProjectId)).ProjectName, a.WorkZoneId, workZoneName = (await db.WorkZones.FindAsync(a.WorkZoneId))?.ZoneName, a.OverallRiskLevel, a.ScheduleRiskLevel, a.VendorRiskLevel, a.QualityRiskLevel, a.ResourceRiskLevel, a.DependencyRiskLevel, a.OverallScore, a.CalculationMethod, a.EvaluatedAt, activeAlertsCount = await db.ProjectRiskAlerts.CountAsync(r => r.ProjectId == a.ProjectId && r.AlertStatus == "ACTIVE") };
    [HttpPost("evaluate"), Authorize("RISK_MANAGE")]
    public async Task<IActionResult> Evaluate(string projectId)
    {
        var p = await db.Projects.FindAsync(projectId) ?? throw new ApiFailure("Project not found: " + projectId);
        var today = DateOnly.FromDateTime(DateTime.Now);
        var overdue = await db.ProjectMilestones.Where(m => m.ProjectId == projectId && m.PlannedEndDate < today && m.Status != "PAID" && m.Status != "PAYMENT_APPROVED").OrderBy(m => m.SequenceNumber).Select(m => m.MilestoneCode).ToListAsync();
        var open = await db.CorrectiveActions.CountAsync(c => c.Status == "OPEN" && db.WorkAssignments.Any(w => w.Id == c.AssignmentId && w.ProjectId == projectId));
        var defects = await db.InfrastructureDefects.Where(d => d.ProjectId == projectId).ToListAsync();
        int recurring = defects.Count(d => d.IsRecurring), critical = defects.Count(d => d.Severity == "CRITICAL" && d.Status != "RESOLVED");
        var active = await db.WorkAssignments.CountAsync(a => a.ProjectId == projectId && a.Status == "IN_PROGRESS");
        bool empty = active > 0 && !await db.WorkerSiteAccess.AnyAsync(a => a.ProjectId == projectId && a.AccessStatus == "ALLOW_ENTRY" && a.ExitTime == null);
        bool rules = active > 0 && await db.WorkTypeDependencies.AnyAsync(d => d.IsActive && (d.ProjectId == null || d.ProjectId == projectId));
        var schedule = overdue.Count > 1 ? 85 : overdue.Count == 1 ? 65 : 10;
        var vendor = open >= 3 ? 70 : open > 0 ? 40 : 12;
        var quality = critical > 0 || recurring >= 2 ? 90 : recurring > 0 || defects.Any(d => d.Severity == "HIGH" && d.Status != "RESOLVED") ? 65 : defects.Count > 2 ? 35 : 10;
        var score = (schedule + vendor + quality) * 0.25m + (empty ? 60 : 15) * 0.15m + (rules ? 25 : 10) * 0.10m;
        static string Level(decimal n) => n >= 75 ? "CRITICAL" : n >= 50 ? "HIGH" : n >= 25 ? "MEDIUM" : "LOW";
        var a = new ProjectRiskAssessmentsRow { Id = NewId(), AssessmentCode = $"RSK-ASSESS-{await Seq("RSK"):D5}", ProjectId = p.Id, OverallRiskLevel = Level(score), ScheduleRiskLevel = Level(schedule), VendorRiskLevel = Level(vendor), QualityRiskLevel = Level(quality), ResourceRiskLevel = empty ? "HIGH" : "LOW", DependencyRiskLevel = "LOW", OverallScore = score, CalculationMethod = "MULTI_DIMENSIONAL_HEURISTIC_V2", EvaluatedAt = Now, CreatedAt = Now };
        db.Add(a);
        void Add(string category, string level, string title, string problem, string evidence, string cause, string impact, string recommendation)
        {
            db.Add(new ProjectRiskAlertsRow { Id = NewId(), AssessmentId = a.Id, ProjectId = p.Id, RiskCategory = category, RiskLevel = level, Title = title, ProblemStatement = problem, SupportingEvidenceData = evidence, RootCauseReason = cause, OperationalImpact = impact, RecommendedAction = recommendation, AlertStatus = "ACTIVE", CreatedAt = Now });
        }
        if (overdue.Count > 0)
            Add("SCHEDULE_RISK", a.ScheduleRiskLevel, $"Project Milestones Overdue: {overdue.Count} stage(s) delayed",
         "Target milestone delivery dates have lapsed without completion verification.", $"Overdue milestone codes: {string.Join(", ", overdue)}. Current date: {today:yyyy-MM-dd}", "Incomplete physical work packages and unclosed quality inspection items.", "Delayed milestone disbursement, contractor liquidity pressure, and corridor traffic blockade.", "Issue work acceleration notice and fast-track pending quality inspections.");
        if (open >= 2)
            Add("VENDOR_EXECUTION_RISK", a.VendorRiskLevel, $"Elevated Vendor Corrective Action Backlog: {open} unclosed",
         "Assigned contractors have accumulating open corrective action requests requiring rework.", $"Open corrective action count: {open} items awaiting contractor resubmission.", "Insufficient field supervision or sub-standard material delivery.", "Quality gate rejection during milestone inspection and potential rework penalties.", "Mandate dedicated QA supervisor on site and convene joint vendor coordination review.");
        if (quality >= 65)
            Add("QUALITY_RISK", a.QualityRiskLevel, "High Structural Defect Recurrence Rate Detected",
         "Computer vision and inspection logs reveal repeated surface cracks or compaction failures in same zones.", $"Found {recurring} recurring defects and {critical} critical unaddressed defects. Total project defect count: {defects.Count}", "Underlying sub-grade instability, inadequate compaction rolling, or incorrect bitumen mix ratio.", "Premature road surface deterioration, pothole formation under monsoon conditions.", "Halt wearing course asphalt overlay until core test and re-compaction test are validated.");
        if (empty)
            Add("RESOURCE_RISK", "HIGH", "Zero Verified Workforce Checked In for Active Assignments",
         "Work assignments are marked IN_PROGRESS but WorkerTrust site access logs indicate 0 verified workers checked in.", $"Active assignments in progress: {active}, Workers on site: 0.", "Unregistered labor bypass of access turnstiles, or stalled site work without status update.", "Severe safety liability, non-compliance with municipal safety directives, and DPDP act breach.", "Dispatch field supervisor to verify site presence and enforce digital QR check-in protocol.");
        await db.SaveChangesAsync();
        return StatusCode(201, Envelope.Ok(await Assessment(a), "Project risk evaluated successfully"));
    }
    [HttpGet("assessments/latest")]
    public async Task<Envelope> Latest(string projectId)
    {
        var a = await db.ProjectRiskAssessments.Where(r => r.ProjectId == projectId).OrderByDescending(r => r.EvaluatedAt).FirstOrDefaultAsync();
        return a == null ? Envelope.Ok(null, "No risk assessment recorded yet") : Envelope.Ok(await Assessment(a), "Latest project risk assessment retrieved");
    }
    [HttpGet("alerts")]
    public Task<Envelope> Alerts(string? projectId, string? category, string? level, string? status, int page = 0, int size = 20) => Pages.Map(db.ProjectRiskAlerts.Where(a => (projectId == null || a.ProjectId == projectId) && (category == null || a.RiskCategory == category) && (level == null || a.RiskLevel == level) && (status == null || a.AlertStatus == status)), page, size, AlertDto, "Risk alerts retrieved");
    [HttpGet("alerts/{id}")]
    public async Task<Envelope> Get(string id) => Envelope.Ok(await AlertDto(await Alert(id)), "Risk alert details retrieved");
    [HttpPatch("alerts/{id}/status"), Authorize("RISK_MANAGE")]
    public async Task<Envelope> Update(string id, RiskResolutionRequest x)
    {
        var a = await Alert(id);
        a.AlertStatus = x.Status;
        a.ResolutionNotes = x.ResolutionNotes;
        a.ResolvedBy = Actor;
        if (x.Status is "RESOLVED" or "DISMISSED")
            a.ResolvedAt = Now;
        await db.SaveChangesAsync();
        return Envelope.Ok(await AlertDto(a), "Risk alert status updated successfully");
    }
    [HttpGet("dashboard")]
    public async Task<Envelope> Dashboard(string? projectId)
    {
        var p = await Pick(projectId);
        var id = p?.Id ?? projectId ?? "none";
        var latest = await db.ProjectRiskAssessments.Where(a => a.ProjectId == id).OrderByDescending(a => a.EvaluatedAt).FirstOrDefaultAsync();
        var alerts = await db.ProjectRiskAlerts.Where(a => a.ProjectId == id && a.AlertStatus == "ACTIVE").ToListAsync();
        List<object> topAlerts = [];
        string[] levels = ["LOW", "MEDIUM", "HIGH", "CRITICAL", "INSUFFICIENT_DATA"];
        foreach (var a in alerts.OrderByDescending(x => Array.IndexOf(levels, x.RiskLevel)).Take(5))
            topAlerts.Add(await AlertDto(a));
        return Envelope.Ok(new
        {
            projectId = id,
            projectName = p?.ProjectName ?? "No Project Available",
            overallRiskLevel = latest?.OverallRiskLevel ?? "LOW",
            overallScore = latest?.OverallScore ?? (p == null ? 0 : 15),
            totalActiveAlerts = alerts.Count,
            criticalAlerts = alerts.Count(a => a.RiskLevel == "CRITICAL"),
            highAlerts = alerts.Count(a => a.RiskLevel == "HIGH"),
            mediumAlerts = alerts.Count(a => a.RiskLevel == "MEDIUM"),
            lowAlerts = alerts.Count(a => a.RiskLevel == "LOW"),
            alertsByCategory = Counts(alerts.Select(a => a.RiskCategory)),
            topAlerts
        }, "Risk dashboard summary retrieved");
    }
}
[Route("api/v1/intelligence")]
public class IntelligenceSuiteController(InfraDb context, AuditService recorder) : IntelligenceOps(context, recorder)
{
    [HttpGet("overview"), Authorize("INTELLIGENCE_VIEW")]
    public async Task<Envelope> Get(string? projectId)
    {
        var p = await Pick(projectId);
        var id = p?.Id ?? projectId ?? "none";
        var reqs = await db.ContractRequirements.Where(r => r.ProjectId == id).ToListAsync();
        var verified = await Verified(id);
        var mapped = await Mappings(id).CountAsync();
        var defects = await db.InfrastructureDefects.Where(d => d.ProjectId == id).ToListAsync();
        var recurring = defects.Count(d => d.IsRecurring);
        var latest = await db.ProjectRiskAssessments.Where(a => a.ProjectId == id).OrderByDescending(a => a.EvaluatedAt).FirstOrDefaultAsync();
        var alerts = await db.ProjectRiskAlerts.Where(a => a.ProjectId == id && a.AlertStatus == "ACTIVE").Select(x => x.RiskLevel).ToListAsync();
        // The supplied overview passes the physical measurement count in this position.
        return Envelope.Ok(new
        {
            projectId = id,
            projectName = p?.ProjectName ?? "No Project Available",
            totalContracts = await db.ProjectContracts.CountAsync(c => c.ProjectId == id),
            totalRequirements = reqs.Count,
            approvedRequirements = reqs.Count(r => r.ApprovalStatus == "APPROVED"),
            verifiedEvidenceCount = verified,
            waivedRequirements = reqs.Count(r => r.RequiresPhysicalMeasurement),
            contractCompliancePercentage = reqs.Count > 0 ? Ratio(verified, mapped) : 0,
            totalDefects = defects.Count,
            openDefects = defects.Count(d => d.Status is "DETECTED" or "UNDER_REVIEW"),
            recurringDefects = recurring,
            defectRecurrencePercentage = Ratio(recurring, defects.Count),
            resolvedDefects = defects.Count(d => d.Status == "RESOLVED"),
            defectsByCategory = Counts(defects.Select(d => d.Category)),
            overallRiskLevel = latest?.OverallRiskLevel ?? "LOW",
            overallRiskScore = latest?.OverallScore ?? (p == null ? 0 : 15),
            activeRiskAlerts = alerts.Count,
            criticalRiskAlerts = alerts.Count(s => s == "CRITICAL"),
            lastEvaluatedAt = Now
        }, "Project intelligence overview retrieved");
    }
}