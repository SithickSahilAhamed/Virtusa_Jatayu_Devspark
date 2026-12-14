# SQL Server mapping

See [SQL Server verification](SQL_SERVER_VERIFICATION.md) for the active database and test results. The source mapping below describes 831 source columns. Four EF migrations yield 837 SQL Server columns. The additions are users.department, users.duty_station, work_evidence.file_content, work_evidence.preview_content, contract_documents.document_content and human_inspection_reviews.checklist_json. The three content columns are nullable varbinary(max) and are excluded from the API JSON payloads.

The EF Core model is in backend/InfraDb.cs. The migration and snapshot are in backend/Migrations. The generated schema.sql includes the original migration seeds. schema.json lists every column, source type, nullability, default, key, constraint, index and sequence parsed from the 15 Flyway source files.

VARCHAR becomes NVARCHAR, TEXT becomes NVARCHAR(MAX), BOOLEAN becomes BIT, timestamps with time zone use datetimeoffset(6), SERIAL and BIGSERIAL use identity columns and fixed-point values retain their declared precision. The supplied IDs use VARCHAR, including non-GUID values. Boundary polygons use text JSON. There are no declared native PostGIS geometry columns in these scripts. EF has the SQL Server NetTopologySuite provider enabled. The evidence service uses SRID 4326 points and the original spherical distance and rounding formula.

SQL Server forbids overlapping cascade routes. The following source cascade paths use NO ACTION. Full cascading delete equivalence, collation differences, unique null handling and timestamp round trips require further verification.

| Child | Column | Parent |
|---|---|---|
| work_assignments | project_id | projects |
| work_evidence | project_id | projects |
| work_evidence | work_zone_id | work_zones |
| work_evidence | vendor_id | vendors |
| human_inspection_reviews | assignment_id | work_assignments |
| corrective_actions | assignment_id | work_assignments |
| inspection_escalations | assessment_id | quality_assessments |
| project_milestones | project_id | projects |
| project_milestones | vendor_id | vendors |
| milestone_work_assignments | assignment_id | work_assignments |
| vendor_payment_requests | project_id | projects |
| vendor_payment_requests | agreement_id | vendor_agreements |
| vendor_payment_requests | vendor_id | vendors |
| worker_project_assignments | project_id | projects |
| contract_requirements | project_id | projects |
| project_risk_alerts | project_id | projects |

## Tables

