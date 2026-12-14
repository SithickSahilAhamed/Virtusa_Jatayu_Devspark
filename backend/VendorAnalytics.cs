using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public record Performance(string VendorId, string VendorCode, string CompanyName, decimal CompletionRate, decimal OnTimeRate, decimal QualityPassRate, decimal ReworkRate, decimal EvidenceComplianceRate, decimal AvgInspectionTurnaroundHours, decimal AvgCorrectiveActionResolutionHours, int OverdueAssignmentsCount, decimal AvgDelayDays, decimal TotalPaymentRequested, decimal TotalPaymentApproved, decimal TotalSimulatedSettled, int PendingFinancialRequestsCount, int RejectedFinancialRequestsCount, string SimulationDisclaimer, int ActiveAssignmentsCount, int CompletedAssignmentsCount, int PendingInspectionsCount, int OpenCorrectiveActionsCount, decimal OverallScore, string DataSufficiencyStatus, int ScoringConfigurationVersion, string RankingTier, Dictionary<string, int> SampleCounts);
public abstract class PerformanceOps(InfraDb context, AuditService recorder) : AnalyticsOps(context, recorder)
{
    protected async Task<Performance> Compute(VendorsRow v, VendorScoringConfigurationsRow c, string? projectId, DateOnly? start = null, DateOnly? end = null)
    {
        var work = await db.WorkAssignments.Where(a => a.VendorId == v.Id && a.Status != "CANCELLED" && (projectId == null || a.ProjectId == projectId) && (start == null || a.PlannedStartDate >= start) && (end == null || a.TargetEndDate <= end)).ToListAsync();
        var ids = work.Select(a => a.Id).ToList();
        var decisions = await db.HumanInspectionDecisions.Where(d => ids.Contains(d.AssignmentId)).OrderByDescending(d => d.DecidedAt).ToListAsync();
        var latest = decisions.ToLookup(d => d.AssignmentId);
        var approved = work.Where(a => a.Status == "COMPLETED" && a.ReleaseStatus == "RELEASED" && latest[a.Id].FirstOrDefault()?.DecisionType == "APPROVED").ToList();
        int onTime = approved.Count(a => (a.ActualEndDate ?? DateOnly.FromDateTime(latest[a.Id].First().DecidedAt.UtcDateTime)) <= a.TargetEndDate);
        var duration = work.Where(a => a.CreatedAt != null && latest[a.Id].Any()).Select(a => (long)(latest[a.Id].First().DecidedAt - a.CreatedAt!.Value).TotalHours).Where(h => h >= 0).ToList();
        var reviews = await db.HumanInspectionReviews.Where(r => ids.Contains(r.AssignmentId)).ToListAsync();
        var perReview = decisions.ToLookup(d => d.ReviewId);
        var done = reviews.Where(r => r.ReviewStatus == "COMPLETED" || perReview[r.Id].Any()).ToList();
        var passed = done.Count(r => perReview[r.Id].FirstOrDefault()?.DecisionType == "APPROVED");
        var actions = await db.CorrectiveActions.Where(a => a.VendorId == v.Id).ToListAsync();
        int rework = actions.Where(a => ids.Contains(a.AssignmentId)).Select(a => a.AssignmentId).Distinct().Count();
        int inspected = done.Count == 0 ? 0 : reviews.Select(r => r.AssignmentId).Distinct().Count();
        int evidence = work.Count(a => a.Status is "SUBMITTED_FOR_REVIEW" or "COMPLETED");
        var resolution = actions.Where(a => a.Status == "CLOSED" && a.ClosedAt != null).Select(a => (long)(a.ClosedAt!.Value - a.CreatedAt).TotalHours).Where(h => h >= 0).ToList();
        var delay = work.Where(a => a.Status != "COMPLETED" && a.TargetEndDate < Today).Select(a => Today.DayNumber - a.TargetEndDate.DayNumber).ToList();
        var requests = await db.VendorPaymentRequests.Where(r => r.VendorId == v.Id && (projectId == null || r.ProjectId == projectId)).ToListAsync();
        var settled = await db.PaymentAuthorizations.Where(a => a.VendorId == v.Id && a.Status == "SETTLED_SIMULATED").SumAsync(a => a.AuthorizedAmount);
        var quality = Rate(passed, done.Count);
        var schedule = Rate(onTime, approved.Count);
        var completion = Rate(approved.Count, work.Count);
        var evidenceRate = Rate(evidence, work.Count);
        var reworkRate = Rate(rework, inspected);
        bool sufficient = work.Count != 0 && done.Count != 0;
        var score = sufficient ? Round((quality * c.QualityWeight + schedule * c.OnTimeWeight + evidenceRate * c.EvidenceWeight + Math.Max(0, 100 - reworkRate) * c.ReworkWeight + completion * c.CompletionWeight) / 100) : 0;
        var tier = !sufficient ? "INSUFFICIENT_DATA" : score >= 85 ? "ELITE" : score >= 65 ? "SATISFACTORY" : "NEEDS_IMPROVEMENT";
        return new(v.Id, v.VendorCode, v.CompanyName, completion, schedule, quality, reworkRate, evidenceRate, duration.Count == 0 ? 0 : Round((decimal)duration.Sum() / duration.Count), resolution.Count == 0 ? 0 : Round((decimal)resolution.Sum() / resolution.Count), delay.Count, delay.Count == 0 ? 0 : Round((decimal)delay.Sum() / delay.Count, 1), requests.Sum(r => r.RequestedAmount), requests.Where(r => r.Status is "APPROVED" or "AUTHORIZED").Sum(r => r.RequestedAmount), settled, requests.Count(r => r.Status is "SUBMITTED" or "UNDER_FINANCIAL_REVIEW"), requests.Count(r => r.Status == "REJECTED"), Disclaimer, work.Count(a => a.Status is "ASSIGNED" or "ACCEPTED" or "IN_PROGRESS" or "SUBMITTED_FOR_REVIEW"), work.Count(a => a.Status == "COMPLETED"), work.Count(a => a.Status == "SUBMITTED_FOR_REVIEW"), actions.Count(a => a.Status is "OPEN" or "IN_PROGRESS"), score, sufficient ? "SUFFICIENT_DATA" : "INSUFFICIENT_DATA", c.Version, tier, new()
        {
            ["totalEligibleAssignments"] = work.Count,
            ["approvedCompletedAssignments"] = approved.Count,
            ["approvedOnTimeAssignments"] = onTime,
            ["completedInspectionReviews"] = done.Count,
            ["approvedInspectionReviews"] = passed,
            ["assignmentsWithRework"] = rework,
            ["inspectedAssignments"] = inspected,
            ["assignmentsWithEvidence"] = evidence
        });
    }
    protected async Task<List<Performance>> DirectoryFor(string? projectId)
    {
        var c = await ActiveConfig();
        List<Performance> result = [];
        foreach (var v in await db.Vendors.ToListAsync())
            result.Add(await Compute(v, c, projectId));
        return result;
    }
}
[Route("api/v1/analytics/vendors"), Authorize("VIEW_ANALYTICS")]
public class VendorAnalyticsController(InfraDb context, AuditService recorder) : PerformanceOps(context, recorder)
{
    async Task<Performance> OneVendor(string id, string? project, DateOnly? start = null, DateOnly? end = null)
    {
        if (Role == "VENDOR")
        {
            var own = await db.Vendors.Where(v => v.UserId == Actor).Select(v => v.Id).SingleOrDefaultAsync();
            if (own is null || (id != Actor && id != own))
                throw new ApiFailure("Vendors may only access their own performance analytics", 403);
            id = own;
        }
        return await Compute(await db.Vendors.FindAsync(id) ?? throw new ApiFailure("Vendor not found: " + id, 404), await ActiveConfig(), project, start, end);
    }
    [HttpGet]
    public async Task<Envelope> Vendors(string? projectId) => Envelope.Ok(Role == "VENDOR" ? new[] { await OneVendor(Actor, projectId) } : await DirectoryFor(projectId));
    [HttpGet("{vendorId}"), HttpGet("{vendorId}/performance")]
    public async Task<Envelope> One(string vendorId, string? projectId, DateOnly? startDate, DateOnly? endDate) => Envelope.Ok(await OneVendor(vendorId, projectId, startDate, endDate));
    [HttpGet("comparison")]
    public async Task<Envelope> Compare([FromQuery] string[] vendorIds, string? projectId)
    {
        if (Role == "VENDOR")
            throw new ApiFailure("Vendors do not have authorization to view comparative multi-vendor benchmarks", 403);
        if (vendorIds.Length == 0)
            throw new ApiFailure("At least one vendorId is required for comparison");
        var c = await ActiveConfig();
        List<Performance> vendors = [];
        foreach (var id in vendorIds.SelectMany(x => x.Split(',')))
        if (await db.Vendors.FindAsync(id) is VendorsRow v)
            vendors.Add(await Compute(v, c, projectId));
        decimal Mean(Func<Performance, decimal> f) => vendors.Count == 0 ? 0 : Round(vendors.Average(f));
        return Envelope.Ok(new
        {
            vendors,
            benchmarkQualityPassRate = Mean(v => v.QualityPassRate),
            benchmarkOnTimeRate = Mean(v => v.OnTimeRate),
            benchmarkReworkRate = Mean(v => v.ReworkRate),
            benchmarkCompletionRate = Mean(v => v.CompletionRate),
            benchmarkOverallScore = Mean(v => v.OverallScore)
        });
    }
    [HttpGet("rankings")]
    public async Task<Envelope> Rankings(string? projectId)
    {
        if (Role == "VENDOR")
            throw new ApiFailure("Vendors do not have authorization to view full vendor rankings", 403);
        int rank = 1;
        return Envelope.Ok((await DirectoryFor(projectId)).OrderByDescending(p => p.DataSufficiencyStatus == "SUFFICIENT_DATA").ThenByDescending(p => p.OverallScore).Select(p => new { rank = p.DataSufficiencyStatus == "SUFFICIENT_DATA" ? rank++ : 0, p.VendorId, p.VendorCode, p.CompanyName, p.OverallScore, tier = p.RankingTier, p.DataSufficiencyStatus, p.QualityPassRate, p.OnTimeRate, p.ReworkRate, p.CompletionRate, totalAssignments = p.SampleCounts["totalEligibleAssignments"] }).ToList());
    }
}