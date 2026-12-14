using Microsoft.EntityFrameworkCore;

public sealed class SystemMetadataRow
{
    public int Id
    {
        get; set;
    }
    public string Key { get; set; } = null!;
    public string Value { get; set; } = null!;
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class UsersRow
{
    public string? Department { get; set; }
    public string? DutyStation { get; set; }
    public string Id { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? PhoneNumber
    {
        get; set;
    }
    public string Role { get; set; } = null!;
    public string Status { get; set; } = null!;
    public bool? EmailVerified
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
    public DateTimeOffset? LastLoginAt
    {
        get; set;
    }
}

public sealed class RefreshTokensRow
{
    public string Id { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string TokenHash { get; set; } = null!;
    public DateTimeOffset ExpiresAt
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? RevokedAt
    {
        get; set;
    }
    public string? DeviceInformation
    {
        get; set;
    }
}

public sealed class AuthenticationAuditRow
{
    public long Id
    {
        get; set;
    }
    public string? UserId
    {
        get; set;
    }
    public string? Email
    {
        get; set;
    }
    public string EventType { get; set; } = null!;
    public DateTimeOffset? EventTimestamp
    {
        get; set;
    }
    public string? IpAddress
    {
        get; set;
    }
    public string? UserAgent
    {
        get; set;
    }
    public string Outcome { get; set; } = null!;
    public string? AdditionalMetadata
    {
        get; set;
    }
}

public sealed class ProjectsRow
{
    public string Id { get; set; } = null!;
    public string ProjectCode { get; set; } = null!;
    public string ProjectName { get; set; } = null!;
    public string? Description
    {
        get; set;
    }
    public string ProjectType { get; set; } = null!;
    public string ClientName { get; set; } = null!;
    public string Region { get; set; } = null!;
    public string State { get; set; } = null!;
    public string District { get; set; } = null!;
    public string PrimaryPincode { get; set; } = null!;
    public DateOnly StartDate
    {
        get; set;
    }
    public DateOnly TargetEndDate
    {
        get; set;
    }
    public DateOnly? ActualEndDate
    {
        get; set;
    }
    public decimal Budget
    {
        get; set;
    }
    public string Status { get; set; } = null!;
    public string? ProjectManagerId
    {
        get; set;
    }
    public string CreatedBy { get; set; } = null!;
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class ProjectManagerAssignmentsRow
{
    public string Id { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string ManagerId { get; set; } = null!;
    public DateTimeOffset? AssignedAt
    {
        get; set;
    }
    public string AssignedBy { get; set; } = null!;
    public bool Active
    {
        get; set;
    }
}

public sealed class VendorsRow
{
    public string Id { get; set; } = null!;
    public string VendorCode { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string ContactPerson { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? AlternatePhone
    {
        get; set;
    }
    public string? AddressLine
    {
        get; set;
    }
    public string? City
    {
        get; set;
    }
    public string? District
    {
        get; set;
    }
    public string? State
    {
        get; set;
    }
    public string Pincode { get; set; } = null!;
    public string? GstNumber
    {
        get; set;
    }
    public string? RegistrationNumber
    {
        get; set;
    }
    public string Status { get; set; } = null!;
    public string? UserId
    {
        get; set;
    }
    public string? CreatedBy
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class VendorServiceCategoriesRow
{
    public string VendorId { get; set; } = null!;
    public string ServiceCategory { get; set; } = null!;
}

public sealed class ProjectVendorsRow
{
    public string Id { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public string AssociationStatus { get; set; } = null!;
    public DateTimeOffset? AssociatedAt
    {
        get; set;
    }
    public DateTimeOffset? DeactivatedAt
    {
        get; set;
    }
    public string AssociatedBy { get; set; } = null!;
    public string? Notes
    {
        get; set;
    }
}

public sealed class AuditEventsRow
{
    public string Id { get; set; } = null!;
    public string? ActorId
    {
        get; set;
    }
    public string EventType { get; set; } = null!;
    public string EntityType { get; set; } = null!;
    public string EntityId { get; set; } = null!;
    public string Summary { get; set; } = null!;
    public string? Reason
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public string? EventCode
    {
        get; set;
    }
    public string? ActorRole
    {
        get; set;
    }
    public string? ActorName
    {
        get; set;
    }
    public string? EventCategory
    {
        get; set;
    }
    public string? Action
    {
        get; set;
    }
    public string? EntityReference
    {
        get; set;
    }
    public string? ProjectId
    {
        get; set;
    }
    public string? VendorId
    {
        get; set;
    }
    public string? Outcome
    {
        get; set;
    }
    public string? CorrelationId
    {
        get; set;
    }
    public string? SourceModule
    {
        get; set;
    }
    public string? BeforeState
    {
        get; set;
    }
    public string? AfterState
    {
        get; set;
    }
    [System.Text.Json.Serialization.JsonIgnore]
    public string? EventPayload
    {
        get; set;
    }
    public string? PreviousHash
    {
        get; set;
    }
    public string? EventHash
    {
        get; set;
    }
    public string? ChainScope
    {
        get; set;
    }
    public long? SequenceNumber
    {
        get; set;
    }
}

public sealed class WorkZonesRow
{
    public string Id { get; set; } = null!;
    public string ZoneCode { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string ZoneName { get; set; } = null!;
    public string? Description
    {
        get; set;
    }
    public string Pincode { get; set; } = null!;
    public string Locality { get; set; } = null!;
    public string District { get; set; } = null!;
    public string State { get; set; } = null!;
    public decimal? CenterLatitude
    {
        get; set;
    }
    public decimal? CenterLongitude
    {
        get; set;
    }
    public string Status { get; set; } = null!;
    public string? CreatedBy
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
    public int GeofenceRadiusMeters
    {
        get; set;
    }
    public string? BoundaryPolygonJson
    {
        get; set;
    }
    public bool IsExclusiveLockEnabled
    {
        get; set;
    }
}

public sealed class WorkAssignmentsRow
{
    public string Id { get; set; } = null!;
    public string AssignmentCode { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string WorkZoneId { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public string WorkType { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Description
    {
        get; set;
    }
    public DateOnly PlannedStartDate
    {
        get; set;
    }
    public DateOnly TargetEndDate
    {
        get; set;
    }
    public DateOnly? ActualStartDate
    {
        get; set;
    }
    public DateOnly? ActualEndDate
    {
        get; set;
    }
    public string Priority { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string? Instructions
    {
        get; set;
    }
    public string? CancellationReason
    {
        get; set;
    }
    public string? RejectionReason
    {
        get; set;
    }
    public string CreatedBy { get; set; } = null!;
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
    public string ReleaseStatus { get; set; } = null!;
    public string? ReleasedBy
    {
        get; set;
    }
    public DateTimeOffset? ReleasedAt
    {
        get; set;
    }
    public string? ReleaseNotes
    {
        get; set;
    }
}

public sealed class WorkTypeDependenciesRow
{
    public string Id { get; set; } = null!;
    public string? ProjectId
    {
        get; set;
    }
    public string PredecessorWorkType { get; set; } = null!;
    public string SuccessorWorkType { get; set; } = null!;
    public string RequiredPredecessorStatus { get; set; } = null!;
    public bool RequiresReleaseApproval
    {
        get; set;
    }
    public bool IsActive
    {
        get; set;
    }
    public int Priority
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class WorkEvidenceRow
{
    [System.Text.Json.Serialization.JsonIgnore] public byte[]? FileContent { get; set; }
    [System.Text.Json.Serialization.JsonIgnore] public byte[]? PreviewContent { get; set; }
    public string Id { get; set; } = null!;
    public string EvidenceCode { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string WorkZoneId { get; set; } = null!;
    public string AssignmentId { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public string UploadedBy { get; set; } = null!;
    public string EvidenceCategory { get; set; } = null!;
    public string OriginalFileName { get; set; } = null!;
    public string StorageKey { get; set; } = null!;
    public string? PreviewStorageKey
    {
        get; set;
    }
    public string StorageProvider { get; set; } = null!;
    public string MimeType { get; set; } = null!;
    public long FileSize
    {
        get; set;
    }
    public string ChecksumSha256 { get; set; } = null!;
    public int? ImageWidth
    {
        get; set;
    }
    public int? ImageHeight
    {
        get; set;
    }
    public DateTimeOffset? CaptureTimestamp
    {
        get; set;
    }
    public DateTimeOffset? UploadedAt
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
    public decimal? Latitude
    {
        get; set;
    }
    public decimal? Longitude
    {
        get; set;
    }
    public string? MetadataJson
    {
        get; set;
    }
    public string ProcessingStatus { get; set; } = null!;
    public string ReviewStatus { get; set; } = null!;
    public string? ReviewNotes
    {
        get; set;
    }
    public string? ReviewedBy
    {
        get; set;
    }
    public DateTimeOffset? ReviewedAt
    {
        get; set;
    }
    public bool IsDeleted
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
    public decimal? GpsAccuracyMeters
    {
        get; set;
    }
    public DateTimeOffset? ServerReceiptTimestamp
    {
        get; set;
    }
    public string GeofenceStatus { get; set; } = null!;
    public decimal? DistanceFromZoneCenterMeters
    {
        get; set;
    }
    public string? PerceptualHash
    {
        get; set;
    }
    public string DuplicateStatus { get; set; } = null!;
    public string? DuplicateOfEvidenceId
    {
        get; set;
    }
    public string? DeviceOrientationJson
    {
        get; set;
    }
    public string DeviceIntegrityStatus { get; set; } = null!;
}

public sealed class AiInferencesRow
{
    public string Id { get; set; } = null!;
    public string InferenceCode { get; set; } = null!;
    public string EvidenceId { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string AssignmentId { get; set; } = null!;
    public string ModelId { get; set; } = null!;
    public string ModelVersion { get; set; } = null!;
    public string InferenceType { get; set; } = null!;
    public string ProcessingStatus { get; set; } = null!;
    public DateTimeOffset StartedAt
    {
        get; set;
    }
    public DateTimeOffset? CompletedAt
    {
        get; set;
    }
    public long? ProcessingDurationMs
    {
        get; set;
    }
    public string? ErrorCode
    {
        get; set;
    }
    public string? ErrorMessage
    {
        get; set;
    }
    public string? CreatedBy
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
}

public sealed class AiDetectionsRow
{
    public string Id { get; set; } = null!;
    public string InferenceId { get; set; } = null!;
    public string ClassId { get; set; } = null!;
    public string ClassLabel { get; set; } = null!;
    public double Confidence
    {
        get; set;
    }
    public string BoundingBoxJson { get; set; } = null!;
    public string? SegmentationReference
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
}

public sealed class AiImageQualityRow
{
    public string Id { get; set; } = null!;
    public string InferenceId { get; set; } = null!;
    public int ResolutionWidth
    {
        get; set;
    }
    public int ResolutionHeight
    {
        get; set;
    }
    public double BlurScore
    {
        get; set;
    }
    public double BrightnessScore
    {
        get; set;
    }
    public double ContrastScore
    {
        get; set;
    }
    public string QualityStatus { get; set; } = null!;
    public string? WarningsJson
    {
        get; set;
    }
}

public sealed class QualityInspectionTemplatesRow
{
    public string Id { get; set; } = null!;
    public string TemplateCode { get; set; } = null!;
    public string WorkType { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Version { get; set; } = null!;
    public string? Description
    {
        get; set;
    }
    public bool IsActive
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
    public DateTimeOffset UpdatedAt
    {
        get; set;
    }
    public string? ContractReference
    {
        get; set;
    }
    public DateOnly? EffectiveStartDate
    {
        get; set;
    }
    public DateOnly? EffectiveEndDate
    {
        get; set;
    }
    public decimal PassingScoreThreshold
    {
        get; set;
    }
}

public sealed class QualityInspectionCriteriaRow
{
    public string Id { get; set; } = null!;
    public string TemplateId { get; set; } = null!;
    public string CriterionCode { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description
    {
        get; set;
    }
    public string Category { get; set; } = null!;
    public bool IsMandatory
    {
        get; set;
    }
    public string Severity { get; set; } = null!;
    public string? TargetDetectionClass
    {
        get; set;
    }
    public string? EvaluationRuleJson
    {
        get; set;
    }
    public int OrderIndex
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
}

public sealed class QualityAssessmentsRow
{
    public string Id { get; set; } = null!;
    public string AssessmentCode { get; set; } = null!;
    public string AssignmentId { get; set; } = null!;
    public string TemplateId { get; set; } = null!;
    public string TemplateVersion { get; set; } = null!;
    public string Status { get; set; } = null!;
    public double EvidenceCompletenessScore
    {
        get; set;
    }
    public int TotalCriteriaEvaluated
    {
        get; set;
    }
    public int PassedCriteriaCount
    {
        get; set;
    }
    public int FlaggedCriteriaCount
    {
        get; set;
    }
    public int FailedCriteriaCount
    {
        get; set;
    }
    public int FindingsCount
    {
        get; set;
    }
    public string? PredecessorAssessmentId
    {
        get; set;
    }
    public int RevisionNumber
    {
        get; set;
    }
    public string? EvaluationSummary
    {
        get; set;
    }
    public string? CreatedBy
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
    public DateTimeOffset UpdatedAt
    {
        get; set;
    }
}

public sealed class QualityAssessmentFindingsRow
{
    public string Id { get; set; } = null!;
    public string AssessmentId { get; set; } = null!;
    public string? CriterionId
    {
        get; set;
    }
    public string CriterionCode { get; set; } = null!;
    public string CriterionName { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string Outcome { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Description
    {
        get; set;
    }
    public string? EvidenceId
    {
        get; set;
    }
    public string? DetectionId
    {
        get; set;
    }
    public string? TechnicalNotes
    {
        get; set;
    }
    public string? SuggestedAction
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
}

public sealed class HumanInspectionReviewsRow
{
    public string? ChecklistJson { get; set; }
    public string Id { get; set; } = null!;
    public string ReviewCode { get; set; } = null!;
    public string AssessmentId { get; set; } = null!;
    public string AssignmentId { get; set; } = null!;
    public string? ReviewerId
    {
        get; set;
    }
    public string ReviewStatus { get; set; } = null!;
    public string Priority { get; set; } = null!;
    public DateTimeOffset? AssignedAt
    {
        get; set;
    }
    public DateTimeOffset? StartedAt
    {
        get; set;
    }
    public DateTimeOffset? CompletedAt
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
    public DateTimeOffset UpdatedAt
    {
        get; set;
    }
}

public sealed class HumanInspectionDecisionsRow
{
    public string Id { get; set; } = null!;
    public string ReviewId { get; set; } = null!;
    public string AssessmentId { get; set; } = null!;
    public string AssignmentId { get; set; } = null!;
    public string DecisionType { get; set; } = null!;
    public string ReviewerId { get; set; } = null!;
    public string ReviewerRole { get; set; } = null!;
    public string Reason { get; set; } = null!;
    public string? Comments
    {
        get; set;
    }
    public string? PreviousDecisionId
    {
        get; set;
    }
    public DateTimeOffset DecidedAt
    {
        get; set;
    }
}

public sealed class PhysicalMeasurementsRow
{
    public string Id { get; set; } = null!;
    public string MeasurementCode { get; set; } = null!;
    public string AssessmentId { get; set; } = null!;
    public string? FindingId
    {
        get; set;
    }
    public string MeasurementType { get; set; } = null!;
    public double MeasuredValue
    {
        get; set;
    }
    public string Unit { get; set; } = null!;
    public string? MeasurementMethod
    {
        get; set;
    }
    public string? InstrumentReference
    {
        get; set;
    }
    public string? CalibrationReference
    {
        get; set;
    }
    public string InspectorId { get; set; } = null!;
    public string? SpecificationReference
    {
        get; set;
    }
    public string? SpecificationVersion
    {
        get; set;
    }
    public double? MinAcceptableValue
    {
        get; set;
    }
    public double? MaxAcceptableValue
    {
        get; set;
    }
    public string VerificationStatus { get; set; } = null!;
    public string? Remarks
    {
        get; set;
    }
    public DateTimeOffset MeasuredAt
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
}

public sealed class CorrectiveActionsRow
{
    public string Id { get; set; } = null!;
    public string ActionCode { get; set; } = null!;
    public string AssessmentId { get; set; } = null!;
    public string AssignmentId { get; set; } = null!;
    public string? FindingId
    {
        get; set;
    }
    public string VendorId { get; set; } = null!;
    public string? AssignedInspectorId
    {
        get; set;
    }
    public string ActionType { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Priority { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTimeOffset? DueAt
    {
        get; set;
    }
    public DateTimeOffset? SubmittedAt
    {
        get; set;
    }
    public DateTimeOffset? VerifiedAt
    {
        get; set;
    }
    public DateTimeOffset? ClosedAt
    {
        get; set;
    }
    public string? VendorNotes
    {
        get; set;
    }
    public string? ReviewerRemarks
    {
        get; set;
    }
    public string CreatedBy { get; set; } = null!;
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
    public DateTimeOffset UpdatedAt
    {
        get; set;
    }
}

public sealed class CorrectiveActionEvidenceRow
{
    public string Id { get; set; } = null!;
    public string CorrectiveActionId { get; set; } = null!;
    public string EvidenceId { get; set; } = null!;
    public string SubmittedBy { get; set; } = null!;
    public string SubmissionType { get; set; } = null!;
    public DateTimeOffset SubmittedAt
    {
        get; set;
    }
    public string? Remarks
    {
        get; set;
    }
}

public sealed class InspectionEscalationsRow
{
    public string Id { get; set; } = null!;
    public string AssessmentId { get; set; } = null!;
    public string ReviewId { get; set; } = null!;
    public string EscalationReason { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string EscalatedBy { get; set; } = null!;
    public string? AssignedRole
    {
        get; set;
    }
    public string? AssignedReviewerId
    {
        get; set;
    }
    public string Status { get; set; } = null!;
    public string? ResolutionNotes
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? ResolvedAt
    {
        get; set;
    }
}

public sealed class VendorAgreementsRow
{
    public string Id { get; set; } = null!;
    public string AgreementCode { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public string ContractReference { get; set; } = null!;
    public decimal ContractValue
    {
        get; set;
    }
    public string Currency { get; set; } = null!;
    public string? PaymentTerms
    {
        get; set;
    }
    public decimal RetentionPercentage
    {
        get; set;
    }
    public decimal TaxPercentage
    {
        get; set;
    }
    public DateOnly StartDate
    {
        get; set;
    }
    public DateOnly EndDate
    {
        get; set;
    }
    public string Status { get; set; } = null!;
    public int CurrentVersion
    {
        get; set;
    }
    public string? SupportingDocumentUrl
    {
        get; set;
    }
    public string? CreatedBy
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
    public DateTimeOffset UpdatedAt
    {
        get; set;
    }
}

public sealed class VendorAgreementVersionsRow
{
    public string Id { get; set; } = null!;
    public string AgreementId { get; set; } = null!;
    public int VersionNumber
    {
        get; set;
    }
    public decimal ContractValue
    {
        get; set;
    }
    public string Currency { get; set; } = null!;
    public string? PaymentTerms
    {
        get; set;
    }
    public decimal RetentionPercentage
    {
        get; set;
    }
    public decimal TaxPercentage
    {
        get; set;
    }
    public string? CommercialTermsSnapshot
    {
        get; set;
    }
    public string? ChangeReason
    {
        get; set;
    }
    public string? ChangedBy
    {
        get; set;
    }
    public string? ApprovedBy
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
}

public sealed class ProjectMilestonesRow
{
    public string Id { get; set; } = null!;
    public string MilestoneCode { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string AgreementId { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description
    {
        get; set;
    }
    public int SequenceNumber
    {
        get; set;
    }
    public string? MilestoneType
    {
        get; set;
    }
    public decimal MilestoneValue
    {
        get; set;
    }
    public string Currency { get; set; } = null!;
    public decimal? PercentageOfContract
    {
        get; set;
    }
    public DateOnly? PlannedStartDate
    {
        get; set;
    }
    public DateOnly? PlannedEndDate
    {
        get; set;
    }
    public DateOnly? ActualCompletionDate
    {
        get; set;
    }
    public string Status { get; set; } = null!;
    public string PaymentPolicy { get; set; } = null!;
    public string? CreatedBy
    {
        get; set;
    }
    public string? ApprovedBy
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
    public DateTimeOffset UpdatedAt
    {
        get; set;
    }
}

public sealed class MilestoneWorkAssignmentsRow
{
    public string Id { get; set; } = null!;
    public string MilestoneId { get; set; } = null!;
    public string AssignmentId { get; set; } = null!;
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
}

public sealed class MilestoneVerificationsRow
{
    public string Id { get; set; } = null!;
    public string MilestoneId { get; set; } = null!;
    public string VerificationStatus { get; set; } = null!;
    public bool EligibilityResult
    {
        get; set;
    }
    public string? Reason
    {
        get; set;
    }
    public string? BlockingConditions
    {
        get; set;
    }
    public string? VerifiedBy
    {
        get; set;
    }
    public DateTimeOffset VerifiedAt
    {
        get; set;
    }
}

public sealed class VendorPaymentRequestsRow
{
    public string Id { get; set; } = null!;
    public string PaymentRequestCode { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string AgreementId { get; set; } = null!;
    public string MilestoneId { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public string InvoiceNumber { get; set; } = null!;
    public DateOnly InvoiceDate
    {
        get; set;
    }
    public decimal RequestedAmount
    {
        get; set;
    }
    public string Currency { get; set; } = null!;
    public string? Description
    {
        get; set;
    }
    public string? SupportingDocumentUrl
    {
        get; set;
    }
    public string Status { get; set; } = null!;
    public DateTimeOffset SubmittedAt
    {
        get; set;
    }
    public string? FinanceReviewerId
    {
        get; set;
    }
    public string? DecisionReason
    {
        get; set;
    }
    public string? CreatedBy
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
    public DateTimeOffset UpdatedAt
    {
        get; set;
    }
}

public sealed class PaymentRequestDocumentsRow
{
    public string Id { get; set; } = null!;
    public string PaymentRequestId { get; set; } = null!;
    public string DocumentName { get; set; } = null!;
    public string EvidenceOrDocumentReference { get; set; } = null!;
    public string DocumentType { get; set; } = null!;
    public string? UploadedBy
    {
        get; set;
    }
    public DateTimeOffset UploadedAt
    {
        get; set;
    }
}

public sealed class InvoiceVerificationsRow
{
    public string Id { get; set; } = null!;
    public string PaymentRequestId { get; set; } = null!;
    public string VerifiedBy { get; set; } = null!;
    public string VerificationStatus { get; set; } = null!;
    public string? VerificationReason
    {
        get; set;
    }
    public DateTimeOffset VerifiedAt
    {
        get; set;
    }
}

public sealed class FinancialApprovalDecisionsRow
{
    public string Id { get; set; } = null!;
    public string PaymentRequestId { get; set; } = null!;
    public string ReviewerId { get; set; } = null!;
    public string ReviewerRole { get; set; } = null!;
    public string DecisionType { get; set; } = null!;
    public string Reason { get; set; } = null!;
    public string? Comments
    {
        get; set;
    }
    public decimal? ApprovedAmount
    {
        get; set;
    }
    public string? PreviousDecisionId
    {
        get; set;
    }
    public DateTimeOffset DecidedAt
    {
        get; set;
    }
}

public sealed class PaymentAuthorizationsRow
{
    public string Id { get; set; } = null!;
    public string PaymentCode { get; set; } = null!;
    public string PaymentRequestId { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string MilestoneId { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public decimal AuthorizedAmount
    {
        get; set;
    }
    public string Currency { get; set; } = null!;
    public string AuthorizationReference { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string SimulationDisclaimer { get; set; } = null!;
    public string AuthorizedBy { get; set; } = null!;
    public DateTimeOffset AuthorizedAt
    {
        get; set;
    }
    public DateTimeOffset? SettledAt
    {
        get; set;
    }
    public string? FailureReason
    {
        get; set;
    }
    public string IdempotencyKey { get; set; } = null!;
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
}

public sealed class FinancialTransactionsRow
{
    public string Id { get; set; } = null!;
    public string PaymentAuthorizationId { get; set; } = null!;
    public string TransactionType { get; set; } = null!;
    public decimal Amount
    {
        get; set;
    }
    public string Currency { get; set; } = null!;
    public string TransactionReference { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string? Description
    {
        get; set;
    }
    public bool SimulationMode
    {
        get; set;
    }
    public DateTimeOffset CreatedAt
    {
        get; set;
    }
}

public sealed class AuditChainHeadsRow
{
    public string Id { get; set; } = null!;
    public string ChainScope { get; set; } = null!;
    public long LastSequence
    {
        get; set;
    }
    public string LastEventHash { get; set; } = null!;
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class VendorScoringConfigurationsRow
{
    public string Id { get; set; } = null!;
    public string ConfigurationName { get; set; } = null!;
    public int Version
    {
        get; set;
    }
    public decimal QualityWeight
    {
        get; set;
    }
    public decimal OnTimeWeight
    {
        get; set;
    }
    public decimal EvidenceWeight
    {
        get; set;
    }
    public decimal ReworkWeight
    {
        get; set;
    }
    public decimal CompletionWeight
    {
        get; set;
    }
    public bool Active
    {
        get; set;
    }
    public string? CreatedBy
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class VendorPerformanceSnapshotsRow
{
    public string Id { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public string? ProjectId
    {
        get; set;
    }
    public string? ScoringConfigurationId
    {
        get; set;
    }
    public DateOnly? PeriodStart
    {
        get; set;
    }
    public DateOnly? PeriodEnd
    {
        get; set;
    }
    public decimal? CompletionRate
    {
        get; set;
    }
    public decimal? OnTimeRate
    {
        get; set;
    }
    public decimal? QualityPassRate
    {
        get; set;
    }
    public decimal? EvidenceComplianceRate
    {
        get; set;
    }
    public decimal? ReworkRate
    {
        get; set;
    }
    public decimal? InspectionTurnaroundHours
    {
        get; set;
    }
    public decimal? CorrectiveActionResolutionHours
    {
        get; set;
    }
    public int? WorkloadCount
    {
        get; set;
    }
    public decimal? OverallScore
    {
        get; set;
    }
    public string DataSufficiencyStatus { get; set; } = null!;
    public string? SampleCounts
    {
        get; set;
    }
    public DateTimeOffset? CalculatedAt
    {
        get; set;
    }
}

public sealed class AnalyticsReportJobsRow
{
    public string? ScopeDigest { get; set; }
    public string Id { get; set; } = null!;
    public string? ReportCode
    {
        get; set;
    }
    public string ReportType { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string RequestedBy { get; set; } = null!;
    public string Format { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string? FilterParameters
    {
        get; set;
    }
    public int? RecordCount
    {
        get; set;
    }
    public string? OutputReference
    {
        get; set;
    }
    public string? ErrorMessage
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? CompletedAt
    {
        get; set;
    }
}

public sealed class WorkersRow
{
    public string Id { get; set; } = null!;
    public string WorkerCode { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? PhotoReference
    {
        get; set;
    }
    public string MobileNumber { get; set; } = null!;
    public string? Email
    {
        get; set;
    }
    public DateOnly? DateOfBirth
    {
        get; set;
    }
    public string CurrentStatus { get; set; } = null!;
    public string JobRole { get; set; } = null!;
    public string? SkillsExperience
    {
        get; set;
    }
    public string? EmergencyContactName
    {
        get; set;
    }
    public string? EmergencyContactPhone
    {
        get; set;
    }
    public string? CreatedBy
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class WorkerVendorAssociationsRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public string AssociationStatus { get; set; } = null!;
    public DateOnly StartDate
    {
        get; set;
    }
    public DateOnly? EndDate
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class WorkerConsentsRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string ConsentType { get; set; } = null!;
    public string Purpose { get; set; } = null!;
    public string ConsentVersion { get; set; } = null!;
    public DateTimeOffset? GrantedAt
    {
        get; set;
    }
    public DateTimeOffset? WithdrawnAt
    {
        get; set;
    }
    public string? RecordedBy
    {
        get; set;
    }
}

public sealed class WorkerDocumentsRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string DocumentType { get; set; } = null!;
    public string SecureStorageReference { get; set; } = null!;
    public string OriginalFilename { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public long FileSize
    {
        get; set;
    }
    public string DocumentStatus { get; set; } = null!;
    public string? ReviewNotes
    {
        get; set;
    }
    public DateTimeOffset? UploadedAt
    {
        get; set;
    }
    public string? UploadedBy
    {
        get; set;
    }
}

public sealed class WorkerIdentityVerificationsRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string VerificationMethod { get; set; } = null!;
    public string? VerificationReference
    {
        get; set;
    }
    public string VerificationStatus { get; set; } = null!;
    public string? VerifiedBy
    {
        get; set;
    }
    public DateTimeOffset? VerifiedAt
    {
        get; set;
    }
    public string? ReviewNotes
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class WorkerCertificationsRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string CertificationType { get; set; } = null!;
    public string IssuingAuthority { get; set; } = null!;
    public string? CertificateNumber
    {
        get; set;
    }
    public DateOnly IssueDate
    {
        get; set;
    }
    public DateOnly? ExpiryDate
    {
        get; set;
    }
    public string VerificationStatus { get; set; } = null!;
    public string? DocumentReference
    {
        get; set;
    }
    public string? VerifiedBy
    {
        get; set;
    }
    public DateTimeOffset? VerifiedAt
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class WorkerApprovalsRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string ReviewerId { get; set; } = null!;
    public string Decision { get; set; } = null!;
    public string Reason { get; set; } = null!;
    public DateTimeOffset? DecidedAt
    {
        get; set;
    }
}

public sealed class WorkerProjectAssignmentsRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string WorkZoneId { get; set; } = null!;
    public string VendorId { get; set; } = null!;
    public DateOnly StartDate
    {
        get; set;
    }
    public DateOnly EndDate
    {
        get; set;
    }
    public string AssignmentStatus { get; set; } = null!;
    public string? RequiredRole
    {
        get; set;
    }
    public string AssignedBy { get; set; } = null!;
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class WorkerQrCredentialsRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string TokenHash { get; set; } = null!;
    public string CredentialPayload { get; set; } = null!;
    public DateTimeOffset? IssuedAt
    {
        get; set;
    }
    public DateTimeOffset ExpiresAt
    {
        get; set;
    }
    public DateTimeOffset? RevokedAt
    {
        get; set;
    }
    public string CredentialStatus { get; set; } = null!;
    public string? IssuedBy
    {
        get; set;
    }
}

public sealed class WorkerSiteAccessRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string? ProjectId
    {
        get; set;
    }
    public string? WorkZoneId
    {
        get; set;
    }
    public DateTimeOffset EntryTime
    {
        get; set;
    }
    public DateTimeOffset? ExitTime
    {
        get; set;
    }
    public string AccessStatus { get; set; } = null!;
    public string? RecordingOfficerId
    {
        get; set;
    }
    public string? BlockingReason
    {
        get; set;
    }
    public string? DeviceReference
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class WorkerIncidentsRow
{
    public string Id { get; set; } = null!;
    public string IncidentReference { get; set; } = null!;
    public string? ProjectId
    {
        get; set;
    }
    public string? WorkZoneId
    {
        get; set;
    }
    public string? WorkerId
    {
        get; set;
    }
    public string IncidentType { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? ImmediateActionTaken
    {
        get; set;
    }
    public string IncidentStatus { get; set; } = null!;
    public string ReportedBy { get; set; } = null!;
    public string? AssignedInvestigatorId
    {
        get; set;
    }
    public string? Resolution
    {
        get; set;
    }
    public DateTimeOffset? ReportedAt
    {
        get; set;
    }
    public DateTimeOffset? ResolvedAt
    {
        get; set;
    }
}

public sealed class WorkerAccessSuspensionsRow
{
    public string Id { get; set; } = null!;
    public string WorkerId { get; set; } = null!;
    public string Reason { get; set; } = null!;
    public string ImposedBy { get; set; } = null!;
    public DateTimeOffset? StartTime
    {
        get; set;
    }
    public DateOnly? ReviewDate
    {
        get; set;
    }
    public DateTimeOffset? EndTime
    {
        get; set;
    }
    public string SuspensionStatus { get; set; } = null!;
    public string? ResolutionNotes
    {
        get; set;
    }
}

public sealed class WorkerNotificationsRow
{
    public string Id { get; set; } = null!;
    public string RecipientUserId { get; set; } = null!;
    public string NotificationType { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? ReferenceType
    {
        get; set;
    }
    public string? ReferenceId
    {
        get; set;
    }
    public DateTimeOffset? ReadAt
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class ProjectContractsRow
{
    public string Id { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string ContractCode { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? ContractorId
    {
        get; set;
    }
    public string ContractType { get; set; } = null!;
    public decimal TotalValue
    {
        get; set;
    }
    public string Status { get; set; } = null!;
    public int VersionNumber
    {
        get; set;
    }
    public string? UploadedBy
    {
        get; set;
    }
    public DateOnly? StartDate
    {
        get; set;
    }
    public DateOnly? EndDate
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class ContractDocumentsRow
{
    [System.Text.Json.Serialization.JsonIgnore] public byte[]? DocumentContent { get; set; }
    public string Id { get; set; } = null!;
    public string ContractId { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string FileType { get; set; } = null!;
    public long FileSizeBytes
    {
        get; set;
    }
    public string StoragePath { get; set; } = null!;
    public string Sha256Hash { get; set; } = null!;
    public string ExtractionStatus { get; set; } = null!;
    public string? ExtractedTextPreview
    {
        get; set;
    }
    public int? ExtractedRequirementsCount
    {
        get; set;
    }
    public int? Version
    {
        get; set;
    }
    public DateTimeOffset? UploadedAt
    {
        get; set;
    }
    public string? UploadedBy
    {
        get; set;
    }
}

public sealed class ContractRequirementsRow
{
    public string Id { get; set; } = null!;
    public string RequirementCode { get; set; } = null!;
    public string ContractId { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string WorkPackage { get; set; } = null!;
    public string? WorkZoneId
    {
        get; set;
    }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Category { get; set; } = null!;
    public string AcceptanceCriteria { get; set; } = null!;
    public string? MeasurementUnit
    {
        get; set;
    }
    public string? RequiredValue
    {
        get; set;
    }
    public string? PermittedTolerance
    {
        get; set;
    }
    public bool Mandatory
    {
        get; set;
    }
    public bool RequiresHumanInspection
    {
        get; set;
    }
    public bool RequiresPhysicalMeasurement
    {
        get; set;
    }
    public string VerificationMethod { get; set; } = null!;
    public string ApprovalStatus { get; set; } = null!;
    public string? ApprovedBy
    {
        get; set;
    }
    public DateTimeOffset? ApprovedAt
    {
        get; set;
    }
    public string? ApprovalNotes
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class ContractRequirementEvidenceRow
{
    public string Id { get; set; } = null!;
    public string RequirementId { get; set; } = null!;
    public string? EvidenceId
    {
        get; set;
    }
    public string? AssignmentId
    {
        get; set;
    }
    public string Status { get; set; } = null!;
    public string? MeasuredValue
    {
        get; set;
    }
    public string? MeasurementUnit
    {
        get; set;
    }
    public string? PhysicalMeasurementTool
    {
        get; set;
    }
    public string? MeasurementNotes
    {
        get; set;
    }
    public string? MeasuredBy
    {
        get; set;
    }
    public DateTimeOffset? MeasuredAt
    {
        get; set;
    }
    public string? WaiverReason
    {
        get; set;
    }
    public string? WaivedBy
    {
        get; set;
    }
    public DateTimeOffset? VerifiedAt
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class InfrastructureDefectsRow
{
    public string Id { get; set; } = null!;
    public string DefectCode { get; set; } = null!;
    public string? EvidenceId
    {
        get; set;
    }
    public string? AssignmentId
    {
        get; set;
    }
    public string ProjectId { get; set; } = null!;
    public string? WorkZoneId
    {
        get; set;
    }
    public string? VendorId
    {
        get; set;
    }
    public string Category { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string Status { get; set; } = null!;
    public decimal? Confidence
    {
        get; set;
    }
    public string? BoundingBoxJson
    {
        get; set;
    }
    public string? ModelId
    {
        get; set;
    }
    public string? ModelVersion
    {
        get; set;
    }
    public string Description { get; set; } = null!;
    public bool IsRecurring
    {
        get; set;
    }
    public string? RecurringClusterId
    {
        get; set;
    }
    public int? RecurrenceCount
    {
        get; set;
    }
    public DateTimeOffset? InitialDetectedAt
    {
        get; set;
    }
    public DateTimeOffset? ResolvedAt
    {
        get; set;
    }
    public string? ReviewedBy
    {
        get; set;
    }
    public string? ReviewNotes
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
    public DateTimeOffset? UpdatedAt
    {
        get; set;
    }
}

public sealed class DefectSimilarityCandidatesRow
{
    public string Id { get; set; } = null!;
    public string DefectId { get; set; } = null!;
    public string CandidateDefectId { get; set; } = null!;
    public decimal SimilarityScore
    {
        get; set;
    }
    public decimal? SpatialDistanceMeters
    {
        get; set;
    }
    public int? TemporalDistanceDays
    {
        get; set;
    }
    public string ComparisonBasis { get; set; } = null!;
    public bool? HumanConfirmed
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class DefectHistoryEventsRow
{
    public string Id { get; set; } = null!;
    public string DefectId { get; set; } = null!;
    public string? PreviousStatus
    {
        get; set;
    }
    public string NewStatus { get; set; } = null!;
    public string ActionTaken { get; set; } = null!;
    public string? Notes
    {
        get; set;
    }
    public string? ActorId
    {
        get; set;
    }
    public string? ActorRole
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class ProjectRiskAssessmentsRow
{
    public string Id { get; set; } = null!;
    public string AssessmentCode { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public string? WorkZoneId
    {
        get; set;
    }
    public string OverallRiskLevel { get; set; } = null!;
    public string ScheduleRiskLevel { get; set; } = null!;
    public string VendorRiskLevel { get; set; } = null!;
    public string QualityRiskLevel { get; set; } = null!;
    public string ResourceRiskLevel { get; set; } = null!;
    public string DependencyRiskLevel { get; set; } = null!;
    public decimal OverallScore
    {
        get; set;
    }
    public string CalculationMethod { get; set; } = null!;
    public DateTimeOffset? EvaluatedAt
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed class ProjectRiskAlertsRow
{
    public string Id { get; set; } = null!;
    public string? AssessmentId
    {
        get; set;
    }
    public string ProjectId { get; set; } = null!;
    public string? WorkZoneId
    {
        get; set;
    }
    public string? VendorId
    {
        get; set;
    }
    public string? WorkAssignmentId
    {
        get; set;
    }
    public string RiskCategory { get; set; } = null!;
    public string RiskLevel { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string ProblemStatement { get; set; } = null!;
    public string SupportingEvidenceData { get; set; } = null!;
    public string RootCauseReason { get; set; } = null!;
    public string OperationalImpact { get; set; } = null!;
    public string RecommendedAction { get; set; } = null!;
    public string? MissingDataNotes
    {
        get; set;
    }
    public string AlertStatus { get; set; } = null!;
    public string? ResolvedBy
    {
        get; set;
    }
    public string? ResolutionNotes
    {
        get; set;
    }
    public DateTimeOffset? ResolvedAt
    {
        get; set;
    }
    public DateTimeOffset? CreatedAt
    {
        get; set;
    }
}

public sealed partial class InfraDb(DbContextOptions<InfraDb> options) : DbContext(options)
{
    public DbSet<SystemMetadataRow> SystemMetadata => Set<SystemMetadataRow>();
    public DbSet<UsersRow> Users => Set<UsersRow>();
    public DbSet<RefreshTokensRow> RefreshTokens => Set<RefreshTokensRow>();
    public DbSet<AuthenticationAuditRow> AuthenticationAudit => Set<AuthenticationAuditRow>();
    public DbSet<ProjectsRow> Projects => Set<ProjectsRow>();
    public DbSet<ProjectManagerAssignmentsRow> ProjectManagerAssignments => Set<ProjectManagerAssignmentsRow>();
    public DbSet<VendorsRow> Vendors => Set<VendorsRow>();
    public DbSet<VendorServiceCategoriesRow> VendorServiceCategories => Set<VendorServiceCategoriesRow>();
    public DbSet<ProjectVendorsRow> ProjectVendors => Set<ProjectVendorsRow>();
    public DbSet<AuditEventsRow> AuditEvents => Set<AuditEventsRow>();
    public DbSet<WorkZonesRow> WorkZones => Set<WorkZonesRow>();
    public DbSet<WorkAssignmentsRow> WorkAssignments => Set<WorkAssignmentsRow>();
    public DbSet<WorkTypeDependenciesRow> WorkTypeDependencies => Set<WorkTypeDependenciesRow>();
    public DbSet<WorkEvidenceRow> WorkEvidence => Set<WorkEvidenceRow>();
    public DbSet<AiInferencesRow> AiInferences => Set<AiInferencesRow>();
    public DbSet<AiDetectionsRow> AiDetections => Set<AiDetectionsRow>();
    public DbSet<AiImageQualityRow> AiImageQuality => Set<AiImageQualityRow>();
    public DbSet<QualityInspectionTemplatesRow> QualityInspectionTemplates => Set<QualityInspectionTemplatesRow>();
    public DbSet<QualityInspectionCriteriaRow> QualityInspectionCriteria => Set<QualityInspectionCriteriaRow>();
    public DbSet<QualityAssessmentsRow> QualityAssessments => Set<QualityAssessmentsRow>();
    public DbSet<QualityAssessmentFindingsRow> QualityAssessmentFindings => Set<QualityAssessmentFindingsRow>();
    public DbSet<HumanInspectionReviewsRow> HumanInspectionReviews => Set<HumanInspectionReviewsRow>();
    public DbSet<HumanInspectionDecisionsRow> HumanInspectionDecisions => Set<HumanInspectionDecisionsRow>();
    public DbSet<PhysicalMeasurementsRow> PhysicalMeasurements => Set<PhysicalMeasurementsRow>();
    public DbSet<CorrectiveActionsRow> CorrectiveActions => Set<CorrectiveActionsRow>();
    public DbSet<CorrectiveActionEvidenceRow> CorrectiveActionEvidence => Set<CorrectiveActionEvidenceRow>();
    public DbSet<InspectionEscalationsRow> InspectionEscalations => Set<InspectionEscalationsRow>();
    public DbSet<VendorAgreementsRow> VendorAgreements => Set<VendorAgreementsRow>();
    public DbSet<VendorAgreementVersionsRow> VendorAgreementVersions => Set<VendorAgreementVersionsRow>();
    public DbSet<ProjectMilestonesRow> ProjectMilestones => Set<ProjectMilestonesRow>();
    public DbSet<MilestoneWorkAssignmentsRow> MilestoneWorkAssignments => Set<MilestoneWorkAssignmentsRow>();
    public DbSet<MilestoneVerificationsRow> MilestoneVerifications => Set<MilestoneVerificationsRow>();
    public DbSet<VendorPaymentRequestsRow> VendorPaymentRequests => Set<VendorPaymentRequestsRow>();
    public DbSet<PaymentRequestDocumentsRow> PaymentRequestDocuments => Set<PaymentRequestDocumentsRow>();
    public DbSet<InvoiceVerificationsRow> InvoiceVerifications => Set<InvoiceVerificationsRow>();
    public DbSet<FinancialApprovalDecisionsRow> FinancialApprovalDecisions => Set<FinancialApprovalDecisionsRow>();
    public DbSet<PaymentAuthorizationsRow> PaymentAuthorizations => Set<PaymentAuthorizationsRow>();
    public DbSet<FinancialTransactionsRow> FinancialTransactions => Set<FinancialTransactionsRow>();
    public DbSet<AuditChainHeadsRow> AuditChainHeads => Set<AuditChainHeadsRow>();
    public DbSet<VendorScoringConfigurationsRow> VendorScoringConfigurations => Set<VendorScoringConfigurationsRow>();
    public DbSet<VendorPerformanceSnapshotsRow> VendorPerformanceSnapshots => Set<VendorPerformanceSnapshotsRow>();
    public DbSet<AnalyticsReportJobsRow> AnalyticsReportJobs => Set<AnalyticsReportJobsRow>();
    public DbSet<WorkersRow> Workers => Set<WorkersRow>();
    public DbSet<WorkerVendorAssociationsRow> WorkerVendorAssociations => Set<WorkerVendorAssociationsRow>();
    public DbSet<WorkerConsentsRow> WorkerConsents => Set<WorkerConsentsRow>();
    public DbSet<WorkerDocumentsRow> WorkerDocuments => Set<WorkerDocumentsRow>();
    public DbSet<WorkerIdentityVerificationsRow> WorkerIdentityVerifications => Set<WorkerIdentityVerificationsRow>();
    public DbSet<WorkerCertificationsRow> WorkerCertifications => Set<WorkerCertificationsRow>();
    public DbSet<WorkerApprovalsRow> WorkerApprovals => Set<WorkerApprovalsRow>();
    public DbSet<WorkerProjectAssignmentsRow> WorkerProjectAssignments => Set<WorkerProjectAssignmentsRow>();
    public DbSet<WorkerQrCredentialsRow> WorkerQrCredentials => Set<WorkerQrCredentialsRow>();
    public DbSet<WorkerSiteAccessRow> WorkerSiteAccess => Set<WorkerSiteAccessRow>();
    public DbSet<WorkerIncidentsRow> WorkerIncidents => Set<WorkerIncidentsRow>();
    public DbSet<WorkerAccessSuspensionsRow> WorkerAccessSuspensions => Set<WorkerAccessSuspensionsRow>();
    public DbSet<WorkerNotificationsRow> WorkerNotifications => Set<WorkerNotificationsRow>();
    public DbSet<ProjectContractsRow> ProjectContracts => Set<ProjectContractsRow>();
    public DbSet<ContractDocumentsRow> ContractDocuments => Set<ContractDocumentsRow>();
    public DbSet<ContractRequirementsRow> ContractRequirements => Set<ContractRequirementsRow>();
    public DbSet<ContractRequirementEvidenceRow> ContractRequirementEvidence => Set<ContractRequirementEvidenceRow>();
    public DbSet<InfrastructureDefectsRow> InfrastructureDefects => Set<InfrastructureDefectsRow>();
    public DbSet<DefectSimilarityCandidatesRow> DefectSimilarityCandidates => Set<DefectSimilarityCandidatesRow>();
    public DbSet<DefectHistoryEventsRow> DefectHistoryEvents => Set<DefectHistoryEventsRow>();
    public DbSet<ProjectRiskAssessmentsRow> ProjectRiskAssessments => Set<ProjectRiskAssessmentsRow>();
    public DbSet<ProjectRiskAlertsRow> ProjectRiskAlerts => Set<ProjectRiskAlertsRow>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        AccessModel(b);
        RecordFilters(b);
        b.Entity<SystemMetadataRow>(e =>
        {
            e.ToTable("system_metadata");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("int").UseIdentityColumn();
            e.Property(x => x.Key).HasColumnName("key").HasColumnType("nvarchar(100)");
            e.Property(x => x.Value).HasColumnName("value").HasColumnType("nvarchar(255)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.Key }, "uk_system_metadata_key").IsUnique();
        });
        b.Entity<UsersRow>(e =>
        {
            e.ToTable("users");
            e.Property(x => x.Department).HasColumnName("department").HasMaxLength(255);
            e.Property(x => x.DutyStation).HasColumnName("duty_station").HasMaxLength(255);
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.FullName).HasColumnName("full_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.Email).HasColumnName("email").HasColumnType("nvarchar(255)");
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").HasColumnType("nvarchar(255)");
            e.Property(x => x.PhoneNumber).HasColumnName("phone_number").HasColumnType("nvarchar(50)");
            e.Property(x => x.Role).HasColumnName("role").HasColumnType("nvarchar(50)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(20)").HasDefaultValueSql("'ACTIVE'");
            e.Property(x => x.EmailVerified).HasColumnName("email_verified").HasColumnType("bit").HasDefaultValueSql("0").HasSentinel(false);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.LastLoginAt).HasColumnName("last_login_at").HasColumnType("datetimeoffset(6)");
            e.HasIndex(x => new { x.Email }, "uk_users_email").IsUnique();
            e.HasIndex(x => new { x.Email }, "idx_users_email");
            e.HasIndex(x => new { x.Role }, "idx_users_role");
            e.HasIndex(x => new { x.Status }, "idx_users_status");
        });
        b.Entity<RefreshTokensRow>(e =>
        {
            e.ToTable("refresh_tokens");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.UserId).HasColumnName("user_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.TokenHash).HasColumnName("token_hash").HasColumnType("nvarchar(64)");
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.DeviceInformation).HasColumnName("device_information").HasColumnType("nvarchar(255)");
            e.HasIndex(x => new { x.TokenHash }, "uk_refresh_tokens_token_hash").IsUnique();
            e.HasIndex(x => new { x.UserId }, "idx_refresh_tokens_user_id");
            e.HasIndex(x => new { x.TokenHash }, "idx_refresh_tokens_token_hash");
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<AuthenticationAuditRow>(e =>
        {
            e.ToTable("authentication_audit");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint").UseIdentityColumn();
            e.Property(x => x.UserId).HasColumnName("user_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Email).HasColumnName("email").HasColumnType("nvarchar(255)");
            e.Property(x => x.EventType).HasColumnName("event_type").HasColumnType("nvarchar(50)");
            e.Property(x => x.EventTimestamp).HasColumnName("event_timestamp").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.IpAddress).HasColumnName("ip_address").HasColumnType("nvarchar(50)");
            e.Property(x => x.UserAgent).HasColumnName("user_agent").HasColumnType("nvarchar(255)");
            e.Property(x => x.Outcome).HasColumnName("outcome").HasColumnType("nvarchar(20)");
            e.Property(x => x.AdditionalMetadata).HasColumnName("additional_metadata").HasColumnType("nvarchar(500)");
            e.HasIndex(x => new { x.UserId }, "idx_auth_audit_user_id");
            e.HasIndex(x => new { x.EventTimestamp }, "idx_auth_audit_timestamp");
            e.HasIndex(x => new { x.EventType }, "idx_auth_audit_event_type");
        });
        b.Entity<ProjectsRow>(e =>
        {
            e.ToTable("projects");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectCode).HasColumnName("project_code").HasColumnType("nvarchar(50)");
            e.Property(x => x.ProjectName).HasColumnName("project_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.ProjectType).HasColumnName("project_type").HasColumnType("nvarchar(50)");
            e.Property(x => x.ClientName).HasColumnName("client_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.Region).HasColumnName("region").HasColumnType("nvarchar(100)");
            e.Property(x => x.State).HasColumnName("state").HasColumnType("nvarchar(100)");
            e.Property(x => x.District).HasColumnName("district").HasColumnType("nvarchar(100)");
            e.Property(x => x.PrimaryPincode).HasColumnName("primary_pincode").HasColumnType("nvarchar(20)");
            e.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date");
            e.Property(x => x.TargetEndDate).HasColumnName("target_end_date").HasColumnType("date");
            e.Property(x => x.ActualEndDate).HasColumnName("actual_end_date").HasColumnType("date");
            e.Property(x => x.Budget).HasColumnName("budget").HasColumnType("numeric(15, 2)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'PLANNED'");
            e.Property(x => x.ProjectManagerId).HasColumnName("project_manager_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.ToTable(t => t.HasCheckConstraint("chk_project_dates", "target_end_date >= start_date"));
            e.ToTable(t => t.HasCheckConstraint("chk_project_budget", "budget > 0"));
            e.HasIndex(x => new { x.ProjectCode }, "uk_projects_project_code").IsUnique();
            e.HasIndex(x => new { x.ProjectCode }, "idx_projects_code");
            e.HasIndex(x => new { x.Status }, "idx_projects_status");
            e.HasIndex(x => new { x.ProjectManagerId }, "idx_projects_pm");
            e.HasIndex(x => new { x.PrimaryPincode }, "idx_projects_pincode");
            e.HasIndex(x => new { x.Region }, "idx_projects_region");
            e.HasIndex(x => new { x.CreatedBy }, "idx_projects_created_by");
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ProjectManagerId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<ProjectManagerAssignmentsRow>(e =>
        {
            e.ToTable("project_manager_assignments");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ManagerId).HasColumnName("manager_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignedAt).HasColumnName("assigned_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.AssignedBy).HasColumnName("assigned_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.Active).HasColumnName("active").HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
            e.HasIndex(x => new { x.ProjectId }, "idx_pm_assignments_project");
            e.HasIndex(x => new { x.ManagerId }, "idx_pm_assignments_manager");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ManagerId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.AssignedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<VendorsRow>(e =>
        {
            e.ToTable("vendors");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorCode).HasColumnName("vendor_code").HasColumnType("nvarchar(50)");
            e.Property(x => x.CompanyName).HasColumnName("company_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.ContactPerson).HasColumnName("contact_person").HasColumnType("nvarchar(255)");
            e.Property(x => x.Email).HasColumnName("email").HasColumnType("nvarchar(255)");
            e.Property(x => x.PhoneNumber).HasColumnName("phone_number").HasColumnType("nvarchar(50)");
            e.Property(x => x.AlternatePhone).HasColumnName("alternate_phone").HasColumnType("nvarchar(50)");
            e.Property(x => x.AddressLine).HasColumnName("address_line").HasColumnType("nvarchar(255)");
            e.Property(x => x.City).HasColumnName("city").HasColumnType("nvarchar(100)");
            e.Property(x => x.District).HasColumnName("district").HasColumnType("nvarchar(100)");
            e.Property(x => x.State).HasColumnName("state").HasColumnType("nvarchar(100)");
            e.Property(x => x.Pincode).HasColumnName("pincode").HasColumnType("nvarchar(20)");
            e.Property(x => x.GstNumber).HasColumnName("gst_number").HasColumnType("nvarchar(50)");
            e.Property(x => x.RegistrationNumber).HasColumnName("registration_number").HasColumnType("nvarchar(100)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'PENDING_VERIFICATION'");
            e.Property(x => x.UserId).HasColumnName("user_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.VendorCode }, "uk_vendors_vendor_code").IsUnique();
            e.HasIndex(x => new { x.VendorCode }, "idx_vendors_code");
            e.HasIndex(x => new { x.Status }, "idx_vendors_status");
            e.HasIndex(x => new { x.Email }, "idx_vendors_email");
            e.HasIndex(x => new { x.Pincode }, "idx_vendors_pincode");
            e.HasIndex(x => new { x.UserId }, "idx_vendors_user_id");
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<VendorServiceCategoriesRow>(e =>
        {
            e.ToTable("vendor_service_categories");
            e.HasKey(x => new { x.VendorId, x.ServiceCategory });
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ServiceCategory).HasColumnName("service_category").HasColumnType("nvarchar(50)");
            e.HasIndex(x => new { x.ServiceCategory }, "idx_vendor_services_cat");
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<ProjectVendorsRow>(e =>
        {
            e.ToTable("project_vendors");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssociationStatus).HasColumnName("association_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'ACTIVE'");
            e.Property(x => x.AssociatedAt).HasColumnName("associated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.DeactivatedAt).HasColumnName("deactivated_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.AssociatedBy).HasColumnName("associated_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.Notes).HasColumnName("notes").HasColumnType("nvarchar(max)");
            e.HasIndex(x => new { x.ProjectId }, "idx_project_vendors_proj");
            e.HasIndex(x => new { x.VendorId }, "idx_project_vendors_vnd");
            e.HasIndex(x => new { x.AssociationStatus }, "idx_project_vendors_status");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.AssociatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<AuditEventsRow>(e =>
        {
            e.ToTable("audit_events");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ActorId).HasColumnName("actor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.EventType).HasColumnName("event_type").HasColumnType("nvarchar(100)");
            e.Property(x => x.EntityType).HasColumnName("entity_type").HasColumnType("nvarchar(50)");
            e.Property(x => x.EntityId).HasColumnName("entity_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Summary).HasColumnName("summary").HasColumnType("nvarchar(500)");
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.EventCode).HasColumnName("event_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.ActorRole).HasColumnName("actor_role").HasColumnType("nvarchar(32)");
            e.Property(x => x.ActorName).HasColumnName("actor_name").HasColumnType("nvarchar(100)");
            e.Property(x => x.EventCategory).HasColumnName("event_category").HasColumnType("nvarchar(50)");
            e.Property(x => x.Action).HasColumnName("action").HasColumnType("nvarchar(100)");
            e.Property(x => x.EntityReference).HasColumnName("entity_reference").HasColumnType("nvarchar(100)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Outcome).HasColumnName("outcome").HasColumnType("nvarchar(32)").HasDefaultValueSql("'SUCCESS'");
            e.Property(x => x.CorrelationId).HasColumnName("correlation_id").HasColumnType("nvarchar(64)");
            e.Property(x => x.SourceModule).HasColumnName("source_module").HasColumnType("nvarchar(50)");
            e.Property(x => x.BeforeState).HasColumnName("before_state").HasColumnType("nvarchar(max)");
            e.Property(x => x.AfterState).HasColumnName("after_state").HasColumnType("nvarchar(max)");
            e.Property(x => x.EventPayload).HasColumnName("event_payload").HasColumnType("nvarchar(max)");
            e.Property(x => x.PreviousHash).HasColumnName("previous_hash").HasColumnType("nvarchar(64)");
            e.Property(x => x.EventHash).HasColumnName("event_hash").HasColumnType("nvarchar(64)");
            e.Property(x => x.ChainScope).HasColumnName("chain_scope").HasColumnType("nvarchar(100)").HasDefaultValueSql("'GLOBAL'");
            e.Property(x => x.SequenceNumber).HasColumnName("sequence_number").HasColumnType("bigint");
            e.HasIndex(x => new { x.EntityType, x.EntityId }, "idx_audit_events_entity");
            e.HasIndex(x => new { x.ActorId }, "idx_audit_events_actor");
            e.HasIndex(x => new { x.CreatedAt }, "idx_audit_events_created_at");
            e.HasIndex(x => new { x.CreatedAt }, "idx_audit_events_created_desc").IsDescending(true);
            e.HasIndex(x => new { x.EntityType, x.EntityId, x.CreatedAt }, "idx_audit_events_entity_lookup").IsDescending(false, false, true);
            e.HasIndex(x => new { x.EventCode }, "idx_audit_events_code");
            e.HasIndex(x => new { x.EventCategory }, "idx_audit_events_category");
            e.HasIndex(x => new { x.ProjectId }, "idx_audit_events_project");
            e.HasIndex(x => new { x.VendorId }, "idx_audit_events_vendor");
            e.HasIndex(x => new { x.Outcome }, "idx_audit_events_outcome");
            e.HasIndex(x => new { x.ChainScope, x.SequenceNumber }, "idx_audit_events_chain");
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkZonesRow>(e =>
        {
            e.ToTable("work_zones");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ZoneCode).HasColumnName("zone_code").HasColumnType("nvarchar(50)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ZoneName).HasColumnName("zone_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.Pincode).HasColumnName("pincode").HasColumnType("nvarchar(20)");
            e.Property(x => x.Locality).HasColumnName("locality").HasColumnType("nvarchar(150)");
            e.Property(x => x.District).HasColumnName("district").HasColumnType("nvarchar(100)");
            e.Property(x => x.State).HasColumnName("state").HasColumnType("nvarchar(100)");
            e.Property(x => x.CenterLatitude).HasColumnName("center_latitude").HasColumnType("numeric(10, 6)");
            e.Property(x => x.CenterLongitude).HasColumnName("center_longitude").HasColumnType("numeric(10, 6)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'AVAILABLE'");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.GeofenceRadiusMeters).HasColumnName("geofence_radius_meters").HasColumnType("int").HasDefaultValueSql("500");
            e.Property(x => x.BoundaryPolygonJson).HasColumnName("boundary_polygon_json").HasColumnType("nvarchar(max)");
            e.Property(x => x.IsExclusiveLockEnabled).HasColumnName("is_exclusive_lock_enabled").HasColumnType("bit").HasDefaultValueSql("0").HasSentinel(false);
            e.HasIndex(x => new { x.ZoneCode }, "uk_work_zones_zone_code").IsUnique();
            e.HasIndex(x => new { x.ProjectId }, "idx_work_zones_project");
            e.HasIndex(x => new { x.Pincode }, "idx_work_zones_pincode");
            e.HasIndex(x => new { x.ZoneCode }, "idx_work_zones_code");
            e.HasIndex(x => new { x.Status }, "idx_work_zones_status");
            e.HasIndex(x => new { x.Locality }, "idx_work_zones_locality");
            e.HasIndex(x => new { x.IsExclusiveLockEnabled }, "idx_work_zones_exclusive_lock");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkAssignmentsRow>(e =>
        {
            e.ToTable("work_assignments");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignmentCode).HasColumnName("assignment_code").HasColumnType("nvarchar(50)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkZoneId).HasColumnName("work_zone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkType).HasColumnName("work_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.Title).HasColumnName("title").HasColumnType("nvarchar(255)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.PlannedStartDate).HasColumnName("planned_start_date").HasColumnType("date");
            e.Property(x => x.TargetEndDate).HasColumnName("target_end_date").HasColumnType("date");
            e.Property(x => x.ActualStartDate).HasColumnName("actual_start_date").HasColumnType("date");
            e.Property(x => x.ActualEndDate).HasColumnName("actual_end_date").HasColumnType("date");
            e.Property(x => x.Priority).HasColumnName("priority").HasColumnType("nvarchar(32)").HasDefaultValueSql("'MEDIUM'");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'ASSIGNED'");
            e.Property(x => x.Instructions).HasColumnName("instructions").HasColumnType("nvarchar(max)");
            e.Property(x => x.CancellationReason).HasColumnName("cancellation_reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.RejectionReason).HasColumnName("rejection_reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.ReleaseStatus).HasColumnName("release_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'PENDING_RELEASE'");
            e.Property(x => x.ReleasedBy).HasColumnName("released_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReleasedAt).HasColumnName("released_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.ReleaseNotes).HasColumnName("release_notes").HasColumnType("nvarchar(max)");
            e.ToTable(t => t.HasCheckConstraint("chk_assignment_dates", "target_end_date >= planned_start_date"));
            e.HasIndex(x => new { x.AssignmentCode }, "uk_work_assignments_assignment_code").IsUnique();
            e.HasIndex(x => new { x.ProjectId }, "idx_assignments_project");
            e.HasIndex(x => new { x.WorkZoneId }, "idx_assignments_zone");
            e.HasIndex(x => new { x.VendorId }, "idx_assignments_vendor");
            e.HasIndex(x => new { x.AssignmentCode }, "idx_assignments_code");
            e.HasIndex(x => new { x.Status }, "idx_assignments_status");
            e.HasIndex(x => new { x.Priority }, "idx_assignments_priority");
            e.HasIndex(x => new { x.WorkType }, "idx_assignments_work_type");
            e.HasIndex(x => new { x.PlannedStartDate, x.TargetEndDate }, "idx_assignments_dates");
            e.HasIndex(x => new { x.ReleaseStatus }, "idx_assignments_release_status");
            e.HasIndex(x => new { x.ProjectId, x.Status }, "idx_assignments_proj_status");
            e.HasIndex(x => new { x.ProjectId, x.WorkZoneId }, "idx_assignments_proj_zone");
            e.HasIndex(x => new { x.VendorId, x.Status }, "idx_assignments_vend_status");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkZonesRow>().WithMany().HasForeignKey(x => x.WorkZoneId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ReleasedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkTypeDependenciesRow>(e =>
        {
            e.ToTable("work_type_dependencies");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.PredecessorWorkType).HasColumnName("predecessor_work_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.SuccessorWorkType).HasColumnName("successor_work_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.RequiredPredecessorStatus).HasColumnName("required_predecessor_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'COMPLETED'");
            e.Property(x => x.RequiresReleaseApproval).HasColumnName("requires_release_approval").HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
            e.Property(x => x.IsActive).HasColumnName("is_active").HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
            e.Property(x => x.Priority).HasColumnName("priority").HasColumnType("int").HasDefaultValueSql("1");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.SuccessorWorkType }, "idx_wtd_successor");
            e.HasIndex(x => new { x.PredecessorWorkType }, "idx_wtd_predecessor");
            e.HasIndex(x => new { x.ProjectId }, "idx_wtd_project");
            e.HasIndex(x => new { x.IsActive }, "idx_wtd_active");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<WorkEvidenceRow>(e =>
        {
            e.ToTable("work_evidence");
            e.Property(x => x.FileContent).HasColumnName("file_content");
            e.Property(x => x.PreviewContent).HasColumnName("preview_content");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.EvidenceCode).HasColumnName("evidence_code").HasColumnType("nvarchar(50)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkZoneId).HasColumnName("work_zone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.UploadedBy).HasColumnName("uploaded_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.EvidenceCategory).HasColumnName("evidence_category").HasColumnType("nvarchar(64)");
            e.Property(x => x.OriginalFileName).HasColumnName("original_file_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.StorageKey).HasColumnName("storage_key").HasColumnType("nvarchar(500)");
            e.Property(x => x.PreviewStorageKey).HasColumnName("preview_storage_key").HasColumnType("nvarchar(500)");
            e.Property(x => x.StorageProvider).HasColumnName("storage_provider").HasColumnType("nvarchar(32)").HasDefaultValueSql("'SQL_SERVER'");
            e.Property(x => x.MimeType).HasColumnName("mime_type").HasColumnType("nvarchar(100)");
            e.Property(x => x.FileSize).HasColumnName("file_size").HasColumnType("bigint");
            e.Property(x => x.ChecksumSha256).HasColumnName("checksum_sha256").HasColumnType("nvarchar(64)");
            e.Property(x => x.ImageWidth).HasColumnName("image_width").HasColumnType("int");
            e.Property(x => x.ImageHeight).HasColumnName("image_height").HasColumnType("int");
            e.Property(x => x.CaptureTimestamp).HasColumnName("capture_timestamp").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.UploadedAt).HasColumnName("uploaded_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.Latitude).HasColumnName("latitude").HasColumnType("numeric(10, 6)");
            e.Property(x => x.Longitude).HasColumnName("longitude").HasColumnType("numeric(10, 6)");
            e.Property(x => x.MetadataJson).HasColumnName("metadata_json").HasColumnType("nvarchar(max)");
            e.Property(x => x.ProcessingStatus).HasColumnName("processing_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'UPLOADED'");
            e.Property(x => x.ReviewStatus).HasColumnName("review_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'NOT_REVIEWED'");
            e.Property(x => x.ReviewNotes).HasColumnName("review_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.ReviewedBy).HasColumnName("reviewed_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewedAt).HasColumnName("reviewed_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasColumnType("bit").HasDefaultValueSql("0").HasSentinel(false);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.GpsAccuracyMeters).HasColumnName("gps_accuracy_meters").HasColumnType("numeric(8, 2)");
            e.Property(x => x.ServerReceiptTimestamp).HasColumnName("server_receipt_timestamp").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.GeofenceStatus).HasColumnName("geofence_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'UNVERIFIED_NO_GPS'");
            e.Property(x => x.DistanceFromZoneCenterMeters).HasColumnName("distance_from_zone_center_meters").HasColumnType("numeric(10, 2)");
            e.Property(x => x.PerceptualHash).HasColumnName("perceptual_hash").HasColumnType("nvarchar(64)");
            e.Property(x => x.DuplicateStatus).HasColumnName("duplicate_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'UNIQUE'");
            e.Property(x => x.DuplicateOfEvidenceId).HasColumnName("duplicate_of_evidence_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DeviceOrientationJson).HasColumnName("device_orientation_json").HasColumnType("nvarchar(max)");
            e.Property(x => x.DeviceIntegrityStatus).HasColumnName("device_integrity_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'WEB_UNATTESTED'");
            e.HasIndex(x => new { x.EvidenceCode }, "uk_work_evidence_evidence_code").IsUnique();
            e.HasIndex(x => new { x.AssignmentId }, "idx_evidence_assignment");
            e.HasIndex(x => new { x.ProjectId }, "idx_evidence_project");
            e.HasIndex(x => new { x.WorkZoneId }, "idx_evidence_work_zone");
            e.HasIndex(x => new { x.VendorId }, "idx_evidence_vendor");
            e.HasIndex(x => new { x.UploadedBy }, "idx_evidence_uploader");
            e.HasIndex(x => new { x.EvidenceCategory }, "idx_evidence_category");
            e.HasIndex(x => new { x.EvidenceCode }, "idx_evidence_code");
            e.HasIndex(x => new { x.UploadedAt }, "idx_evidence_uploaded_at");
            e.HasIndex(x => new { x.ProcessingStatus }, "idx_evidence_processing_status");
            e.HasIndex(x => new { x.ReviewStatus }, "idx_evidence_review_status");
            e.HasIndex(x => new { x.IsDeleted }, "idx_evidence_is_deleted");
            e.HasIndex(x => new { x.GeofenceStatus }, "idx_evidence_geofence_status");
            e.HasIndex(x => new { x.PerceptualHash }, "idx_evidence_perceptual_hash");
            e.HasIndex(x => new { x.DuplicateStatus }, "idx_evidence_duplicate_status");
            e.HasIndex(x => new { x.DeviceIntegrityStatus }, "idx_evidence_device_integrity");
            e.HasIndex(x => new { x.ServerReceiptTimestamp }, "idx_evidence_server_receipt");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkZonesRow>().WithMany().HasForeignKey(x => x.WorkZoneId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.UploadedBy).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ReviewedBy).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkEvidenceRow>().WithMany().HasForeignKey(x => x.DuplicateOfEvidenceId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<AiInferencesRow>(e =>
        {
            e.ToTable("ai_inferences");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.InferenceCode).HasColumnName("inference_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.EvidenceId).HasColumnName("evidence_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ModelId).HasColumnName("model_id").HasColumnType("nvarchar(64)");
            e.Property(x => x.ModelVersion).HasColumnName("model_version").HasColumnType("nvarchar(32)");
            e.Property(x => x.InferenceType).HasColumnName("inference_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.ProcessingStatus).HasColumnName("processing_status").HasColumnType("nvarchar(32)");
            e.Property(x => x.StartedAt).HasColumnName("started_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.ProcessingDurationMs).HasColumnName("processing_duration_ms").HasColumnType("bigint");
            e.Property(x => x.ErrorCode).HasColumnName("error_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.ErrorMessage).HasColumnName("error_message").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.InferenceCode }, "uk_ai_inferences_inference_code").IsUnique();
            e.HasIndex(x => new { x.EvidenceId }, "idx_ai_inferences_evidence_id");
            e.HasIndex(x => new { x.AssignmentId }, "idx_ai_inferences_assignment_id");
            e.HasIndex(x => new { x.ProjectId }, "idx_ai_inferences_project_id");
            e.HasIndex(x => new { x.ProcessingStatus }, "idx_ai_inferences_status");
            e.HasOne<WorkEvidenceRow>().WithMany().HasForeignKey(x => x.EvidenceId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<AiDetectionsRow>(e =>
        {
            e.ToTable("ai_detections");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.InferenceId).HasColumnName("inference_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ClassId).HasColumnName("class_id").HasColumnType("nvarchar(64)");
            e.Property(x => x.ClassLabel).HasColumnName("class_label").HasColumnType("nvarchar(128)");
            e.Property(x => x.Confidence).HasColumnName("confidence").HasColumnType("float");
            e.Property(x => x.BoundingBoxJson).HasColumnName("bounding_box_json").HasColumnType("nvarchar(max)");
            e.Property(x => x.SegmentationReference).HasColumnName("segmentation_reference").HasColumnType("nvarchar(256)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.InferenceId }, "idx_ai_detections_inference_id");
            e.HasIndex(x => new { x.ClassId }, "idx_ai_detections_class_id");
            e.HasOne<AiInferencesRow>().WithMany().HasForeignKey(x => x.InferenceId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<AiImageQualityRow>(e =>
        {
            e.ToTable("ai_image_quality");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.InferenceId).HasColumnName("inference_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ResolutionWidth).HasColumnName("resolution_width").HasColumnType("int");
            e.Property(x => x.ResolutionHeight).HasColumnName("resolution_height").HasColumnType("int");
            e.Property(x => x.BlurScore).HasColumnName("blur_score").HasColumnType("float");
            e.Property(x => x.BrightnessScore).HasColumnName("brightness_score").HasColumnType("float");
            e.Property(x => x.ContrastScore).HasColumnName("contrast_score").HasColumnType("float");
            e.Property(x => x.QualityStatus).HasColumnName("quality_status").HasColumnType("nvarchar(64)");
            e.Property(x => x.WarningsJson).HasColumnName("warnings_json").HasColumnType("nvarchar(max)");
            e.HasIndex(x => new { x.InferenceId }, "idx_ai_quality_inference_id");
            e.HasOne<AiInferencesRow>().WithMany().HasForeignKey(x => x.InferenceId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<QualityInspectionTemplatesRow>(e =>
        {
            e.ToTable("quality_inspection_templates");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.TemplateCode).HasColumnName("template_code").HasColumnType("nvarchar(50)");
            e.Property(x => x.WorkType).HasColumnName("work_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.Name).HasColumnName("name").HasColumnType("nvarchar(200)");
            e.Property(x => x.Version).HasColumnName("version").HasColumnType("nvarchar(32)").HasDefaultValueSql("'1.0.0'");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.IsActive).HasColumnName("is_active").HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.ContractReference).HasColumnName("contract_reference").HasColumnType("nvarchar(128)");
            e.Property(x => x.EffectiveStartDate).HasColumnName("effective_start_date").HasColumnType("date");
            e.Property(x => x.EffectiveEndDate).HasColumnName("effective_end_date").HasColumnType("date");
            e.Property(x => x.PassingScoreThreshold).HasColumnName("passing_score_threshold").HasColumnType("numeric(5, 2)").HasDefaultValueSql("85.00");
            e.HasIndex(x => new { x.TemplateCode }, "uk_quality_inspection_templates_template_code").IsUnique();
            e.HasIndex(x => new { x.WorkType }, "idx_qit_work_type");
        });
        b.Entity<QualityInspectionCriteriaRow>(e =>
        {
            e.ToTable("quality_inspection_criteria");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.TemplateId).HasColumnName("template_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.CriterionCode).HasColumnName("criterion_code").HasColumnType("nvarchar(50)");
            e.Property(x => x.Name).HasColumnName("name").HasColumnType("nvarchar(200)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.Category).HasColumnName("category").HasColumnType("nvarchar(64)");
            e.Property(x => x.IsMandatory).HasColumnName("is_mandatory").HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
            e.Property(x => x.Severity).HasColumnName("severity").HasColumnType("nvarchar(32)").HasDefaultValueSql("'HIGH'");
            e.Property(x => x.TargetDetectionClass).HasColumnName("target_detection_class").HasColumnType("nvarchar(64)");
            e.Property(x => x.EvaluationRuleJson).HasColumnName("evaluation_rule_json").HasColumnType("nvarchar(max)");
            e.Property(x => x.OrderIndex).HasColumnName("order_index").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.TemplateId, x.CriterionCode }, "uk_criteria_template_code").IsUnique();
            e.HasIndex(x => new { x.TemplateId }, "idx_qic_template");
            e.HasIndex(x => new { x.Category }, "idx_qic_category");
            e.HasOne<QualityInspectionTemplatesRow>().WithMany().HasForeignKey(x => x.TemplateId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<QualityAssessmentsRow>(e =>
        {
            e.ToTable("quality_assessments");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssessmentCode).HasColumnName("assessment_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.TemplateId).HasColumnName("template_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.TemplateVersion).HasColumnName("template_version").HasColumnType("nvarchar(32)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(64)");
            e.Property(x => x.EvidenceCompletenessScore).HasColumnName("evidence_completeness_score").HasColumnType("float").HasDefaultValueSql("0.0");
            e.Property(x => x.TotalCriteriaEvaluated).HasColumnName("total_criteria_evaluated").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.PassedCriteriaCount).HasColumnName("passed_criteria_count").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.FlaggedCriteriaCount).HasColumnName("flagged_criteria_count").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.FailedCriteriaCount).HasColumnName("failed_criteria_count").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.FindingsCount).HasColumnName("findings_count").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.PredecessorAssessmentId).HasColumnName("predecessor_assessment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.RevisionNumber).HasColumnName("revision_number").HasColumnType("int").HasDefaultValueSql("1");
            e.Property(x => x.EvaluationSummary).HasColumnName("evaluation_summary").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.AssessmentCode }, "uk_quality_assessments_assessment_code").IsUnique();
            e.HasIndex(x => new { x.AssignmentId }, "idx_qa_assignment");
            e.HasIndex(x => new { x.Status }, "idx_qa_status");
            e.HasIndex(x => new { x.PredecessorAssessmentId }, "idx_qa_predecessor");
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<QualityInspectionTemplatesRow>().WithMany().HasForeignKey(x => x.TemplateId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<QualityAssessmentsRow>().WithMany().HasForeignKey(x => x.PredecessorAssessmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<QualityAssessmentFindingsRow>(e =>
        {
            e.ToTable("quality_assessment_findings");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssessmentId).HasColumnName("assessment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.CriterionId).HasColumnName("criterion_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.CriterionCode).HasColumnName("criterion_code").HasColumnType("nvarchar(50)");
            e.Property(x => x.CriterionName).HasColumnName("criterion_name").HasColumnType("nvarchar(200)");
            e.Property(x => x.Severity).HasColumnName("severity").HasColumnType("nvarchar(32)");
            e.Property(x => x.Outcome).HasColumnName("outcome").HasColumnType("nvarchar(64)");
            e.Property(x => x.Title).HasColumnName("title").HasColumnType("nvarchar(255)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.EvidenceId).HasColumnName("evidence_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DetectionId).HasColumnName("detection_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.TechnicalNotes).HasColumnName("technical_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.SuggestedAction).HasColumnName("suggested_action").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.AssessmentId }, "idx_qaf_assessment");
            e.HasIndex(x => new { x.Outcome }, "idx_qaf_outcome");
            e.HasIndex(x => new { x.EvidenceId }, "idx_qaf_evidence");
            e.HasOne<QualityAssessmentsRow>().WithMany().HasForeignKey(x => x.AssessmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<QualityInspectionCriteriaRow>().WithMany().HasForeignKey(x => x.CriterionId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkEvidenceRow>().WithMany().HasForeignKey(x => x.EvidenceId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<HumanInspectionReviewsRow>(e =>
        {
            e.ToTable("human_inspection_reviews");
            e.Property(x => x.ChecklistJson).HasColumnName("checklist_json");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewCode).HasColumnName("review_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.AssessmentId).HasColumnName("assessment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewerId).HasColumnName("reviewer_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewStatus).HasColumnName("review_status").HasColumnType("nvarchar(64)").HasDefaultValueSql("'PENDING'");
            e.Property(x => x.Priority).HasColumnName("priority").HasColumnType("nvarchar(32)").HasDefaultValueSql("'MEDIUM'");
            e.Property(x => x.AssignedAt).HasColumnName("assigned_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.StartedAt).HasColumnName("started_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.ReviewCode }, "uk_human_inspection_reviews_review_code").IsUnique();
            e.HasIndex(x => new { x.AssessmentId }, "idx_hir_assessment");
            e.HasIndex(x => new { x.AssignmentId }, "idx_hir_assignment");
            e.HasIndex(x => new { x.ReviewerId }, "idx_hir_reviewer");
            e.HasIndex(x => new { x.ReviewStatus }, "idx_hir_status");
            e.HasIndex(x => new { x.Priority }, "idx_hir_priority");
            e.HasOne<QualityAssessmentsRow>().WithMany().HasForeignKey(x => x.AssessmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<HumanInspectionDecisionsRow>(e =>
        {
            e.ToTable("human_inspection_decisions");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewId).HasColumnName("review_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssessmentId).HasColumnName("assessment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DecisionType).HasColumnName("decision_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.ReviewerId).HasColumnName("reviewer_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewerRole).HasColumnName("reviewer_role").HasColumnType("nvarchar(64)");
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.Comments).HasColumnName("comments").HasColumnType("nvarchar(max)");
            e.Property(x => x.PreviousDecisionId).HasColumnName("previous_decision_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DecidedAt).HasColumnName("decided_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.ReviewId }, "idx_hid_review");
            e.HasIndex(x => new { x.AssessmentId }, "idx_hid_assessment");
            e.HasIndex(x => new { x.AssignmentId }, "idx_hid_assignment");
            e.HasIndex(x => new { x.DecisionType }, "idx_hid_type");
            e.HasOne<HumanInspectionReviewsRow>().WithMany().HasForeignKey(x => x.ReviewId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<QualityAssessmentsRow>().WithMany().HasForeignKey(x => x.AssessmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<HumanInspectionDecisionsRow>().WithMany().HasForeignKey(x => x.PreviousDecisionId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<PhysicalMeasurementsRow>(e =>
        {
            e.ToTable("physical_measurements");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.MeasurementCode).HasColumnName("measurement_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.AssessmentId).HasColumnName("assessment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.FindingId).HasColumnName("finding_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.MeasurementType).HasColumnName("measurement_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.MeasuredValue).HasColumnName("measured_value").HasColumnType("float");
            e.Property(x => x.Unit).HasColumnName("unit").HasColumnType("nvarchar(32)");
            e.Property(x => x.MeasurementMethod).HasColumnName("measurement_method").HasColumnType("nvarchar(128)");
            e.Property(x => x.InstrumentReference).HasColumnName("instrument_reference").HasColumnType("nvarchar(128)");
            e.Property(x => x.CalibrationReference).HasColumnName("calibration_reference").HasColumnType("nvarchar(128)");
            e.Property(x => x.InspectorId).HasColumnName("inspector_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.SpecificationReference).HasColumnName("specification_reference").HasColumnType("nvarchar(255)");
            e.Property(x => x.SpecificationVersion).HasColumnName("specification_version").HasColumnType("nvarchar(64)");
            e.Property(x => x.MinAcceptableValue).HasColumnName("min_acceptable_value").HasColumnType("float");
            e.Property(x => x.MaxAcceptableValue).HasColumnName("max_acceptable_value").HasColumnType("float");
            e.Property(x => x.VerificationStatus).HasColumnName("verification_status").HasColumnType("nvarchar(64)").HasDefaultValueSql("'PENDING'");
            e.Property(x => x.Remarks).HasColumnName("remarks").HasColumnType("nvarchar(max)");
            e.Property(x => x.MeasuredAt).HasColumnName("measured_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.MeasurementCode }, "uk_physical_measurements_measurement_code").IsUnique();
            e.HasIndex(x => new { x.AssessmentId }, "idx_pm_assessment");
            e.HasIndex(x => new { x.FindingId }, "idx_pm_finding");
            e.HasIndex(x => new { x.VerificationStatus }, "idx_pm_status");
            e.HasOne<QualityAssessmentsRow>().WithMany().HasForeignKey(x => x.AssessmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<QualityAssessmentFindingsRow>().WithMany().HasForeignKey(x => x.FindingId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.InspectorId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<CorrectiveActionsRow>(e =>
        {
            e.ToTable("corrective_actions");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ActionCode).HasColumnName("action_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.AssessmentId).HasColumnName("assessment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.FindingId).HasColumnName("finding_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignedInspectorId).HasColumnName("assigned_inspector_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ActionType).HasColumnName("action_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.Priority).HasColumnName("priority").HasColumnType("nvarchar(32)").HasDefaultValueSql("'MEDIUM'");
            e.Property(x => x.Severity).HasColumnName("severity").HasColumnType("nvarchar(32)").HasDefaultValueSql("'HIGH'");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(64)").HasDefaultValueSql("'OPEN'");
            e.Property(x => x.DueAt).HasColumnName("due_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.SubmittedAt).HasColumnName("submitted_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.VerifiedAt).HasColumnName("verified_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.ClosedAt).HasColumnName("closed_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.VendorNotes).HasColumnName("vendor_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.ReviewerRemarks).HasColumnName("reviewer_remarks").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.ActionCode }, "uk_corrective_actions_action_code").IsUnique();
            e.HasIndex(x => new { x.AssessmentId }, "idx_ca_assessment");
            e.HasIndex(x => new { x.AssignmentId }, "idx_ca_assignment");
            e.HasIndex(x => new { x.VendorId }, "idx_ca_vendor");
            e.HasIndex(x => new { x.Status }, "idx_ca_status");
            e.HasIndex(x => new { x.AssignedInspectorId }, "idx_ca_inspector");
            e.HasOne<QualityAssessmentsRow>().WithMany().HasForeignKey(x => x.AssessmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<QualityAssessmentFindingsRow>().WithMany().HasForeignKey(x => x.FindingId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.AssignedInspectorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<CorrectiveActionEvidenceRow>(e =>
        {
            e.ToTable("corrective_action_evidence");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.CorrectiveActionId).HasColumnName("corrective_action_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.EvidenceId).HasColumnName("evidence_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.SubmittedBy).HasColumnName("submitted_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.SubmissionType).HasColumnName("submission_type").HasColumnType("nvarchar(64)").HasDefaultValueSql("'REWORK_COMPLETION'");
            e.Property(x => x.SubmittedAt).HasColumnName("submitted_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.Remarks).HasColumnName("remarks").HasColumnType("nvarchar(max)");
            e.HasIndex(x => new { x.CorrectiveActionId }, "idx_cae_action");
            e.HasIndex(x => new { x.EvidenceId }, "idx_cae_evidence");
            e.HasOne<CorrectiveActionsRow>().WithMany().HasForeignKey(x => x.CorrectiveActionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<WorkEvidenceRow>().WithMany().HasForeignKey(x => x.EvidenceId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.SubmittedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<InspectionEscalationsRow>(e =>
        {
            e.ToTable("inspection_escalations");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssessmentId).HasColumnName("assessment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewId).HasColumnName("review_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.EscalationReason).HasColumnName("escalation_reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.Severity).HasColumnName("severity").HasColumnType("nvarchar(32)").HasDefaultValueSql("'HIGH'");
            e.Property(x => x.EscalatedBy).HasColumnName("escalated_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignedRole).HasColumnName("assigned_role").HasColumnType("nvarchar(64)");
            e.Property(x => x.AssignedReviewerId).HasColumnName("assigned_reviewer_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'OPEN'");
            e.Property(x => x.ResolutionNotes).HasColumnName("resolution_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.ResolvedAt).HasColumnName("resolved_at").HasColumnType("datetimeoffset(6)");
            e.HasIndex(x => new { x.AssessmentId }, "idx_ie_assessment");
            e.HasIndex(x => new { x.ReviewId }, "idx_ie_review");
            e.HasIndex(x => new { x.Status }, "idx_ie_status");
            e.HasOne<QualityAssessmentsRow>().WithMany().HasForeignKey(x => x.AssessmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<HumanInspectionReviewsRow>().WithMany().HasForeignKey(x => x.ReviewId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.EscalatedBy).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.AssignedReviewerId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<VendorAgreementsRow>(e =>
        {
            e.ToTable("vendor_agreements");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AgreementCode).HasColumnName("agreement_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ContractReference).HasColumnName("contract_reference").HasColumnType("nvarchar(128)");
            e.Property(x => x.ContractValue).HasColumnName("contract_value").HasColumnType("numeric(15, 2)");
            e.Property(x => x.Currency).HasColumnName("currency").HasColumnType("nvarchar(10)").HasDefaultValueSql("'USD'");
            e.Property(x => x.PaymentTerms).HasColumnName("payment_terms").HasColumnType("nvarchar(max)");
            e.Property(x => x.RetentionPercentage).HasColumnName("retention_percentage").HasColumnType("numeric(5, 2)").HasDefaultValueSql("0.00");
            e.Property(x => x.TaxPercentage).HasColumnName("tax_percentage").HasColumnType("numeric(5, 2)").HasDefaultValueSql("0.00");
            e.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date");
            e.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'ACTIVE'");
            e.Property(x => x.CurrentVersion).HasColumnName("current_version").HasColumnType("int").HasDefaultValueSql("1");
            e.Property(x => x.SupportingDocumentUrl).HasColumnName("supporting_document_url").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.AgreementCode }, "uk_vendor_agreements_agreement_code").IsUnique();
            e.HasIndex(x => new { x.ProjectId }, "idx_va_project");
            e.HasIndex(x => new { x.VendorId }, "idx_va_vendor");
            e.HasIndex(x => new { x.Status }, "idx_va_status");
            e.HasIndex(x => new { x.AgreementCode }, "idx_va_code");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<VendorAgreementVersionsRow>(e =>
        {
            e.ToTable("vendor_agreement_versions");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AgreementId).HasColumnName("agreement_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VersionNumber).HasColumnName("version_number").HasColumnType("int");
            e.Property(x => x.ContractValue).HasColumnName("contract_value").HasColumnType("numeric(15, 2)");
            e.Property(x => x.Currency).HasColumnName("currency").HasColumnType("nvarchar(10)");
            e.Property(x => x.PaymentTerms).HasColumnName("payment_terms").HasColumnType("nvarchar(max)");
            e.Property(x => x.RetentionPercentage).HasColumnName("retention_percentage").HasColumnType("numeric(5, 2)").HasDefaultValueSql("0.00");
            e.Property(x => x.TaxPercentage).HasColumnName("tax_percentage").HasColumnType("numeric(5, 2)").HasDefaultValueSql("0.00");
            e.Property(x => x.CommercialTermsSnapshot).HasColumnName("commercial_terms_snapshot").HasColumnType("nvarchar(max)");
            e.Property(x => x.ChangeReason).HasColumnName("change_reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.ChangedBy).HasColumnName("changed_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.ApprovedBy).HasColumnName("approved_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.AgreementId }, "idx_vav_agreement");
            e.HasIndex(x => new { x.AgreementId, x.VersionNumber }, "idx_vav_version");
            e.HasOne<VendorAgreementsRow>().WithMany().HasForeignKey(x => x.AgreementId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ChangedBy).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ApprovedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<ProjectMilestonesRow>(e =>
        {
            e.ToTable("project_milestones");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.MilestoneCode).HasColumnName("milestone_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AgreementId).HasColumnName("agreement_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Name).HasColumnName("name").HasColumnType("nvarchar(128)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.SequenceNumber).HasColumnName("sequence_number").HasColumnType("int").HasDefaultValueSql("1");
            e.Property(x => x.MilestoneType).HasColumnName("milestone_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.MilestoneValue).HasColumnName("milestone_value").HasColumnType("numeric(15, 2)");
            e.Property(x => x.Currency).HasColumnName("currency").HasColumnType("nvarchar(10)").HasDefaultValueSql("'USD'");
            e.Property(x => x.PercentageOfContract).HasColumnName("percentage_of_contract").HasColumnType("numeric(5, 2)");
            e.Property(x => x.PlannedStartDate).HasColumnName("planned_start_date").HasColumnType("date");
            e.Property(x => x.PlannedEndDate).HasColumnName("planned_end_date").HasColumnType("date");
            e.Property(x => x.ActualCompletionDate).HasColumnName("actual_completion_date").HasColumnType("date");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(64)").HasDefaultValueSql("'DRAFT'");
            e.Property(x => x.PaymentPolicy).HasColumnName("payment_policy").HasColumnType("nvarchar(64)").HasDefaultValueSql("'SINGLE_PAYMENT'");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.ApprovedBy).HasColumnName("approved_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.MilestoneCode }, "uk_project_milestones_milestone_code").IsUnique();
            e.HasIndex(x => new { x.ProjectId }, "idx_pm_project");
            e.HasIndex(x => new { x.AgreementId }, "idx_pm_agreement");
            e.HasIndex(x => new { x.VendorId }, "idx_pm_vendor");
            e.HasIndex(x => new { x.Status }, "idx_pm_status");
            e.HasIndex(x => new { x.MilestoneCode }, "idx_pm_code");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<VendorAgreementsRow>().WithMany().HasForeignKey(x => x.AgreementId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ApprovedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<MilestoneWorkAssignmentsRow>(e =>
        {
            e.ToTable("milestone_work_assignments");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.MilestoneId).HasColumnName("milestone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.MilestoneId, x.AssignmentId }, "uk_milestone_assignment").IsUnique();
            e.HasIndex(x => new { x.MilestoneId }, "idx_mwa_milestone");
            e.HasIndex(x => new { x.AssignmentId }, "idx_mwa_assignment");
            e.HasOne<ProjectMilestonesRow>().WithMany().HasForeignKey(x => x.MilestoneId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<MilestoneVerificationsRow>(e =>
        {
            e.ToTable("milestone_verifications");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.MilestoneId).HasColumnName("milestone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VerificationStatus).HasColumnName("verification_status").HasColumnType("nvarchar(64)");
            e.Property(x => x.EligibilityResult).HasColumnName("eligibility_result").HasColumnType("bit");
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.BlockingConditions).HasColumnName("blocking_conditions").HasColumnType("nvarchar(max)");
            e.Property(x => x.VerifiedBy).HasColumnName("verified_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.VerifiedAt).HasColumnName("verified_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.MilestoneId }, "idx_mv_milestone");
            e.HasIndex(x => new { x.VerificationStatus }, "idx_mv_status");
            e.HasOne<ProjectMilestonesRow>().WithMany().HasForeignKey(x => x.MilestoneId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.VerifiedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<VendorPaymentRequestsRow>(e =>
        {
            e.ToTable("vendor_payment_requests");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.PaymentRequestCode).HasColumnName("payment_request_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AgreementId).HasColumnName("agreement_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.MilestoneId).HasColumnName("milestone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.InvoiceNumber).HasColumnName("invoice_number").HasColumnType("nvarchar(128)");
            e.Property(x => x.InvoiceDate).HasColumnName("invoice_date").HasColumnType("date");
            e.Property(x => x.RequestedAmount).HasColumnName("requested_amount").HasColumnType("numeric(15, 2)");
            e.Property(x => x.Currency).HasColumnName("currency").HasColumnType("nvarchar(10)").HasDefaultValueSql("'USD'");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.SupportingDocumentUrl).HasColumnName("supporting_document_url").HasColumnType("nvarchar(max)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(64)").HasDefaultValueSql("'SUBMITTED'");
            e.Property(x => x.SubmittedAt).HasColumnName("submitted_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.FinanceReviewerId).HasColumnName("finance_reviewer_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DecisionReason).HasColumnName("decision_reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.PaymentRequestCode }, "uk_vendor_payment_requests_payment_request_code").IsUnique();
            e.HasIndex(x => new { x.ProjectId, x.VendorId, x.InvoiceNumber }, "uk_vpr_invoice").IsUnique();
            e.HasIndex(x => new { x.ProjectId }, "idx_vpr_project");
            e.HasIndex(x => new { x.VendorId }, "idx_vpr_vendor");
            e.HasIndex(x => new { x.MilestoneId }, "idx_vpr_milestone");
            e.HasIndex(x => new { x.Status }, "idx_vpr_status");
            e.HasIndex(x => new { x.PaymentRequestCode }, "idx_vpr_code");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<VendorAgreementsRow>().WithMany().HasForeignKey(x => x.AgreementId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<ProjectMilestonesRow>().WithMany().HasForeignKey(x => x.MilestoneId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.FinanceReviewerId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<PaymentRequestDocumentsRow>(e =>
        {
            e.ToTable("payment_request_documents");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.PaymentRequestId).HasColumnName("payment_request_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DocumentName).HasColumnName("document_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.EvidenceOrDocumentReference).HasColumnName("evidence_or_document_reference").HasColumnType("nvarchar(max)");
            e.Property(x => x.DocumentType).HasColumnName("document_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.UploadedBy).HasColumnName("uploaded_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.UploadedAt).HasColumnName("uploaded_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.PaymentRequestId }, "idx_prd_request");
            e.HasOne<VendorPaymentRequestsRow>().WithMany().HasForeignKey(x => x.PaymentRequestId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.UploadedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<InvoiceVerificationsRow>(e =>
        {
            e.ToTable("invoice_verifications");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.PaymentRequestId).HasColumnName("payment_request_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VerifiedBy).HasColumnName("verified_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.VerificationStatus).HasColumnName("verification_status").HasColumnType("nvarchar(64)");
            e.Property(x => x.VerificationReason).HasColumnName("verification_reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.VerifiedAt).HasColumnName("verified_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.PaymentRequestId }, "idx_iv_request");
            e.HasOne<VendorPaymentRequestsRow>().WithMany().HasForeignKey(x => x.PaymentRequestId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.VerifiedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<FinancialApprovalDecisionsRow>(e =>
        {
            e.ToTable("financial_approval_decisions");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.PaymentRequestId).HasColumnName("payment_request_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewerId).HasColumnName("reviewer_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewerRole).HasColumnName("reviewer_role").HasColumnType("nvarchar(64)");
            e.Property(x => x.DecisionType).HasColumnName("decision_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.Comments).HasColumnName("comments").HasColumnType("nvarchar(max)");
            e.Property(x => x.ApprovedAmount).HasColumnName("approved_amount").HasColumnType("numeric(15, 2)");
            e.Property(x => x.PreviousDecisionId).HasColumnName("previous_decision_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DecidedAt).HasColumnName("decided_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.PaymentRequestId }, "idx_fad_request");
            e.HasIndex(x => new { x.ReviewerId }, "idx_fad_reviewer");
            e.HasIndex(x => new { x.DecisionType }, "idx_fad_type");
            e.HasOne<VendorPaymentRequestsRow>().WithMany().HasForeignKey(x => x.PaymentRequestId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<FinancialApprovalDecisionsRow>().WithMany().HasForeignKey(x => x.PreviousDecisionId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<PaymentAuthorizationsRow>(e =>
        {
            e.ToTable("payment_authorizations");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.PaymentCode).HasColumnName("payment_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.PaymentRequestId).HasColumnName("payment_request_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.MilestoneId).HasColumnName("milestone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AuthorizedAmount).HasColumnName("authorized_amount").HasColumnType("numeric(15, 2)");
            e.Property(x => x.Currency).HasColumnName("currency").HasColumnType("nvarchar(10)").HasDefaultValueSql("'USD'");
            e.Property(x => x.AuthorizationReference).HasColumnName("authorization_reference").HasColumnType("nvarchar(128)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(64)").HasDefaultValueSql("'AUTHORIZED'");
            e.Property(x => x.SimulationDisclaimer).HasColumnName("simulation_disclaimer").HasColumnType("nvarchar(255)").HasDefaultValueSql("'SIMULATED PAYMENT — NO REAL FUNDS TRANSFERRED'");
            e.Property(x => x.AuthorizedBy).HasColumnName("authorized_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.AuthorizedAt).HasColumnName("authorized_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.SettledAt).HasColumnName("settled_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.FailureReason).HasColumnName("failure_reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.IdempotencyKey).HasColumnName("idempotency_key").HasColumnType("nvarchar(128)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.PaymentCode }, "uk_payment_authorizations_payment_code").IsUnique();
            e.HasIndex(x => new { x.AuthorizationReference }, "uk_payment_authorizations_authorization_reference").IsUnique();
            e.HasIndex(x => new { x.IdempotencyKey }, "uk_payment_authorizations_idempotency_key").IsUnique();
            e.HasIndex(x => new { x.PaymentRequestId }, "idx_pa_request");
            e.HasIndex(x => new { x.MilestoneId }, "idx_pa_milestone");
            e.HasIndex(x => new { x.VendorId }, "idx_pa_vendor");
            e.HasIndex(x => new { x.Status }, "idx_pa_status");
            e.HasIndex(x => new { x.PaymentCode }, "idx_pa_code");
            e.HasOne<VendorPaymentRequestsRow>().WithMany().HasForeignKey(x => x.PaymentRequestId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<ProjectMilestonesRow>().WithMany().HasForeignKey(x => x.MilestoneId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.AuthorizedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<FinancialTransactionsRow>(e =>
        {
            e.ToTable("financial_transactions");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.PaymentAuthorizationId).HasColumnName("payment_authorization_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.TransactionType).HasColumnName("transaction_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.Amount).HasColumnName("amount").HasColumnType("numeric(15, 2)");
            e.Property(x => x.Currency).HasColumnName("currency").HasColumnType("nvarchar(10)").HasDefaultValueSql("'USD'");
            e.Property(x => x.TransactionReference).HasColumnName("transaction_reference").HasColumnType("nvarchar(128)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(64)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.SimulationMode).HasColumnName("simulation_mode").HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.TransactionReference }, "uk_financial_transactions_transaction_reference").IsUnique();
            e.HasIndex(x => new { x.PaymentAuthorizationId }, "idx_ft_auth");
            e.HasIndex(x => new { x.TransactionType }, "idx_ft_type");
            e.HasOne<PaymentAuthorizationsRow>().WithMany().HasForeignKey(x => x.PaymentAuthorizationId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<AuditChainHeadsRow>(e =>
        {
            e.ToTable("audit_chain_heads");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ChainScope).HasColumnName("chain_scope").HasColumnType("nvarchar(100)");
            e.Property(x => x.LastSequence).HasColumnName("last_sequence").HasColumnType("bigint").HasDefaultValueSql("0");
            e.Property(x => x.LastEventHash).HasColumnName("last_event_hash").HasColumnType("nvarchar(64)");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.ChainScope }, "uk_audit_chain_heads_chain_scope").IsUnique();
        });
        b.Entity<VendorScoringConfigurationsRow>(e =>
        {
            e.ToTable("vendor_scoring_configurations");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ConfigurationName).HasColumnName("configuration_name").HasColumnType("nvarchar(100)");
            e.Property(x => x.Version).HasColumnName("version").HasColumnType("int");
            e.Property(x => x.QualityWeight).HasColumnName("quality_weight").HasColumnType("decimal(5, 2)").HasDefaultValueSql("30.00");
            e.Property(x => x.OnTimeWeight).HasColumnName("on_time_weight").HasColumnType("decimal(5, 2)").HasDefaultValueSql("25.00");
            e.Property(x => x.EvidenceWeight).HasColumnName("evidence_weight").HasColumnType("decimal(5, 2)").HasDefaultValueSql("15.00");
            e.Property(x => x.ReworkWeight).HasColumnName("rework_weight").HasColumnType("decimal(5, 2)").HasDefaultValueSql("20.00");
            e.Property(x => x.CompletionWeight).HasColumnName("completion_weight").HasColumnType("decimal(5, 2)").HasDefaultValueSql("10.00");
            e.Property(x => x.Active).HasColumnName("active").HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.Active }, "idx_vendor_scoring_active");
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<VendorPerformanceSnapshotsRow>(e =>
        {
            e.ToTable("vendor_performance_snapshots");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ScoringConfigurationId).HasColumnName("scoring_configuration_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.PeriodStart).HasColumnName("period_start").HasColumnType("date");
            e.Property(x => x.PeriodEnd).HasColumnName("period_end").HasColumnType("date");
            e.Property(x => x.CompletionRate).HasColumnName("completion_rate").HasColumnType("decimal(6, 2)");
            e.Property(x => x.OnTimeRate).HasColumnName("on_time_rate").HasColumnType("decimal(6, 2)");
            e.Property(x => x.QualityPassRate).HasColumnName("quality_pass_rate").HasColumnType("decimal(6, 2)");
            e.Property(x => x.EvidenceComplianceRate).HasColumnName("evidence_compliance_rate").HasColumnType("decimal(6, 2)");
            e.Property(x => x.ReworkRate).HasColumnName("rework_rate").HasColumnType("decimal(6, 2)");
            e.Property(x => x.InspectionTurnaroundHours).HasColumnName("inspection_turnaround_hours").HasColumnType("decimal(8, 2)");
            e.Property(x => x.CorrectiveActionResolutionHours).HasColumnName("corrective_action_resolution_hours").HasColumnType("decimal(8, 2)");
            e.Property(x => x.WorkloadCount).HasColumnName("workload_count").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.OverallScore).HasColumnName("overall_score").HasColumnType("decimal(6, 2)");
            e.Property(x => x.DataSufficiencyStatus).HasColumnName("data_sufficiency_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'SUFFICIENT_DATA'");
            e.Property(x => x.SampleCounts).HasColumnName("sample_counts").HasColumnType("nvarchar(max)");
            e.Property(x => x.CalculatedAt).HasColumnName("calculated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.VendorId }, "idx_perf_snapshot_vendor");
            e.HasIndex(x => new { x.ProjectId }, "idx_perf_snapshot_project");
            e.HasIndex(x => new { x.CalculatedAt }, "idx_perf_snapshot_calc");
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<VendorScoringConfigurationsRow>().WithMany().HasForeignKey(x => x.ScoringConfigurationId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<AnalyticsReportJobsRow>(e =>
        {
            e.ToTable("analytics_report_jobs");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReportCode).HasColumnName("report_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.ReportType).HasColumnName("report_type").HasColumnType("nvarchar(50)");
            e.Property(x => x.Title).HasColumnName("title").HasColumnType("nvarchar(200)");
            e.Property(x => x.RequestedBy).HasColumnName("requested_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.Format).HasColumnName("format").HasColumnType("nvarchar(16)").HasDefaultValueSql("'CSV'");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'COMPLETED'");
            e.Property(x => x.FilterParameters).HasColumnName("filter_parameters").HasColumnType("nvarchar(max)");
            e.Property(x => x.RecordCount).HasColumnName("record_count").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.OutputReference).HasColumnName("output_reference").HasColumnType("nvarchar(max)");
            e.Property(x => x.ErrorMessage).HasColumnName("error_message").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("datetimeoffset(6)");
            e.HasIndex(x => new { x.ReportCode }, "uk_analytics_report_jobs_report_code").IsUnique();
            e.HasIndex(x => new { x.RequestedBy }, "idx_report_jobs_user");
            e.HasIndex(x => new { x.ReportType }, "idx_report_jobs_type");
            e.HasIndex(x => new { x.CreatedAt }, "idx_report_jobs_created");
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.RequestedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkersRow>(e =>
        {
            e.ToTable("workers");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerCode).HasColumnName("worker_code").HasColumnType("nvarchar(50)");
            e.Property(x => x.FullName).HasColumnName("full_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.PhotoReference).HasColumnName("photo_reference").HasColumnType("nvarchar(500)");
            e.Property(x => x.MobileNumber).HasColumnName("mobile_number").HasColumnType("nvarchar(50)");
            e.Property(x => x.Email).HasColumnName("email").HasColumnType("nvarchar(255)");
            e.Property(x => x.DateOfBirth).HasColumnName("date_of_birth").HasColumnType("date");
            e.Property(x => x.CurrentStatus).HasColumnName("current_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'REGISTERED'");
            e.Property(x => x.JobRole).HasColumnName("job_role").HasColumnType("nvarchar(100)").HasDefaultValueSql("'GENERAL_WORKER'");
            e.Property(x => x.SkillsExperience).HasColumnName("skills_experience").HasColumnType("nvarchar(max)");
            e.Property(x => x.EmergencyContactName).HasColumnName("emergency_contact_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.EmergencyContactPhone).HasColumnName("emergency_contact_phone").HasColumnType("nvarchar(50)");
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.WorkerCode }, "uk_workers_worker_code").IsUnique();
            e.HasIndex(x => new { x.WorkerCode }, "idx_workers_code");
            e.HasIndex(x => new { x.CurrentStatus }, "idx_workers_status");
            e.HasIndex(x => new { x.MobileNumber }, "idx_workers_mobile");
            e.HasIndex(x => new { x.CreatedBy }, "idx_workers_created_by");
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerVendorAssociationsRow>(e =>
        {
            e.ToTable("worker_vendor_associations");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssociationStatus).HasColumnName("association_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'ACTIVE'");
            e.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date");
            e.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_vendor_worker");
            e.HasIndex(x => new { x.VendorId }, "idx_worker_vendor_vendor");
            e.HasIndex(x => new { x.AssociationStatus }, "idx_worker_vendor_status");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<WorkerConsentsRow>(e =>
        {
            e.ToTable("worker_consents");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ConsentType).HasColumnName("consent_type").HasColumnType("nvarchar(100)");
            e.Property(x => x.Purpose).HasColumnName("purpose").HasColumnType("nvarchar(max)");
            e.Property(x => x.ConsentVersion).HasColumnName("consent_version").HasColumnType("nvarchar(50)").HasDefaultValueSql("'1.0'");
            e.Property(x => x.GrantedAt).HasColumnName("granted_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.WithdrawnAt).HasColumnName("withdrawn_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.RecordedBy).HasColumnName("recorded_by").HasColumnType("nvarchar(36)");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_consents_worker");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.RecordedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerDocumentsRow>(e =>
        {
            e.ToTable("worker_documents");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DocumentType).HasColumnName("document_type").HasColumnType("nvarchar(100)");
            e.Property(x => x.SecureStorageReference).HasColumnName("secure_storage_reference").HasColumnType("nvarchar(500)");
            e.Property(x => x.OriginalFilename).HasColumnName("original_filename").HasColumnType("nvarchar(255)");
            e.Property(x => x.ContentType).HasColumnName("content_type").HasColumnType("nvarchar(100)");
            e.Property(x => x.FileSize).HasColumnName("file_size").HasColumnType("bigint");
            e.Property(x => x.DocumentStatus).HasColumnName("document_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'PENDING'");
            e.Property(x => x.ReviewNotes).HasColumnName("review_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.UploadedAt).HasColumnName("uploaded_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UploadedBy).HasColumnName("uploaded_by").HasColumnType("nvarchar(36)");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_documents_worker");
            e.HasIndex(x => new { x.DocumentStatus }, "idx_worker_documents_status");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.UploadedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerIdentityVerificationsRow>(e =>
        {
            e.ToTable("worker_identity_verifications");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VerificationMethod).HasColumnName("verification_method").HasColumnType("nvarchar(100)");
            e.Property(x => x.VerificationReference).HasColumnName("verification_reference").HasColumnType("nvarchar(255)");
            e.Property(x => x.VerificationStatus).HasColumnName("verification_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'PENDING'");
            e.Property(x => x.VerifiedBy).HasColumnName("verified_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.VerifiedAt).HasColumnName("verified_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.ReviewNotes).HasColumnName("review_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_verif_worker");
            e.HasIndex(x => new { x.VerificationStatus }, "idx_worker_verif_status");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.VerifiedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerCertificationsRow>(e =>
        {
            e.ToTable("worker_certifications");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.CertificationType).HasColumnName("certification_type").HasColumnType("nvarchar(100)");
            e.Property(x => x.IssuingAuthority).HasColumnName("issuing_authority").HasColumnType("nvarchar(255)");
            e.Property(x => x.CertificateNumber).HasColumnName("certificate_number").HasColumnType("nvarchar(100)");
            e.Property(x => x.IssueDate).HasColumnName("issue_date").HasColumnType("date");
            e.Property(x => x.ExpiryDate).HasColumnName("expiry_date").HasColumnType("date");
            e.Property(x => x.VerificationStatus).HasColumnName("verification_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'PENDING'");
            e.Property(x => x.DocumentReference).HasColumnName("document_reference").HasColumnType("nvarchar(500)");
            e.Property(x => x.VerifiedBy).HasColumnName("verified_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.VerifiedAt).HasColumnName("verified_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_certs_worker");
            e.HasIndex(x => new { x.CertificationType }, "idx_worker_certs_type");
            e.HasIndex(x => new { x.ExpiryDate }, "idx_worker_certs_expiry");
            e.HasIndex(x => new { x.VerificationStatus }, "idx_worker_certs_status");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.VerifiedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerApprovalsRow>(e =>
        {
            e.ToTable("worker_approvals");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewerId).HasColumnName("reviewer_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Decision).HasColumnName("decision").HasColumnType("nvarchar(50)");
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.DecidedAt).HasColumnName("decided_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_approvals_worker");
            e.HasIndex(x => new { x.ReviewerId }, "idx_worker_approvals_reviewer");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerProjectAssignmentsRow>(e =>
        {
            e.ToTable("worker_project_assignments");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkZoneId).HasColumnName("work_zone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date");
            e.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date");
            e.Property(x => x.AssignmentStatus).HasColumnName("assignment_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'ACTIVE'");
            e.Property(x => x.RequiredRole).HasColumnName("required_role").HasColumnType("nvarchar(100)");
            e.Property(x => x.AssignedBy).HasColumnName("assigned_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_assign_worker");
            e.HasIndex(x => new { x.ProjectId }, "idx_worker_assign_project");
            e.HasIndex(x => new { x.WorkZoneId }, "idx_worker_assign_zone");
            e.HasIndex(x => new { x.VendorId }, "idx_worker_assign_vendor");
            e.HasIndex(x => new { x.AssignmentStatus }, "idx_worker_assign_status");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkZonesRow>().WithMany().HasForeignKey(x => x.WorkZoneId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.AssignedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerQrCredentialsRow>(e =>
        {
            e.ToTable("worker_qr_credentials");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.TokenHash).HasColumnName("token_hash").HasColumnType("nvarchar(64)");
            e.Property(x => x.CredentialPayload).HasColumnName("credential_payload").HasColumnType("nvarchar(max)");
            e.Property(x => x.IssuedAt).HasColumnName("issued_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.CredentialStatus).HasColumnName("credential_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'ACTIVE'");
            e.Property(x => x.IssuedBy).HasColumnName("issued_by").HasColumnType("nvarchar(36)");
            e.HasIndex(x => new { x.TokenHash }, "uk_worker_qr_credentials_token_hash").IsUnique();
            e.HasIndex(x => new { x.TokenHash }, "idx_worker_qr_token_hash");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_qr_worker");
            e.HasIndex(x => new { x.CredentialStatus }, "idx_worker_qr_status");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.IssuedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerSiteAccessRow>(e =>
        {
            e.ToTable("worker_site_access");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkZoneId).HasColumnName("work_zone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.EntryTime).HasColumnName("entry_time").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.ExitTime).HasColumnName("exit_time").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.AccessStatus).HasColumnName("access_status").HasColumnType("nvarchar(50)");
            e.Property(x => x.RecordingOfficerId).HasColumnName("recording_officer_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.BlockingReason).HasColumnName("blocking_reason").HasColumnType("nvarchar(255)");
            e.Property(x => x.DeviceReference).HasColumnName("device_reference").HasColumnType("nvarchar(100)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_site_worker");
            e.HasIndex(x => new { x.ProjectId }, "idx_worker_site_project");
            e.HasIndex(x => new { x.WorkZoneId }, "idx_worker_site_zone");
            e.HasIndex(x => new { x.EntryTime }, "idx_worker_site_entry");
            e.HasIndex(x => new { x.ExitTime }, "idx_worker_site_exit");
            e.HasIndex(x => new { x.AccessStatus }, "idx_worker_site_status");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkZonesRow>().WithMany().HasForeignKey(x => x.WorkZoneId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.RecordingOfficerId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerIncidentsRow>(e =>
        {
            e.ToTable("worker_incidents");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.IncidentReference).HasColumnName("incident_reference").HasColumnType("nvarchar(50)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkZoneId).HasColumnName("work_zone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.IncidentType).HasColumnName("incident_type").HasColumnType("nvarchar(100)");
            e.Property(x => x.Severity).HasColumnName("severity").HasColumnType("nvarchar(50)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.ImmediateActionTaken).HasColumnName("immediate_action_taken").HasColumnType("nvarchar(max)");
            e.Property(x => x.IncidentStatus).HasColumnName("incident_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'REPORTED'");
            e.Property(x => x.ReportedBy).HasColumnName("reported_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignedInvestigatorId).HasColumnName("assigned_investigator_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Resolution).HasColumnName("resolution").HasColumnType("nvarchar(max)");
            e.Property(x => x.ReportedAt).HasColumnName("reported_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.ResolvedAt).HasColumnName("resolved_at").HasColumnType("datetimeoffset(6)");
            e.HasIndex(x => new { x.IncidentReference }, "uk_worker_incidents_incident_reference").IsUnique();
            e.HasIndex(x => new { x.IncidentReference }, "idx_worker_incidents_ref");
            e.HasIndex(x => new { x.ProjectId }, "idx_worker_incidents_project");
            e.HasIndex(x => new { x.WorkZoneId }, "idx_worker_incidents_zone");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_incidents_worker");
            e.HasIndex(x => new { x.IncidentStatus }, "idx_worker_incidents_status");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkZonesRow>().WithMany().HasForeignKey(x => x.WorkZoneId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ReportedBy).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.AssignedInvestigatorId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerAccessSuspensionsRow>(e =>
        {
            e.ToTable("worker_access_suspensions");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkerId).HasColumnName("worker_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.ImposedBy).HasColumnName("imposed_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.StartTime).HasColumnName("start_time").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.ReviewDate).HasColumnName("review_date").HasColumnType("date");
            e.Property(x => x.EndTime).HasColumnName("end_time").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.SuspensionStatus).HasColumnName("suspension_status").HasColumnType("nvarchar(50)").HasDefaultValueSql("'ACTIVE'");
            e.Property(x => x.ResolutionNotes).HasColumnName("resolution_notes").HasColumnType("nvarchar(max)");
            e.HasIndex(x => new { x.WorkerId }, "idx_worker_susp_worker");
            e.HasIndex(x => new { x.SuspensionStatus }, "idx_worker_susp_status");
            e.HasOne<WorkersRow>().WithMany().HasForeignKey(x => x.WorkerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ImposedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<WorkerNotificationsRow>(e =>
        {
            e.ToTable("worker_notifications");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.RecipientUserId).HasColumnName("recipient_user_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.NotificationType).HasColumnName("notification_type").HasColumnType("nvarchar(100)");
            e.Property(x => x.Message).HasColumnName("message").HasColumnType("nvarchar(max)");
            e.Property(x => x.ReferenceType).HasColumnName("reference_type").HasColumnType("nvarchar(50)");
            e.Property(x => x.ReferenceId).HasColumnName("reference_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReadAt).HasColumnName("read_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.RecipientUserId }, "idx_worker_notif_recipient");
            e.HasIndex(x => new { x.ReadAt }, "idx_worker_notif_read");
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.RecipientUserId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<ProjectContractsRow>(e =>
        {
            e.ToTable("project_contracts");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ContractCode).HasColumnName("contract_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.Title).HasColumnName("title").HasColumnType("nvarchar(255)");
            e.Property(x => x.ContractorId).HasColumnName("contractor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ContractType).HasColumnName("contract_type").HasColumnType("nvarchar(64)").HasDefaultValueSql("'CIVIL_INFRASTRUCTURE'");
            e.Property(x => x.TotalValue).HasColumnName("total_value").HasColumnType("numeric(15, 2)").HasDefaultValueSql("0.00");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'DRAFT'");
            e.Property(x => x.VersionNumber).HasColumnName("version_number").HasColumnType("int").HasDefaultValueSql("1");
            e.Property(x => x.UploadedBy).HasColumnName("uploaded_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date");
            e.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.ContractCode }, "uk_project_contracts_contract_code").IsUnique();
            e.HasIndex(x => new { x.ProjectId }, "idx_contracts_project");
            e.HasIndex(x => new { x.ContractorId }, "idx_contracts_contractor");
            e.HasIndex(x => new { x.Status }, "idx_contracts_status");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.ContractorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.UploadedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<ContractDocumentsRow>(e =>
        {
            e.ToTable("contract_documents");
            e.Property(x => x.DocumentContent).HasColumnName("document_content");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ContractId).HasColumnName("contract_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.FileName).HasColumnName("file_name").HasColumnType("nvarchar(255)");
            e.Property(x => x.FileType).HasColumnName("file_type").HasColumnType("nvarchar(64)");
            e.Property(x => x.FileSizeBytes).HasColumnName("file_size_bytes").HasColumnType("bigint");
            e.Property(x => x.StoragePath).HasColumnName("storage_path").HasColumnType("nvarchar(512)");
            e.Property(x => x.Sha256Hash).HasColumnName("sha256_hash").HasColumnType("nvarchar(64)");
            e.Property(x => x.ExtractionStatus).HasColumnName("extraction_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'UPLOADED'");
            e.Property(x => x.ExtractedTextPreview).HasColumnName("extracted_text_preview").HasColumnType("nvarchar(max)");
            e.Property(x => x.ExtractedRequirementsCount).HasColumnName("extracted_requirements_count").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.Version).HasColumnName("version").HasColumnType("int").HasDefaultValueSql("1");
            e.Property(x => x.UploadedAt).HasColumnName("uploaded_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UploadedBy).HasColumnName("uploaded_by").HasColumnType("nvarchar(36)");
            e.HasIndex(x => new { x.ContractId }, "idx_contract_docs_contract");
            e.HasIndex(x => new { x.Sha256Hash }, "idx_contract_docs_hash");
            e.HasOne<ProjectContractsRow>().WithMany().HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.UploadedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<ContractRequirementsRow>(e =>
        {
            e.ToTable("contract_requirements");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.RequirementCode).HasColumnName("requirement_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.ContractId).HasColumnName("contract_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkPackage).HasColumnName("work_package").HasColumnType("nvarchar(128)");
            e.Property(x => x.WorkZoneId).HasColumnName("work_zone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Title).HasColumnName("title").HasColumnType("nvarchar(255)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.Category).HasColumnName("category").HasColumnType("nvarchar(64)").HasDefaultValueSql("'SPECIFICATION'");
            e.Property(x => x.AcceptanceCriteria).HasColumnName("acceptance_criteria").HasColumnType("nvarchar(max)");
            e.Property(x => x.MeasurementUnit).HasColumnName("measurement_unit").HasColumnType("nvarchar(32)");
            e.Property(x => x.RequiredValue).HasColumnName("required_value").HasColumnType("nvarchar(64)");
            e.Property(x => x.PermittedTolerance).HasColumnName("permitted_tolerance").HasColumnType("nvarchar(64)");
            e.Property(x => x.Mandatory).HasColumnName("mandatory").HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
            e.Property(x => x.RequiresHumanInspection).HasColumnName("requires_human_inspection").HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
            e.Property(x => x.RequiresPhysicalMeasurement).HasColumnName("requires_physical_measurement").HasColumnType("bit").HasDefaultValueSql("0").HasSentinel(false);
            e.Property(x => x.VerificationMethod).HasColumnName("verification_method").HasColumnType("nvarchar(64)").HasDefaultValueSql("'PHOTO_EVIDENCE'");
            e.Property(x => x.ApprovalStatus).HasColumnName("approval_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'DRAFT'");
            e.Property(x => x.ApprovedBy).HasColumnName("approved_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.ApprovedAt).HasColumnName("approved_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.ApprovalNotes).HasColumnName("approval_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.RequirementCode }, "uk_contract_requirements_requirement_code").IsUnique();
            e.HasIndex(x => new { x.ContractId }, "idx_req_contract");
            e.HasIndex(x => new { x.ProjectId }, "idx_req_project");
            e.HasIndex(x => new { x.WorkZoneId }, "idx_req_zone");
            e.HasIndex(x => new { x.ApprovalStatus }, "idx_req_approval_status");
            e.HasIndex(x => new { x.Category }, "idx_req_category");
            e.HasOne<ProjectContractsRow>().WithMany().HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkZonesRow>().WithMany().HasForeignKey(x => x.WorkZoneId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ApprovedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<ContractRequirementEvidenceRow>(e =>
        {
            e.ToTable("contract_requirement_evidence");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.RequirementId).HasColumnName("requirement_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.EvidenceId).HasColumnName("evidence_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'EVIDENCE_PENDING'");
            e.Property(x => x.MeasuredValue).HasColumnName("measured_value").HasColumnType("nvarchar(64)");
            e.Property(x => x.MeasurementUnit).HasColumnName("measurement_unit").HasColumnType("nvarchar(32)");
            e.Property(x => x.PhysicalMeasurementTool).HasColumnName("physical_measurement_tool").HasColumnType("nvarchar(128)");
            e.Property(x => x.MeasurementNotes).HasColumnName("measurement_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.MeasuredBy).HasColumnName("measured_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.MeasuredAt).HasColumnName("measured_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.WaiverReason).HasColumnName("waiver_reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.WaivedBy).HasColumnName("waived_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.VerifiedAt).HasColumnName("verified_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.RequirementId }, "idx_req_evid_req");
            e.HasIndex(x => new { x.EvidenceId }, "idx_req_evid_evid");
            e.HasIndex(x => new { x.AssignmentId }, "idx_req_evid_assign");
            e.HasIndex(x => new { x.Status }, "idx_req_evid_status");
            e.HasOne<ContractRequirementsRow>().WithMany().HasForeignKey(x => x.RequirementId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<WorkEvidenceRow>().WithMany().HasForeignKey(x => x.EvidenceId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.MeasuredBy).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.WaivedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<InfrastructureDefectsRow>(e =>
        {
            e.ToTable("infrastructure_defects");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DefectCode).HasColumnName("defect_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.EvidenceId).HasColumnName("evidence_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkZoneId).HasColumnName("work_zone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.Category).HasColumnName("category").HasColumnType("nvarchar(64)");
            e.Property(x => x.Severity).HasColumnName("severity").HasColumnType("nvarchar(32)").HasDefaultValueSql("'MEDIUM'");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'DETECTED'");
            e.Property(x => x.Confidence).HasColumnName("confidence").HasColumnType("numeric(5, 4)");
            e.Property(x => x.BoundingBoxJson).HasColumnName("bounding_box_json").HasColumnType("nvarchar(max)");
            e.Property(x => x.ModelId).HasColumnName("model_id").HasColumnType("nvarchar(64)");
            e.Property(x => x.ModelVersion).HasColumnName("model_version").HasColumnType("nvarchar(32)");
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            e.Property(x => x.IsRecurring).HasColumnName("is_recurring").HasColumnType("bit").HasDefaultValueSql("0").HasSentinel(false);
            e.Property(x => x.RecurringClusterId).HasColumnName("recurring_cluster_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.RecurrenceCount).HasColumnName("recurrence_count").HasColumnType("int").HasDefaultValueSql("0");
            e.Property(x => x.InitialDetectedAt).HasColumnName("initial_detected_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.ResolvedAt).HasColumnName("resolved_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.ReviewedBy).HasColumnName("reviewed_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.ReviewNotes).HasColumnName("review_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.DefectCode }, "uk_infrastructure_defects_defect_code").IsUnique();
            e.HasIndex(x => new { x.ProjectId }, "idx_defects_project");
            e.HasIndex(x => new { x.WorkZoneId }, "idx_defects_zone");
            e.HasIndex(x => new { x.VendorId }, "idx_defects_vendor");
            e.HasIndex(x => new { x.Category }, "idx_defects_category");
            e.HasIndex(x => new { x.Status }, "idx_defects_status");
            e.HasIndex(x => new { x.IsRecurring }, "idx_defects_recurring");
            e.HasOne<WorkEvidenceRow>().WithMany().HasForeignKey(x => x.EvidenceId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<WorkZonesRow>().WithMany().HasForeignKey(x => x.WorkZoneId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ReviewedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<DefectSimilarityCandidatesRow>(e =>
        {
            e.ToTable("defect_similarity_candidates");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DefectId).HasColumnName("defect_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.CandidateDefectId).HasColumnName("candidate_defect_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.SimilarityScore).HasColumnName("similarity_score").HasColumnType("numeric(5, 4)");
            e.Property(x => x.SpatialDistanceMeters).HasColumnName("spatial_distance_meters").HasColumnType("numeric(10, 2)");
            e.Property(x => x.TemporalDistanceDays).HasColumnName("temporal_distance_days").HasColumnType("int");
            e.Property(x => x.ComparisonBasis).HasColumnName("comparison_basis").HasColumnType("nvarchar(128)");
            e.Property(x => x.HumanConfirmed).HasColumnName("human_confirmed").HasColumnType("bit").HasDefaultValueSql("NULL");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.DefectId }, "idx_defect_sim_defect");
            e.HasIndex(x => new { x.CandidateDefectId }, "idx_defect_sim_candidate");
            e.HasOne<InfrastructureDefectsRow>().WithMany().HasForeignKey(x => x.DefectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<InfrastructureDefectsRow>().WithMany().HasForeignKey(x => x.CandidateDefectId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<DefectHistoryEventsRow>(e =>
        {
            e.ToTable("defect_history_events");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.DefectId).HasColumnName("defect_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.PreviousStatus).HasColumnName("previous_status").HasColumnType("nvarchar(32)");
            e.Property(x => x.NewStatus).HasColumnName("new_status").HasColumnType("nvarchar(32)");
            e.Property(x => x.ActionTaken).HasColumnName("action_taken").HasColumnType("nvarchar(128)");
            e.Property(x => x.Notes).HasColumnName("notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.ActorId).HasColumnName("actor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ActorRole).HasColumnName("actor_role").HasColumnType("nvarchar(32)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.DefectId }, "idx_defect_hist_defect");
            e.HasOne<InfrastructureDefectsRow>().WithMany().HasForeignKey(x => x.DefectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<ProjectRiskAssessmentsRow>(e =>
        {
            e.ToTable("project_risk_assessments");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssessmentCode).HasColumnName("assessment_code").HasColumnType("nvarchar(64)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkZoneId).HasColumnName("work_zone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.OverallRiskLevel).HasColumnName("overall_risk_level").HasColumnType("nvarchar(32)").HasDefaultValueSql("'LOW'");
            e.Property(x => x.ScheduleRiskLevel).HasColumnName("schedule_risk_level").HasColumnType("nvarchar(32)").HasDefaultValueSql("'LOW'");
            e.Property(x => x.VendorRiskLevel).HasColumnName("vendor_risk_level").HasColumnType("nvarchar(32)").HasDefaultValueSql("'LOW'");
            e.Property(x => x.QualityRiskLevel).HasColumnName("quality_risk_level").HasColumnType("nvarchar(32)").HasDefaultValueSql("'LOW'");
            e.Property(x => x.ResourceRiskLevel).HasColumnName("resource_risk_level").HasColumnType("nvarchar(32)").HasDefaultValueSql("'LOW'");
            e.Property(x => x.DependencyRiskLevel).HasColumnName("dependency_risk_level").HasColumnType("nvarchar(32)").HasDefaultValueSql("'LOW'");
            e.Property(x => x.OverallScore).HasColumnName("overall_score").HasColumnType("numeric(5, 2)").HasDefaultValueSql("0.00");
            e.Property(x => x.CalculationMethod).HasColumnName("calculation_method").HasColumnType("nvarchar(64)").HasDefaultValueSql("'DETERMINISTIC_RULES_V1'");
            e.Property(x => x.EvaluatedAt).HasColumnName("evaluated_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.AssessmentCode }, "uk_project_risk_assessments_assessment_code").IsUnique();
            e.HasIndex(x => new { x.ProjectId }, "idx_risk_assess_project");
            e.HasIndex(x => new { x.OverallRiskLevel }, "idx_risk_assess_level");
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<WorkZonesRow>().WithMany().HasForeignKey(x => x.WorkZoneId).OnDelete(DeleteBehavior.NoAction);
        });
        b.Entity<ProjectRiskAlertsRow>(e =>
        {
            e.ToTable("project_risk_alerts");
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("nvarchar(36)");
            e.Property(x => x.AssessmentId).HasColumnName("assessment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.ProjectId).HasColumnName("project_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkZoneId).HasColumnName("work_zone_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.VendorId).HasColumnName("vendor_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.WorkAssignmentId).HasColumnName("work_assignment_id").HasColumnType("nvarchar(36)");
            e.Property(x => x.RiskCategory).HasColumnName("risk_category").HasColumnType("nvarchar(64)");
            e.Property(x => x.RiskLevel).HasColumnName("risk_level").HasColumnType("nvarchar(32)").HasDefaultValueSql("'MEDIUM'");
            e.Property(x => x.Title).HasColumnName("title").HasColumnType("nvarchar(255)");
            e.Property(x => x.ProblemStatement).HasColumnName("problem_statement").HasColumnType("nvarchar(max)");
            e.Property(x => x.SupportingEvidenceData).HasColumnName("supporting_evidence_data").HasColumnType("nvarchar(max)");
            e.Property(x => x.RootCauseReason).HasColumnName("root_cause_reason").HasColumnType("nvarchar(max)");
            e.Property(x => x.OperationalImpact).HasColumnName("operational_impact").HasColumnType("nvarchar(max)");
            e.Property(x => x.RecommendedAction).HasColumnName("recommended_action").HasColumnType("nvarchar(max)");
            e.Property(x => x.MissingDataNotes).HasColumnName("missing_data_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.AlertStatus).HasColumnName("alert_status").HasColumnType("nvarchar(32)").HasDefaultValueSql("'ACTIVE'");
            e.Property(x => x.ResolvedBy).HasColumnName("resolved_by").HasColumnType("nvarchar(36)");
            e.Property(x => x.ResolutionNotes).HasColumnName("resolution_notes").HasColumnType("nvarchar(max)");
            e.Property(x => x.ResolvedAt).HasColumnName("resolved_at").HasColumnType("datetimeoffset(6)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset(6)").HasDefaultValueSql("SYSDATETIMEOFFSET()");
            e.HasIndex(x => new { x.ProjectId }, "idx_risk_alerts_project");
            e.HasIndex(x => new { x.RiskCategory }, "idx_risk_alerts_category");
            e.HasIndex(x => new { x.RiskLevel }, "idx_risk_alerts_level");
            e.HasIndex(x => new { x.AlertStatus }, "idx_risk_alerts_status");
            e.HasOne<ProjectRiskAssessmentsRow>().WithMany().HasForeignKey(x => x.AssessmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<ProjectsRow>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkZonesRow>().WithMany().HasForeignKey(x => x.WorkZoneId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<VendorsRow>().WithMany().HasForeignKey(x => x.VendorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x => x.WorkAssignmentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<UsersRow>().WithMany().HasForeignKey(x => x.ResolvedBy).OnDelete(DeleteBehavior.NoAction);
        });
        b.HasSequence<long>("work_assignment_seq").StartsAt(1001);
        b.HasSequence<long>("work_evidence_seq").StartsAt(1001);
        b.HasSequence<long>("ai_inference_seq").StartsAt(1001);
        b.HasSequence<long>("quality_assessment_seq").StartsAt(1001);
        b.HasSequence<long>("human_review_seq").StartsAt(1001);
        b.HasSequence<long>("corrective_action_seq").StartsAt(1001);
        b.HasSequence<long>("measurement_seq").StartsAt(1001);
        b.HasSequence<long>("agreement_seq").StartsAt(1001);
        b.HasSequence<long>("milestone_seq").StartsAt(1001);
        b.HasSequence<long>("payment_request_seq").StartsAt(1001);
        b.HasSequence<long>("payment_auth_seq").StartsAt(1001);
        b.HasSequence<long>("financial_txn_seq").StartsAt(1001);
        b.HasSequence<long>("audit_seq").StartsAt(1001);
        b.HasSequence<long>("report_seq").StartsAt(1001);
        b.HasSequence<long>("worker_code_seq").StartsAt(100001);
        b.HasSequence<long>("worker_incident_seq").StartsAt(1001);
        b.HasSequence<long>("contract_code_seq").StartsAt(1001);
        b.HasSequence<long>("requirement_code_seq").StartsAt(1001);
        b.HasSequence<long>("defect_code_seq").StartsAt(1001);
        b.HasSequence<long>("risk_assessment_seq").StartsAt(1001);
        b.HasSequence<long>("risk_alert_seq").StartsAt(1001);
    }
}
