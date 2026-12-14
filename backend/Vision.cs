using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController, Route("api/v1"), Authorize(Policy = "VisionRead")]
public class AiProcessingController(InfraDb db, IHttpClientFactory http, AuditService audit) : ControllerBase
{
    string Actor => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    static readonly string[] Unsupported = ["Trench depth", "Underground cable installation depth", "Backfill soil compaction level", "Asphalt layer thickness"];
    [HttpGet("ai/models")]
    public async Task<Envelope> Models()
    {
        try
        {
            var data = await http.CreateClient("Vision").GetFromJsonAsync<JsonElement>("/api/v1/models");
            return Envelope.Ok(data.GetProperty("models").EnumerateArray().Select(m => new
            {
                modelId = m.GetProperty("model_id"),
                modelName = m.GetProperty("model_name"),
                version = m.GetProperty("version"),
                framework = m.GetProperty("framework"),
                modelType = m.GetProperty("model_type"),
                supportedClasses = m.GetProperty("supported_classes"),
                license = m.GetProperty("license"),
                description = m.GetProperty("description"),
                activationStatus = m.GetProperty("activation_status")
            }).ToList());
        }
        catch (Exception e) when (e is HttpRequestException or JsonException or TaskCanceledException) { throw new ApiFailure("AI model registry unavailable", 503); }
    }
    async Task<WorkEvidenceRow> Evidence(string id, bool allowDeleted = false)
    {
        var e = await db.WorkEvidence.SingleOrDefaultAsync(e => e.Id == id && (allowDeleted || !e.IsDeleted)) ?? throw new ApiFailure("WorkEvidence not found with id: " + id, 404);
        if (User.IsInRole("VENDOR") && !await db.Vendors.AnyAsync(v => v.UserId == Actor && v.Id == e.VendorId))
            throw new ApiFailure("Access denied: Insufficient privileges to perform this operation.", 403);
        return e;
    }
    [HttpGet("evidence/{evidenceId}/analysis")]
    public async Task<Envelope> List(string evidenceId)
    {
        var evidence = await Evidence(evidenceId);
        List<object> result = [];
        foreach (var i in await db.AiInferences.Where(i => i.EvidenceId == evidenceId).OrderByDescending(i => i.CreatedAt).ToListAsync())
            result.Add(await Map(i, evidence));
        return Envelope.Ok(result);
    }
    [HttpGet("ai/inferences/{inferenceId}")]
    public async Task<Envelope> Get(string inferenceId)
    {
        var i = await db.AiInferences.FindAsync(inferenceId) ?? throw new ApiFailure("AiInference not found with id: " + inferenceId, 404);
        return Envelope.Ok(await Map(i, await Evidence(i.EvidenceId, true)));
    }
    async Task<object> Map(AiInferencesRow i, WorkEvidenceRow e, string[]? unsupported = null, string[]? warnings = null)
    {
        var q = await db.AiImageQuality.FirstOrDefaultAsync(q => q.InferenceId == i.Id);
        var imageQuality = q == null ? null : new
        {
            q.ResolutionWidth,
            q.ResolutionHeight,
            q.BlurScore,
            q.BrightnessScore,
            q.ContrastScore,
            q.QualityStatus,
            warnings = JsonSerializer.Deserialize<string[]>(q.WarningsJson ?? "[]")
        };
        var detections = (await db.AiDetections.Where(d => d.InferenceId == i.Id).ToListAsync()).Select(d => new { d.Id, d.ClassId, d.ClassLabel, d.Confidence, boundingBox = JsonSerializer.Deserialize<JsonElement>(d.BoundingBoxJson), d.SegmentationReference }).ToArray();
        return new
        {
            i.Id,
            i.InferenceCode,
            i.EvidenceId,
            e.EvidenceCode,
            i.ProjectId,
            i.AssignmentId,
            i.ModelId,
            i.ModelVersion,
            i.InferenceType,
            i.ProcessingStatus,
            i.StartedAt,
            i.CompletedAt,
            i.ProcessingDurationMs,
            imageQuality,
            detections,
            totalDetections = detections.Length,
            unsupportedCategories = unsupported ?? Unsupported.Select(name => name + " (REQUIRES_PHYSICAL_MEASUREMENT_OR_HUMAN_VERIFICATION)").ToArray(),
            warnings = warnings ?? [],
            i.ErrorCode,
            i.ErrorMessage,
            i.CreatedAt
        };
    }
    [HttpPost("evidence/{evidenceId}/analyze"), Authorize(Policy = "VisionWrite")]
    public async Task<Envelope> Analyze(string evidenceId)
    {
        var e = await Evidence(evidenceId);
        var actor = (await db.Users.FindAsync(Actor))!;
        var bytes = e.FileContent ?? throw new ApiFailure("Evidence bytes unavailable", 404);
        if (bytes.Length == 0)
            throw new ApiFailure("Original evidence image binary is empty.");
        await using var tx = await db.Database.BeginTransactionAsync();
        var sequence = (await db.Database.SqlQueryRaw<long>("SELECT NEXT VALUE FOR ai_inference_seq AS [Value]").ToListAsync()).Single();
        var i = new AiInferencesRow { Id = Guid.NewGuid().ToString(), InferenceCode = $"INF-AI-{DateTime.Now.Year}-{sequence:D6}", EvidenceId = e.Id, ProjectId = e.ProjectId, AssignmentId = e.AssignmentId, ModelId = "infrapulse-cv-v1", ModelVersion = "1.0.0", InferenceType = "FULL_ANALYSIS", ProcessingStatus = "PROCESSING", StartedAt = DateTimeOffset.UtcNow, CreatedAt = DateTimeOffset.UtcNow, CreatedBy = Actor };
        db.AiInferences.Add(i);
        await db.SaveChangesAsync();
        try
        {
            using var form = new MultipartFormDataContent();
            var file = new ByteArrayContent(bytes);
            file.Headers.ContentType = new(e.MimeType);
            form.Add(file, "file", Path.GetFileName(e.OriginalFileName));
            form.Add(new StringContent(e.Id), "evidence_id");
            using var result = await http.CreateClient("Vision").PostAsync("/api/v1/inference/analyze", form);
            result.EnsureSuccessStatusCode();
            var raw = await result.Content.ReadFromJsonAsync<JsonElement>();
            if (raw.TryGetProperty("image_quality", out var q) && q.ValueKind == JsonValueKind.Object)
                db.AiImageQuality.Add(new()
                {
                    Id = Guid.NewGuid().ToString(),
                    InferenceId = i.Id,
                    ResolutionWidth = q.GetProperty("resolution_width").GetInt32(),
                    ResolutionHeight = q.GetProperty("resolution_height").GetInt32(),
                    BlurScore = q.GetProperty("blur_score").GetDouble(),
                    BrightnessScore = q.GetProperty("brightness_score").GetDouble(),
                    ContrastScore = q.GetProperty("contrast_score").GetDouble(),
                    QualityStatus = q.GetProperty("quality_status").ToString(),
                    WarningsJson = q.GetProperty("warnings").GetRawText()
                });
            var detections = raw.GetProperty("detections");
            foreach (var d in detections.EnumerateArray())
            {
                db.AiDetections.Add(new()
                {
                    Id = Guid.NewGuid().ToString(),
                    InferenceId = i.Id,
                    ClassId = d.GetProperty("class_id").ToString(),
                    ClassLabel = d.GetProperty("class_label").ToString(),
                    Confidence = d.GetProperty("confidence").GetDouble(),
                    BoundingBoxJson = d.GetProperty("bounding_box").GetRawText(),
                    SegmentationReference = d.TryGetProperty("segmentation_reference", out var seg) ? seg.GetString() : null,
                    CreatedAt = DateTimeOffset.UtcNow
                });
            }
            i.ProcessingStatus = "COMPLETED";
            i.CompletedAt = DateTimeOffset.UtcNow;
            i.ProcessingDurationMs = (long)raw.GetProperty("processing_duration_ms").GetDouble();
            await db.SaveChangesAsync();
            var dto = await Map(i, e, raw.GetProperty("unsupported_categories").Deserialize<string[]>(), raw.GetProperty("warnings").Deserialize<string[]>());
            await audit.Record(actor, new()
            {
                EventCategory = "EVIDENCE_AI",
                EventType = "AI_INFERENCE_COMPLETED",
                EntityType = "AiInference",
                EntityId = i.Id,
                Summary = $"AI computer vision analysis completed: code={i.InferenceCode}, detections={detections.GetArrayLength()}"
            });
            await tx.CommitAsync();
            return Envelope.Ok(dto, "AI computer vision analysis completed successfully");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            await tx.DisposeAsync();
            db.ChangeTracker.Clear();
            await audit.Record(actor, new()
            {
                EventCategory = "EVIDENCE_AI",
                EventType = "AI_INFERENCE_FAILED",
                EntityType = "AiInference",
                EntityId = i.Id,
                Outcome="FAILED", Summary = "AI computer vision analysis failed",
                Reason = ex.GetType().Name
            });
            throw new ApiFailure("AI inference execution failed. Retry later.", 500);
        }
    }
}