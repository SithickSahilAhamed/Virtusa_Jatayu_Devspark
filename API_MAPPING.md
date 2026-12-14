> **14 December 2026 update** | [SQL Server verification](SQL_SERVER_VERIFICATION.md) supersedes the earlier database, persistence, fallback and test status below. Earlier screenshots and parity counts are baseline evidence only. The current Angular build requires a real login. Historical data remains pending approval.

# HTTP contract inventory

Found 263 Java method and path combinations, including controller aliases and multi-verb actions. 263 have matching ASP.NET Core route declarations. 0 remain pending. Response codes record requests in the local test logs. A declaration or a single response does not establish payload, authorization or business parity. An em dash means untested. Source prefixes and verbs are preserved.

| Source | Verb | Path | Target in backend | Observed status |
|---|---|---|---|---|
| AuditController | GET | `/api/v1/audit-events` | AuditController in Audit.cs | 200 |
| AuditController | GET | `/api/v1/audit-events/{eventId}` | AuditController in Audit.cs | 200 |
| AuditController | GET | `/api/v1/audit-events/entity/{entityType}/{entityId}` | AuditController in Audit.cs | 200 |
| AuditController | GET | `/api/v1/audit-events/users/{userId}` | AuditController in Audit.cs | 200 |
| AuditController | GET | `/api/v1/projects/{projectId}/activity` | AuditController in Audit.cs | 200 |
| AuditController | GET | `/api/v1/vendors/{vendorId}/activity` | AuditController in Audit.cs | 200 |
| AuditController | GET | `/api/v1/audit-events/integrity` | AuditController in Audit.cs | 200 |
| AuditController | GET | `/api/v1/audit-events/integrity/{eventId}` | AuditController in Audit.cs | 200 |
| AuditController | POST | `/api/v1/audit-events/integrity/verify` | AuditController in Audit.cs | 200 |
| AiProcessingController | POST | `/api/v1/evidence/{evidenceId}/analyze` | AiProcessingController in Vision.cs | 200, 404 |
| AiProcessingController | GET | `/api/v1/evidence/{evidenceId}/analysis` | AiProcessingController in Vision.cs | 200, 404 |
| AiProcessingController | GET | `/api/v1/ai/inferences/{inferenceId}` | AiProcessingController in Vision.cs | 200, 404 |
| AiProcessingController | GET | `/api/v1/ai/models` | AiProcessingController in Vision.cs | 200 |
| OperationalAnalyticsController | GET | `/api/v1/analytics/dashboard/summary` | OperationalAnalyticsController in Analytics.cs | 200 |
| OperationalAnalyticsController | GET | `/api/v1/analytics/dashboard/work-status` | OperationalAnalyticsController in Analytics.cs | 200 |
| OperationalAnalyticsController | GET | `/api/v1/analytics/dashboard/quality` | OperationalAnalyticsController in Analytics.cs | 200 |
| OperationalAnalyticsController | GET | `/api/v1/analytics/dashboard/corrective-actions` | OperationalAnalyticsController in Analytics.cs | 200 |
| OperationalAnalyticsController | GET | `/api/v1/analytics/dashboard/financial` | OperationalAnalyticsController in Analytics.cs | 200 |
| ProjectAnalyticsController | GET | `/api/v1/analytics/projects` | ProjectAnalyticsController in Analytics.cs | 200 |
| ProjectAnalyticsController | GET | `/api/v1/analytics/projects/{projectId}` | ProjectAnalyticsController in Analytics.cs | 200 |
| ProjectAnalyticsController | GET | `/api/v1/analytics/projects/{projectId}/performance` | ProjectAnalyticsController in Analytics.cs | 200 |
| ReportExportController | GET | `/api/v1/reports` | ReportExportController in Reports.cs | 200 |
| ReportExportController | GET | `/api/v1/reports/jobs` | ReportExportController in Reports.cs | 200 |
| ReportExportController | POST | `/api/v1/reports/export` | ReportExportController in Reports.cs | 201, 403 |
| ReportExportController | GET | `/api/v1/reports/{reportId}` | ReportExportController in Reports.cs | 200 |
| ReportExportController | GET | `/api/v1/reports/jobs/{reportId}` | ReportExportController in Reports.cs | 200 |
| ReportExportController | GET | `/api/v1/reports/{reportId}/download` | ReportExportController in Reports.cs | 200, 403 |
| ReportExportController | GET | `/api/v1/reports/jobs/{reportId}/download` | ReportExportController in Reports.cs | 200 |
| ScoringConfigurationController | GET | `/api/v1/analytics/scoring-configurations` | ScoringConfigurationController in Analytics.cs | 200 |
| ScoringConfigurationController | GET | `/api/v1/analytics/scoring-configs` | ScoringConfigurationController in Analytics.cs | 200 |
| ScoringConfigurationController | GET | `/api/v1/analytics/scoring-configurations/active` | ScoringConfigurationController in Analytics.cs | 200 |
| ScoringConfigurationController | GET | `/api/v1/analytics/scoring-configs/active` | ScoringConfigurationController in Analytics.cs | 200 |
| ScoringConfigurationController | POST | `/api/v1/analytics/scoring-configurations` | ScoringConfigurationController in Analytics.cs | 201, 400 |
| ScoringConfigurationController | POST | `/api/v1/analytics/scoring-configs` | ScoringConfigurationController in Analytics.cs | 201, 400, 403 |
| ScoringConfigurationController | PATCH | `/api/v1/analytics/scoring-configurations/{configurationId}/activate` | ScoringConfigurationController in Analytics.cs | 200 |
| ScoringConfigurationController | POST | `/api/v1/analytics/scoring-configurations/{configurationId}/activate` | ScoringConfigurationController in Analytics.cs | 200 |
| ScoringConfigurationController | PATCH | `/api/v1/analytics/scoring-configs/{configurationId}/activate` | ScoringConfigurationController in Analytics.cs | 200 |
| ScoringConfigurationController | POST | `/api/v1/analytics/scoring-configs/{configurationId}/activate` | ScoringConfigurationController in Analytics.cs | 200 |
| VendorAnalyticsController | GET | `/api/v1/analytics/vendors` | VendorAnalyticsController in VendorAnalytics.cs | 200 |
| VendorAnalyticsController | GET | `/api/v1/analytics/vendors/{vendorId}` | VendorAnalyticsController in VendorAnalytics.cs | 200, 403 |
| VendorAnalyticsController | GET | `/api/v1/analytics/vendors/{vendorId}/performance` | VendorAnalyticsController in VendorAnalytics.cs | 200 |
| VendorAnalyticsController | GET | `/api/v1/analytics/vendors/comparison` | VendorAnalyticsController in VendorAnalytics.cs | 200 |
| VendorAnalyticsController | GET | `/api/v1/analytics/vendors/rankings` | VendorAnalyticsController in VendorAnalytics.cs | 200, 403 |
| AuthController | POST | `/api/auth/login` | AuthController in Identity.cs | 200, 400 |
| AuthController | POST | `/api/auth/register` | AuthController in Identity.cs | 201 |
| AuthController | POST | `/api/auth/refresh` | AuthController in Identity.cs | 200, 400, 401 |
| AuthController | POST | `/api/auth/logout` | AuthController in Identity.cs | 200 |
| AuthController | GET | `/api/auth/me` | AuthController in Identity.cs | 200, 401 |
| UserController | GET | `/api/users` | UserController in Identity.cs | 200, 403 |
| UserController | GET | `/api/users/{id}` | UserController in Identity.cs | 200 |
| UserController | POST | `/api/users` | UserController in Identity.cs | 201 |
| UserController | PATCH | `/api/users/{id}/status` | UserController in Identity.cs | 200, 400 |
| UserController | PATCH | `/api/users/{id}/role` | UserController in Identity.cs | 200, 400 |
| DashboardController | GET | `/api/v1/dashboard/summary` | DashboardController in Dashboard.cs | 200 |
| DashboardController | GET | `/api/v1/dashboard/assignment-distribution` | DashboardController in Dashboard.cs | 200 |
| DashboardController | GET | `/api/v1/dashboard/project-progress` | DashboardController in Dashboard.cs | 200 |
| DashboardController | GET | `/api/v1/dashboard/work-zones` | DashboardController in Dashboard.cs | 200, 403 |
| DashboardController | GET | `/api/v1/dashboard/dependency-monitoring` | DashboardController in Dashboard.cs | 200 |
| DashboardController | GET | `/api/v1/dashboard/vendor-workload` | DashboardController in Dashboard.cs | 200 |
| DashboardController | GET | `/api/v1/dashboard/recent-activity` | DashboardController in Dashboard.cs | 200 |
| DashboardController | GET | `/api/v1/dashboard/search` | DashboardController in Dashboard.cs | 200 |
| EvidenceController | POST | `/api/v1/work-assignments/{assignmentId}/evidence` | EvidenceController in Evidence.cs | 201 |
| EvidenceController | GET | `/api/v1/work-assignments/{assignmentId}/evidence` | EvidenceController in Evidence.cs | 200 |
| EvidenceController | GET | `/api/v1/evidence/{evidenceId}` | EvidenceController in Evidence.cs | 200 |
| EvidenceController | GET | `/api/v1/evidence/{evidenceId}/file` | EvidenceController in Evidence.cs | 200 |
| EvidenceController | GET | `/api/v1/evidence/{evidenceId}/preview` | EvidenceController in Evidence.cs | 200 |
| EvidenceController | GET | `/api/v1/evidence/{evidenceId}/integrity` | EvidenceController in Evidence.cs | 200 |
| EvidenceController | POST | `/api/v1/evidence/{evidenceId}/review` | EvidenceController in Evidence.cs | 200 |
| EvidenceController | DELETE | `/api/v1/evidence/{evidenceId}` | EvidenceController in Evidence.cs | 200 |
| FinanceReviewController | GET | `/api/v1/finance/review-queue` | FinanceReviewController in Finance.cs | 200 |
| FinanceReviewController | GET | `/api/v1/finance/payment-requests/{requestId}` | FinanceReviewController in Finance.cs | 200, 403 |
| FinanceReviewController | POST | `/api/v1/finance/payment-requests/{requestId}/verify-invoice` | FinanceReviewController in Finance.cs | 200 |
| FinanceReviewController | POST | `/api/v1/finance/payment-requests/{requestId}/decisions` | FinanceReviewController in Finance.cs | 200, 400 |
| FinanceReviewController | GET | `/api/v1/finance/payment-requests/{requestId}/decision-history` | FinanceReviewController in Finance.cs | 200 |
| FinanceReviewController | POST | `/api/v1/finance/payment-requests/{requestId}/authorize` | FinanceReviewController in Finance.cs | 200 |
| FinanceReviewController | GET | `/api/v1/finance/dashboard/summary` | FinanceReviewController in Finance.cs | 200 |
| PaymentAuthorizationController | GET | `/api/v1/payments` | PaymentAuthorizationController in Finance.cs | 200 |
| PaymentAuthorizationController | GET | `/api/v1/payments/{paymentId}` | PaymentAuthorizationController in Finance.cs | 200 |
| PaymentAuthorizationController | POST | `/api/v1/payments/{paymentId}/simulate-settlement` | PaymentAuthorizationController in Finance.cs | 200, 400 |
| PaymentAuthorizationController | GET | `/api/v1/payments/milestone/{milestoneId}` | PaymentAuthorizationController in Finance.cs | 200 |
| ProjectMilestoneController | POST | `/api/v1/milestones` | ProjectMilestoneController in Milestones.cs | 201, 403 |
| ProjectMilestoneController | PUT | `/api/v1/milestones/{milestoneId}` | ProjectMilestoneController in Milestones.cs | 200 |
| ProjectMilestoneController | GET | `/api/v1/milestones/{milestoneId}` | ProjectMilestoneController in Milestones.cs | 200 |
| ProjectMilestoneController | GET | `/api/v1/milestones` | ProjectMilestoneController in Milestones.cs | 200 |
| ProjectMilestoneController | GET | `/api/v1/milestones/project/{projectId}` | ProjectMilestoneController in Milestones.cs | 200 |
| ProjectMilestoneController | GET | `/api/v1/milestones/vendor/me` | ProjectMilestoneController in Milestones.cs | 200 |
| ProjectMilestoneController | POST | `/api/v1/milestones/{milestoneId}/assignments` | ProjectMilestoneController in Milestones.cs | 200 |
| ProjectMilestoneController | DELETE | `/api/v1/milestones/{milestoneId}/assignments/{assignmentId}` | ProjectMilestoneController in Milestones.cs | 200 |
| ProjectMilestoneController | GET | `/api/v1/milestones/{milestoneId}/eligibility` | ProjectMilestoneController in Milestones.cs | 200 |
| ProjectMilestoneController | POST | `/api/v1/milestones/{milestoneId}/evaluate-eligibility` | ProjectMilestoneController in Milestones.cs | 200 |
| VendorAgreementController | POST | `/api/v1/vendor-agreements` | VendorAgreementController in Agreements.cs | 201, 400, 403 |
| VendorAgreementController | PUT | `/api/v1/vendor-agreements/{agreementId}` | VendorAgreementController in Agreements.cs | 200 |
| VendorAgreementController | GET | `/api/v1/vendor-agreements/{agreementId}` | VendorAgreementController in Agreements.cs | 200 |
| VendorAgreementController | GET | `/api/v1/vendor-agreements` | VendorAgreementController in Agreements.cs | 200 |
| VendorAgreementController | GET | `/api/v1/vendor-agreements/{agreementId}/versions` | VendorAgreementController in Agreements.cs | 200 |
| VendorPaymentRequestController | POST | `/api/v1/payment-requests/milestone/{milestoneId}` | VendorPaymentRequestController in PaymentRequests.cs | 201, 400, 409 |
| VendorPaymentRequestController | GET | `/api/v1/payment-requests/{requestId}` | VendorPaymentRequestController in PaymentRequests.cs | 200 |
| VendorPaymentRequestController | GET | `/api/v1/payment-requests` | VendorPaymentRequestController in PaymentRequests.cs | 200 |
| VendorPaymentRequestController | GET | `/api/v1/payment-requests/vendor/me` | VendorPaymentRequestController in PaymentRequests.cs | 200 |
| VendorPaymentRequestController | POST | `/api/v1/payment-requests/{requestId}/clarification` | VendorPaymentRequestController in PaymentRequests.cs | 200 |
| HealthController | GET | `/api/health` | HealthController in Identity.cs | 200 |
| CorrectiveActionController | GET | `/api/v1/corrective-actions` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | GET | `/api/v1/corrective-actions/{actionId}` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | GET | `/api/v1/quality/assessments/{assessmentId}/corrective-actions` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | POST | `/api/v1/quality/assessments/{assessmentId}/corrective-actions` | CorrectiveActionController in CorrectiveActions.cs | 201 |
| CorrectiveActionController | POST | `/api/v1/corrective-actions/{actionId}/assign` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | PATCH | `/api/v1/corrective-actions/{actionId}/assign` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | POST | `/api/v1/corrective-actions/{actionId}/status` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | PATCH | `/api/v1/corrective-actions/{actionId}/status` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | POST | `/api/v1/corrective-actions/{actionId}/submit` | CorrectiveActionController in CorrectiveActions.cs | 200, 400 |
| CorrectiveActionController | POST | `/api/v1/corrective-actions/{actionId}/verify` | CorrectiveActionController in CorrectiveActions.cs | 200, 403 |
| CorrectiveActionController | PUT | `/api/v1/corrective-actions/{actionId}/verify` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | PATCH | `/api/v1/corrective-actions/{actionId}/verify` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | GET | `/api/v1/vendors/me/corrective-actions` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| CorrectiveActionController | GET | `/api/v1/corrective-actions/my-actions` | CorrectiveActionController in CorrectiveActions.cs | 200 |
| HumanReviewController | GET | `/api/v1/human-reviews` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | GET | `/api/v1/human-reviews/{reviewId}` | HumanReviewController in Reviews.cs | 200, 403 |
| HumanReviewController | GET | `/api/v1/quality/assessments/{assessmentId}/review` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | GET | `/api/v1/quality/assessments/{assessmentId}/human-review` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | GET | `/api/v1/human-reviews/assessment/{assessmentId}` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | POST | `/api/v1/quality/assessments/{assessmentId}/human-review` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | POST | `/api/v1/human-reviews/{reviewId}/assign` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | PATCH | `/api/v1/human-reviews/{reviewId}/assign` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | POST | `/api/v1/human-reviews/{reviewId}/decisions` | HumanReviewController in Reviews.cs | 201, 400, 403 |
| HumanReviewController | GET | `/api/v1/human-reviews/{reviewId}/decisions` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | GET | `/api/v1/human-reviews/{reviewId}/decision-history` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | GET | `/api/v1/quality/assessments/{assessmentId}/decisions` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | GET | `/api/v1/quality/assessments/{assessmentId}/decision-history` | HumanReviewController in Reviews.cs | 200 |
| HumanReviewController | POST | `/api/v1/human-reviews/{reviewId}/escalate` | HumanReviewController in Reviews.cs | 201 |
| PhysicalMeasurementController | POST | `/api/v1/quality/assessments/{assessmentId}/measurements` | PhysicalMeasurementController in Measurements.cs | 201, 400 |
| PhysicalMeasurementController | GET | `/api/v1/quality/assessments/{assessmentId}/measurements` | PhysicalMeasurementController in Measurements.cs | 200 |
| PhysicalMeasurementController | POST | `/api/v1/quality/measurements/{measurementId}/verify` | PhysicalMeasurementController in Measurements.cs | 200 |
| PhysicalMeasurementController | PATCH | `/api/v1/quality/measurements/{measurementId}/verify` | PhysicalMeasurementController in Measurements.cs | 200 |
| PhysicalMeasurementController | PUT | `/api/v1/quality/measurements/{measurementId}/verify` | PhysicalMeasurementController in Measurements.cs | 200 |
| PhysicalMeasurementController | POST | `/api/v1/measurements/{measurementId}/verify` | PhysicalMeasurementController in Measurements.cs | 200 |
| PhysicalMeasurementController | PATCH | `/api/v1/measurements/{measurementId}/verify` | PhysicalMeasurementController in Measurements.cs | 200 |
| PhysicalMeasurementController | PUT | `/api/v1/measurements/{measurementId}/verify` | PhysicalMeasurementController in Measurements.cs | 200 |
| ContractIntelligenceController | POST | `/api/v1/intelligence/contracts` | ContractIntelligenceController in Contracts.cs | 201, 403 |
| ContractIntelligenceController | GET | `/api/v1/intelligence/contracts/{id}` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | GET | `/api/v1/intelligence/contracts` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | POST | `/api/v1/intelligence/contracts/{id}/documents` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | POST | `/api/v1/intelligence/contracts/{id}/requirements` | ContractIntelligenceController in Contracts.cs | 201 |
| ContractIntelligenceController | GET | `/api/v1/intelligence/contracts/{id}/requirements` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | GET | `/api/v1/intelligence/projects/{projectId}/requirements` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | GET | `/api/v1/intelligence/requirements` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | PATCH | `/api/v1/intelligence/requirements/{id}/approve` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | PATCH | `/api/v1/intelligence/requirements/{id}/reject` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | GET | `/api/v1/intelligence/requirements/{requirementId}/evidence` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | POST | `/api/v1/intelligence/requirements/evidence/{id}/measurement` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | POST | `/api/v1/intelligence/requirements/evidence/{id}/waive` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | GET | `/api/v1/intelligence/projects/{projectId}/compliance` | ContractIntelligenceController in Contracts.cs | 200 |
| ContractIntelligenceController | GET | `/api/v1/intelligence/contracts/summary` | ContractIntelligenceController in Contracts.cs | 200 |
| DefectIntelligenceController | POST | `/api/v1/intelligence/defects` | DefectIntelligenceController in Defects.cs | 201, 403 |
| DefectIntelligenceController | GET | `/api/v1/intelligence/defects` | DefectIntelligenceController in Defects.cs | 200 |
| DefectIntelligenceController | GET | `/api/v1/intelligence/defects/{id}` | DefectIntelligenceController in Defects.cs | 200 |
| DefectIntelligenceController | GET | `/api/v1/intelligence/defects/{id}/recurrence-candidates` | DefectIntelligenceController in Defects.cs | 200 |
| DefectIntelligenceController | PATCH | `/api/v1/intelligence/defects/{id}/status` | DefectIntelligenceController in Defects.cs | 200 |
| DefectIntelligenceController | POST | `/api/v1/intelligence/defects/recurrence/{candidateId}/confirm` | DefectIntelligenceController in Defects.cs | 200 |
| DefectIntelligenceController | GET | `/api/v1/intelligence/defects/summary` | DefectIntelligenceController in Defects.cs | 200 |
| DefectIntelligenceController | GET | `/api/v1/intelligence/defects/vendor-scorecard/{vendorId}` | DefectIntelligenceController in Defects.cs | 200 |
| IntelligenceSuiteController | GET | `/api/v1/intelligence/overview` | IntelligenceSuiteController in Risk.cs | 200 |
| PredictiveRiskController | POST | `/api/v1/intelligence/risk/evaluate` | PredictiveRiskController in Risk.cs | 201, 403 |
| PredictiveRiskController | GET | `/api/v1/intelligence/risk/assessments/latest` | PredictiveRiskController in Risk.cs | 200 |
| PredictiveRiskController | GET | `/api/v1/intelligence/risk/alerts` | PredictiveRiskController in Risk.cs | 200 |
| PredictiveRiskController | GET | `/api/v1/intelligence/risk/alerts/{id}` | PredictiveRiskController in Risk.cs | 200 |
| PredictiveRiskController | PATCH | `/api/v1/intelligence/risk/alerts/{id}/status` | PredictiveRiskController in Risk.cs | 200 |
| PredictiveRiskController | GET | `/api/v1/intelligence/risk/dashboard` | PredictiveRiskController in Risk.cs | 200 |
| ProjectController | POST | `/api/v1/projects` | ProjectController in Portfolio.cs | 201, 400 |
| ProjectController | POST | `/api/projects` | ProjectController in Portfolio.cs | 201 |
| ProjectController | GET | `/api/v1/projects` | ProjectController in Portfolio.cs | 200 |
| ProjectController | GET | `/api/projects` | ProjectController in Portfolio.cs | 200 |
| ProjectController | GET | `/api/v1/projects/{id}` | ProjectController in Portfolio.cs | 200 |
| ProjectController | GET | `/api/projects/{id}` | ProjectController in Portfolio.cs | 200 |
| ProjectController | PUT | `/api/v1/projects/{id}` | ProjectController in Portfolio.cs | 200 |
| ProjectController | PUT | `/api/projects/{id}` | ProjectController in Portfolio.cs | 200 |
| ProjectController | PATCH | `/api/v1/projects/{id}/status` | ProjectController in Portfolio.cs | 200 |
| ProjectController | PATCH | `/api/projects/{id}/status` | ProjectController in Portfolio.cs | 200 |
| ProjectController | PUT | `/api/v1/projects/{id}/manager` | ProjectController in Portfolio.cs | 200 |
| ProjectController | PUT | `/api/projects/{id}/manager` | ProjectController in Portfolio.cs | 200 |
| ProjectController | POST | `/api/v1/projects/{projectId}/vendors` | ProjectController in Portfolio.cs | 201 |
| ProjectController | POST | `/api/projects/{projectId}/vendors` | ProjectController in Portfolio.cs | 201 |
| ProjectController | DELETE | `/api/v1/projects/{projectId}/vendors/{vendorId}` | ProjectController in Portfolio.cs | 200 |
| ProjectController | DELETE | `/api/projects/{projectId}/vendors/{vendorId}` | ProjectController in Portfolio.cs | 200 |
| QualityInspectionController | POST | `/api/v1/work-assignments/{assignmentId}/quality-assessments` | QualityInspectionController in Quality.cs | 200, 403 |
| QualityInspectionController | GET | `/api/v1/work-assignments/{assignmentId}/quality-assessments` | QualityInspectionController in Quality.cs | 200 |
| QualityInspectionController | GET | `/api/v1/quality/assessments/{assessmentId}` | QualityInspectionController in Quality.cs | 200, 404 |
| QualityInspectionController | POST | `/api/v1/quality/assessments/{assessmentId}/reassess` | QualityInspectionController in Quality.cs | 200 |
| QualityInspectionController | GET | `/api/v1/quality/assessments/{assessmentId}/revisions` | QualityInspectionController in Quality.cs | 200 |
| QualityInspectionController | GET | `/api/v1/quality/templates` | QualityInspectionController in Quality.cs | 200 |
| VendorController | POST | `/api/v1/vendors` | VendorController in Vendors.cs | 201, 400 |
| VendorController | POST | `/api/vendors` | VendorController in Vendors.cs | 201 |
| VendorController | GET | `/api/v1/vendors` | VendorController in Vendors.cs | 200 |
| VendorController | GET | `/api/vendors` | VendorController in Vendors.cs | 200 |
| VendorController | GET | `/api/v1/vendors/{id}` | VendorController in Vendors.cs | 200 |
| VendorController | GET | `/api/vendors/{id}` | VendorController in Vendors.cs | 200 |
| VendorController | PUT | `/api/v1/vendors/{id}` | VendorController in Vendors.cs | 200 |
| VendorController | PUT | `/api/vendors/{id}` | VendorController in Vendors.cs | 200 |
| VendorController | PATCH | `/api/v1/vendors/{id}/status` | VendorController in Vendors.cs | 200 |
| VendorController | PATCH | `/api/vendors/{id}/status` | VendorController in Vendors.cs | 200 |
| WorkAssignmentController | POST | `/api/v1/work-assignments` | WorkAssignmentController in Assignments.cs | 201, 400 |
| WorkAssignmentController | GET | `/api/v1/work-assignments` | WorkAssignmentController in Assignments.cs | 200 |
| WorkAssignmentController | GET | `/api/v1/work-assignments/{id}` | WorkAssignmentController in Assignments.cs | 200 |
| WorkAssignmentController | PUT | `/api/v1/work-assignments/{id}` | WorkAssignmentController in Assignments.cs | 200 |
| WorkAssignmentController | PATCH | `/api/v1/work-assignments/{id}/status` | WorkAssignmentController in Assignments.cs | 200, 400 |
| WorkAssignmentController | POST | `/api/v1/work-assignments/{id}/cancel` | WorkAssignmentController in Assignments.cs | 200 |
| WorkAssignmentController | POST | `/api/v1/work-assignments/validate` | WorkDependencyController in Dependencies.cs | 200, 404 |
| WorkAssignmentController | POST | `/api/v1/work-assignments/{id}/release` | WorkAssignmentController in Assignments.cs | 200, 400 |
| WorkAssignmentController | GET | `/api/v1/vendors/me/work-assignments` | WorkAssignmentController in Assignments.cs | 200, 403 |
| WorkDependencyController | GET | `/api/v1/work-dependencies` | WorkDependencyController in Dependencies.cs | 200 |
| WorkDependencyController | GET | `/api/v1/work-dependencies/work-type/{workType}` | WorkDependencyController in Dependencies.cs | 200 |
| WorkDependencyController | GET | `/api/v1/work-dependencies/{id}` | WorkDependencyController in Dependencies.cs | 200 |
| WorkDependencyController | POST | `/api/v1/work-dependencies` | WorkDependencyController in Dependencies.cs | 201, 409 |
| WorkDependencyController | PUT | `/api/v1/work-dependencies/{id}` | WorkDependencyController in Dependencies.cs | 200 |
| WorkDependencyController | PATCH | `/api/v1/work-dependencies/{id}/status` | WorkDependencyController in Dependencies.cs | 200 |
| WorkerTrustController | POST | `/api/v1/workertrust/workers` | WorkerTrustController in Workers.cs | 201, 400 |
| WorkerTrustController | POST | `/api/workertrust/workers` | WorkerTrustController in Workers.cs | 201, 400 |
| WorkerTrustController | GET | `/api/v1/workertrust/workers` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/workertrust/workers` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/v1/workertrust/workers/{id}` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/workertrust/workers/{id}` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/v1/workertrust/workers/{id}/documents` | WorkerTrustController in Workers.cs | 201 |
| WorkerTrustController | POST | `/api/workertrust/workers/{id}/documents` | WorkerTrustController in Workers.cs | 201 |
| WorkerTrustController | PATCH | `/api/v1/workertrust/documents/{documentId}/review` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | PATCH | `/api/workertrust/documents/{documentId}/review` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | PATCH | `/api/v1/workertrust/verifications/{verificationId}/review` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | PATCH | `/api/workertrust/verifications/{verificationId}/review` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/v1/workertrust/workers/{id}/certifications` | WorkerTrustController in Workers.cs | 201 |
| WorkerTrustController | POST | `/api/workertrust/workers/{id}/certifications` | WorkerTrustController in Workers.cs | 201 |
| WorkerTrustController | PATCH | `/api/v1/workertrust/certifications/{certId}/verify` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | PATCH | `/api/workertrust/certifications/{certId}/verify` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/v1/workertrust/workers/{id}/approval` | WorkerTrustController in Workers.cs | 200, 403 |
| WorkerTrustController | POST | `/api/workertrust/workers/{id}/approval` | WorkerTrustController in Workers.cs | 200, 403 |
| WorkerTrustController | POST | `/api/v1/workertrust/workers/{id}/suspend` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/workertrust/workers/{id}/suspend` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/v1/workertrust/workers/{id}/reactivate` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/workertrust/workers/{id}/reactivate` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/v1/workertrust/workers/{id}/qr-badge` | WorkerTrustController in Workers.cs | 200, 400 |
| WorkerTrustController | GET | `/api/workertrust/workers/{id}/qr-badge` | WorkerTrustController in Workers.cs | 200, 400 |
| WorkerTrustController | POST | `/api/v1/workertrust/workers/{id}/assignments` | WorkerTrustController in Workers.cs | 201, 400 |
| WorkerTrustController | POST | `/api/workertrust/workers/{id}/assignments` | WorkerTrustController in Workers.cs | 201, 400 |
| WorkerTrustController | DELETE | `/api/v1/workertrust/assignments/{assignmentId}` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | DELETE | `/api/workertrust/assignments/{assignmentId}` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/v1/workertrust/site-access/check-in` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/workertrust/site-access/check-in` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/v1/workertrust/site-access/check-out` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/workertrust/site-access/check-out` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/v1/workertrust/site-access/emergency-headcount` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/workertrust/site-access/emergency-headcount` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/v1/workertrust/site-access/attendance` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/workertrust/site-access/attendance` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | POST | `/api/v1/workertrust/incidents` | WorkerTrustController in Workers.cs | 201 |
| WorkerTrustController | POST | `/api/workertrust/incidents` | WorkerTrustController in Workers.cs | 201 |
| WorkerTrustController | GET | `/api/v1/workertrust/incidents` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/workertrust/incidents` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | PATCH | `/api/v1/workertrust/incidents/{id}/resolve` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | PATCH | `/api/workertrust/incidents/{id}/resolve` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/v1/workertrust/analytics` | WorkerTrustController in Workers.cs | 200 |
| WorkerTrustController | GET | `/api/workertrust/analytics` | WorkerTrustController in Workers.cs | 200 |
| WorkZoneController | POST | `/api/v1/work-zones` | WorkZoneController in Zones.cs | 201, 400 |
| WorkZoneController | GET | `/api/v1/work-zones` | WorkZoneController in Zones.cs | 200 |
| WorkZoneController | GET | `/api/v1/work-zones/{id}` | WorkZoneController in Zones.cs | 200 |
| WorkZoneController | PUT | `/api/v1/work-zones/{id}` | WorkZoneController in Zones.cs | 200 |
| WorkZoneController | PATCH | `/api/v1/work-zones/{id}/status` | WorkZoneController in Zones.cs | 200, 409 |
