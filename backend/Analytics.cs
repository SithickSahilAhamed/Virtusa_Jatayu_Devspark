using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public abstract class AnalyticsOps(InfraDb context, AuditService recorder) : Operations(context, recorder)
{
    protected const string Disclaimer = "SIMULATED PAYMENT — NO REAL FUNDS TRANSFERRED";
    protected static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);
    protected static decimal Round(decimal v, int digits = 2) => Math.Round(v, digits, MidpointRounding.AwayFromZero);
    protected static decimal Rate(int count, int total) => total > 0 ? Round(count * 100m / total) : 0;
    protected static Dictionary<string, int> Distribution(IEnumerable<string> values) => values.GroupBy(v => v).ToDictionary(g => g.Key, g => g.Count());
    protected async Task<VendorScoringConfigurationsRow> ActiveConfig()
    {
        var config = await db.VendorScoringConfigurations.Where(c => c.Active).OrderByDescending(c => c.Version).FirstOrDefaultAsync();
        if (config != null)
            return config;
        config = new()
        {
            Id = "cfg-default-v1",
            ConfigurationName = "Standard Enterprise Infrastructure Weighting",
            Version = 1,
            QualityWeight = 30,
            OnTimeWeight = 25,
            EvidenceWeight = 15,
            ReworkWeight = 20,
            CompletionWeight = 10,
            Active = true,
            CreatedAt = DateTimeOffset.UtcNow
        };
        db.Add(config);
        await db.SaveChangesAsync();
        return config;
    }
    protected async Task Record(AuditEventsRow row)
    {
        row.SourceModule = "ANALYTICS_MODULE";
        row.EventCategory = "SYSTEM";
        row.Outcome = "SUCCESS";
        await using var tx = db.Database.CurrentTransaction == null ? await db.Database.BeginTransactionAsync() : null;
        await db.SaveChangesAsync();
        await audit.Record(await Current(), row);
        if(tx!=null) await tx.CommitAsync();
    }
}
[Route("api/v1/analytics/dashboard"), Authorize("VIEW_ANALYTICS")]
public class OperationalAnalyticsController(InfraDb context, AuditService recorder) : AnalyticsOps(context, recorder)
{
    IQueryable<WorkAssignmentsRow> Work(string? id) => db.WorkAssignments.Where(a => string.IsNullOrWhiteSpace(id) || a.ProjectId == id);
    [HttpGet("work-status")]
    public async Task<Envelope> Statuses(string? projectId) => Envelope.Ok(Distribution(await Work(projectId).Select(a => a.Status).ToListAsync()));
    [HttpGet("quality")]
    public async Task<Envelope> Quality() => Envelope.Ok(Distribution(await db.HumanInspectionDecisions.Select(d => d.DecisionType).ToListAsync()));
    [HttpGet("corrective-actions")]
    public async Task<Envelope> Corrective() => Envelope.Ok(Distribution(await db.CorrectiveActions.Select(c => c.Status).ToListAsync()));
    [HttpGet("financial")]
    public async Task<Envelope> Financial() => Envelope.Ok(new { paymentRequestStatuses = Distribution(await db.VendorPaymentRequests.Select(r => r.Status).ToListAsync()), authorizedTotal = await db.PaymentAuthorizations.SumAsync(a => a.AuthorizedAmount), simulatedSettledTotal = await db.PaymentAuthorizations.Where(a => a.Status == "SETTLED_SIMULATED").SumAsync(a => a.AuthorizedAmount), simulationDisclaimer = Disclaimer });
    [HttpGet("summary")]
    public async Task<Envelope> Summary(string? projectId)
    {
        var work = await Work(projectId).ToListAsync();
        var requests = await db.VendorPaymentRequests.Select(x => x.Status).ToListAsync();
        var actions = await db.CorrectiveActions.Select(x => x.Status).ToListAsync();
        return Envelope.Ok(new
        {
            activeProjectsCount = await db.Projects.CountAsync(p => p.Status == "ACTIVE"),
            activeVendorsCount = await db.Vendors.CountAsync(v => v.Status == "ACTIVE"),
            totalWorkAssignmentsCount = work.Count,
            assignmentsInProgressCount = work.Count(a => a.Status == "IN_PROGRESS"),
            pendingHumanReviewsCount = await db.HumanInspectionReviews.CountAsync(r => r.ReviewStatus == "PENDING" || r.ReviewStatus == "IN_REVIEW"),
            openCorrectiveActionsCount = actions.Count(s => s is "OPEN" or "IN_PROGRESS"),
            overdueAssignmentsCount = work.Count(a => a.Status != "COMPLETED" && a.TargetEndDate < Today),
            milestonesEligibleForPaymentCount = await db.ProjectMilestones.CountAsync(m => m.Status == "ELIGIBLE_FOR_PAYMENT"),
            pendingPaymentRequestsCount = requests.Count(s => s is "SUBMITTED" or "UNDER_FINANCIAL_REVIEW"),
            simulatedAuthorizationsCount = await db.PaymentAuthorizations.CountAsync(),
            totalContractValue = 0m,
            totalAuthorizedAmount = await db.PaymentAuthorizations.SumAsync(a => a.AuthorizedAmount),
            totalSimulatedSettledAmount = await db.PaymentAuthorizations.Where(a => a.Status == "SETTLED_SIMULATED").SumAsync(a => a.AuthorizedAmount),
            simulatedDisclaimer = Disclaimer,
            workStatusDistribution = Distribution(work.Select(a => a.Status)),
            qualityOutcomeDistribution = (await Quality()).Data,
            correctiveActionStatusDistribution = Distribution(actions),
            paymentStatusDistribution = Distribution(requests)
        });
    }
}
[Route("api/v1/analytics/projects"), Authorize("VIEW_ANALYTICS")]
public class ProjectAnalyticsController(InfraDb context, AuditService recorder) : AnalyticsOps(context, recorder)
{
    async Task<object> Metrics(ProjectsRow p)
    {
        var work = await db.WorkAssignments.Where(a => a.ProjectId == p.Id).Select(a => new { a.Status, a.ReleaseStatus, a.WorkType, a.TargetEndDate, decision = db.HumanInspectionDecisions.Where(d => d.AssignmentId == a.Id).OrderByDescending(d => d.DecidedAt).Select(d => d.DecisionType).FirstOrDefault() }).ToListAsync();
        var approvedAssignments = work.Count(a => a.Status == "COMPLETED" && a.ReleaseStatus == "RELEASED" && a.decision == "APPROVED");
        var ms = await db.ProjectMilestones.Where(m => m.ProjectId == p.Id).Select(m => m.Status).ToListAsync();
        var auth = await db.PaymentAuthorizations.Where(a => a.ProjectId == p.Id).ToListAsync();
        return new
        {
            projectId = p.Id,
            p.ProjectCode,
            p.ProjectName,
            p.Status,
            totalAssignments = work.Count,
            approvedAssignments,
            pendingInspections = work.Count(a => a.Status == "SUBMITTED_FOR_REVIEW"),
            openCorrectiveActions = 0,
            overdueAssignments = work.Count(a => a.Status != "COMPLETED" && a.TargetEndDate < Today),
            completionRate = Rate(approvedAssignments, work.Count),
            qualityPassRate = 0m,
            milestoneProgressPercentage = Rate(ms.Count(s => s == "PAID"), ms.Count),
            totalContractValue = db.PrivateFunding.Contains(p.Id)?(decimal?)null:p.Budget,
            authorizedPaymentAmount = auth.Sum(a => a.AuthorizedAmount),
            simulatedSettledAmount = auth.Where(a => a.Status == "SETTLED_SIMULATED").Sum(a => a.AuthorizedAmount),
            workTypeDistribution = Distribution(work.Select(a => a.WorkType)),
            zoneStatusDistribution = Distribution(await db.WorkZones.Where(z => z.ProjectId == p.Id).Select(z => z.Status).ToListAsync())
        };
    }
    [HttpGet]
    public async Task<Envelope> All()
    {
        List<object> rows = [];
        foreach (var p in await db.Projects.ToListAsync())
            rows.Add(await Metrics(p));
        return Envelope.Ok(rows);
    }
    [HttpGet("{projectId}"), HttpGet("{projectId}/performance")]
    public async Task<Envelope> One(string projectId) => Envelope.Ok(await Metrics(await db.Projects.FindAsync(projectId) ?? throw new ApiFailure("Project not found: " + projectId, 404)));
}
public record ScoringInput(string? ConfigurationName, decimal QualityWeight, decimal OnTimeWeight, decimal EvidenceWeight, decimal ReworkWeight, decimal CompletionWeight, bool Active);
[Route("api/v1/analytics/scoring-configurations"), Route("api/v1/analytics/scoring-configs")]
public class ScoringConfigurationController(InfraDb context, AuditService recorder) : AnalyticsOps(context, recorder)
{
    async Task<object> Dto(VendorScoringConfigurationsRow c) => new { c.Id, c.ConfigurationName, c.Version, c.QualityWeight, c.OnTimeWeight, c.EvidenceWeight, c.ReworkWeight, c.CompletionWeight, c.Active, createdByName = (await db.Users.FindAsync(c.CreatedBy))?.FullName, c.CreatedAt };
    async Task Deactivate()
    {
        foreach (var c in await db.VendorScoringConfigurations.Where(x => x.Active).ToListAsync())
            c.Active = false;
    }
    [HttpGet, Authorize("VIEW_ANALYTICS")]
    public async Task<Envelope> All()
    {
        List<object> rows = [];
        foreach (var c in await db.VendorScoringConfigurations.OrderByDescending(x => x.Version).ToListAsync())
            rows.Add(await Dto(c));
        return Envelope.Ok(rows);
    }
    [HttpGet("active"), Authorize("VIEW_ANALYTICS")]
    public async Task<Envelope> Active() => Envelope.Ok(await Dto(await ActiveConfig()));
    [HttpPost, Authorize("MANAGE_SCORING_CONFIG")]
    public async Task<IActionResult> Create(ScoringInput x)
    {
        var sum = x.QualityWeight + x.OnTimeWeight + x.EvidenceWeight + x.ReworkWeight + x.CompletionWeight;
        if (sum != 100)
            throw new ApiFailure("Weights must sum to exactly 100.00%. Current sum: " + sum);
        int version = (await db.VendorScoringConfigurations.MaxAsync(c => (int?)c.Version) ?? 0) + 1;
        if (x.Active)
            await Deactivate();
        var c = new VendorScoringConfigurationsRow { Id = NewId(), ConfigurationName = x.ConfigurationName ?? "Custom Configuration v" + version, Version = version, QualityWeight = x.QualityWeight, OnTimeWeight = x.OnTimeWeight, EvidenceWeight = x.EvidenceWeight, ReworkWeight = x.ReworkWeight, CompletionWeight = x.CompletionWeight, Active = x.Active, CreatedBy = Actor, CreatedAt = DateTimeOffset.UtcNow };
        db.Add(c);
        await Record(new()
        {
            EventType = "SCORING_CONFIGURATION_CREATED",
            Action = "CREATE_SCORING_CONFIG",
            EntityType = "SCORING_CONFIG",
            EntityId = c.Id,
            EntityReference = c.ConfigurationName,
            Summary = "Created scoring configuration v" + version
        });
        return StatusCode(201, Envelope.Ok(await Dto(c)));
    }
    [HttpPatch("{configurationId}/activate"), HttpPost("{configurationId}/activate"), Authorize("MANAGE_SCORING_CONFIG")]
    public async Task<Envelope> Activate(string configurationId)
    {
        var c = await db.VendorScoringConfigurations.FindAsync(configurationId) ?? throw new ApiFailure("Scoring configuration not found: " + configurationId, 404);
        await Deactivate();
        c.Active = true;
        await Record(new()
        {
            EventType = "SCORING_CONFIGURATION_ACTIVATED",
            Action = "ACTIVATE_SCORING_CONFIG",
            EntityType = "SCORING_CONFIG",
            EntityId = c.Id,
            EntityReference = c.ConfigurationName,
            Summary = "Activated scoring configuration v" + c.Version
        });
        return Envelope.Ok(await Dto(c));
    }
}