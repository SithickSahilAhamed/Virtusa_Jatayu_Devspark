using Microsoft.EntityFrameworkCore;

// The Java service exposes these operations internally. Its controllers never invoke them.
public sealed class IntelligenceOrchestration(InfraDb db, DefectService defects)
{
    public async Task AutoMapEvidenceToRequirements(WorkEvidenceRow? evidence)
    {
        if (evidence == null) return;
        var assignment = await db.WorkAssignments.FindAsync(evidence.AssignmentId);
        if (assignment == null) return;
        var requirements = await db.ContractRequirements.Where(r =>
            r.ProjectId == assignment.ProjectId && r.ApprovalStatus == "APPROVED" &&
            !db.ContractRequirementEvidence.Any(e => e.RequirementId == r.Id && e.EvidenceId == evidence.Id)).ToListAsync();
        var now = DateTimeOffset.UtcNow;
        foreach (var requirement in requirements)
        {
            var measure = requirement.RequiresPhysicalMeasurement;
            db.Add(new ContractRequirementEvidenceRow
            {
                Id = Guid.NewGuid().ToString(),
                RequirementId = requirement.Id,
                AssignmentId = assignment.Id,
                EvidenceId = evidence.Id,
                Status = measure ? "REQUIRES_PHYSICAL_MEASUREMENT" : "VERIFIED",
                MeasurementNotes = measure
                    ? "Evidence attached. Calibration / physical measurement record required."
                    : "Visual compliance evidence auto-mapped from uploaded work evidence.",
                CreatedAt = now,
                UpdatedAt = now
            });
        }
        await db.SaveChangesAsync();
    }

    public Task RecordDefectFromInspection(string projectId, string workZoneId, string vendorId,
        string assignmentId, string evidenceId, string category, string severity, string description, UsersRow actor) =>
        defects.Create(new(evidenceId, assignmentId, projectId, workZoneId, vendorId, category, severity,
            0.88m, null, "infrapulse-vision-v2", "2.4.0", description), actor);
}
