using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public abstract class ReviewOps(InfraDb context, AuditService recorder) : InspectionOps(context, recorder)
{
    protected IQueryable<object> Measurements(string id, string? measurementId = null) => from m in db.PhysicalMeasurements
                                                                                          where m.AssessmentId == id && (measurementId == null || m.Id == measurementId)
                                                                                          orderby m.MeasuredAt descending
                                                                                          select new
                                                                                          {
                                                                                              m.Id,
                                                                                              m.MeasurementCode,
                                                                                              m.AssessmentId,
                                                                                              m.FindingId,
                                                                                              m.MeasurementType,
                                                                                              m.MeasuredValue,
                                                                                              m.Unit,
                                                                                              m.MeasurementMethod,
                                                                                              m.InstrumentReference,
                                                                                              m.CalibrationReference,
                                                                                              m.InspectorId,
                                                                                              inspectorName = db.Users.Where(u => u.Id == m.InspectorId).Select(u => u.FullName).FirstOrDefault(),
                                                                                              m.SpecificationReference,
                                                                                              m.SpecificationVersion,
                                                                                              m.MinAcceptableValue,
                                                                                              m.MaxAcceptableValue,
                                                                                              m.VerificationStatus,
                                                                                              m.Remarks,
                                                                                              m.MeasuredAt,
                                                                                              m.CreatedAt
                                                                                          };
    protected IQueryable<object> Actions(IQueryable<CorrectiveActionsRow> source) => source.Select(c => new
    {
        c.Id,
        c.ActionCode,
        c.AssessmentId,
        c.AssignmentId,
        assignmentCode = db.WorkAssignments.Where(a => a.Id == c.AssignmentId).Select(a => a.AssignmentCode).FirstOrDefault(),
        assignmentTitle = db.WorkAssignments.Where(a => a.Id == c.AssignmentId).Select(a => a.Title).FirstOrDefault(),
        c.FindingId,
        c.VendorId,
        vendorName = db.Vendors.Where(v => v.Id == c.VendorId).Select(v => v.CompanyName).FirstOrDefault(),
        c.AssignedInspectorId,
        assignedInspectorName = db.Users.Where(u => u.Id == c.AssignedInspectorId).Select(u => u.FullName).FirstOrDefault(),
        c.ActionType,
        c.Description,
        c.Priority,
        c.Severity,
        c.Status,
        c.DueAt,
        c.SubmittedAt,
        c.VerifiedAt,
        c.ClosedAt,
        c.VendorNotes,
        c.ReviewerRemarks,
        createdById = c.CreatedBy,
        createdByName = db.Users.Where(u => u.Id == c.CreatedBy).Select(u => u.FullName).FirstOrDefault(),
        c.CreatedAt,
        c.UpdatedAt,
        evidenceList = (from r in db.CorrectiveActionEvidence join e in db.WorkEvidence on r.EvidenceId equals e.Id join u in db.Users on r.SubmittedBy equals u.Id where r.CorrectiveActionId == c.Id select new { r.Id, evidenceId = e.Id, e.EvidenceCode, fileUrl = e.StorageKey, r.SubmissionType, submittedByName = u.FullName, r.SubmittedAt, r.Remarks }).ToList()
    });
    protected async Task<List<object>> ActionList(string id) => await Actions(db.CorrectiveActions.Where(c => c.AssessmentId == id).OrderByDescending(c => c.CreatedAt)).ToListAsync();
    protected async Task<QualityAssessmentFindingsRow?> Finding(string? id) => string.IsNullOrWhiteSpace(id) ? null : await db.QualityAssessmentFindings.FindAsync(id) ?? throw new ApiFailure("Finding not found: " + id, 404);
    protected static string Append(string? existing, string note, string separator = " | ") => existing == null ? note : existing + separator + note;
    protected static void Pass(QualityAssessmentFindingsRow finding, string note)
    {
        finding.Outcome = "PASS";
        finding.Description = Append(finding.Description, note);
    }
}
[Route("api/v1")]
public class PhysicalMeasurementController(InfraDb context, AuditService recorder) : ReviewOps(context, recorder)
{
    [HttpGet("quality/assessments/{assessmentId}/measurements"), Authorize("Inspect")]
    public async Task<Envelope> List(string assessmentId) => Envelope.Ok(await Measurements(assessmentId).ToListAsync(), "Physical measurements retrieved");
    [HttpPost("quality/assessments/{assessmentId}/measurements"), Authorize("Inspect")]
    public async Task<IActionResult> Create(string assessmentId, RecordMeasurementRequest x)
    {
        var q = await FindAssessment(assessmentId);
        var f = await Finding(x.FindingId);
        var now = DateTimeOffset.UtcNow;
        var m = new PhysicalMeasurementsRow { Id = NewId(), MeasurementCode = $"PM-{await Next("measurement_seq"):D5}", AssessmentId = q.Id, FindingId = f?.Id, MeasurementType = x.MeasurementType, MeasuredValue = x.MeasuredValue!.Value, Unit = x.Unit, MeasurementMethod = x.MeasurementMethod, InstrumentReference = x.InstrumentReference, CalibrationReference = x.CalibrationReference, InspectorId = Actor, SpecificationReference = x.SpecificationReference, SpecificationVersion = x.SpecificationVersion, MinAcceptableValue = x.MinAcceptableValue, MaxAcceptableValue = x.MaxAcceptableValue, Remarks = x.Remarks, MeasuredAt = x.MeasuredAt ?? now, CreatedAt = now };
        m.VerificationStatus = string.IsNullOrWhiteSpace(x.SpecificationReference) || (x.MinAcceptableValue == null && x.MaxAcceptableValue == null) ? "SPECIFICATION_REQUIRED" : m.MeasuredValue < x.MinAcceptableValue || m.MeasuredValue > x.MaxAcceptableValue ? "VERIFIED_FAIL" : "VERIFIED_PASS";
        var value = m.MeasuredValue.ToString("0.0###############", System.Globalization.CultureInfo.InvariantCulture);
        if (f != null && m.VerificationStatus == "VERIFIED_PASS" && f.Outcome is "REQUIRES_PHYSICAL_MEASUREMENT" or "INCONCLUSIVE")
            Pass(f, $"Verified by physical measurement {m.MeasurementCode} ({value} {m.Unit})");
        db.Add(m);
        await Save("PHYSICAL_MEASUREMENT_RECORDED", "PhysicalMeasurement", m.Id, $"Recorded measurement {m.MeasurementCode} for assessment {q.AssessmentCode}: {value} {m.Unit} ({m.VerificationStatus})");
        return StatusCode(201, Envelope.Ok(await Measurements(q.Id, m.Id).SingleAsync(), "Physical measurement recorded successfully"));
    }
    [HttpPost("quality/measurements/{measurementId}/verify"), HttpPost("measurements/{measurementId}/verify")]
    [HttpPut("quality/measurements/{measurementId}/verify"), HttpPut("measurements/{measurementId}/verify")]
    [HttpPatch("quality/measurements/{measurementId}/verify"), HttpPatch("measurements/{measurementId}/verify")]
    [Authorize("APPROVE_QUALITY_REVIEW")]
    public async Task<Envelope> Verify(string measurementId, VerifyMeasurementRequest x)
    {
        var m = await db.PhysicalMeasurements.FindAsync(measurementId) ?? throw new ApiFailure("PhysicalMeasurement not found: " + measurementId, 404);
        m.VerificationStatus = x.VerificationStatus;
        if (!string.IsNullOrWhiteSpace(x.Remarks))
            m.Remarks = Append(m.Remarks, x.Remarks);
        if (m.FindingId != null && m.VerificationStatus == "VERIFIED_PASS")
            Pass((await Finding(m.FindingId))!, "Manually verified pass by inspector " + (await Current()).FullName);
        await Save("PHYSICAL_MEASUREMENT_VERIFIED", "PhysicalMeasurement", m.Id, $"Measurement {m.MeasurementCode} status updated to {m.VerificationStatus}");
        return Envelope.Ok(await Measurements(m.AssessmentId, m.Id).SingleAsync(), "Measurement verification status updated");
    }
}