| Source migration | Table | EF type | Columns | Primary key |
|---|---|---|---|---|
| V1 | system_metadata | SystemMetadataRow | 5 | id |
| V2 | users | UsersRow | 11 | id |
| V2 | refresh_tokens | RefreshTokensRow | 7 | id |
| V2 | authentication_audit | AuthenticationAuditRow | 9 | id |
| V3 | projects | ProjectsRow | 19 | id |
| V3 | project_manager_assignments | ProjectManagerAssignmentsRow | 6 | id |
| V3 | vendors | VendorsRow | 19 | id |
| V3 | vendor_service_categories | VendorServiceCategoriesRow | 2 | vendor_id, service_category |
| V3 | project_vendors | ProjectVendorsRow | 8 | id |
| V3 | audit_events | AuditEventsRow | 26 | id |
| V4 | work_zones | WorkZonesRow | 18 | id |
| V4 | work_assignments | WorkAssignmentsRow | 24 | id |
| V5 | work_type_dependencies | WorkTypeDependenciesRow | 11 | id |
| V7 | work_evidence | WorkEvidenceRow | 40 | id |
| V8 | ai_inferences | AiInferencesRow | 16 | id |
| V8 | ai_detections | AiDetectionsRow | 8 | id |
| V8 | ai_image_quality | AiImageQualityRow | 9 | id |
| V9 | quality_inspection_templates | QualityInspectionTemplatesRow | 13 | id |
| V9 | quality_inspection_criteria | QualityInspectionCriteriaRow | 12 | id |
| V9 | quality_assessments | QualityAssessmentsRow | 18 | id |
| V9 | quality_assessment_findings | QualityAssessmentFindingsRow | 14 | id |
| V10 | human_inspection_reviews | HumanInspectionReviewsRow | 12 | id |
| V10 | human_inspection_decisions | HumanInspectionDecisionsRow | 11 | id |
| V10 | physical_measurements | PhysicalMeasurementsRow | 19 | id |
| V10 | corrective_actions | CorrectiveActionsRow | 21 | id |
| V10 | corrective_action_evidence | CorrectiveActionEvidenceRow | 7 | id |
| V10 | inspection_escalations | InspectionEscalationsRow | 12 | id |
| V11 | vendor_agreements | VendorAgreementsRow | 18 | id |
| V11 | vendor_agreement_versions | VendorAgreementVersionsRow | 13 | id |
| V11 | project_milestones | ProjectMilestonesRow | 21 | id |
| V11 | milestone_work_assignments | MilestoneWorkAssignmentsRow | 4 | id |
| V11 | milestone_verifications | MilestoneVerificationsRow | 8 | id |
| V11 | vendor_payment_requests | VendorPaymentRequestsRow | 19 | id |
| V11 | payment_request_documents | PaymentRequestDocumentsRow | 7 | id |
| V11 | invoice_verifications | InvoiceVerificationsRow | 6 | id |
| V11 | financial_approval_decisions | FinancialApprovalDecisionsRow | 10 | id |
| V11 | payment_authorizations | PaymentAuthorizationsRow | 17 | id |
| V11 | financial_transactions | FinancialTransactionsRow | 10 | id |
| V12 | audit_chain_heads | AuditChainHeadsRow | 5 | id |
| V12 | vendor_scoring_configurations | VendorScoringConfigurationsRow | 11 | id |
| V12 | vendor_performance_snapshots | VendorPerformanceSnapshotsRow | 18 | id |
| V12 | analytics_report_jobs | AnalyticsReportJobsRow | 13 | id |
| V14 | workers | WorkersRow | 15 | id |
| V14 | worker_vendor_associations | WorkerVendorAssociationsRow | 7 | id |
| V14 | worker_consents | WorkerConsentsRow | 8 | id |
| V14 | worker_documents | WorkerDocumentsRow | 11 | id |
| V14 | worker_identity_verifications | WorkerIdentityVerificationsRow | 9 | id |
| V14 | worker_certifications | WorkerCertificationsRow | 12 | id |
| V14 | worker_approvals | WorkerApprovalsRow | 6 | id |
| V14 | worker_project_assignments | WorkerProjectAssignmentsRow | 11 | id |
| V14 | worker_qr_credentials | WorkerQrCredentialsRow | 9 | id |
| V14 | worker_site_access | WorkerSiteAccessRow | 11 | id |
| V14 | worker_incidents | WorkerIncidentsRow | 15 | id |
| V14 | worker_access_suspensions | WorkerAccessSuspensionsRow | 9 | id |
| V14 | worker_notifications | WorkerNotificationsRow | 8 | id |
| V15 | project_contracts | ProjectContractsRow | 15 | id |
| V15 | contract_documents | ContractDocumentsRow | 13 | id |
| V15 | contract_requirements | ContractRequirementsRow | 23 | id |
| V15 | contract_requirement_evidence | ContractRequirementEvidenceRow | 16 | id |
| V15 | infrastructure_defects | InfrastructureDefectsRow | 24 | id |
| V15 | defect_similarity_candidates | DefectSimilarityCandidatesRow | 9 | id |
| V15 | defect_history_events | DefectHistoryEventsRow | 9 | id |
| V15 | project_risk_assessments | ProjectRiskAssessmentsRow | 14 | id |
| V15 | project_risk_alerts | ProjectRiskAlertsRow | 20 | id |

## Historical records

No historical data was supplied. transfer.py opens a repeatable-read, read-only PostgreSQL transaction and imports into a new, uniquely named local database only. The import omits EF seed inserts, copies source identities and rows, restarts named sequences, checks counts and validates constraints. It refuses existing destinations. No PostgreSQL import has run. Quiesce source writes first for sequence consistency. Historical external evidence and contract files require a matching export. Import mode reads that export, checks file hashes and writes the bytes into SQL Server. SQL Server Management Studio can inspect the local catalog using Windows Authentication.

## Migration correction

A repeated upload exposed an accidental unique index on duplicate_status. The source DEFAULT 'UNIQUE' is a string literal. CorrectEvidenceStatusIndex drops only the incorrect unique index. The source nonunique lookup index remains. The parser excludes string literals when identifying unique constraints. Apply the entire migration chain including this correction.

## Catalog checks

The checker compares complete column-name sets, primary-key columns, foreign-key endpoints, sequence and check names, constraint trust, unique index sets and the ordered columns of all named indexes. The two SERIAL fields use identity columns. The transfer reads PostgreSQL identity sequence state separately from named code sequences. The catalog checks ran on both local databases. PostgreSQL snapshot, identity transfer, timestamp fidelity and row-by-row equivalence are still untested.
