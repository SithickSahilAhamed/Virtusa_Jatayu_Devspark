# S01 access matrix

The inventory below comes from ASP.NET endpoint metadata on the changed build. There are 273 method and path pairs on 32 controllers. Six new pairs extend the previous 267. No public scope oracle was added.

## Effective identity

| Login role | Synthetic member | Mandate | Expected boundary |
| --- | --- | --- | --- |
| PLATFORM_ADMIN | admin | ADMIN, platform | Account administration and own profile. No operational grant, media, approvals or expenditure. |
| PROJECT_MANAGER | officer | MANAGE, authority, shared project | Project administration and scoped issuance or revocation. No review authority. |
| PROJECT_MANAGER | submitter | SUBMIT and REVIEW, authority, shared | Cannot sign own evidence in another capacity. |
| FIELD_ENGINEER | reviewer and alternate | REVIEW, authority, shared | Read scoped work and evidence. Only the task holder with an independent grant may sign. |
| FIELD_ENGINEER | disabled | none | Invalid login. |
| FINANCE_OFFICER | finance | FINANCE, authority, shared | Scoped queue, separate verification required for decisions. No field review. |
| VENDOR | vendorA and vendorB | SUBMIT, A or B | Own vendor, associated shared and private projects, own work and media. |

The platform ADMIN mandate is explicitly global for account administration. It is created by the operator fixture. The grant endpoint cannot issue ADMIN or MANAGE. A public registration receives the compatibility VENDOR label and no party membership. An issuer can work only within its own project, party, dates and existing membership. The active project is derived from the mandate. For vendors the persisted vendor link and active project association further narrow it. If two different parties remain active for one actor, the operational policy denies the ambiguous request. The model supports project and platform mandates. It cannot yet express every future contract or partial-extent mandate.

## Enforcement and limits

* Identity.cs and Program.cs validate the user and current refresh-token row. Auth endpoints exposing profile and activity use the authenticated subject. User endpoints require ADMIN. DelegationsController restricts lists to the actor and grants under its MANAGE mandate.
* DecisionGuard.cs runs before controller execution. ScopePolicy.cs resolves current rights. RecordFilters.cs filters SQL roots for projects, vendors, assignments, zones, evidence, related results, workers, aggregate inputs and report jobs. It checks project and vendor fields on writes. Identity tables, global lookup configuration, templates and the chain head have separate access paths. Project filters do not substitute for independent checks on every linked foreign key.
* Reports.cs constrains list, detail and download aliases by requester and effective scope fingerprint. A change makes prior results unavailable. Legacy exports without a fingerprint fail closed. Responses use no-store. Internal audit recording uses a separate context. The grant event and authentication audit for a decision share its SQL transaction.
* Privileged means the decision filter also requires a session-bound proof. The HTTP path, including the target and query, verb, grant identity and revision, operation ID, target revision and request content digest are bound. Scope is checked again at commit. Existing endpoints have different revision support. The new proof check alone does not establish optimistic concurrency for every earlier workflow.
* Positive and negative probes are in tests/access.mjs, transitions.mjs, browser.mjs, registration.mjs, open-session.mjs, handoff.mjs, expiry.mjs and PolicyChecks.cs. A route inventory row is a policy classification. It does not certify a successful API test. The legacy client scripts that use platform-wide administrative powers are not acceptance evidence.
* Ownership for follow-up belongs to the identity lead and each controller owner. Recheck every row marked NOT RUN, nested references, all status aliases, user metadata projections, inspection reassignment, cross-party writes, configuration access and former admin-only operations with dedicated operational grants. Expand the browser role-change check to additional protected pages and downloads.

## Runtime inventory

tests/routes.mjs verified anonymous denial across all 267 protected pairs. The probe column below covers additional handler-specific checks. NOT RUN indicates no dedicated scenario beyond that boundary. A probe can test only denial or one branch of a handler.

