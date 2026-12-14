using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public abstract class InspectionOps(InfraDb context, AuditService recorder) : Operations(context, recorder)
{
    protected async Task<long> Next(string sequence)
    {
        var sql = sequence switch
        {
            "measurement_seq" => "SELECT NEXT VALUE FOR [measurement_seq] AS [Value]",
            "corrective_action_seq" => "SELECT NEXT VALUE FOR [corrective_action_seq] AS [Value]",
            "human_review_seq" => "SELECT NEXT VALUE FOR [human_review_seq] AS [Value]",
            "quality_assessment_seq" => "SELECT NEXT VALUE FOR [quality_assessment_seq] AS [Value]",
            _ => throw new ArgumentException(nameof(sequence))
        };
        return (await db.Database.SqlQueryRaw<long>(sql).ToListAsync()).Single();
    }
    protected async Task<QualityAssessmentsRow> FindAssessment(string id) => await db.QualityAssessments.FindAsync(id) ?? throw new ApiFailure("QualityAssessment not found: " + id, 404);
    protected async Task<HumanInspectionReviewsRow> Enqueue(QualityAssessmentsRow q)
    {
        var prior = await db.HumanInspectionReviews.FirstOrDefaultAsync(r => r.AssessmentId == q.Id);
        if (prior != null)
            return prior;
        var r = new HumanInspectionReviewsRow { Id = NewId(), ReviewCode = $"HIR-{await Next("human_review_seq"):D5}", AssignmentId = q.AssignmentId, AssessmentId = q.Id, ReviewStatus = "PENDING", Priority = q.FailedCriteriaCount > 0 ? "HIGH" : "MEDIUM", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow };
        db.Add(r);
        return r;
    }
    protected async Task<object> Assessment(QualityAssessmentsRow q)
    {
        var a = (await db.WorkAssignments.FindAsync(q.AssignmentId))!;
        var t = (await db.QualityInspectionTemplates.FindAsync(q.TemplateId))!;
        var z = (await db.WorkZones.FindAsync(a.WorkZoneId))!;
        var findings = await (from f in db.QualityAssessmentFindings
                              where f.AssessmentId == q.Id
                              join c in db.QualityInspectionCriteria on f.CriterionId equals c.Id into criteria
                              from c in criteria.DefaultIfEmpty()
                              orderby c.OrderIndex
                              select new
                              {
                                  f.Id,
                                  f.CriterionId,
                                  f.CriterionCode,
                                  f.CriterionName,
                                  category = c.Category ?? "GENERAL",
                                  f.Severity,
                                  f.Outcome,
                                  f.Title,
                                  f.Description,
                                  f.EvidenceId,
                                  f.DetectionId,
                                  f.TechnicalNotes,
                                  f.SuggestedAction,
                                  detectedClasses = c.TargetDetectionClass == null ? Array.Empty<string>() : new[] { c.TargetDetectionClass },
                                  f.CreatedAt
                              }).ToListAsync();
        return new
        {
            q.Id,
            q.AssessmentCode,
            q.AssignmentId,
            a.AssignmentCode,
            a.WorkType,
            a.ProjectId,
            (await db.Projects.FindAsync(a.ProjectId))!.ProjectName,
            a.WorkZoneId,
            workZoneName = z.ZoneName,
            pinCode = z.Pincode,
            a.VendorId,
            vendorName = (await db.Vendors.FindAsync(a.VendorId))?.CompanyName,
            q.TemplateId,
            t.TemplateCode,
            templateName = t.Name,
            q.TemplateVersion,
            q.Status,
            q.EvidenceCompletenessScore,
            q.TotalCriteriaEvaluated,
            q.PassedCriteriaCount,
            q.FlaggedCriteriaCount,
            q.FailedCriteriaCount,
            q.FindingsCount,
            q.PredecessorAssessmentId,
            q.RevisionNumber,
            q.EvaluationSummary,
            createdById = q.CreatedBy,
            createdByName = (await db.Users.FindAsync(q.CreatedBy))?.FullName,
            q.CreatedAt,
            q.UpdatedAt,
            findings
        };
    }
}
[Route("api/v1")]
public class QualityInspectionController(InfraDb context, AuditService recorder) : InspectionOps(context, recorder)
{
    [HttpGet("quality/templates"), Authorize("QualityRead")]
    public async Task<Envelope> Templates() => Envelope.Ok(await db.QualityInspectionTemplates.Select(t => new { t.Id, t.TemplateCode, t.WorkType, t.Name, t.Version, t.Description, active = t.IsActive, criteria = db.QualityInspectionCriteria.Where(c => c.TemplateId == t.Id).OrderBy(c => c.OrderIndex).Select(c => new { c.Id, c.CriterionCode, c.Name, c.Description, c.Category, mandatory = c.IsMandatory, c.Severity, c.TargetDetectionClass, c.EvaluationRuleJson, c.OrderIndex }).ToList(), t.CreatedAt }).ToListAsync());
    [HttpGet("quality/assessments/{assessmentId}"), Authorize("QualityRead")]
    public async Task<Envelope> Get(string assessmentId) => Envelope.Ok(await Assessment(await FindAssessment(assessmentId)));
    async Task<List<object>> List(string id)
    {
        List<object> result = [];
        foreach (var q in await db.QualityAssessments.Where(q => q.AssignmentId == id).OrderByDescending(q => q.CreatedAt).ToListAsync())
            result.Add(await Assessment(q));
        return result;
    }
    [HttpGet("work-assignments/{assignmentId}/quality-assessments"), Authorize("QualityRead")]
    public async Task<Envelope> History(string assignmentId) => Envelope.Ok(await List(assignmentId));
    [HttpGet("quality/assessments/{assessmentId}/revisions"), Authorize("QualityRead")]
    public async Task<Envelope> Revisions(string assessmentId) => Envelope.Ok(await List((await FindAssessment(assessmentId)).AssignmentId), "Assessment revisions retrieved");
    [HttpPost("quality/assessments/{assessmentId}/reassess"), Authorize("Inspect")]
    public async Task<Envelope> Repeat(string assessmentId) => Envelope.Ok(await Evaluate((await FindAssessment(assessmentId)).AssignmentId, assessmentId), "Assessment reassessment generated successfully");
    [HttpPost("work-assignments/{assignmentId}/quality-assessments"), Authorize("Inspect")]
    public async Task<Envelope> Check(string assignmentId, string? predecessorAssessmentId) => Envelope.Ok(await Evaluate(assignmentId, predecessorAssessmentId), "Quality inspection assessment generated successfully");
    async Task<object> Evaluate(string id, string? prior)
    {
        var a = await db.WorkAssignments.FindAsync(id) ?? throw new ApiFailure("WorkAssignment not found: " + id, 404);
        var t = await db.QualityInspectionTemplates.Where(t => t.IsActive && (t.WorkType == a.WorkType || t.WorkType == "FINAL_INSPECTION")).OrderByDescending(t => t.WorkType == a.WorkType).ThenByDescending(t => t.Version).FirstOrDefaultAsync() ?? throw new ApiFailure("No active inspection template found for work type: " + a.WorkType, 404);
        var categories = await db.WorkEvidence.Where(e => e.AssignmentId == id && !e.IsDeleted).Select(e => e.EvidenceCategory).ToListAsync();
        var n = categories.Count;
        var distinct = categories.Distinct().Count();
        var detections = await (from i in db.AiInferences join d in db.AiDetections on i.Id equals d.InferenceId where i.AssignmentId == id orderby i.CreatedAt descending select new { d, i.EvidenceId }).ToListAsync();
        var poor = await (from i in db.AiInferences join j in db.AiImageQuality on i.Id equals j.InferenceId where i.AssignmentId == id && j.QualityStatus == "POOR_QUALITY" select j).AnyAsync();
        var last = prior == null ? null : await db.QualityAssessments.FindAsync(prior);
        var now = DateTimeOffset.UtcNow;
        var q = new QualityAssessmentsRow { Id = NewId(), AssessmentCode = $"QA-{DateTime.Now.Year}-{await Next("quality_assessment_seq"):D6}", AssignmentId = id, TemplateId = t.Id, TemplateVersion = t.Version, RevisionNumber = (last?.RevisionNumber ?? 0) + 1, PredecessorAssessmentId = last?.Id, CreatedBy = Actor, CreatedAt = now, UpdatedAt = now, EvidenceCompletenessScore = Math.Min(100, distinct / 3d * 100) };
        db.Add(q);
        foreach (var c in await db.QualityInspectionCriteria.Where(c => c.TemplateId == t.Id).OrderBy(c => c.OrderIndex).ToListAsync())
        {
            var f = new QualityAssessmentFindingsRow { Id = NewId(), AssessmentId = q.Id, CriterionId = c.Id, CriterionCode = c.CriterionCode, CriterionName = c.Name, Severity = c.Severity, CreatedAt = now };
            void Set(string outcome, string title, string? desc, string? notes = null, string? action = null)
            {
                f.Outcome = outcome;
                f.Title = title;
                f.Description = desc;
                f.TechnicalNotes = notes;
                f.SuggestedAction = action;
                if (outcome == "FAIL")
                    q.FailedCriteriaCount++;
                else if (outcome == "PASS")
                    q.PassedCriteriaCount++;
                else
                    q.FlaggedCriteriaCount++;
            }
            switch (c.Category)
            {
                case "EVIDENCE_COMPLETENESS":
                    if (n < 2)
                        Set("FAIL", "Insufficient Photographic Evidence", $"Only {n} photo evidence submitted. Minimum 2 distinct captures required across work phases.", "Mandatory categories require: BEFORE_WORK/WORK_IN_PROGRESS and AFTER_WORK.", "Request additional photographic evidence documenting required phases.");
                    else
                        Set("PASS", "Evidence Completeness Satisfied", $"Adequate photographic records submitted ({n} items, {distinct} categories).");
                    break;
                case "IMAGE_QUALITY":
                    if (poor)
                        Set("REQUIRES_HUMAN_REVIEW", "Image Optical Quality Warning", "One or more evidence photographs exhibited high blur or severe contrast degradation.", "Automated clarity checks flagged optical variance below quality threshold.", "Field Engineer should inspect original photo or request resubmission.");
                    else
                        Set("PASS", "Optical Clarity Meets Acceptance Standard", "Submitted evidence has acceptable sharpness, brightness, and contrast.");
                    break;
                case "VISUAL_DETECTION":
                    var hits = detections.Where(x => x.d.ClassId.Equals(c.TargetDetectionClass, StringComparison.OrdinalIgnoreCase)).ToList();
                    if (hits.Count == 0)
                        Set("PASS", $"No {c.Name} Detected", $"Computer vision analysis found no visual indications of {c.TargetDetectionClass ?? "defects"}.");
                    else
                    {
                        var d = hits[0].d;
                        f.EvidenceId = hits[0].EvidenceId;
                        f.DetectionId = d.Id;
                        Set(c.IsMandatory ? "FAIL" : "REQUIRES_HUMAN_REVIEW", "Visual Defect Identified: " + d.ClassLabel, $"AI computer vision detected {hits.Count} instances of {d.ClassLabel} with confidence up to {d.Confidence * 100:F1}%", "Detection coordinates: " + d.BoundingBoxJson, "Field inspection required to determine if structural rework or patching is necessary.");
                    }
                    break;
                case "PHYSICAL_MEASUREMENT":
                    Set("REQUIRES_PHYSICAL_MEASUREMENT", "Physical Measurement Required: " + c.Name, "Standard 2D photographic evidence cannot reliably verify hidden engineering dimensions or soil compaction. Must be physically confirmed against project specification.", "Requires authorized inspector tool calibration and applicable specification reference.", "Inspector must record and verify on-site calibrated physical measurement before approval.");
                    break;
                default:
                    Set("REQUIRES_HUMAN_REVIEW", "Inspection Criterion Pending Review", c.Description);
                    break;
            }
            db.Add(f);
            q.FindingsCount++;
        }
        q.TotalCriteriaEvaluated = q.FindingsCount;
        q.Status = q.FailedCriteriaCount > 0 ? "FAIL" : q.FlaggedCriteriaCount > 0 ? "REQUIRES_HUMAN_REVIEW" : q.PassedCriteriaCount > 0 ? "PASS" : "INCONCLUSIVE";
        q.EvaluationSummary = $"AI Quality Assessment evaluated {q.FindingsCount} criteria ({q.PassedCriteriaCount} passed, {q.FlaggedCriteriaCount} flagged/requiring physical measurement, {q.FailedCriteriaCount} failed). Evidence completeness: {q.EvidenceCompletenessScore:F1}%. Authoritative human review mandatory.";
        await Enqueue(q);
        await Save("QUALITY_ASSESSMENT_GENERATED", "QualityAssessment", q.Id, $"Generated quality assessment: code={q.AssessmentCode}, status={q.Status}, assignment={a.AssignmentCode}");
        return await Assessment(q);
    }
}