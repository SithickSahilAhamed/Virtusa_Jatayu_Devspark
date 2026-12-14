# Database gap analysis

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Gaps](BRD_GAP_ANALYSIS.md) · [Traceability](REQUIREMENTS_TRACEABILITY_MATRIX.md) · [SRS](SOFTWARE_REQUIREMENTS_SPECIFICATION.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Permissions](ROLE_PERMISSION_MATRIX.md) · [Workflows](BUSINESS_WORKFLOW_ANALYSIS.md) · [API](API_GAP_ANALYSIS.md) · [AI](AI_FEASIBILITY_AND_GAP_ANALYSIS.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

## Fresh SQL Server observations

SQL Server 2022 Express on `.\SQLEXPRESS` returned both migrated catalogs using Windows authentication with the tracked read-only `SSMS-Verify.sql`. The databases were `InfraPulse_Migrated_20261214` and `InfraPulse_Migrated_QA_20261214`. Each returned 64 application tables, 837 columns, 169 foreign keys and 315 non-primary indexes. Both reported zero untrusted or disabled foreign keys and checks. QA contained 10 originals with matching hashes, 10 previews and three matching contract documents. Primary contained zero evidence or uploaded contracts. Browser and business-write checks remain earlier evidence.

The four migration IDs returned by both databases map to `backend/Migrations/`. The baseline is followed by removal of an inappropriate unique evidence status index, SQL media and profile persistence, and checklist JSON. The earlier model drift result was clean. No migration or DDL was executed for this phase.

| Migration | EF version |
| --- | --- |
| 20261214080757_InitialInfraPulse | 10.0.16 |
| 20261214084918_CorrectEvidenceStatusIndex | 10.0.16 |
| 20261214094927_SqlPersistence | 10.0.16 |
| 20261214095840_PersistReviewChecklist | 10.0.16 |

## Current entity inventory

Catalog row estimates are a snapshot. Foreign key paths come from `schema.json` and earlier structural verification. Live aggregate totals do not revalidate every constraint definition. Blank data does not establish a missing implementation.

| dbo table | PK | FK | Other indexes | Primary rows | QA rows | FK targets |
| --- | --- | --- | --- | --- | --- | --- |
| ai_detections | id | 1 | 2 | 0 | 45 | inference_id → ai_inferences.id |
| ai_image_quality | id | 1 | 1 | 0 | 3 | inference_id → ai_inferences.id |
| ai_inferences | id | 4 | 6 | 0 | 3 | evidence_id → work_evidence.id, project_id → projects.id, assignment_id → work_assignments.id, created_by → users.id |
| analytics_report_jobs | id | 1 | 4 | 0 | 21 | requested_by → users.id |
| audit_chain_heads | id | 0 | 1 | 1 | 1 | — |
| audit_events | id | 1 | 11 | 17 | 643 | actor_id → users.id |
| authentication_audit | id | 0 | 3 | 2027 | 569 | — |
| contract_documents | id | 2 | 3 | 0 | 3 | contract_id → project_contracts.id, uploaded_by → users.id |
| contract_requirement_evidence | id | 5 | 6 | 0 | 3 | requirement_id → contract_requirements.id, evidence_id → work_evidence.id, assignment_id → work_assignments.id, measured_by → users.id, waived_by → users.id |
| contract_requirements | id | 4 | 7 | 4 | 25 | contract_id → project_contracts.id, project_id → projects.id, work_zone_id → work_zones.id, approved_by → users.id |
| corrective_action_evidence | id | 3 | 3 | 0 | 3 | corrective_action_id → corrective_actions.id, evidence_id → work_evidence.id, submitted_by → users.id |
| corrective_actions | id | 6 | 8 | 0 | 3 | assessment_id → quality_assessments.id, assignment_id → work_assignments.id, finding_id → quality_assessment_findings.id, vendor_id → vendors.id, assigned_inspector_id → users.id, created_by → users.id |
| defect_history_events | id | 2 | 2 | 2 | 20 | defect_id → infrastructure_defects.id, actor_id → users.id |
| defect_similarity_candidates | id | 2 | 2 | 1 | 22 | defect_id → infrastructure_defects.id, candidate_defect_id → infrastructure_defects.id |
| financial_approval_decisions | id | 3 | 4 | 0 | 12 | payment_request_id → vendor_payment_requests.id, reviewer_id → users.id, previous_decision_id → financial_approval_decisions.id |
| financial_transactions | id | 1 | 3 | 0 | 12 | payment_authorization_id → payment_authorizations.id |
| human_inspection_decisions | id | 5 | 6 | 0 | 12 | review_id → human_inspection_reviews.id, assessment_id → quality_assessments.id, assignment_id → work_assignments.id, reviewer_id → users.id, previous_decision_id → human_inspection_decisions.id |
| human_inspection_reviews | id | 3 | 6 | 0 | 13 | assessment_id → quality_assessments.id, assignment_id → work_assignments.id, reviewer_id → users.id |
| infrastructure_defects | id | 6 | 10 | 4 | 10 | evidence_id → work_evidence.id, assignment_id → work_assignments.id, project_id → projects.id, work_zone_id → work_zones.id, vendor_id → vendors.id, reviewed_by → users.id |
| inspection_escalations | id | 4 | 5 | 0 | 3 | assessment_id → quality_assessments.id, review_id → human_inspection_reviews.id, escalated_by → users.id, assigned_reviewer_id → users.id |
| invoice_verifications | id | 2 | 2 | 0 | 6 | payment_request_id → vendor_payment_requests.id, verified_by → users.id |
| milestone_verifications | id | 2 | 3 | 0 | 28 | milestone_id → project_milestones.id, verified_by → users.id |
| milestone_work_assignments | id | 2 | 3 | 0 | 8 | milestone_id → project_milestones.id, assignment_id → work_assignments.id |
| payment_authorizations | id | 5 | 10 | 0 | 6 | payment_request_id → vendor_payment_requests.id, project_id → projects.id, milestone_id → project_milestones.id, vendor_id → vendors.id, authorized_by → users.id |
| payment_request_documents | id | 2 | 2 | 0 | 6 | payment_request_id → vendor_payment_requests.id, uploaded_by → users.id |
| physical_measurements | id | 3 | 5 | 0 | 12 | assessment_id → quality_assessments.id, finding_id → quality_assessment_findings.id, inspector_id → users.id |
| project_contracts | id | 3 | 5 | 1 | 4 | project_id → projects.id, contractor_id → vendors.id, uploaded_by → users.id |
| project_manager_assignments | id | 3 | 3 | 8 | 14 | project_id → projects.id, manager_id → users.id, assigned_by → users.id |
| project_milestones | id | 5 | 8 | 0 | 8 | project_id → projects.id, agreement_id → vendor_agreements.id, vendor_id → vendors.id, created_by → users.id, approved_by → users.id |
| project_risk_alerts | id | 6 | 9 | 2 | 5 | assessment_id → project_risk_assessments.id, project_id → projects.id, work_zone_id → work_zones.id, vendor_id → vendors.id, work_assignment_id → work_assignments.id, resolved_by → users.id |
| project_risk_assessments | id | 2 | 4 | 1 | 4 | project_id → projects.id, work_zone_id → work_zones.id |
| project_vendors | id | 3 | 4 | 8 | 14 | project_id → projects.id, vendor_id → vendors.id, associated_by → users.id |
| projects | id | 2 | 7 | 8 | 14 | project_manager_id → users.id, created_by → users.id |
| quality_assessment_findings | id | 3 | 4 | 0 | 65 | assessment_id → quality_assessments.id, criterion_id → quality_inspection_criteria.id, evidence_id → work_evidence.id |
| quality_assessments | id | 4 | 6 | 0 | 13 | assignment_id → work_assignments.id, template_id → quality_inspection_templates.id, predecessor_assessment_id → quality_assessments.id, created_by → users.id |
| quality_inspection_criteria | id | 1 | 3 | 9 | 9 | template_id → quality_inspection_templates.id |
| quality_inspection_templates | id | 0 | 2 | 5 | 5 | — |
| refresh_tokens | id | 1 | 3 | 1960 | 559 | user_id → users.id |
| system_metadata | id | 0 | 1 | 2 | 2 | — |
| users | id | 0 | 4 | 5 | 11 | — |
| vendor_agreement_versions | id | 3 | 4 | 0 | 10 | agreement_id → vendor_agreements.id, changed_by → users.id, approved_by → users.id |
| vendor_agreements | id | 3 | 6 | 0 | 8 | project_id → projects.id, vendor_id → vendors.id, created_by → users.id |
| vendor_payment_requests | id | 6 | 10 | 0 | 6 | project_id → projects.id, agreement_id → vendor_agreements.id, milestone_id → project_milestones.id, vendor_id → vendors.id, finance_reviewer_id → users.id, created_by → users.id |
| vendor_performance_snapshots | id | 3 | 4 | 0 | 0 | vendor_id → vendors.id, project_id → projects.id, scoring_configuration_id → vendor_scoring_configurations.id |
| vendor_scoring_configurations | id | 1 | 2 | 1 | 7 | created_by → users.id |
| vendor_service_categories | vendor_id,service_category | 1 | 1 | 6 | 18 | vendor_id → vendors.id |
| vendors | id | 2 | 7 | 3 | 9 | user_id → users.id, created_by → users.id |
| work_assignments | id | 5 | 15 | 14 | 17 | project_id → projects.id, work_zone_id → work_zones.id, vendor_id → vendors.id, created_by → users.id, released_by → users.id |
| work_evidence | id | 7 | 19 | 0 | 10 | project_id → projects.id, work_zone_id → work_zones.id, assignment_id → work_assignments.id, vendor_id → vendors.id, uploaded_by → users.id, reviewed_by → users.id, duplicate_of_evidence_id → work_evidence.id |
| work_type_dependencies | id | 1 | 4 | 4 | 7 | project_id → projects.id |
| work_zones | id | 2 | 8 | 17 | 20 | project_id → projects.id, created_by → users.id |
| worker_access_suspensions | id | 2 | 3 | 1 | 9 | worker_id → workers.id, imposed_by → users.id |
| worker_approvals | id | 2 | 2 | 3 | 11 | worker_id → workers.id, reviewer_id → users.id |
| worker_certifications | id | 2 | 5 | 4 | 12 | worker_id → workers.id, verified_by → users.id |
| worker_consents | id | 2 | 2 | 3 | 11 | worker_id → workers.id, recorded_by → users.id |
| worker_documents | id | 2 | 3 | 2 | 10 | worker_id → workers.id, uploaded_by → users.id |
| worker_identity_verifications | id | 2 | 3 | 4 | 12 | worker_id → workers.id, verified_by → users.id |
| worker_incidents | id | 5 | 8 | 1 | 9 | project_id → projects.id, work_zone_id → work_zones.id, worker_id → workers.id, reported_by → users.id, assigned_investigator_id → users.id |
| worker_notifications | id | 1 | 2 | 0 | 8 | recipient_user_id → users.id |
| worker_project_assignments | id | 5 | 6 | 2 | 10 | worker_id → workers.id, project_id → projects.id, work_zone_id → work_zones.id, vendor_id → vendors.id, assigned_by → users.id |
| worker_qr_credentials | id | 2 | 5 | 2 | 18 | worker_id → workers.id, issued_by → users.id |
| worker_site_access | id | 4 | 7 | 2 | 42 | worker_id → workers.id, project_id → projects.id, work_zone_id → work_zones.id, recording_officer_id → users.id |
| worker_vendor_associations | id | 2 | 3 | 5 | 13 | worker_id → workers.id, vendor_id → vendors.id |
| workers | id | 1 | 5 | 5 | 13 | created_by → users.id |

## Proposed additions by module

These are logical targets for EF design review. Existing data remains authoritative within its current scope. Add nullable bridges or mapping tables before enforcing new invariants on old records. A reference to an existing entity uses its exact key type. New standalone IDs may use uniqueidentifier. Preserve all original IDs and versions. Each child collection in the SRS needs a unique parent and line identity.

| Area | Existing storage to retain | Proposed relationships and constraint | Business reason |
| --- | --- | --- | --- |
| M01 | users, refresh_tokens, authentication_audit | access_grants → users + parties, grant_events → access_grants. No two active copies of a grant. | Decouple demo settings and report safe readiness |
| M02 | vendors, vendor_service_categories, project_vendors, users | parties → optional parent party, qualifications and memberships → parties, subcontract_limits → parent order. Unique issuer plus legal reference. | Add legal party identity, coverage and expiring qualifications |
| M03 | projects, project_manager_assignments, project_vendors, project_milestones | corridors → parties, project_packages → projects + corridors, budget_entries → project_packages. Unique project plus package reference. | Add issuer and sanctioned funding metadata |
| M04 | No dedicated model | tender_revisions → parties, tender_pins and award_records → tender_revisions, awards → packages. Unique issuer, reference and revision. | Create a versioned official notice registry |
| M05 | vendor_agreements, vendor_agreement_versions, project_contracts, contract_documents, contract_requirements | term_sources → contract_documents + vendor_agreement_versions, clause_reviews → term_sources, impact_holds → clause_reviews. Freeze approved revisions. | Link immutable approved terms, drawings and source revisions |
| M06 | work_assignments, milestone_work_assignments, project_milestones, quality_inspection_templates, quality_inspection_criteria | work_orders → project_packages + term_sources, boq_lines and stage_plans → work_orders, order_links → work_assignments. Unique revision plus line reference. | Bind order to award, agreement, officer and segment |
| M07 | work_zones, projects | extent_revisions → work_zones, segments and conflict_features → extent_revisions. Spatial index on shape, unique zone plus revision. | Model mapped limits and responsible authority |
| M08 | work_zones, work_assignments | reservations → segments + work_orders, reservation_cells and occupancy_events → reservations. Serialize by sorted intersecting spatial keys, unique command ID. | Evaluate intersecting shapes, times and incompatible activities |
| M09 | No dedicated model | site_permits → segments + parties, permit_scopes → work_orders, emergency_events → site_permits. Index expiry and scope. | Capture permit conditions, document and validity windows |
| M10 | work_type_dependencies, work_assignments, work_zones | activity_edges → two order activities, dispatch_checks → reservations + site_permits, start_events → work_assignments. Unique edge and effective start. | Validate a segment-specific acyclic graph on every edit |
| M11 | work_assignments, corrective_actions, worker_site_access | daily_reports → work_assignments, shift_events and daily_lines → daily_reports. Unique activity, shift and revision. | Combine current drawings, dependencies, inspections and actions |
| M12 | work_evidence, work_assignments, work_zones | capture_manifests → work_evidence + segments, capture_challenges → work_assignments. Single use nonce, index digest within scope. | Guide required views and restrict imported photos |
| M13 | work_evidence, human_inspection_reviews | submissions → work_assignments, evidence_revisions → submissions + work_evidence, sync_receipts → submissions. One active revision and unique client ID per party. | Encrypt issued-task drafts and preserve upload sequence |
| M14 | ai_inferences, ai_detections, ai_image_quality, quality_assessments, quality_assessment_findings | screening_jobs → evidence_revisions, criterion_scores → ai_inferences + stage_plans. One effective run per revision, model and rubric. | Enqueue an immutable packet screening on every submission |
| M15 | physical_measurements, human_inspection_reviews, human_inspection_decisions, corrective_actions, inspection_escalations | lab_results → stage_plans + evidence_revisions, inspection_signatures → human_inspection_decisions, appeal_cases → inspection_escalations. Unique sample revision. | Bind samples and lab signatures to the exact inspected layer |
| M16 | work_assignments, milestone_verifications, human_inspection_decisions | verification_events → project_milestones, handover_offers → verification_events + receiver order, responses → offers. One effective transfer per extent and revision. | Emit one verification and initiate separate eligibility and handover checks |
| M17 | No dedicated model | purchase_orders → parties, goods_receipts → purchase_lines, stock_events → goods_receipts + segments, invoice_matches → goods_receipts. Unique delivery line. | Approve buyer-specific supply order with delivery terms |
| M18 | workers, worker_project_assignments, worker_site_access, worker_incidents | agency_orders → parties, shift_costs → worker_site_access, plant_hires → project_packages, cost_entries → source lines. One recognition per cost event. | Associate attendance with agency output and authorised reviewers |
| M19 | physical_measurements, project_milestones, milestone_work_assignments | measurement_lines → boq_lines + verification_events, check_measurements → measurement_lines, certificates → accepted lines. Prevent overlapping certified intervals per scope. | Create signed dimensions linked to BOQ, drawing and accepted limits |
| M20 | vendor_payment_requests, payment_request_documents, invoice_verifications, vendor_agreements | bill_revisions → certificates, bill_lines → measurement_lines, invoice_returns → bill_revisions. Unique payer, supplier and invoice family plus revision. | Build Angular claim preparation, return, correction and certification |
| M21 | milestone_verifications, vendor_payment_requests, financial_approval_decisions, payment_authorizations | eligibility_snapshots → bill_revisions, funding_holds and instalments → snapshots, approval_signatures → instalments. One active authorisation per instalment. | Recompute eligibility for the exact current bill and payee |
| M22 | payment_authorizations, financial_transactions | settlement_instructions → instalments + payment_authorizations, partner_events → instructions. Unique mode, partner reference and event identity. | Verify the sandbox is isolated across UI, routes, ledger and reports |
| M23 | financial_transactions, payment_authorizations, vendor_payment_requests | ledger_accounts → party pair + contract, receipt_allocations → instructions + bill_lines, reversals → allocations, retention_lots → bill_lines. Unique posting reference. | Partition obligations by payer, payee, contract and currency |
| M24 | inspection_escalations, corrective_actions, vendor_payment_requests | change_requests → work_orders, impact_reviews and dispute_notices → changes, claim_decisions → disputes. One authorised variation per revision. | Record a revision-specific change and instruction |
| M25 | projects, infrastructure_defects, defect_history_events | assets → segments, taking_over_records → assets, warranty_cases → assets + infrastructure_defects, closing_statements → ledger_accounts. Persist owner periods. | Enforce complete as-built, inspection, permit and custody evidence |
| M26 | No dedicated model | public_notices → assets, complaints → segments, complaint_history → complaints. Separate private reporter data and public projection. Unique opaque tracking reference. | Publish whitelisted progress fields through an isolated read model |
| M27 | project_risk_alerts, worker_notifications, analytics_report_jobs | operational_tasks → controlled events, delivery_attempts → operational_tasks, report_scopes → analytics_report_jobs. Unique event, recipient and escalation level. | Consolidate scoped tasks and source links for each accountable role |
| M28 | audit_events, audit_chain_heads, authentication_audit, system_metadata | transition_outbox → command ID, event_context → audit_events, record_holds → retained objects, recovery_runs → environment checkpoint. Unique event sequence per chain. | Write a durable transactional event with effective grant and record versions |

## Transaction and migration strategy

1. Extend `backend/InfraDb.cs` and EF mappings through additive version-controlled migrations, designer files and model snapshot changes. Review generated SQL, including down scripts, against an empty target and a representative authorised clone. Do not replay the baseline on live tables.
2. Introduce party, membership, scoped mandate and environment keys first. Bind event identity, reason, timestamp, prior and new versions, grant and correlation to each controlled write. The business context in `Portfolio.cs:26-41` currently calls `Audit.cs:29-55` which commits separately. Persist an event or outbox row inside the business transaction, deduplicate delivery and validate history by immutable ID. Legacy display codes are not unique.
3. Attach issuer, corridor, package, order, map and stage revisions. Use checked FKs, non-cascading deletion on signed records, start-before-end checks, rowversion on mutable aggregates, and filtered uniqueness for one current revision. Use spatial indexes for candidate retrieval, exact intersection and buffer rules for decisions. Serialize on common impacted resources across project IDs, re-read conflicting occupancy in the transaction and reject a losing request. Every path that changes geometry, dates or status needs the same protection.
4. Keep media bytes in SQL. Index revision, digest, scoped submission ID and job status. Record both source and replacement. Do not overwrite signed outputs. Link laboratory signatures and occupancy handover independently. A prior hash mismatch is a quarantine condition. Operator-visible samples must never replace original evidence.
5. Use decimal quantities and monetary amounts, currency, signed adjustment direction and versioned rounding. Link each bill line to eligible measurement intervals, prior certificates and changes. Unique authorisation per instalment, immutable payload digest, unique partner event, idempotent postings and separate retention lots prevent duplicate effects. Lock the current payable balance while checking holds and reserving. Never include the same receipt and its released reservation twice.
6. Index due tasks by scope, state and due time. Separate private complaint records from public summaries. Define per-class retention and legal-hold checks. Preserve old code paths through explicit compatibility reads, with unresolved party, scope or signer mappings held for review rather than inferred.

## Migration and recovery gates

`transfer.py` imports psycopg only for historical reads. Its SQL schema checker, isolated rehearsal and actual source import are different operations. It checks source columns, table counts, identity and sequence handling, media references and constraint trust. It does not prove deduplicated legal parties, converted spatial accuracy, semantic mapping of an old status to the new lifecycle, complete exception disposition or per-currency reconciliation. DDL rehearsal may create a database. No transfer or rehearsal was run.

Require an approved inventory, owner mapping, immutable source snapshot, media export, identity crosswalk and quarantine register. Compare source and target counts by table, orphan keys, next sequence and identity values, timezones, geographic round trips, file SHA-256, signed history and totals by payer and currency. Retain original legacy states. Never infer receiver approval, certified amounts or receipts from old assignment and payment flags. A failed reconciliation stops cutover. Rehearse rollback, obtain written data-owner release and preserve the prior environment. No QA-to-primary copying.

Restore a consistent SQL and media checkpoint to an isolated environment. Disable dispatch before reconnecting any service. Verify two evidence versions, audit continuity, pending jobs, ledger allocations, unresolved instructions and partner references. Resume only after signed reconciliation. Proposed objectives are RTO 4 hours and RPO 15 minutes. The earlier OFFLINE/ONLINE exercise is neither a backup restore nor a server crash drill.