| Method and path | Category | Handler | File | Probe |
| --- | --- | --- | --- | --- |
| `GET /api/v1/ai/inferences/{inferenceId}` | Scoped read | AiProcessing.Get | backend/Vision.cs | NOT RUN |
| `GET /api/v1/ai/models` | Scoped read | AiProcessing.Models | backend/Vision.cs | NOT RUN |
| `GET /api/v1/evidence/{evidenceId}/analysis` | Scoped read | AiProcessing.List | backend/Vision.cs | NOT RUN |
| `POST /api/v1/evidence/{evidenceId}/analyze` | Scoped write | AiProcessing.Analyze | backend/Vision.cs | NOT RUN |
| `GET /api/v1/audit-events` | Scoped read | Audit.Search | backend/Audit.cs | NOT RUN |
| `GET /api/v1/audit-events/entity/{entityType}/{entityId}` | Scoped read | Audit.Entity | backend/Audit.cs | NOT RUN |
| `GET /api/v1/audit-events/integrity` | Scoped read | Audit.Integrity | backend/Audit.cs | NOT RUN |
| `POST /api/v1/audit-events/integrity/verify` | Scoped write | Audit.Verify | backend/Audit.cs | NOT RUN |
| `GET /api/v1/audit-events/integrity/{eventId}` | Scoped read | Audit.Check | backend/Audit.cs | NOT RUN |
| `GET /api/v1/audit-events/users/{userId}` | Scoped read | Audit.UserLog | backend/Audit.cs | NOT RUN |
| `GET /api/v1/audit-events/{eventId}` | Scoped read | Audit.Detail | backend/Audit.cs | NOT RUN |
| `GET /api/v1/projects/{projectId}/activity` | Scoped read | Audit.Project | backend/Audit.cs | NOT RUN |
| `GET /api/v1/vendors/{vendorId}/activity` | Scoped read | Audit.Vendor | backend/Audit.cs | NOT RUN |
| `POST /api/auth/login` | Narrowly public | Auth.Login | backend/Identity.cs | access.mjs |
| `POST /api/auth/logout` | Narrowly public | Auth.Logout | backend/Identity.cs | access.mjs |
| `GET /api/auth/me` | Scoped read | Auth.Me | backend/Identity.cs | access.mjs |
| `PATCH /api/auth/me` | Scoped write | Auth.Edit | backend/Identity.cs | registration.mjs |
| `GET /api/auth/me/activity` | Scoped read | Auth.Activity | backend/Identity.cs | registration.mjs |
| `POST /api/auth/refresh` | Narrowly public | Auth.Refresh | backend/Identity.cs | access.mjs |
| `POST /api/auth/register` | Narrowly public | Auth.Register | backend/Identity.cs | registration.mjs |
| `GET /api/v1/intelligence/contracts` | Scoped read | ContractIntelligence.List | backend/Contracts.cs | NOT RUN |
| `POST /api/v1/intelligence/contracts` | Scoped write | ContractIntelligence.Create | backend/Contracts.cs | NOT RUN |
| `GET /api/v1/intelligence/contracts/summary` | Scoped read | ContractIntelligence.Summary | backend/Contracts.cs | NOT RUN |
| `GET /api/v1/intelligence/contracts/{id}` | Scoped read | ContractIntelligence.Get | backend/Contracts.cs | NOT RUN |
| `POST /api/v1/intelligence/contracts/{id}/documents` | Scoped write | ContractIntelligence.Upload | backend/Contracts.cs | NOT RUN |
| `GET /api/v1/intelligence/contracts/{id}/requirements` | Scoped read | ContractIntelligence.ForContract | backend/Contracts.cs | NOT RUN |
| `POST /api/v1/intelligence/contracts/{id}/requirements` | Scoped write | ContractIntelligence.CreateRequirement | backend/Contracts.cs | NOT RUN |
| `GET /api/v1/intelligence/projects/{projectId}/compliance` | Scoped read | ContractIntelligence.Summary | backend/Contracts.cs | NOT RUN |
| `GET /api/v1/intelligence/projects/{projectId}/requirements` | Scoped read | ContractIntelligence.Requirements | backend/Contracts.cs | NOT RUN |
| `GET /api/v1/intelligence/requirements` | Scoped read | ContractIntelligence.Requirements | backend/Contracts.cs | NOT RUN |
| `POST /api/v1/intelligence/requirements/evidence/{id}/measurement` | Scoped write | ContractIntelligence.Measure | backend/Contracts.cs | NOT RUN |
| `POST /api/v1/intelligence/requirements/evidence/{id}/waive` | Scoped write | ContractIntelligence.Waive | backend/Contracts.cs | NOT RUN |
| `PATCH /api/v1/intelligence/requirements/{id}/approve` | Scoped write | ContractIntelligence.Review | backend/Contracts.cs | NOT RUN |
| `PATCH /api/v1/intelligence/requirements/{id}/reject` | Scoped write | ContractIntelligence.Review | backend/Contracts.cs | NOT RUN |
| `GET /api/v1/intelligence/requirements/{requirementId}/evidence` | Scoped read | ContractIntelligence.EvidenceList | backend/Contracts.cs | NOT RUN |
| `GET /api/v1/corrective-actions` | Scoped read | CorrectiveAction.Queue | backend/CorrectiveActions.cs | NOT RUN |
| `GET /api/v1/corrective-actions/my-actions` | Scoped read | CorrectiveAction.Mine | backend/CorrectiveActions.cs | NOT RUN |
| `GET /api/v1/corrective-actions/{actionId}` | Scoped read | CorrectiveAction.Detail | backend/CorrectiveActions.cs | NOT RUN |
| `PATCH /api/v1/corrective-actions/{actionId}/assign` | Scoped write | CorrectiveAction.Assign | backend/CorrectiveActions.cs | NOT RUN |
| `POST /api/v1/corrective-actions/{actionId}/assign` | Scoped write | CorrectiveAction.Assign | backend/CorrectiveActions.cs | NOT RUN |
| `PATCH /api/v1/corrective-actions/{actionId}/status` | Scoped write | CorrectiveAction.Change | backend/CorrectiveActions.cs | NOT RUN |
| `POST /api/v1/corrective-actions/{actionId}/status` | Scoped write | CorrectiveAction.Change | backend/CorrectiveActions.cs | NOT RUN |
| `POST /api/v1/corrective-actions/{actionId}/submit` | Scoped write | CorrectiveAction.Submit | backend/CorrectiveActions.cs | NOT RUN |
| `PATCH /api/v1/corrective-actions/{actionId}/verify` | Scoped write | CorrectiveAction.Verify | backend/CorrectiveActions.cs | NOT RUN |
| `POST /api/v1/corrective-actions/{actionId}/verify` | Scoped write | CorrectiveAction.Verify | backend/CorrectiveActions.cs | NOT RUN |
| `PUT /api/v1/corrective-actions/{actionId}/verify` | Scoped write | CorrectiveAction.Verify | backend/CorrectiveActions.cs | NOT RUN |
| `GET /api/v1/quality/assessments/{assessmentId}/corrective-actions` | Scoped read | CorrectiveAction.List | backend/CorrectiveActions.cs | NOT RUN |
| `POST /api/v1/quality/assessments/{assessmentId}/corrective-actions` | Scoped write | CorrectiveAction.Create | backend/CorrectiveActions.cs | NOT RUN |
| `GET /api/v1/vendors/me/corrective-actions` | Scoped read | CorrectiveAction.Mine | backend/CorrectiveActions.cs | NOT RUN |
| `GET /api/v1/dashboard/assignment-distribution` | Scoped read | Dashboard.Distribution | backend/Dashboard.cs | NOT RUN |
| `GET /api/v1/dashboard/dependency-monitoring` | Scoped read | Dashboard.Dependencies | backend/Dashboard.cs | NOT RUN |
| `GET /api/v1/dashboard/project-progress` | Scoped read | Dashboard.Progress | backend/Dashboard.cs | NOT RUN |
| `GET /api/v1/dashboard/recent-activity` | Scoped read | Dashboard.Activity | backend/Dashboard.cs | NOT RUN |
| `GET /api/v1/dashboard/search` | Scoped read | Dashboard.Search | backend/Dashboard.cs | NOT RUN |
| `GET /api/v1/dashboard/summary` | Scoped read | Dashboard.Summary | backend/Dashboard.cs | NOT RUN |
| `GET /api/v1/dashboard/vendor-workload` | Scoped read | Dashboard.Workload | backend/Dashboard.cs | NOT RUN |
| `GET /api/v1/dashboard/work-zones` | Scoped read | Dashboard.Zones | backend/Dashboard.cs | NOT RUN |
| `GET /api/v1/intelligence/defects` | Scoped read | DefectIntelligence.List | backend/Defects.cs | NOT RUN |
| `POST /api/v1/intelligence/defects` | Scoped write | DefectIntelligence.Create | backend/Defects.cs | NOT RUN |
| `POST /api/v1/intelligence/defects/recurrence/{candidateId}/confirm` | Scoped write | DefectIntelligence.Confirm | backend/Defects.cs | NOT RUN |
| `GET /api/v1/intelligence/defects/summary` | Scoped read | DefectIntelligence.Summary | backend/Defects.cs | NOT RUN |
| `GET /api/v1/intelligence/defects/vendor-scorecard/{vendorId}` | Scoped read | DefectIntelligence.Scorecard | backend/Defects.cs | NOT RUN |
| `GET /api/v1/intelligence/defects/{id}` | Scoped read | DefectIntelligence.Get | backend/Defects.cs | NOT RUN |
| `GET /api/v1/intelligence/defects/{id}/recurrence-candidates` | Scoped read | DefectIntelligence.Candidates | backend/Defects.cs | NOT RUN |
| `PATCH /api/v1/intelligence/defects/{id}/status` | Scoped write | DefectIntelligence.Update | backend/Defects.cs | NOT RUN |
| `GET /api/v1/delegations` | Scoped read | Delegations.List | backend/Delegations.cs | transitions.mjs |
| `POST /api/v1/delegations` | Administrative | Delegations.Assign | backend/Delegations.cs | transitions.mjs |
| `GET /api/v1/delegations/history` | Scoped read | Delegations.History | backend/Delegations.cs | access.mjs |
| `POST /api/v1/delegations/revoke` | Administrative | Delegations.Revoke | backend/Delegations.cs | transitions.mjs |
| `POST /api/v1/delegations/step-up` | Administrative | Delegations.StepUp | backend/Delegations.cs | transitions.mjs |
| `GET /api/v1/evidence` | Scoped read | Evidence.List | backend/Evidence.cs | access.mjs |
| `DELETE /api/v1/evidence/{evidenceId}` | Scoped write | Evidence.Withdraw | backend/Evidence.cs | access.mjs |
| `GET /api/v1/evidence/{evidenceId}` | Scoped read | Evidence.Detail | backend/Evidence.cs | access.mjs |
| `GET /api/v1/evidence/{evidenceId}/file` | Protected file or export | Evidence.Download | backend/Evidence.cs | access.mjs |
| `GET /api/v1/evidence/{evidenceId}/integrity` | Scoped read | Evidence.Integrity | backend/Evidence.cs | access.mjs |
| `GET /api/v1/evidence/{evidenceId}/preview` | Protected file or export | Evidence.Preview | backend/Evidence.cs | access.mjs |
| `POST /api/v1/evidence/{evidenceId}/review` | Scoped write | Evidence.Review | backend/Evidence.cs | transitions.mjs |
| `GET /api/v1/work-assignments/{assignmentId}/evidence` | Scoped read | Evidence.List | backend/Evidence.cs | NOT RUN |
| `POST /api/v1/work-assignments/{assignmentId}/evidence` | Scoped write | Evidence.Upload | backend/Evidence.cs | NOT RUN |
| `GET /api/v1/finance/dashboard/summary` | Scoped read | FinanceReview.Dashboard | backend/Finance.cs | NOT RUN |
| `GET /api/v1/finance/payment-requests/{requestId}` | Scoped read | FinanceReview.Get | backend/Finance.cs | NOT RUN |
| `POST /api/v1/finance/payment-requests/{requestId}/authorize` | Scoped write | FinanceReview.Issue | backend/Finance.cs | NOT RUN |
| `GET /api/v1/finance/payment-requests/{requestId}/decision-history` | Scoped read | FinanceReview.Decisions | backend/Finance.cs | NOT RUN |
| `POST /api/v1/finance/payment-requests/{requestId}/decisions` | Scoped write | FinanceReview.Decide | backend/Finance.cs | NOT RUN |
| `POST /api/v1/finance/payment-requests/{requestId}/verify-invoice` | Scoped write | FinanceReview.Verify | backend/Finance.cs | NOT RUN |
| `GET /api/v1/finance/review-queue` | Scoped read | FinanceReview.Queue | backend/Finance.cs | access.mjs |
| `GET /api/health` | Narrowly public | Health.Health | backend/Identity.cs | Launch.ps1 |
| `GET /api/health/setup` | Narrowly public | Health.Setup | backend/Identity.cs | Launch.ps1 |
| `GET /api/v1/human-reviews` | Scoped read | HumanReview.Queue | backend/Reviews.cs | NOT RUN |
| `GET /api/v1/human-reviews/assessment/{assessmentId}` | Scoped read | HumanReview.ByAssessment | backend/Reviews.cs | NOT RUN |
| `GET /api/v1/human-reviews/{reviewId}` | Scoped read | HumanReview.Get | backend/Reviews.cs | NOT RUN |
| `PATCH /api/v1/human-reviews/{reviewId}/assign` | Scoped write | HumanReview.Assign | backend/Reviews.cs | NOT RUN |
| `POST /api/v1/human-reviews/{reviewId}/assign` | Scoped write | HumanReview.Assign | backend/Reviews.cs | NOT RUN |
| `PUT /api/v1/human-reviews/{reviewId}/checklist` | Scoped write | HumanReview.Checklist | backend/Reviews.cs | NOT RUN |
| `GET /api/v1/human-reviews/{reviewId}/decision-history` | Scoped read | HumanReview.History | backend/Reviews.cs | NOT RUN |
| `GET /api/v1/human-reviews/{reviewId}/decisions` | Scoped read | HumanReview.History | backend/Reviews.cs | NOT RUN |
| `POST /api/v1/human-reviews/{reviewId}/decisions` | Scoped write | HumanReview.Decide | backend/Reviews.cs | NOT RUN |
| `POST /api/v1/human-reviews/{reviewId}/escalate` | Scoped write | HumanReview.Escalate | backend/Reviews.cs | NOT RUN |
| `GET /api/v1/quality/assessments/{assessmentId}/decision-history` | Scoped read | HumanReview.Previous | backend/Reviews.cs | NOT RUN |
| `GET /api/v1/quality/assessments/{assessmentId}/decisions` | Scoped read | HumanReview.Previous | backend/Reviews.cs | NOT RUN |
| `GET /api/v1/quality/assessments/{assessmentId}/human-review` | Scoped read | HumanReview.ByAssessment | backend/Reviews.cs | NOT RUN |
| `POST /api/v1/quality/assessments/{assessmentId}/human-review` | Scoped write | HumanReview.ByAssessment | backend/Reviews.cs | NOT RUN |
| `GET /api/v1/quality/assessments/{assessmentId}/review` | Scoped read | HumanReview.ByAssessment | backend/Reviews.cs | NOT RUN |
| `GET /api/v1/intelligence/overview` | Scoped read | IntelligenceSuite.Get | backend/Risk.cs | NOT RUN |
| `GET /api/v1/analytics/dashboard/corrective-actions` | Scoped read | OperationalAnalytics.Corrective | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/analytics/dashboard/financial` | Scoped read | OperationalAnalytics.Financial | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/analytics/dashboard/quality` | Scoped read | OperationalAnalytics.Quality | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/analytics/dashboard/summary` | Scoped read | OperationalAnalytics.Summary | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/analytics/dashboard/work-status` | Scoped read | OperationalAnalytics.Statuses | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/payments` | Scoped read | PaymentAuthorization.List | backend/Finance.cs | NOT RUN |
| `GET /api/v1/payments/milestone/{milestoneId}` | Scoped read | PaymentAuthorization.ForMilestone | backend/Finance.cs | NOT RUN |
| `GET /api/v1/payments/{paymentId}` | Scoped read | PaymentAuthorization.Get | backend/Finance.cs | NOT RUN |
| `POST /api/v1/payments/{paymentId}/simulate-settlement` | Scoped write | PaymentAuthorization.Settle | backend/Finance.cs | NOT RUN |
| `PATCH /api/v1/measurements/{measurementId}/verify` | Scoped write | PhysicalMeasurement.Verify | backend/Measurements.cs | NOT RUN |
| `POST /api/v1/measurements/{measurementId}/verify` | Scoped write | PhysicalMeasurement.Verify | backend/Measurements.cs | NOT RUN |
| `PUT /api/v1/measurements/{measurementId}/verify` | Scoped write | PhysicalMeasurement.Verify | backend/Measurements.cs | NOT RUN |
| `GET /api/v1/quality/assessments/{assessmentId}/measurements` | Scoped read | PhysicalMeasurement.List | backend/Measurements.cs | NOT RUN |
| `POST /api/v1/quality/assessments/{assessmentId}/measurements` | Scoped write | PhysicalMeasurement.Create | backend/Measurements.cs | NOT RUN |
| `PATCH /api/v1/quality/measurements/{measurementId}/verify` | Scoped write | PhysicalMeasurement.Verify | backend/Measurements.cs | NOT RUN |
| `POST /api/v1/quality/measurements/{measurementId}/verify` | Scoped write | PhysicalMeasurement.Verify | backend/Measurements.cs | NOT RUN |
| `PUT /api/v1/quality/measurements/{measurementId}/verify` | Scoped write | PhysicalMeasurement.Verify | backend/Measurements.cs | NOT RUN |
| `GET /api/v1/intelligence/risk/alerts` | Scoped read | PredictiveRisk.Alerts | backend/Risk.cs | NOT RUN |
| `GET /api/v1/intelligence/risk/alerts/{id}` | Scoped read | PredictiveRisk.Get | backend/Risk.cs | NOT RUN |
| `PATCH /api/v1/intelligence/risk/alerts/{id}/status` | Scoped write | PredictiveRisk.Update | backend/Risk.cs | NOT RUN |
| `GET /api/v1/intelligence/risk/assessments/latest` | Scoped read | PredictiveRisk.Latest | backend/Risk.cs | NOT RUN |
| `GET /api/v1/intelligence/risk/dashboard` | Scoped read | PredictiveRisk.Dashboard | backend/Risk.cs | NOT RUN |
| `POST /api/v1/intelligence/risk/evaluate` | Scoped write | PredictiveRisk.Evaluate | backend/Risk.cs | NOT RUN |
| `GET /api/projects` | Scoped read | Project.List | backend/Portfolio.cs | access.mjs |
| `POST /api/projects` | Scoped write | Project.Create | backend/Portfolio.cs | NOT RUN |
| `GET /api/projects/{id}` | Scoped read | Project.Detail | backend/Portfolio.cs | access.mjs |
| `PUT /api/projects/{id}` | Scoped write | Project.Update | backend/Portfolio.cs | NOT RUN |
| `PUT /api/projects/{id}/manager` | Scoped write | Project.Reassign | backend/Portfolio.cs | NOT RUN |
| `PATCH /api/projects/{id}/status` | Scoped write | Project.Status | backend/Portfolio.cs | NOT RUN |
| `POST /api/projects/{projectId}/vendors` | Scoped write | Project.Associate | backend/Portfolio.cs | NOT RUN |
| `DELETE /api/projects/{projectId}/vendors/{vendorId}` | Scoped write | Project.Remove | backend/Portfolio.cs | NOT RUN |
| `GET /api/v1/projects` | Scoped read | Project.List | backend/Portfolio.cs | access.mjs |
| `POST /api/v1/projects` | Scoped write | Project.Create | backend/Portfolio.cs | NOT RUN |
| `GET /api/v1/projects/{id}` | Scoped read | Project.Detail | backend/Portfolio.cs | access.mjs |
| `PUT /api/v1/projects/{id}` | Scoped write | Project.Update | backend/Portfolio.cs | NOT RUN |
| `PUT /api/v1/projects/{id}/manager` | Scoped write | Project.Reassign | backend/Portfolio.cs | NOT RUN |
| `PATCH /api/v1/projects/{id}/status` | Scoped write | Project.Status | backend/Portfolio.cs | NOT RUN |
| `POST /api/v1/projects/{projectId}/vendors` | Scoped write | Project.Associate | backend/Portfolio.cs | NOT RUN |
| `DELETE /api/v1/projects/{projectId}/vendors/{vendorId}` | Scoped write | Project.Remove | backend/Portfolio.cs | NOT RUN |
| `GET /api/v1/analytics/projects` | Scoped read | ProjectAnalytics.All | backend/Analytics.cs | access.mjs |
| `GET /api/v1/analytics/projects/{projectId}` | Scoped read | ProjectAnalytics.One | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/analytics/projects/{projectId}/performance` | Scoped read | ProjectAnalytics.One | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/milestones` | Scoped read | ProjectMilestone.List | backend/Milestones.cs | NOT RUN |
| `POST /api/v1/milestones` | Scoped write | ProjectMilestone.Create | backend/Milestones.cs | NOT RUN |
| `GET /api/v1/milestones/project/{projectId}` | Scoped read | ProjectMilestone.ByProject | backend/Milestones.cs | NOT RUN |
| `GET /api/v1/milestones/vendor/me` | Scoped read | ProjectMilestone.Mine | backend/Milestones.cs | NOT RUN |
| `GET /api/v1/milestones/{milestoneId}` | Scoped read | ProjectMilestone.Get | backend/Milestones.cs | NOT RUN |
| `PUT /api/v1/milestones/{milestoneId}` | Scoped write | ProjectMilestone.Update | backend/Milestones.cs | NOT RUN |
| `POST /api/v1/milestones/{milestoneId}/assignments` | Scoped write | ProjectMilestone.Associate | backend/Milestones.cs | NOT RUN |
| `DELETE /api/v1/milestones/{milestoneId}/assignments/{assignmentId}` | Scoped write | ProjectMilestone.Remove | backend/Milestones.cs | NOT RUN |
| `GET /api/v1/milestones/{milestoneId}/eligibility` | Scoped read | ProjectMilestone.Check | backend/Milestones.cs | NOT RUN |
| `POST /api/v1/milestones/{milestoneId}/evaluate-eligibility` | Scoped write | ProjectMilestone.Check | backend/Milestones.cs | NOT RUN |
| `GET /api/v1/quality/assessments/{assessmentId}` | Scoped read | QualityInspection.Get | backend/Quality.cs | NOT RUN |
| `POST /api/v1/quality/assessments/{assessmentId}/reassess` | Scoped write | QualityInspection.Repeat | backend/Quality.cs | NOT RUN |
| `GET /api/v1/quality/assessments/{assessmentId}/revisions` | Scoped read | QualityInspection.Revisions | backend/Quality.cs | NOT RUN |
| `GET /api/v1/quality/templates` | Scoped read | QualityInspection.Templates | backend/Quality.cs | NOT RUN |
| `GET /api/v1/work-assignments/{assignmentId}/quality-assessments` | Scoped read | QualityInspection.History | backend/Quality.cs | NOT RUN |
| `POST /api/v1/work-assignments/{assignmentId}/quality-assessments` | Scoped write | QualityInspection.Check | backend/Quality.cs | NOT RUN |
| `GET /api/v1/reports` | Scoped read | ReportExport.List | backend/Reports.cs | NOT RUN |
| `POST /api/v1/reports/export` | Protected file or export | ReportExport.Export | backend/Reports.cs | access.mjs |
| `GET /api/v1/reports/jobs` | Scoped read | ReportExport.List | backend/Reports.cs | NOT RUN |
| `GET /api/v1/reports/jobs/{reportId}` | Scoped read | ReportExport.Get | backend/Reports.cs | NOT RUN |
| `GET /api/v1/reports/jobs/{reportId}/download` | Protected file or export | ReportExport.Download | backend/Reports.cs | access.mjs |
| `GET /api/v1/reports/{reportId}` | Scoped read | ReportExport.Get | backend/Reports.cs | NOT RUN |
| `GET /api/v1/reports/{reportId}/download` | Protected file or export | ReportExport.Download | backend/Reports.cs | access.mjs |
| `GET /api/v1/analytics/scoring-configs` | Scoped read | ScoringConfiguration.All | backend/Analytics.cs | NOT RUN |
| `POST /api/v1/analytics/scoring-configs` | Scoped write | ScoringConfiguration.Create | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/analytics/scoring-configs/active` | Scoped read | ScoringConfiguration.Active | backend/Analytics.cs | NOT RUN |
| `PATCH /api/v1/analytics/scoring-configs/{configurationId}/activate` | Scoped write | ScoringConfiguration.Activate | backend/Analytics.cs | NOT RUN |
| `POST /api/v1/analytics/scoring-configs/{configurationId}/activate` | Scoped write | ScoringConfiguration.Activate | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/analytics/scoring-configurations` | Scoped read | ScoringConfiguration.All | backend/Analytics.cs | NOT RUN |
| `POST /api/v1/analytics/scoring-configurations` | Scoped write | ScoringConfiguration.Create | backend/Analytics.cs | NOT RUN |
| `GET /api/v1/analytics/scoring-configurations/active` | Scoped read | ScoringConfiguration.Active | backend/Analytics.cs | NOT RUN |
| `PATCH /api/v1/analytics/scoring-configurations/{configurationId}/activate` | Scoped write | ScoringConfiguration.Activate | backend/Analytics.cs | NOT RUN |
| `POST /api/v1/analytics/scoring-configurations/{configurationId}/activate` | Scoped write | ScoringConfiguration.Activate | backend/Analytics.cs | NOT RUN |
| `GET /api/users` | Administrative | User.List | backend/Identity.cs | access.mjs |
| `POST /api/users` | Administrative | User.Create | backend/Identity.cs | NOT RUN |
| `GET /api/users/{id}` | Administrative | User.Get | backend/Identity.cs | transitions.mjs |
| `PATCH /api/users/{id}/role` | Administrative | User.Role | backend/Identity.cs | transitions.mjs |
| `PATCH /api/users/{id}/status` | Administrative | User.Status | backend/Identity.cs | transitions.mjs |
| `GET /api/v1/vendors` | Scoped read | Vendor.List | backend/Vendors.cs | access.mjs |
| `POST /api/v1/vendors` | Scoped write | Vendor.Create | backend/Vendors.cs | NOT RUN |
| `GET /api/v1/vendors/{id}` | Scoped read | Vendor.Detail | backend/Vendors.cs | access.mjs |
| `PUT /api/v1/vendors/{id}` | Scoped write | Vendor.Update | backend/Vendors.cs | NOT RUN |
| `PATCH /api/v1/vendors/{id}/status` | Scoped write | Vendor.Status | backend/Vendors.cs | NOT RUN |
| `GET /api/vendors` | Scoped read | Vendor.List | backend/Vendors.cs | access.mjs |
| `POST /api/vendors` | Scoped write | Vendor.Create | backend/Vendors.cs | NOT RUN |
| `GET /api/vendors/{id}` | Scoped read | Vendor.Detail | backend/Vendors.cs | access.mjs |
| `PUT /api/vendors/{id}` | Scoped write | Vendor.Update | backend/Vendors.cs | NOT RUN |
| `PATCH /api/vendors/{id}/status` | Scoped write | Vendor.Status | backend/Vendors.cs | NOT RUN |
| `GET /api/v1/vendor-agreements` | Scoped read | VendorAgreement.List | backend/Agreements.cs | NOT RUN |
| `POST /api/v1/vendor-agreements` | Scoped write | VendorAgreement.Create | backend/Agreements.cs | NOT RUN |
| `GET /api/v1/vendor-agreements/{agreementId}` | Scoped read | VendorAgreement.Get | backend/Agreements.cs | NOT RUN |
| `PUT /api/v1/vendor-agreements/{agreementId}` | Scoped write | VendorAgreement.Update | backend/Agreements.cs | NOT RUN |
| `GET /api/v1/vendor-agreements/{agreementId}/versions` | Scoped read | VendorAgreement.Versions | backend/Agreements.cs | NOT RUN |
| `GET /api/v1/analytics/vendors` | Scoped read | VendorAnalytics.Vendors | backend/VendorAnalytics.cs | NOT RUN |
| `GET /api/v1/analytics/vendors/comparison` | Scoped read | VendorAnalytics.Compare | backend/VendorAnalytics.cs | NOT RUN |
| `GET /api/v1/analytics/vendors/rankings` | Scoped read | VendorAnalytics.Rankings | backend/VendorAnalytics.cs | NOT RUN |
| `GET /api/v1/analytics/vendors/{vendorId}` | Scoped read | VendorAnalytics.One | backend/VendorAnalytics.cs | NOT RUN |
| `GET /api/v1/analytics/vendors/{vendorId}/performance` | Scoped read | VendorAnalytics.One | backend/VendorAnalytics.cs | NOT RUN |
| `GET /api/v1/payment-requests` | Scoped read | VendorPaymentRequest.List | backend/PaymentRequests.cs | NOT RUN |
| `POST /api/v1/payment-requests/milestone/{milestoneId}` | Scoped write | VendorPaymentRequest.Submit | backend/PaymentRequests.cs | NOT RUN |
| `GET /api/v1/payment-requests/vendor/me` | Scoped read | VendorPaymentRequest.Mine | backend/PaymentRequests.cs | NOT RUN |
| `GET /api/v1/payment-requests/{requestId}` | Scoped read | VendorPaymentRequest.Get | backend/PaymentRequests.cs | NOT RUN |
| `POST /api/v1/payment-requests/{requestId}/clarification` | Scoped write | VendorPaymentRequest.Clarify | backend/PaymentRequests.cs | NOT RUN |
| `GET /api/v1/vendors/me/work-assignments` | Scoped read | WorkAssignment.Mine | backend/Assignments.cs | NOT RUN |
| `GET /api/v1/work-assignments` | Scoped read | WorkAssignment.List | backend/Assignments.cs | access.mjs |
| `POST /api/v1/work-assignments` | Scoped write | WorkAssignment.Create | backend/Assignments.cs | NOT RUN |
| `GET /api/v1/work-assignments/{id}` | Scoped read | WorkAssignment.Detail | backend/Assignments.cs | access.mjs |
| `PUT /api/v1/work-assignments/{id}` | Scoped write | WorkAssignment.Update | backend/Assignments.cs | NOT RUN |
| `POST /api/v1/work-assignments/{id}/cancel` | Scoped write | WorkAssignment.Cancel | backend/Assignments.cs | NOT RUN |
| `POST /api/v1/work-assignments/{id}/release` | Scoped write | WorkAssignment.Release | backend/Assignments.cs | NOT RUN |
| `PATCH /api/v1/work-assignments/{id}/status` | Scoped write | WorkAssignment.Status | backend/Assignments.cs | NOT RUN |
| `POST /api/v1/work-assignments/validate` | Scoped write | WorkDependency.Validate | backend/Dependencies.cs | NOT RUN |
| `GET /api/v1/work-dependencies` | Scoped read | WorkDependency.List | backend/Dependencies.cs | NOT RUN |
| `POST /api/v1/work-dependencies` | Scoped write | WorkDependency.Create | backend/Dependencies.cs | NOT RUN |
| `GET /api/v1/work-dependencies/work-type/{workType}` | Scoped read | WorkDependency.Applicable | backend/Dependencies.cs | NOT RUN |
| `GET /api/v1/work-dependencies/{id}` | Scoped read | WorkDependency.Get | backend/Dependencies.cs | NOT RUN |
| `PUT /api/v1/work-dependencies/{id}` | Scoped write | WorkDependency.Update | backend/Dependencies.cs | NOT RUN |
| `PATCH /api/v1/work-dependencies/{id}/status` | Scoped write | WorkDependency.Toggle | backend/Dependencies.cs | NOT RUN |
| `GET /api/v1/work-zones` | Scoped read | WorkZone.List | backend/Zones.cs | NOT RUN |
| `POST /api/v1/work-zones` | Scoped write | WorkZone.Create | backend/Zones.cs | NOT RUN |
| `GET /api/v1/work-zones/{id}` | Scoped read | WorkZone.Detail | backend/Zones.cs | NOT RUN |
| `PUT /api/v1/work-zones/{id}` | Scoped write | WorkZone.Update | backend/Zones.cs | NOT RUN |
| `PATCH /api/v1/work-zones/{id}/status` | Scoped write | WorkZone.Status | backend/Zones.cs | NOT RUN |
| `GET /api/v1/workertrust/analytics` | Scoped read | WorkerTrust.Analytics | backend/Workers.cs | NOT RUN |
| `DELETE /api/v1/workertrust/assignments/{assignmentId}` | Scoped write | WorkerTrust.Cancel | backend/Workers.cs | NOT RUN |
| `PATCH /api/v1/workertrust/certifications/{certId}/verify` | Scoped write | WorkerTrust.VerifyCert | backend/Workers.cs | NOT RUN |
| `PATCH /api/v1/workertrust/documents/{documentId}/review` | Scoped write | WorkerTrust.ReviewDocument | backend/Workers.cs | NOT RUN |
| `GET /api/v1/workertrust/incidents` | Scoped read | WorkerTrust.Incidents | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/incidents` | Scoped write | WorkerTrust.Report | backend/Workers.cs | NOT RUN |
| `PATCH /api/v1/workertrust/incidents/{id}/resolve` | Scoped write | WorkerTrust.Resolve | backend/Workers.cs | NOT RUN |
| `GET /api/v1/workertrust/site-access/attendance` | Scoped read | WorkerTrust.Attendance | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/site-access/check-in` | Scoped write | WorkerTrust.CheckIn | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/site-access/check-out` | Scoped write | WorkerTrust.CheckOut | backend/Workers.cs | NOT RUN |
| `GET /api/v1/workertrust/site-access/emergency-headcount` | Scoped read | WorkerTrust.Headcount | backend/Workers.cs | NOT RUN |
| `PATCH /api/v1/workertrust/verifications/{verificationId}/review` | Scoped write | WorkerTrust.Verify | backend/Workers.cs | NOT RUN |
| `GET /api/v1/workertrust/workers` | Scoped read | WorkerTrust.Workers | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/workers` | Scoped write | WorkerTrust.Register | backend/Workers.cs | NOT RUN |
| `GET /api/v1/workertrust/workers/{id}` | Scoped read | WorkerTrust.Detail | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/workers/{id}/approval` | Scoped write | WorkerTrust.Approve | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/workers/{id}/assignments` | Scoped write | WorkerTrust.Assign | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/workers/{id}/certifications` | Scoped write | WorkerTrust.AddCertification | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/workers/{id}/documents` | Scoped write | WorkerTrust.Upload | backend/Workers.cs | NOT RUN |
| `GET /api/v1/workertrust/workers/{id}/qr-badge` | Scoped read | WorkerTrust.Qr | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/workers/{id}/reactivate` | Scoped write | WorkerTrust.Reactivate | backend/Workers.cs | NOT RUN |
| `POST /api/v1/workertrust/workers/{id}/suspend` | Scoped write | WorkerTrust.Suspend | backend/Workers.cs | NOT RUN |
| `GET /api/workertrust/analytics` | Scoped read | WorkerTrust.Analytics | backend/Workers.cs | NOT RUN |
| `DELETE /api/workertrust/assignments/{assignmentId}` | Scoped write | WorkerTrust.Cancel | backend/Workers.cs | NOT RUN |
| `PATCH /api/workertrust/certifications/{certId}/verify` | Scoped write | WorkerTrust.VerifyCert | backend/Workers.cs | NOT RUN |
| `PATCH /api/workertrust/documents/{documentId}/review` | Scoped write | WorkerTrust.ReviewDocument | backend/Workers.cs | NOT RUN |
| `GET /api/workertrust/incidents` | Scoped read | WorkerTrust.Incidents | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/incidents` | Scoped write | WorkerTrust.Report | backend/Workers.cs | NOT RUN |
| `PATCH /api/workertrust/incidents/{id}/resolve` | Scoped write | WorkerTrust.Resolve | backend/Workers.cs | NOT RUN |
| `GET /api/workertrust/site-access/attendance` | Scoped read | WorkerTrust.Attendance | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/site-access/check-in` | Scoped write | WorkerTrust.CheckIn | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/site-access/check-out` | Scoped write | WorkerTrust.CheckOut | backend/Workers.cs | NOT RUN |
| `GET /api/workertrust/site-access/emergency-headcount` | Scoped read | WorkerTrust.Headcount | backend/Workers.cs | NOT RUN |
| `PATCH /api/workertrust/verifications/{verificationId}/review` | Scoped write | WorkerTrust.Verify | backend/Workers.cs | NOT RUN |
| `GET /api/workertrust/workers` | Scoped read | WorkerTrust.Workers | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/workers` | Scoped write | WorkerTrust.Register | backend/Workers.cs | NOT RUN |
| `GET /api/workertrust/workers/{id}` | Scoped read | WorkerTrust.Detail | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/workers/{id}/approval` | Scoped write | WorkerTrust.Approve | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/workers/{id}/assignments` | Scoped write | WorkerTrust.Assign | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/workers/{id}/certifications` | Scoped write | WorkerTrust.AddCertification | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/workers/{id}/documents` | Scoped write | WorkerTrust.Upload | backend/Workers.cs | NOT RUN |
| `GET /api/workertrust/workers/{id}/qr-badge` | Scoped read | WorkerTrust.Qr | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/workers/{id}/reactivate` | Scoped write | WorkerTrust.Reactivate | backend/Workers.cs | NOT RUN |
| `POST /api/workertrust/workers/{id}/suspend` | Scoped write | WorkerTrust.Suspend | backend/Workers.cs | NOT RUN |

## Recovery check, 14 December 2026

Recovered from the untracked docs/sprints/S01 directory of InfraPulse-Migrated, main at 0a2aa5a. History contained no committed S01 handoff. The working tree included 35 modified tracked files and additional implementation and local files. The hash of all 49 recorded application and build inputs matched the earlier verification exactly. No prior report or unrelated changes were discarded.

Source inspection confirmed the session-row check in Program.cs, scope filters in RecordFilters.cs, guarded decisions in DecisionGuard.cs, evidence checks in Evidence.cs and requester plus fingerprint checks in Reports.cs. The project analytics query relies on the EF context filter. The earlier clean runs and full verifier logs were reopened. They confirm isolation of two vendor sessions, an independent alternate, immediate report download denial and earlier immutable signatures. The separate AuditService context is still a transaction boundary requiring BR-28a. The matrix describes the S01 build only.
