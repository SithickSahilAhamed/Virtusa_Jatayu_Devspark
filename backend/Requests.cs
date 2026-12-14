using System.ComponentModel.DataAnnotations;
public record AssignProjectManagerRequest(
    [Required(ErrorMessage = "Manager ID is required")] string ManagerId);
public record CreateProjectRequest(
    [Required(ErrorMessage = "Project name is required"), MaxLength(255, ErrorMessage = "Project name must not exceed 255 characters")] string ProjectName,
    [MaxLength(2000, ErrorMessage = "Description must not exceed 2000 characters")] string? Description,
    [Required(ErrorMessage = "Project type is required"), RegularExpression("^(TELECOM|ROAD_INFRASTRUCTURE|UTILITY|FIBER_OPTIC|ELECTRICAL|OTHER)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string ProjectType,
    [Required(ErrorMessage = "Client name is required"), MaxLength(255, ErrorMessage = "Client name must not exceed 255 characters")] string ClientName,
    [Required(ErrorMessage = "Region is required"), MaxLength(100, ErrorMessage = "Region must not exceed 100 characters")] string Region,
    [Required(ErrorMessage = "State is required"), MaxLength(100, ErrorMessage = "State must not exceed 100 characters")] string State,
    [Required(ErrorMessage = "District is required"), MaxLength(100, ErrorMessage = "District must not exceed 100 characters")] string District,
    [Required(ErrorMessage = "Primary PIN code is required"), RegularExpression("^[1-9][0-9]{5}$", ErrorMessage = "PIN code must be a valid 6-digit postal code")] string PrimaryPincode,
    [Required(ErrorMessage = "Start date is required")] DateOnly? StartDate,
    [Required(ErrorMessage = "Target completion date is required")] DateOnly? TargetEndDate,
    [Required(ErrorMessage = "Budget is required"), Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Budget must be greater than zero")] decimal? Budget,
    string? ProjectManagerId);
public record UpdateProjectRequest(
    [Required(ErrorMessage = "Project name is required"), MaxLength(255, ErrorMessage = "Project name must not exceed 255 characters")] string ProjectName,
    [MaxLength(2000, ErrorMessage = "Description must not exceed 2000 characters")] string? Description,
    [Required(ErrorMessage = "Project type is required"), RegularExpression("^(TELECOM|ROAD_INFRASTRUCTURE|UTILITY|FIBER_OPTIC|ELECTRICAL|OTHER)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string ProjectType,
    [Required(ErrorMessage = "Client name is required"), MaxLength(255, ErrorMessage = "Client name must not exceed 255 characters")] string ClientName,
    [Required(ErrorMessage = "Region is required"), MaxLength(100, ErrorMessage = "Region must not exceed 100 characters")] string Region,
    [Required(ErrorMessage = "State is required"), MaxLength(100, ErrorMessage = "State must not exceed 100 characters")] string State,
    [Required(ErrorMessage = "District is required"), MaxLength(100, ErrorMessage = "District must not exceed 100 characters")] string District,
    [Required(ErrorMessage = "Primary PIN code is required"), RegularExpression("^[1-9][0-9]{5}$", ErrorMessage = "PIN code must be a valid 6-digit postal code")] string PrimaryPincode,
    [Required(ErrorMessage = "Start date is required")] DateOnly? StartDate,
    [Required(ErrorMessage = "Target completion date is required")] DateOnly? TargetEndDate,
    [Required(ErrorMessage = "Budget is required"), Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Budget must be greater than zero")] decimal? Budget);
public record UpdateProjectStatusRequest(
    [Required(ErrorMessage = "Status is required"), RegularExpression("^(PLANNED|ACTIVE|ON_HOLD|COMPLETED|CANCELLED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Status,
    [MaxLength(1000, ErrorMessage = "Reason must not exceed 1000 characters")] string? Reason);
public record AssociateVendorRequest(
    [Required(ErrorMessage = "Vendor ID is required")] string VendorId,
    [MaxLength(1000, ErrorMessage = "Notes must not exceed 1000 characters")] string? Notes);
public record CreateVendorRequest(
    [Required(ErrorMessage = "Company name is required"), MaxLength(255, ErrorMessage = "Company name must not exceed 255 characters")] string CompanyName,
    [Required(ErrorMessage = "Contact person is required"), MaxLength(255, ErrorMessage = "Contact person must not exceed 255 characters")] string ContactPerson,
    [Required(ErrorMessage = "Email is required"), EmailAddress(ErrorMessage = "Must be a valid email address"), MaxLength(255, ErrorMessage = "Email must not exceed 255 characters")] string Email,
    [Required(ErrorMessage = "Phone number is required"), MaxLength(50, ErrorMessage = "Phone number must not exceed 50 characters")] string PhoneNumber,
    [MaxLength(50, ErrorMessage = "Alternate phone must not exceed 50 characters")] string? AlternatePhone,
    [MaxLength(255, ErrorMessage = "Address line must not exceed 255 characters")] string? AddressLine,
    [MaxLength(100, ErrorMessage = "City must not exceed 100 characters")] string? City,
    [MaxLength(100, ErrorMessage = "District must not exceed 100 characters")] string? District,
    [MaxLength(100, ErrorMessage = "State must not exceed 100 characters")] string? State,
    [Required(ErrorMessage = "PIN code is required"), RegularExpression("^[1-9][0-9]{5}$", ErrorMessage = "PIN code must be a valid 6-digit postal code")] string Pincode,
    [MaxLength(50, ErrorMessage = "GST number must not exceed 50 characters")] string? GstNumber,
    [MaxLength(100, ErrorMessage = "Registration number must not exceed 100 characters")] string? RegistrationNumber,
    [MinLength(1, ErrorMessage = "At least one service category is required"), Required(ErrorMessage = "At least one service category is required")] string[] ServiceCategories,
    string? UserId);
public record UpdateVendorRequest(
    [Required(ErrorMessage = "Company name is required"), MaxLength(255, ErrorMessage = "Company name must not exceed 255 characters")] string CompanyName,
    [Required(ErrorMessage = "Contact person is required"), MaxLength(255, ErrorMessage = "Contact person must not exceed 255 characters")] string ContactPerson,
    [Required(ErrorMessage = "Email is required"), EmailAddress(ErrorMessage = "Must be a valid email address"), MaxLength(255, ErrorMessage = "Email must not exceed 255 characters")] string Email,
    [Required(ErrorMessage = "Phone number is required"), MaxLength(50, ErrorMessage = "Phone number must not exceed 50 characters")] string PhoneNumber,
    [MaxLength(50, ErrorMessage = "Alternate phone must not exceed 50 characters")] string? AlternatePhone,
    [MaxLength(255, ErrorMessage = "Address line must not exceed 255 characters")] string? AddressLine,
    [MaxLength(100, ErrorMessage = "City must not exceed 100 characters")] string? City,
    [MaxLength(100, ErrorMessage = "District must not exceed 100 characters")] string? District,
    [MaxLength(100, ErrorMessage = "State must not exceed 100 characters")] string? State,
    [Required(ErrorMessage = "PIN code is required"), RegularExpression("^[1-9][0-9]{5}$", ErrorMessage = "PIN code must be a valid 6-digit postal code")] string Pincode,
    [MaxLength(50, ErrorMessage = "GST number must not exceed 50 characters")] string? GstNumber,
    [MaxLength(100, ErrorMessage = "Registration number must not exceed 100 characters")] string? RegistrationNumber,
    [MinLength(1, ErrorMessage = "At least one service category is required"), Required(ErrorMessage = "At least one service category is required")] string[] ServiceCategories);
public record UpdateVendorStatusRequest(
    [Required(ErrorMessage = "Status is required"), RegularExpression("^(PENDING_VERIFICATION|ACTIVE|INACTIVE|SUSPENDED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Status,
    [MaxLength(1000, ErrorMessage = "Reason must not exceed 1000 characters")] string? Reason);
public record CreateWorkZoneRequest(
    [Required(ErrorMessage = "Associated project ID is mandatory")] string ProjectId,
    [Required(ErrorMessage = "Work zone name is mandatory"), MaxLength(255, ErrorMessage = "Zone name cannot exceed 255 characters")] string ZoneName,
    string? Description,
    [Required(ErrorMessage = "PIN code is mandatory"), RegularExpression("^\\d{6}$", ErrorMessage = "PIN code must be exactly 6 numeric digits")] string Pincode,
    [Required(ErrorMessage = "Locality is mandatory"), MaxLength(150, ErrorMessage = "Locality cannot exceed 150 characters")] string Locality,
    [Required(ErrorMessage = "District is mandatory"), MaxLength(100, ErrorMessage = "District cannot exceed 100 characters")] string District,
    [Required(ErrorMessage = "State is mandatory"), MaxLength(100, ErrorMessage = "State cannot exceed 100 characters")] string State,
    decimal? CenterLatitude,
    decimal? CenterLongitude);
public record UpdateWorkZoneRequest(
    [Required(ErrorMessage = "Work zone name is mandatory"), MaxLength(255, ErrorMessage = "Zone name cannot exceed 255 characters")] string ZoneName,
    string? Description,
    [Required(ErrorMessage = "Locality is mandatory"), MaxLength(150, ErrorMessage = "Locality cannot exceed 150 characters")] string Locality,
    [Required(ErrorMessage = "District is mandatory"), MaxLength(100, ErrorMessage = "District cannot exceed 100 characters")] string District,
    [Required(ErrorMessage = "State is mandatory"), MaxLength(100, ErrorMessage = "State cannot exceed 100 characters")] string State,
    decimal? CenterLatitude,
    decimal? CenterLongitude);
public record UpdateZoneStatusRequest(
    [Required(ErrorMessage = "New zone status is mandatory"), RegularExpression("^(AVAILABLE|ACTIVE|COMPLETED|INACTIVE)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Status,
    string? Reason);
public record CancelAssignmentRequest(
    [Required(ErrorMessage = "Cancellation reason is mandatory"), MaxLength(500, ErrorMessage = "Cancellation reason must be between 5 and 500 characters")] string Reason);
public record CreateWorkAssignmentRequest(
    [Required(ErrorMessage = "Project ID is mandatory")] string ProjectId,
    [Required(ErrorMessage = "Work zone ID is mandatory")] string WorkZoneId,
    [Required(ErrorMessage = "Vendor ID is mandatory")] string VendorId,
    [Required(ErrorMessage = "Infrastructure work type is mandatory"), RegularExpression("^(TRENCHING|UNDERGROUND_CABLE_INSTALLATION|BACKFILLING|ROAD_RESURFACING|FINAL_INSPECTION)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string WorkType,
    [Required(ErrorMessage = "Assignment title is mandatory"), MaxLength(255, ErrorMessage = "Assignment title cannot exceed 255 characters")] string Title,
    string? Description,
    [Required(ErrorMessage = "Planned start date is mandatory")] DateOnly? PlannedStartDate,
    [Required(ErrorMessage = "Target completion date is mandatory")] DateOnly? TargetEndDate,
    [RegularExpression("^(LOW|MEDIUM|HIGH|CRITICAL)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? Priority,
    string? Instructions);
public record UpdateAssignmentStatusRequest(
    [Required(ErrorMessage = "New assignment status is mandatory"), RegularExpression("^(DRAFT|ASSIGNED|ACCEPTED|IN_PROGRESS|SUBMITTED_FOR_REVIEW|COMPLETED|REJECTED|CANCELLED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Status,
    string? Reason);
public record UpdateWorkAssignmentRequest(
    [Required(ErrorMessage = "Assignment title is mandatory"), MaxLength(255, ErrorMessage = "Assignment title cannot exceed 255 characters")] string Title,
    string? Description,
    [Required(ErrorMessage = "Planned start date is mandatory")] DateOnly? PlannedStartDate,
    [Required(ErrorMessage = "Target completion date is mandatory")] DateOnly? TargetEndDate,
    [Required(ErrorMessage = "Priority is mandatory"), RegularExpression("^(LOW|MEDIUM|HIGH|CRITICAL)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Priority,
    string? Instructions);
public record CreateCorrectiveActionRequest(
    string? FindingId,
    [Required(ErrorMessage = "Action type is required"), RegularExpression("^(RESUBMIT_EVIDENCE|REPAIR_OR_REWORK|PHYSICAL_MEASUREMENT|DOCUMENT_SUBMISSION|SITE_INSPECTION|OTHER)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string ActionType,
    [Required(ErrorMessage = "Description is required")] string Description,
    [RegularExpression("^(CRITICAL|HIGH|MEDIUM|LOW)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? Priority,
    [RegularExpression("^(CRITICAL|HIGH|MEDIUM|LOW)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? Severity,
    string? AssignedInspectorId,
    DateTimeOffset? DueAt);
public record CreateEscalationRequest(
    [Required(ErrorMessage = "Escalation reason is required")] string EscalationReason,
    string? Severity,
    string? AssignedRole,
    string? AssignedReviewerId);
public record RecordDecisionRequest(
    [Required(ErrorMessage = "Decision type is required"), RegularExpression("^(APPROVED|REJECTED|REQUEST_MORE_EVIDENCE|REWORK_REQUIRED|NEEDS_PHYSICAL_INSPECTION|ESCALATED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string DecisionType,
    [Required(ErrorMessage = "Reason is required")] string Reason,
    string? Comments);
public record RecordMeasurementRequest(
    string? FindingId,
    [Required(ErrorMessage = "Measurement type is required"), RegularExpression("^(TRENCH_DEPTH|TRENCH_WIDTH|CABLE_DEPTH|BACKFILL_LAYER_THICKNESS|ASPHALT_THICKNESS|COMPACTION_TEST_RESULT|MATERIAL_TEST_RESULT|CUSTOM)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string MeasurementType,
    [Required(ErrorMessage = "Measured value is required")] double? MeasuredValue,
    [Required(ErrorMessage = "Unit is required"), RegularExpression("^(METERS|CENTIMETERS|MILLIMETERS|PERCENTAGE|MPA)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Unit,
    string? MeasurementMethod,
    string? InstrumentReference,
    string? CalibrationReference,
    string? SpecificationReference,
    string? SpecificationVersion,
    double? MinAcceptableValue,
    double? MaxAcceptableValue,
    string? Remarks,
    DateTimeOffset? MeasuredAt);
public record SubmitCorrectiveEvidenceRequest(
    [Required(ErrorMessage = "Evidence ID is required")] string EvidenceId,
    string? SubmissionType,
    string? Remarks,
    string? VendorNotes);
public record VerifyCorrectiveActionRequest(
    [Required(ErrorMessage = "Verification outcome status is required"), RegularExpression("^(OPEN|ASSIGNED|IN_PROGRESS|SUBMITTED_FOR_VERIFICATION|VERIFICATION_FAILED|VERIFIED|CLOSED|CANCELLED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Status,
    [Required(ErrorMessage = "Reviewer remarks are required")] string ReviewerRemarks);
public record VerifyMeasurementRequest(
    [Required(ErrorMessage = "Verification status is required"), RegularExpression("^(PENDING|VERIFIED_PASS|VERIFIED_FAIL|SPECIFICATION_REQUIRED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string VerificationStatus,
    string? Remarks);
public record AssociateMilestoneAssignmentsRequest(
    [MinLength(1, ErrorMessage = "At least one assignment ID is required"), Required(ErrorMessage = "At least one assignment ID is required")] string[] AssignmentIds);
public record AuthorizePaymentRequest(
    [Required(ErrorMessage = "Idempotency key is required to prevent duplicate authorizations")] string IdempotencyKey,
    decimal? AuthorizedAmount);
public record CreateAgreementRequest(
    [Required(ErrorMessage = "Project ID is mandatory")] string ProjectId,
    [Required(ErrorMessage = "Vendor ID is mandatory")] string VendorId,
    [Required(ErrorMessage = "Contract reference is mandatory")] string ContractReference,
    [Required(ErrorMessage = "Contract value is mandatory"), Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Contract value must be greater than zero")] decimal? ContractValue,
    string? Currency,
    string? PaymentTerms,
    [Range(typeof(decimal), "0", "100", ErrorMessage = "Retention percentage cannot be negative")] decimal? RetentionPercentage,
    [Range(typeof(decimal), "0", "100", ErrorMessage = "Tax percentage cannot be negative")] decimal? TaxPercentage,
    [Required(ErrorMessage = "Start date is mandatory")] DateOnly? StartDate,
    [Required(ErrorMessage = "End date is mandatory")] DateOnly? EndDate,
    string? SupportingDocumentUrl);
public record CreateMilestoneRequest(
    [Required(ErrorMessage = "Project ID is mandatory")] string ProjectId,
    [Required(ErrorMessage = "Agreement ID is mandatory")] string AgreementId,
    [Required(ErrorMessage = "Vendor ID is mandatory")] string VendorId,
    [Required(ErrorMessage = "Milestone name is mandatory")] string Name,
    string? Description,
    [Range(1, int.MaxValue, ErrorMessage = "Sequence number must be at least 1")] int? SequenceNumber,
    string? MilestoneType,
    [Required(ErrorMessage = "Milestone value is mandatory"), Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Milestone value must be greater than zero")] decimal? MilestoneValue,
    string? Currency,
    decimal? PercentageOfContract,
    DateOnly? PlannedStartDate,
    DateOnly? PlannedEndDate,
    [RegularExpression("^(SINGLE_PAYMENT|PARTIAL_ALLOWED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? PaymentPolicy,
    string[]? AssignmentIds);
public record FinancialDecisionRequest(
    [Required(ErrorMessage = "Decision type is mandatory"), RegularExpression("^(APPROVE|REJECT|REQUEST_CLARIFICATION|HOLD)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string DecisionType,
    [Required(ErrorMessage = "Reason is mandatory")] string Reason,
    string? Comments,
    decimal? ApprovedAmount);
public record SubmitClarificationRequest(
    [Required(ErrorMessage = "Clarification text is required")] string Clarification,
    string? SupportingDocumentUrl);
public record UpdateAgreementRequest(
    [Required(ErrorMessage = "Contract reference is mandatory")] string ContractReference,
    [Required(ErrorMessage = "Contract value is mandatory"), Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Contract value must be greater than zero")] decimal? ContractValue,
    string? PaymentTerms,
    [Range(typeof(decimal), "0", "100", ErrorMessage = "Retention percentage cannot be negative")] decimal? RetentionPercentage,
    [Range(typeof(decimal), "0", "100", ErrorMessage = "Tax percentage cannot be negative")] decimal? TaxPercentage,
    DateOnly? StartDate,
    DateOnly? EndDate,
    [RegularExpression("^(DRAFT|PENDING_APPROVAL|ACTIVE|ON_HOLD|EXPIRED|TERMINATED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? Status,
    string? SupportingDocumentUrl,
    [Required(ErrorMessage = "Change reason is required for versioning")] string ChangeReason);
public record UpdateMilestoneRequest(
    [Required(ErrorMessage = "Milestone name is mandatory")] string Name,
    string? Description,
    [Range(1, int.MaxValue, ErrorMessage = "Sequence number must be at least 1")] int? SequenceNumber,
    string? MilestoneType,
    [Required(ErrorMessage = "Milestone value is mandatory"), Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Milestone value must be greater than zero")] decimal? MilestoneValue,
    decimal? PercentageOfContract,
    DateOnly? PlannedStartDate,
    DateOnly? PlannedEndDate,
    DateOnly? ActualCompletionDate,
    [RegularExpression("^(DRAFT|SCHEDULED|IN_PROGRESS|PENDING_VERIFICATION|VERIFICATION_FAILED|ELIGIBLE_FOR_PAYMENT|PAYMENT_REQUESTED|PAYMENT_APPROVED|PARTIALLY_PAID|PAID|ON_HOLD|CANCELLED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? Status,
    [RegularExpression("^(SINGLE_PAYMENT|PARTIAL_ALLOWED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? PaymentPolicy);
public record VerifyInvoiceRequest(
    [Required(ErrorMessage = "Verification status is mandatory"), RegularExpression("^(VERIFIED|REJECTED|DISCREPANCY)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string VerificationStatus,
    string? VerificationReason);
public record AddCertificationRequest(
    [Required(ErrorMessage = "Certification type is required"), RegularExpression("^(GENERAL_CONSTRUCTION_SAFETY|ELECTRICAL_SAFETY|EXCAVATION_SAFETY|ROADWORK_SAFETY|PPE_TRAINING|WORKING_AT_HEIGHT|CONFINED_SPACE|FIRST_AID|HEAVY_EQUIPMENT_OPERATION)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string CertificationType,
    [Required(ErrorMessage = "Issuing authority is required")] string IssuingAuthority,
    string? CertificateNumber,
    [Required(ErrorMessage = "Issue date is required")] DateOnly? IssueDate,
    DateOnly? ExpiryDate,
    string? DocumentReference);
public record AssignWorkerRequest(
    [Required(ErrorMessage = "Project ID is required")] string ProjectId,
    [Required(ErrorMessage = "Work Zone ID is required")] string WorkZoneId,
    [Required(ErrorMessage = "Start date is required")] DateOnly? StartDate,
    [Required(ErrorMessage = "End date is required")] DateOnly? EndDate,
    string? RequiredRole);
public record ReactivateWorkerRequest(
    [Required(ErrorMessage = "Documented reactivation justification notes are mandatory")] string ResolutionNotes);
public record RegisterWorkerRequest(
    [Required(ErrorMessage = "Worker full name is required")] string FullName,
    [Required(ErrorMessage = "Mobile number is required")] string MobileNumber,
    string? Email,
    DateOnly? DateOfBirth,
    string? JobRole,
    string? SkillsExperience,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    string? VendorId,
    [Required(ErrorMessage = "Explicit privacy consent must be acknowledged")] bool? ConsentGranted,
    [RegularExpression("^(OFFLINE_UIDAI_XML_CONSENT|MANUAL_REVIEW|VOTER_ID|PASSPORT|DRIVING_LICENSE|POLICE_CLEARANCE_CERT)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? VerificationMethod,
    string? VerificationReference);
public record ReportIncidentRequest(
    string? ProjectId,
    string? WorkZoneId,
    string? WorkerId,
    [Required(ErrorMessage = "Incident type is required"), RegularExpression("^(SAFETY_VIOLATION|MISSING_PPE|UNAUTHORIZED_ACCESS|EQUIPMENT_MISUSE|ACCIDENT|NEAR_MISS|CERTIFICATION_BREACH)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string IncidentType,
    [Required(ErrorMessage = "Incident severity is required"), RegularExpression("^(LOW|MEDIUM|HIGH|CRITICAL)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Severity,
    [Required(ErrorMessage = "Incident description is required")] string Description,
    string? ImmediateActionTaken);
public record ResolveIncidentRequest(
    [Required(ErrorMessage = "Resolution details are required")] string Resolution,
    [Required(ErrorMessage = "Incident target status is required"), RegularExpression("^(REPORTED|ACKNOWLEDGED|UNDER_INVESTIGATION|ACTION_REQUIRED|RESOLVED|CLOSED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string IncidentStatus);
public record ReviewDocumentRequest(
    [Required(ErrorMessage = "Document status is required"), RegularExpression("^(PENDING|VERIFIED|REJECTED|REQUIRES_CORRECTION)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string DocumentStatus,
    string? ReviewNotes);
public record SiteCheckInRequest(
    [Required(ErrorMessage = "QR Token or Worker Code is required")] string TokenOrWorkerCode,
    [Required(ErrorMessage = "Project ID is required")] string ProjectId,
    string? WorkZoneId,
    string? DeviceReference);
public record SiteCheckOutRequest(
    [Required(ErrorMessage = "Site access ID or Worker Code is required")] string Identifier);
public record SuspendWorkerRequest(
    [Required(ErrorMessage = "Documented suspension reason is mandatory")] string Reason,
    DateOnly? ReviewDate);
public record UpdateVerificationRequest(
    [Required(ErrorMessage = "Verification status is required"), RegularExpression("^(NOT_SUBMITTED|PENDING|IN_REVIEW|VERIFIED|REJECTED|EXPIRED|REQUIRES_CORRECTION|UNAVAILABLE)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string VerificationStatus,
    string? ReviewNotes);
public record WorkerApprovalRequest(
    [Required(ErrorMessage = "Decision is required"), RegularExpression("^(APPROVED|REJECTED|CORRECTION_REQUESTED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Decision,
    [Required(ErrorMessage = "A documented reason or review justification is required")] string Reason);
public record CreateContractRequest(
    [Required(ErrorMessage = "Project ID is mandatory")] string ProjectId,
    string? ContractCode,
    [Required(ErrorMessage = "Contract title is mandatory")] string Title,
    string? ContractorId,
    [RegularExpression("^(CIVIL_INFRASTRUCTURE|ROAD_WORKS|OPTICAL_FIBER|WATER_SUPPLY_DRAINAGE|ELECTRICAL_GRID)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? ContractType,
    decimal? TotalValue,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? Description);
public record CreateRequirementRequest(
    [Required(ErrorMessage = "Work package is mandatory")] string WorkPackage,
    string? WorkZoneId,
    [Required(ErrorMessage = "Requirement title is mandatory")] string Title,
    [Required(ErrorMessage = "Requirement description is mandatory")] string Description,
    [RegularExpression("^(SPECIFICATION|TOLERANCE|SAFETY_RULE|MATERIAL_QUALITY|DIMENSIONAL|ENVIRONMENTAL)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? Category,
    [Required(ErrorMessage = "Acceptance criteria is mandatory")] string AcceptanceCriteria,
    string? MeasurementUnit,
    string? RequiredValue,
    string? PermittedTolerance,
    bool? Mandatory,
    bool? RequiresHumanInspection,
    bool? RequiresPhysicalMeasurement,
    [RegularExpression("^(PHYSICAL_MEASUREMENT|PHOTO_EVIDENCE|LAB_REPORT_VERIFICATION|ON_SITE_AUDIT)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? VerificationMethod);
public record ContractMeasurementRequest(
    [Required(ErrorMessage = "Measured value is mandatory")] string MeasuredValue,
    string? MeasurementUnit,
    [Required(ErrorMessage = "Measurement tool is mandatory")] string PhysicalMeasurementTool,
    string? MeasurementNotes);
public record WaiverRequest(
    [Required(ErrorMessage = "Documented waiver rationale is mandatory")] string WaiverReason);
public record CreateDefectRequest(
    string? EvidenceId,
    string? AssignmentId,
    [Required(ErrorMessage = "Project ID is mandatory")] string ProjectId,
    string? WorkZoneId,
    string? VendorId,
    [Required(ErrorMessage = "Defect category is mandatory"), RegularExpression("^(ROAD_CRACK|POTHOLE|SURFACE_DETERIORATION|WATER_ACCUMULATION|INCOMPLETE_CONSTRUCTION|MISSING_SAFETY_BARRIER|MATERIAL_IRREGULARITY|UNAUTHORIZED_DEVIATION)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Category,
    [RegularExpression("^(LOW|MEDIUM|HIGH|CRITICAL)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string? Severity,
    decimal? Confidence,
    string? BoundingBoxJson,
    string? ModelId,
    string? ModelVersion,
    [Required(ErrorMessage = "Defect description is mandatory")] string Description);
public record DefectStatusUpdateRequest(
    [Required(ErrorMessage = "New defect status is mandatory"), RegularExpression("^(DETECTED|UNDER_REVIEW|CONFIRMED|CORRECTIVE_ACTION_REQUIRED|REWORK_SUBMITTED|REINSPECTION|RESOLVED|REJECTED_AS_FALSE_POSITIVE|REOPENED|CLOSED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string NewStatus,
    string? ReviewNotes,
    string? ActionTaken);
public record RiskResolutionRequest(
    [Required(ErrorMessage = "Alert status is mandatory"), RegularExpression("^(ACTIVE|ACKNOWLEDGED|ACTION_IN_PROGRESS|RESOLVED|DISMISSED)$", ErrorMessage = "Malformed JSON request payload or unreadable input")] string Status,
    string? ResolutionNotes);