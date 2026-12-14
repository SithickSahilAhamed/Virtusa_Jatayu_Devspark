using Microsoft.EntityFrameworkCore;

public sealed partial class InfraDb
{
    internal bool Scoped {get;set;}
    internal string[] ProjectKeys {get;set;}=[];
    internal string? VendorKey {get;set;}
    internal string? PartyKey {get;set;}
    internal string? Actor {get;set;}
    internal string[] PrivateFunding {get;set;}=[];
    internal string? ScopeDigest {get;set;}

    void RecordFilters(ModelBuilder b)
    {
        b.Entity<ProjectsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.Id)));
        b.Entity<ProjectManagerAssignmentsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!)));
        b.Entity<VendorsRow>().HasQueryFilter(x=>!Scoped || ((VendorKey==null || x.Id==VendorKey) && ProjectVendors.Any(a=>a.VendorId==x.Id)));
        b.Entity<VendorServiceCategoriesRow>().HasQueryFilter(x=>!Scoped || (Vendors.Any(a=>a.Id==x.VendorId)));
        b.Entity<ProjectVendorsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<AuditEventsRow>().HasQueryFilter(x=>!Scoped || (x.ProjectId==null && x.ActorId==Actor || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey))));
        b.Entity<WorkZonesRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId) && (VendorKey==null || WorkAssignments.Any(a=>a.WorkZoneId==x.Id))));
        b.Entity<WorkAssignmentsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<WorkTypeDependenciesRow>().HasQueryFilter(x=>!Scoped || (x.ProjectId==null || ProjectKeys.Contains(x.ProjectId)));
        b.Entity<WorkEvidenceRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<AiInferencesRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && WorkAssignments.Any(a=>a.Id==x.AssignmentId)));
        b.Entity<AiDetectionsRow>().HasQueryFilter(x=>!Scoped || (AiInferences.Any(a=>a.Id==x.InferenceId)));
        b.Entity<AiImageQualityRow>().HasQueryFilter(x=>!Scoped || (AiInferences.Any(a=>a.Id==x.InferenceId)));
        b.Entity<QualityAssessmentsRow>().HasQueryFilter(x=>!Scoped || (WorkAssignments.Any(a=>a.Id==x.AssignmentId)));
        b.Entity<QualityAssessmentFindingsRow>().HasQueryFilter(x=>!Scoped || (QualityAssessments.Any(a=>a.Id==x.AssessmentId)));
        b.Entity<HumanInspectionReviewsRow>().HasQueryFilter(x=>!Scoped || (WorkAssignments.Any(a=>a.Id==x.AssignmentId)));
        b.Entity<HumanInspectionDecisionsRow>().HasQueryFilter(x=>!Scoped || (WorkAssignments.Any(a=>a.Id==x.AssignmentId)));
        b.Entity<PhysicalMeasurementsRow>().HasQueryFilter(x=>!Scoped || (QualityAssessments.Any(a=>a.Id==x.AssessmentId)));
        b.Entity<CorrectiveActionsRow>().HasQueryFilter(x=>!Scoped || (WorkAssignments.Any(a=>a.Id==x.AssignmentId)));
        b.Entity<CorrectiveActionEvidenceRow>().HasQueryFilter(x=>!Scoped || (CorrectiveActions.Any(a=>a.Id==x.CorrectiveActionId) && WorkEvidence.Any(a=>a.Id==x.EvidenceId)));
        b.Entity<InspectionEscalationsRow>().HasQueryFilter(x=>!Scoped || (QualityAssessments.Any(a=>a.Id==x.AssessmentId)));
        b.Entity<VendorAgreementsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<VendorAgreementVersionsRow>().HasQueryFilter(x=>!Scoped || (VendorAgreements.Any(a=>a.Id==x.AgreementId)));
        b.Entity<ProjectMilestonesRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<MilestoneWorkAssignmentsRow>().HasQueryFilter(x=>!Scoped || (WorkAssignments.Any(a=>a.Id==x.AssignmentId)));
        b.Entity<MilestoneVerificationsRow>().HasQueryFilter(x=>!Scoped || (ProjectMilestones.Any(a=>a.Id==x.MilestoneId)));
        b.Entity<VendorPaymentRequestsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<PaymentRequestDocumentsRow>().HasQueryFilter(x=>!Scoped || (VendorPaymentRequests.Any(a=>a.Id==x.PaymentRequestId)));
        b.Entity<InvoiceVerificationsRow>().HasQueryFilter(x=>!Scoped || (VendorPaymentRequests.Any(a=>a.Id==x.PaymentRequestId)));
        b.Entity<FinancialApprovalDecisionsRow>().HasQueryFilter(x=>!Scoped || (VendorPaymentRequests.Any(a=>a.Id==x.PaymentRequestId)));
        b.Entity<PaymentAuthorizationsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<FinancialTransactionsRow>().HasQueryFilter(x=>!Scoped || (PaymentAuthorizations.Any(a=>a.Id==x.PaymentAuthorizationId)));
        b.Entity<VendorPerformanceSnapshotsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<AnalyticsReportJobsRow>().HasQueryFilter(x=>!Scoped || (x.RequestedBy==Actor && x.ScopeDigest==ScopeDigest));
        b.Entity<WorkersRow>().HasQueryFilter(x=>!Scoped || (WorkerVendorAssociations.Any(a=>a.WorkerId==x.Id)));
        b.Entity<WorkerVendorAssociationsRow>().HasQueryFilter(x=>!Scoped || (Vendors.Any(a=>a.Id==x.VendorId)));
        b.Entity<WorkerConsentsRow>().HasQueryFilter(x=>!Scoped || (Workers.Any(a=>a.Id==x.WorkerId)));
        b.Entity<WorkerDocumentsRow>().HasQueryFilter(x=>!Scoped || (Workers.Any(a=>a.Id==x.WorkerId)));
        b.Entity<WorkerIdentityVerificationsRow>().HasQueryFilter(x=>!Scoped || (Workers.Any(a=>a.Id==x.WorkerId)));
        b.Entity<WorkerCertificationsRow>().HasQueryFilter(x=>!Scoped || (Workers.Any(a=>a.Id==x.WorkerId)));
        b.Entity<WorkerApprovalsRow>().HasQueryFilter(x=>!Scoped || (Workers.Any(a=>a.Id==x.WorkerId)));
        b.Entity<WorkerProjectAssignmentsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<WorkerQrCredentialsRow>().HasQueryFilter(x=>!Scoped || (Workers.Any(a=>a.Id==x.WorkerId)));
        b.Entity<WorkerSiteAccessRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId) && Workers.Any(a=>a.Id==x.WorkerId)));
        b.Entity<WorkerIncidentsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && Workers.Any(a=>a.Id==x.WorkerId)));
        b.Entity<WorkerAccessSuspensionsRow>().HasQueryFilter(x=>!Scoped || (Workers.Any(a=>a.Id==x.WorkerId)));
        b.Entity<WorkerNotificationsRow>().HasQueryFilter(x=>!Scoped || (x.RecipientUserId==Actor));
        b.Entity<ProjectContractsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId) && (VendorKey==null || x.ContractorId==VendorKey)));
        b.Entity<ContractDocumentsRow>().HasQueryFilter(x=>!Scoped || (ProjectContracts.Any(a=>a.Id==x.ContractId)));
        b.Entity<ContractRequirementsRow>().HasQueryFilter(x=>!Scoped || (ProjectContracts.Any(a=>a.Id==x.ContractId)));
        b.Entity<ContractRequirementEvidenceRow>().HasQueryFilter(x=>!Scoped || (ContractRequirements.Any(a=>a.Id==x.RequirementId) && WorkEvidence.Any(a=>a.Id==x.EvidenceId)));
        b.Entity<InfrastructureDefectsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId!) && (VendorKey==null || x.VendorId==VendorKey)));
        b.Entity<DefectSimilarityCandidatesRow>().HasQueryFilter(x=>!Scoped || (InfrastructureDefects.Any(a=>a.Id==x.DefectId) && InfrastructureDefects.Any(a=>a.Id==x.CandidateDefectId)));
        b.Entity<DefectHistoryEventsRow>().HasQueryFilter(x=>!Scoped || (InfrastructureDefects.Any(a=>a.Id==x.DefectId)));
        b.Entity<ProjectRiskAssessmentsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId) && VendorKey==null));
        b.Entity<ProjectRiskAlertsRow>().HasQueryFilter(x=>!Scoped || (ProjectKeys.Contains(x.ProjectId) && (VendorKey==null || x.VendorId==VendorKey)));
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken=default)
    {
        foreach(var entry in ChangeTracker.Entries()){
            if(entry.State==EntityState.Deleted && entry.Entity is not (VendorServiceCategoriesRow or MilestoneWorkAssignmentsRow))
                throw new ApiFailure("Retention approval is required. Record preserved.",409);
            if(entry.Entity is WorkEvidenceRow w && entry.State==EntityState.Modified &&
                entry.Property(nameof(w.IsDeleted)).IsModified && w.IsDeleted)
                throw new ApiFailure("No approved disposal policy. Evidence preserved.",409);
        }
        if(Scoped)
        foreach(var entry in ChangeTracker.Entries().Where(x=>x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            if(entry.Metadata.FindProperty("ProjectId")!=null && entry.Property("ProjectId").CurrentValue is string id && !ProjectKeys.Contains(id))
                throw new ApiFailure("Outside project scope",403);
            if(VendorKey!=null && entry.Metadata.FindProperty("VendorId")!=null && !Equals(entry.Property("VendorId").CurrentValue,VendorKey))
                throw new ApiFailure("Outside party scope",403);
        }
        return base.SaveChangesAsync(acceptAllChangesOnSuccess,cancellationToken);
    }
}
