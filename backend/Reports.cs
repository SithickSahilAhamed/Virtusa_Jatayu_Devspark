using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Text;
using System.Globalization;
using System.ComponentModel.DataAnnotations;
public record ReportInput([Required, RegularExpression("^(VENDOR_PERFORMANCE|PROJECT_PROGRESS|WORK_ASSIGNMENT|QUALITY_INSPECTION|CORRECTIVE_ACTION|AUDIT_EVENT|MILESTONE_FINANCIAL)$")] string ReportType, string? Format, string? Title, string? ProjectId, string? VendorId, DateOnly? StartDate, DateOnly? EndDate);
[Route("api/v1/reports")]
public class ReportExportController(InfraDb context, AuditService recorder) : PerformanceOps(context, recorder)
{
    static string CsvCell(object? value)
    {
        var s = value switch
        {
            DateTimeOffset t => t.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.FFFFFF'Z'", CultureInfo.InvariantCulture),
            DateOnly day => day.ToString("yyyy-MM-dd"),
            double d => d.ToString("0.0###############", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? ""
        };
        if(s.TrimStart().FirstOrDefault() is '=' or '+' or '-' or '@' && value is string) s="'"+s;
        return s.IndexOfAny([',', '"', '\n']) < 0 ? s : "\"" + s.Replace("\"", "\"\"") + "\"";
    }
    async Task<string> Csv(ReportInput x)
    {
        var sb = new StringBuilder();
        void Row(params object?[] cells) => sb.AppendJoin(',', cells.Select(CsvCell)).Append('\n');
        switch (x.ReportType)
        {
            case "VENDOR_PERFORMANCE":
                sb.Append("Vendor Code,Company Name,Overall Score,Tier,Quality Pass Rate (%),On-Time Rate (%),Rework Rate (%),Completion Rate (%),Total Assignments\n");
                foreach (var v in await DirectoryFor(x.ProjectId))
                    Row(v.VendorCode, v.CompanyName, v.OverallScore, v.RankingTier, v.QualityPassRate, v.OnTimeRate, v.ReworkRate, v.CompletionRate, v.SampleCounts["totalEligibleAssignments"]);
                break;
            case "PROJECT_PROGRESS":
                sb.Append("Project Code,Project Name,Status,Budget,Total Assignments,Approved Assignments,Completion Rate (%),Milestone Progress (%)\n");
                foreach (var p in await db.Projects.ToListAsync())
                {
                    var a = await db.WorkAssignments.Where(a => a.ProjectId == p.Id).Select(a => a.Status).ToListAsync();
                    int done = a.Count(s => s == "COMPLETED");
                    // ReportExportService emits this literal for milestone progress independently of the dashboard.
                    Row(p.ProjectCode, p.ProjectName, p.Status, db.PrivateFunding.Contains(p.Id)?null:p.Budget, a.Count, done, Rate(done, a.Count).ToString("F2", CultureInfo.InvariantCulture), "100.00");
                }
                break;
            case "WORK_ASSIGNMENT":
                sb.Append("Assignment Code,Title,Work Type,Vendor,Project,Status,Release Status,Planned Start,Target End\n");
                foreach (var a in await db.WorkAssignments.Where(a => x.ProjectId == null || x.ProjectId == a.ProjectId).ToListAsync())
                    Row(a.AssignmentCode, a.Title, a.WorkType, (await db.Vendors.FindAsync(a.VendorId))?.CompanyName, (await db.Projects.FindAsync(a.ProjectId))?.ProjectName, a.Status, a.ReleaseStatus, a.PlannedStartDate, a.TargetEndDate);
                break;
            case "QUALITY_INSPECTION":
                sb.Append("Assessment Code,Assignment Code,Status,Completeness Score,Total Criteria,Passed Criteria,Created At\n");
                foreach (var q in await db.QualityAssessments.ToListAsync())
                    Row(q.AssessmentCode, (await db.WorkAssignments.FindAsync(q.AssignmentId))?.AssignmentCode, q.Status, q.EvidenceCompletenessScore, q.TotalCriteriaEvaluated, q.PassedCriteriaCount, q.CreatedAt);
                break;
            case "CORRECTIVE_ACTION":
                sb.Append("Action Code,Vendor,Action Type,Severity,Status,Description,Due At,Created At\n");
                foreach (var c in await db.CorrectiveActions.ToListAsync())
                    Row(c.ActionCode, (await db.Vendors.FindAsync(c.VendorId))?.CompanyName, c.ActionType, c.Severity, c.Status, c.Description, c.DueAt ?? (object)"null", c.CreatedAt);
                break;
            case "AUDIT_EVENT":
                sb.Append("Event Code,Category,Event Type,Actor,Entity Type,Entity Reference,Outcome,Created At,Event Hash\n");
                foreach (var e in await db.AuditEvents.ToListAsync())
                    Row(e.EventCode, e.EventCategory, e.EventType, e.ActorName, e.EntityType, e.EntityReference, e.Outcome, e.CreatedAt, e.EventHash);
                break;
            case "MILESTONE_FINANCIAL":
                sb.Append("Milestone Code,Name,Project,Vendor,Milestone Value,Status,Payment Policy,Sequence\n");
                foreach (var m in await db.ProjectMilestones.ToListAsync())
                    Row(m.MilestoneCode, m.Name, (await db.Projects.FindAsync(m.ProjectId))?.ProjectName, (await db.Vendors.FindAsync(m.VendorId))?.CompanyName, m.MilestoneValue, m.Status, m.PaymentPolicy, m.SequenceNumber);
                break;
            default:
                throw new ApiFailure("Malformed JSON request payload or unreadable input");
        }
        return sb.ToString();
    }
    async Task<object> Dto(AnalyticsReportJobsRow j) => new { j.Id, j.ReportCode, j.ReportType, j.Title, j.Format, j.Status, j.RecordCount, requestedByName = (await db.Users.FindAsync(j.RequestedBy))?.FullName, j.CreatedAt, j.CompletedAt };
    async Task<AnalyticsReportJobsRow> Find(string id, string action)
    {
        var job = await db.AnalyticsReportJobs.FirstOrDefaultAsync(j => j.Id == id || j.ReportCode == id) ?? throw new ApiFailure("Report job not found: " + id, 404);
        if (!User.HasClaim("permission","EXPORT_REPORTS") || job.ReportType=="AUDIT_EVENT" && !User.HasClaim("permission","VIEW_AUDIT_TRAIL") || job.RequestedBy != Actor || job.ScopeDigest!=db.ScopeDigest)
            throw new ApiFailure($"Unauthorized to {action} other user's report job", 403);
        return job;
    }
    [HttpGet, HttpGet("jobs"), Authorize("VIEW_ANALYTICS")]
    public Task<Envelope> List(int page = 0, int size = 20) => Pages.Map(db.AnalyticsReportJobs.Where(j => j.RequestedBy == Actor).OrderByDescending(j => j.CreatedAt), page, size, Dto, "Operation successful");
    [HttpGet("{reportId}"), HttpGet("jobs/{reportId}"), Authorize("VIEW_ANALYTICS")]
    public async Task<Envelope> Get(string reportId) => Envelope.Ok(await Dto(await Find(reportId, "access")));
    [HttpGet("{reportId}/download"), HttpGet("jobs/{reportId}/download"), Authorize("VIEW_ANALYTICS")]
    public async Task<IActionResult> Download(string reportId) => File(Encoding.UTF8.GetBytes((await Find(reportId, "download")).OutputReference ?? ""), "text/csv; charset=UTF-8", $"report_{reportId}.csv");
    [HttpPost("export"), Authorize("EXPORT_REPORTS")]
    public async Task<IActionResult> Export(ReportInput x)
    {
        if (x.ProjectId!=null && !await db.Projects.AnyAsync(p=>p.Id==x.ProjectId) ||
            x.VendorId!=null && !await db.Vendors.AnyAsync(v=>v.Id==x.VendorId)) throw new ApiFailure("Scope unavailable",404);
        if(x.ReportType=="AUDIT_EVENT" && !User.HasClaim("permission","VIEW_AUDIT_TRAIL")) throw new ApiFailure("Audit scope required",403);
        var csv = await Csv(x);
        var seq = (await db.Database.SqlQueryRaw<long>("SELECT NEXT VALUE FOR report_seq AS [Value]").ToListAsync()).Single();
        var now = DateTimeOffset.UtcNow;
        var job = new AnalyticsReportJobsRow { Id = NewId(), ReportCode = "REP-" + seq, ReportType = x.ReportType, Title = string.IsNullOrWhiteSpace(x.Title) ? "Report: " + x.ReportType : x.Title, RequestedBy = Actor, ScopeDigest=db.ScopeDigest, Format = "CSV", Status = "COMPLETED", RecordCount = csv.TrimEnd('\n').Count(ch => ch == '\n'), OutputReference = csv, CreatedAt = now, CompletedAt = now };
        db.Add(job);
        await Record(new()
        {
            EventType = "REPORT_EXPORTED",
            Action = "EXPORT_REPORT",
            EntityType = "REPORT",
            EntityId = job.Id,
            EntityReference = job.ReportCode,
            ProjectId = x.ProjectId,
            VendorId = x.VendorId,
            Summary = $"Exported {x.ReportType} report with {job.RecordCount} records"
        });
        return StatusCode(201, Envelope.Ok(await Dto(job)));
    }
}