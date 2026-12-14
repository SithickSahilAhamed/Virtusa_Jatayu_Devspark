using Microsoft.EntityFrameworkCore;
using System.Text.Json;

public sealed class DefectService(InfraDb db, IHttpClientFactory clients, ILogger<DefectService> logger)
{
    static string NewId() => Guid.NewGuid().ToString();
    static DateTimeOffset Now => DateTimeOffset.UtcNow;
    async Task<long> NextCode() => (await db.Database.SqlQueryRaw<long>("SELECT NEXT VALUE FOR defect_code_seq AS [Value]").ToListAsync()).Single();
    public void History(UsersRow? actor, InfrastructureDefectsRow d, string? old, string action, string notes, bool ai = false)
    {
        db.Add(new DefectHistoryEventsRow { Id = NewId(), DefectId = d.Id, PreviousStatus = old, NewStatus = d.Status, ActionTaken = action, Notes = notes, ActorId = ai ? null : actor!.Id, ActorRole = ai ? "AI_ENGINE" : actor!.Role, CreatedAt = Now });
    }
    record Match(string candidate_id, decimal similarity_score, decimal? spatial_distance_meters, int? temporal_distance_days, bool is_probable_recurrence, string comparison_basis);
    async Task Compare(InfrastructureDefectsRow d, WorkEvidenceRow? e)
    {
        var prior = await db.InfrastructureDefects.Where(p => p.ProjectId == d.ProjectId && p.Category == d.Category && p.Id != d.Id).ToDictionaryAsync(p => p.Id);
        if (prior.Count == 0)
            return;
        List<object> candidates = [];
        foreach (var p in prior.Values)
        {
            var other = await db.WorkEvidence.FindAsync(p.EvidenceId);
            candidates.Add(new
            {
                candidate_id = p.Id,
                category = p.Category,
                latitude = other?.Latitude,
                longitude = other?.Longitude,
                detected_days_ago = Math.Max(0, (d.InitialDetectedAt!.Value - p.InitialDetectedAt!.Value).Days)
            });
        }
        List<Match> results;
        try
        {
            using var res = await clients.CreateClient("Vision").PostAsJsonAsync("/api/v1/intelligence/compare-defects", new
            {
                reference_category = d.Category,
                reference_latitude = e?.Latitude,
                reference_longitude = e?.Longitude,
                candidates
            });
            res.EnsureSuccessStatusCode();
            var data = await res.Content.ReadFromJsonAsync<JsonElement>();
            results = data.TryGetProperty("results", out var items) ? items.Deserialize<List<Match>>() ?? [] : [];
        }
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(error, "Recurrence analysis unavailable for {DefectId}", d.Id);
            throw new ApiFailure("Recurrence analysis unavailable. Retry the request.", 503);
        }
        foreach (var match in results)
        {
            if (!prior.TryGetValue(match.candidate_id, out var p))
                continue;
            db.Add(new DefectSimilarityCandidatesRow { Id = NewId(), DefectId = d.Id, CandidateDefectId = p.Id, SimilarityScore = match.similarity_score, SpatialDistanceMeters = match.spatial_distance_meters, TemporalDistanceDays = match.temporal_distance_days, ComparisonBasis = match.comparison_basis ?? "Evaluated match", HumanConfirmed = match.is_probable_recurrence ? true : null, CreatedAt = Now });
            if (match.is_probable_recurrence)
            {
                d.IsRecurring = true;
                d.RecurringClusterId ??= p.RecurringClusterId ?? p.Id;
            }
        }
        if (d.IsRecurring)
        {
            d.RecurrenceCount++;
            History(null, d, d.Status, "RECURRENCE_ENGINE_MATCH", "Probable recurring defect identified based on spatial and category recurrence engine.", true);
        }
    }
    public async Task<InfrastructureDefectsRow> Create(CreateDefectRequest x, UsersRow actor)
    {
        var project = await db.Projects.FindAsync(x.ProjectId) ?? throw new ApiFailure("Project not found: " + x.ProjectId);
        var file = await db.WorkEvidence.FindAsync(x.EvidenceId);
        var assignment = await db.WorkAssignments.FindAsync(x.AssignmentId) ?? await db.WorkAssignments.FindAsync(file?.AssignmentId);
        var d = new InfrastructureDefectsRow { Id = NewId(), DefectCode = $"DEF-{await NextCode():D5}", EvidenceId = file?.Id, AssignmentId = assignment?.Id, ProjectId = project.Id, WorkZoneId = (await db.WorkZones.FindAsync(x.WorkZoneId))?.Id ?? assignment?.WorkZoneId, VendorId = (await db.Vendors.FindAsync(x.VendorId))?.Id ?? assignment?.VendorId, Category = x.Category, Severity = x.Severity ?? "MEDIUM", Status = "DETECTED", Confidence = x.Confidence ?? 0.8500m, BoundingBoxJson = x.BoundingBoxJson, ModelId = x.ModelId ?? "infrapulse-vision-v2", ModelVersion = x.ModelVersion ?? "2.4.0", Description = x.Description, ReviewedBy = actor.Id, InitialDetectedAt = Now, CreatedAt = Now, UpdatedAt = Now, RecurrenceCount = 0 };
        db.Add(d);
        History(actor, d, null, "INITIAL_DETECTION", "Automated defect detection logged with confidence: " + d.Confidence);
        await Compare(d, file);
        await db.SaveChangesAsync();
        return d;
    }
}
