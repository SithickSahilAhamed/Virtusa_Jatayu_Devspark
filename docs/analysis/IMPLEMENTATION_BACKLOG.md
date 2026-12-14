# Implementation backlog

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Gaps](BRD_GAP_ANALYSIS.md) · [Traceability](REQUIREMENTS_TRACEABILITY_MATRIX.md) · [SRS](SOFTWARE_REQUIREMENTS_SPECIFICATION.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Permissions](ROLE_PERMISSION_MATRIX.md) · [Workflows](BUSINESS_WORKFLOW_ANALYSIS.md) · [Database](DATABASE_GAP_ANALYSIS.md) · [API](API_GAP_ANALYSIS.md) · [AI](AI_FEASIBILITY_AND_GAP_ANALYSIS.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

## Delivery contract

The 28 BR groups split into 33 scoped business tasks and three enabling tasks. Every business rule has exactly one primary task. EN-01–EN-03 are enabling tasks for the BRD service checks. All figures are provisional engineering and QA person-days, including test implementation and review. No owner approvals, hardware lead time, field data collection or provider onboarding are priced. P3 covers design and disabled contract evaluation only. It is not a quote for production money movement.

Each task requires code review, preserved working flows and aliases, role and record-scope tests, validation, audit evidence, documented error handling, repeatable setup, successful builds and reviewer sign-off on its specified outcomes. Database tasks require forward and rollback rehearsal in authorised isolation. Never transfer historical data or enable payment dispatch from this backlog. Existing paths below are context or integration points. New paths are proposed and may be consolidated. Shared feature services and migrations should be extended in later tasks rather than duplicated. For split modules stage only the columns and controls relevant to the listed rules.

| Priority | Task count | Engineering and QA person-days | Boundary |
| --- | --- | --- | --- |
| P0 | 28 | 215–369 | Supervised sandbox pilot |
| P1 | 6 | 42–73 | Operational workflows |
| P2 | 1 | 5–10 | Conditional isolated import rehearsal |
| P3 | 1 | 5–10 | Future mandate design only |

### EN-01 · P0 · Sprint 01

**Reproducible QA provisioning and test installation**


| Work item | Specification |
| --- | --- |
| BRD references | M01.1, M02.2, M13.3, M28.3 · N01 |
| Prerequisites | Approved QA target and bootstrap contract |
| Estimate | 4-7 person-days |
| Affected source | start-local.ps1, start-api.ps1, package.json, qa-client.mjs, backend/Bootstrap.cs |
| Proposed new files | scripts/ProvisionQa.ps1, tests/fixtures/manifest.json, tests/startup.spec.ts |
| Angular | Show safe configuration and visible QA identity without demo account data in normal builds. |
| ASP.NET Core | Validate required settings. Pin runners and generate authorised synthetic fixtures for two vendors, independent signers, permit, tests and bills. |
| SQL Server and EF | Target only named QA, use migrations and deterministic references. No copy into primary. |
| FastAPI and OpenCV | Pin Python test environment and include neutral document fixture. |
| Tests | U01 setup and N01, repeat independently twice with missing local.js. |
| Done when | Independent operator launches from version control and identifies the correct database without private source files. |

### BR-01 · P0 · Sprint 01

**Decouple demo settings and report safe readiness · Bind a stronger challenge to each privileged decision · Enforce scoped resource policies in every query and download · Version delegations and reroute pending work on revocation**


| Work item | Specification |
| --- | --- |
| BRD references | M01.1, M01.2, M01.3, M01.4 |
| Prerequisites | EN-01 for packaged retest |
| Estimate | 8-13 person-days |
| Affected source | `backend/Identity.cs` · `backend/Permissions.cs` · `backend/Program.cs` · `backend/Reports.cs` · `frontend/index.html` · `frontend/src/page.ts` · `frontend/src/pages/LoginPage.js` · `frontend/src/pages/ProfilePage.js` · `frontend/src/pages/UserManagementPage.js` · `start-api.ps1` |
| Proposed new files | frontend/src/features/delegations/delegations.component.ts, backend/Features/Delegations/DelegationsService.cs, backend/Migrations/<stamp>_Delegations.cs, tests/delegations-1.spec.ts |
| Angular | Extend Setup diagnostics, sign-in and grant history. |
| ASP.NET Core | Implement GET /api/health/setup, POST /api/v1/delegations/step-up, Internal only · check-scope, POST /api/v1/delegations/revoke. |
| SQL Server and EF | access_grants → users + parties, grant_events → access_grants. No two active copies of a grant. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T01 and U01 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Remove local.js. Login still renders. Missing required server configuration identifies the setup step without values. Disable the user between refresh and signing. Deny the signature. Expired challenges cannot be reused. A vendor cannot list, fetch, count or export another party’s record even with its identifier. Revoke a reviewer during assignment. The alternate sees one task and previous signatures remain unchanged. |

### BR-02 · P0 · Sprint 02

**Add legal party identity, coverage and expiring qualifications · Issue expiring invitations and check legal representation · Validate delegated chain and buyer against parent limits · Route ineligible parties to continuity review**


| Work item | Specification |
| --- | --- |
| BRD references | M02.1, M02.2, M02.3, M02.4 |
| Prerequisites | BR-01, BR-06 for final subcontract activation test |
| Estimate | 8-14 person-days |
| Affected source | `backend/Assignments.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `backend/Vendors.cs` · `frontend/src/pages/UserManagementPage.js` · `frontend/src/pages/VendorDetailPage.js` · `frontend/src/pages/VendorsPage.js` |
| Proposed new files | frontend/src/features/parties/parties.component.ts, backend/Features/Parties/PartiesService.cs, backend/Migrations/<stamp>_Parties.cs, tests/parties-2.spec.ts |
| Angular | Extend Department directory, party qualifications, invitations and subcontract approval. |
| ASP.NET Core | Implement POST /api/v1/parties/qualify, POST /api/v1/parties/invite, POST /api/v1/parties/delegate, POST /api/v1/parties/suspend. |
| SQL Server and EF | parties → optional parent party, qualifications and memberships → parties, subcontract_limits → parent order. Unique issuer plus legal reference. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T02 and U01 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | A duplicate legal reference fails. Expired qualification removes the party from eligible assignments. An expired invitation fails. An accepted invite without proof cannot activate the order. An otherwise valid subcontract extending one day past its parent remains pending and grants no access. Suspension blocks new work immediately and opens one case for each active order without cancelling it. |

### BR-28a · P0 · Sprint 02

**Write a durable transactional event with effective grant and record versions · Protect history, constrain exports and enforce legal holds**


| Work item | Specification |
| --- | --- |
| BRD references | M28.1, M28.2 |
| Prerequisites | BR-01, BR-02 scope keys |
| Estimate | 5-9 person-days |
| Affected source | `backend/Audit.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `frontend/src/pages/AuditTrailPage.js` · `frontend/src/pages/ReportsPage.js` · `restart-check.py` · `transfer.py` |
| Proposed new files | frontend/src/features/assurance/assurance.component.ts, backend/Features/Assurance/AssuranceService.cs, backend/Migrations/<stamp>_Assurance.cs, tests/assurance-28a.spec.ts |
| Angular | Add environment identity, event context, retention and hold controls. |
| ASP.NET Core | Implement Internal only · record, POST /api/v1/assurance/preserve. |
| SQL Server and EF | transition_outbox → command ID, event_context → audit_events, record_holds → retained objects, recovery_runs → environment checkpoint. Unique event sequence per chain. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T28 and U12 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Abort a business transaction. No committed-success event survives. Successful retries yield one fully attributed event. Detect altered test history, reject a held disposal and deny auditor edits while allowing scoped read. |

### EN-02 · P0 · Sprint 02

**Mobile shell and accessible controls**


| Work item | Specification |
| --- | --- |
| BRD references | M01.1, M11.1, M12.1, M13.1 · N02, N03 |
| Prerequisites | BR-01, agreed phone and language list |
| Estimate | 6-10 person-days |
| Affected source | frontend/src/layouts/DashboardLayout.js, frontend/src/components/layout/PageContainer.js, frontend/src/pages/WorkDependenciesPage.js, frontend/src/styles/index.css |
| Proposed new files | tests/mobile.spec.ts, frontend/src/i18n/field.json |
| Angular | Fix shared width and contained grid overflow. Add translated instructions, focus recovery and text states. |
| ASP.NET Core | Expose field-specific error codes with no secret values. |
| SQL Server and EF | No schema change. |
| FastAPI and OpenCV | Display pending or unsupported analysis distinctly. |
| Tests | 34 destinations plus additions at four widths. Test keyboard, rotation, denied sensors and assisted reading. |
| Done when | All primary actions reachable. No unintended page scroll. Retest each new workspace before acceptance. |

### BR-03 · P0 · Sprint 03

**Add issuer and sanctioned funding metadata · Create owned packages and measured milestones · Post distinct budget movements with prior overrun approval · Require closure or signed transfer and immutable reason history**


| Work item | Specification |
| --- | --- |
| BRD references | M03.1, M03.2, M03.3, M03.4 |
| Prerequisites | BR-02 |
| Estimate | 7-12 person-days |
| Affected source | `backend/Finance.cs` · `backend/Milestones.cs` · `backend/Portfolio.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/ProjectDetailPage.js` · `frontend/src/pages/ProjectsPage.js` |
| Proposed new files | frontend/src/features/packages/packages.component.ts, backend/Features/Packages/PackagesService.cs, backend/Migrations/<stamp>_Packages.cs, tests/packages-3.spec.ts |
| Angular | Extend Sanctions, corridor packages and budget ledger. |
| ASP.NET Core | Implement POST /api/v1/packages/sanction, POST /api/v1/packages/split, POST /api/v1/packages/commit, POST /api/v1/packages/archive. |
| SQL Server and EF | corridors → parties, project_packages → projects + corridors, budget_entries → project_packages. Unique project plus package reference. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T03 and U02 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Submission without sanction fails. Two owners see common corridor dates but only their own budget. Two packages share a corridor and retain independent dates, owners, values and activity links. Propose one unit over available funds. No commitment posts until approved and the five balances stay separate. An open order blocks archive until its transfer is signed. Earlier cancellation reason remains retrievable. |

### BR-04 · P0 · Sprint 03

**Create a versioned official notice registry · Expose public search facets and freshness warnings · Retain bid references and immutable notice revisions · Gate issuance on an official signed award**


| Work item | Specification |
| --- | --- |
| BRD references | M04.1, M04.2, M04.3, M04.4 |
| Prerequisites | BR-02, BR-03 |
| Estimate | 9-15 person-days |
| Affected source | No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs. |
| Proposed new files | frontend/src/features/notices/notices.component.ts, backend/Features/Notices/NoticesService.cs, backend/Migrations/<stamp>_Notices.cs, tests/notices-4.spec.ts |
| Angular | Extend PIN search, notice revisions, watchlist and award register. |
| ASP.NET Core | Implement POST /api/v1/notices/publish, GET /api/v1/notices?view=search, POST /api/v1/notices/amend, POST /api/v1/notices/confirm-award. |
| SQL Server and EF | tender_revisions → parties, tender_pins and award_records → tender_revisions, awards → packages. Unique issuer, reference and revision. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T04 and U02 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | A notice for two six-digit PINs is retrievable by both. Reject a malformed PIN and duplicate issuer revision. Search 400001 with issuer, category and deadline. An overdue verification shows a warning, source and change alert. Amend the deadline and withdraw the old notice. Only the current version is actionable and no sealed contents are stored. A watchlist, bid or cancelled revision cannot issue an order. Matching signed award and scope allow drafting. |

### BR-07 · P0 · Sprint 03

**Model mapped limits and responsible authority · Approve conflict features separately from map drafts · Separate zone, segment and geographic postal policies · Re-evaluate dependent reservations and handovers on revision**


| Work item | Specification |
| --- | --- |
| BRD references | M07.1, M07.2, M07.3, M07.4 |
| Prerequisites | BR-03 |
| Estimate | 8-14 person-days |
| Affected source | `backend/Assignments.cs` · `backend/Zones.cs` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkZonesPage.js` |
| Proposed new files | frontend/src/features/extents/extents.component.ts, backend/Features/Extents/ExtentsService.cs, backend/Migrations/<stamp>_Extents.cs, tests/extents-7.spec.ts |
| Angular | Extend Map editor, segment chainage and approval comparison. |
| ASP.NET Core | Implement POST /api/v1/extents/map, POST /api/v1/extents/approve-map, POST /api/v1/extents/policy, POST /api/v1/extents/revise. |
| SQL Server and EF | extent_revisions → work_zones, segments and conflict_features → extent_revisions. Spatial index on shape, unique zone plus revision. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T07 and U03 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Reject inverted chainage or invalid shape. An approved 0–80 m segment records side, PIN and map version. Pending geometry grants no occupancy. A shared junction links two differently numbered PIN zones. Two independent segments may proceed under approved segment mode. A bare PIN never locks the area. Move the boundary across a slot. New starts wait for revalidation and earlier decisions show the old polygon. |

### BR-05 · P0 · Sprint 04

**Link immutable approved terms, drawings and source revisions · Classify before extraction and abstain on unrelated content · Attach page, passage, unit and uncertainty to proposed values · Freeze impacted decisions and require named reconfirmation**


| Work item | Specification |
| --- | --- |
| BRD references | M05.1, M05.2, M05.3, M05.4 |
| Prerequisites | BR-04, approved sample agreement set |
| Estimate | 8-13 person-days |
| Affected source | `ai-service/app/api/intelligence.py` · `ai-service/app/services/contract_document_extractor.py` · `backend/Agreements.cs` · `backend/Contracts.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/intelligence/IntelligenceSuitePage.js` |
| Proposed new files | frontend/src/features/terms/terms.component.ts, backend/Features/Terms/TermsService.cs, backend/Migrations/<stamp>_Terms.cs, tests/terms-5.spec.ts |
| Angular | Extend Agreement versions, source viewer and impacted decisions. |
| ASP.NET Core | Implement POST /api/v1/terms/version, POST /api/v1/terms/classify, POST /api/v1/terms/annotate, POST /api/v1/terms/confirm. |
| SQL Server and EF | term_sources → contract_documents + vendor_agreement_versions, clause_reviews → term_sources, impact_holds → clause_reviews. Freeze approved revisions. |
| FastAPI and OpenCV | Add document classification and abstention in ai-service/app/services/contract_document_extractor.py. Return located candidates only. |
| Tests | T05 and U02 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | New drawing creates a successor. Attempting to edit the old effective agreement fails and its page stays readable. Agenda, blank and unsupported input yield zero usable clauses and a review reason. A relevant document produces candidates only. Reviewer can open each source passage. Missing tolerance remains unknown and blocks publication until resolved. Change a published limit. Show affected checklists, orders, signatures and unsent instructions before activation. |

### BR-06 · P0 · Sprint 04

**Bind order to award, agreement, officer and segment · Define controlled units, measurement method and tolerance · Publish a stage plan with named witnesses and mandatory tests · Require revision-specific acceptance or clarification**


| Work item | Specification |
| --- | --- |
| BRD references | M06.1, M06.2, M06.3, M06.4 |
| Prerequisites | BR-03, BR-05, BR-07 |
| Estimate | 11-18 person-days |
| Affected source | `backend/Agreements.cs` · `backend/Assignments.cs` · `backend/Milestones.cs` · `backend/Quality.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` |
| Proposed new files | frontend/src/features/orders/orders.component.ts, backend/Features/Orders/OrdersService.cs, backend/Migrations/<stamp>_Orders.cs, tests/orders-6.spec.ts |
| Angular | Extend Order editor, BOQ lines, quality stages and vendor response. |
| ASP.NET Core | Implement POST /api/v1/orders/issue, POST /api/v1/orders/boq, POST /api/v1/orders/plan, POST /api/v1/orders/respond. |
| SQL Server and EF | work_orders → project_packages + term_sources, boq_lines and stage_plans → work_orders, order_links → work_assignments. Unique revision plus line reference. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T06 and U02 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | A replaced agreement or mismatched winning vendor blocks issue. Correct issue identifies the exact segment and revision. Reject missing unit or negative tolerance. A valid rate and authorised quantity remain fixed on the signed revision. A density-dependent plan without test definition cannot activate. Missing open-trench view prevents concealment. Clarification pauses mobilisation. A newer order invalidates previous acceptance and requires an explicit reply. |

### BR-08 · P0 · Sprint 05

**Evaluate intersecting shapes, times and incompatible activities · Serialize competing spatial bookings and return safe alternatives · Revalidate reschedules, approved splits and transfers atomically · Hold unfinished occupancy beyond the planned end**


| Work item | Specification |
| --- | --- |
| BRD references | M08.1, M08.2, M08.3, M08.4 |
| Prerequisites | BR-06, BR-07 |
| Estimate | 9-16 person-days |
| Affected source | `backend/Assignments.cs` · `backend/Dependencies.cs` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` · `frontend/src/pages/WorkZonesPage.js` |
| Proposed new files | frontend/src/features/reservations/reservations.component.ts, backend/Features/Reservations/ReservationsService.cs, backend/Migrations/<stamp>_Reservations.cs, tests/reservations-8.spec.ts |
| Angular | Extend Booking timeline, conflict map, split and overrun holds. |
| ASP.NET Core | Implement POST /api/v1/reservations/check, POST /api/v1/reservations/reserve, POST /api/v1/reservations/reschedule, POST /api/v1/reservations/overrun. |
| SQL Server and EF | reservations → segments + work_orders, reservation_cells and occupancy_events → reservations. Serialize by sorted intersecting spatial keys, unique command ID. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T08 and U03 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Two orders sharing a junction across PINs conflict for overlapping time. Independent streets do not. Submit simultaneous conflicting requests. Exactly one wins. Retry returns the same ID and the loser gets a redacted conflict and next option. Move a booking into another active slot. Reject the whole change and preserve both original times. After planned expiry an unfinished crew retains the hold. Only recorded clearance permits release. |

### BR-09 · P0 · Sprint 05

**Capture permit conditions, document and validity windows · Match vendor, task, location, hours and authority at start · Block future starts and escalate withdrawal to site lead · Record authority-led emergency intervention and re-entry checks**


| Work item | Specification |
| --- | --- |
| BRD references | M09.1, M09.2, M09.3, M09.4 |
| Prerequisites | BR-06, BR-07 |
| Estimate | 6-11 person-days |
| Affected source | No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs. |
| Proposed new files | frontend/src/features/permits/permits.component.ts, backend/Features/Permits/PermitsService.cs, backend/Migrations/<stamp>_Permits.cs, tests/permits-9.spec.ts |
| Angular | Extend Permit register, renewal comparison and emergency log. |
| ASP.NET Core | Implement POST /api/v1/permits/record, POST /api/v1/permits/validate, POST /api/v1/permits/withdraw, POST /api/v1/permits/emergency. |
| SQL Server and EF | site_permits → segments + parties, permit_scopes → work_orders, emergency_events → site_permits. Index expiry and scope. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T09 and U03 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | A permit without an issuer or scope cannot activate. Attach the signed source to the current extent. Renew A1 only. Reject A2 and any start outside working hours even with the same contractor. Withdraw a permit mid-shift. Next start fails and the current team sees one response task. Log urgent access after external response. Preserve previous booking and require reassessment before normal work resumes. |

### BR-10 · P0 · Sprint 06

**Validate a segment-specific acyclic graph on every edit · Use one atomic start guard across all status entry points · Persist each blocked decision, owner and next step · Freeze affected successors and alert operating crews**


| Work item | Specification |
| --- | --- |
| BRD references | M10.1, M10.2, M10.3, M10.4 |
| Prerequisites | BR-08, BR-09, BR-16 for receiver integration retest |
| Estimate | 8-13 person-days |
| Affected source | `backend/Assignments.cs` · `backend/Dependencies.cs` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` · `frontend/src/pages/WorkDependenciesPage.js` |
| Proposed new files | frontend/src/features/dispatch/dispatch.component.ts, backend/Features/Dispatch/DispatchService.cs, backend/Migrations/<stamp>_Dispatch.cs, tests/dispatch-10.spec.ts |
| Angular | Extend Dependency graph, dispatch check and blocked work. |
| ASP.NET Core | Implement POST /api/v1/dispatch/link, POST /api/v1/dispatch/start, POST /api/v1/dispatch/explain, POST /api/v1/dispatch/freeze. |
| SQL Server and EF | activity_edges → two order activities, dispatch_checks → reservations + site_permits, start_events → work_assignments. Unique edge and effective start. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T10 and U03 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Reject A→B→C→A, a missing predecessor and reversed dates. Two mandatory predecessors must both clear. A direct start during rework or after permit expiry fails. A signed, accepted and permitted segment alone starts. A denied start shows a responsible party and remedy. A later pause changes no original plan date. Withdraw a prior signature. Unstarted A2 blocks immediately while active A1 receives a recorded site review if impacted. |

### BR-24a · P0 · Sprint 06

**Hold altered work until written authority and full revalidation**


| Work item | Specification |
| --- | --- |
| BRD references | M24.2 |
| Prerequisites | BR-06, BR-10 |
| Estimate | 3-5 person-days |
| Affected source | `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js` |
| Proposed new files | frontend/src/features/variations/variations.component.ts, backend/Features/Variations/VariationsService.cs, backend/Migrations/<stamp>_Variations.cs, tests/variations-24a.spec.ts |
| Angular | Show the unapproved-scope hold and signed variation reference in order and bill screens. |
| ASP.NET Core | Implement POST /api/v1/variations/authorise. |
| SQL Server and EF | change_requests → work_orders, impact_reviews and dispute_notices → changes, claim_decisions → disputes. One authorised variation per revision. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T24 and U10 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Reject the old quote, approve a different revision and permit only its new quantity after all dependency checks. |

### BR-11 · P0 · Sprint 06

**Combine current drawings, dependencies, inspections and actions · Record quantity, resources, downtime and previous shift · Time-stamp interruptions separately from measured quantities · Require a supervisor disposition for each daily revision**


| Work item | Specification |
| --- | --- |
| BRD references | M11.1, M11.2, M11.3, M11.4 |
| Prerequisites | BR-10 |
| Estimate | 6-11 person-days |
| Affected source | `backend/Assignments.cs` · `backend/CorrectiveActions.cs` · `frontend/src/pages/VendorCorrectiveActionsPage.js` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` |
| Proposed new files | frontend/src/features/shifts/shifts.component.ts, backend/Features/Shifts/ShiftsService.cs, backend/Migrations/<stamp>_Shifts.cs, tests/shifts-11.spec.ts |
| Angular | Extend Crew shift, daily report, interruptions and corrections. |
| ASP.NET Core | Implement POST /api/v1/shifts/brief, POST /api/v1/shifts/report, POST /api/v1/shifts/pause, POST /api/v1/shifts/confirm. |
| SQL Server and EF | daily_reports → work_assignments, shift_events and daily_lines → daily_reports. Unique activity, shift and revision. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T11 and U04 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | An assigned crew sees the latest drawing and due checks on a phone. Unrelated orders remain hidden. Save an interrupted report with batch, plant, idle time and prior shift. Show the same values after reload. Pause and resume once. Reported quantity changes neither the Measurement Book nor the certified quantity. Supervisor returns a quantity mismatch. Author corrects it and the original remains visible before confirmation. |

### BR-12 · P0 · Sprint 07

**Guide required views and restrict imported photos · Capture measured sensor values and explicit unavailable states · Issue capture challenges and sign a manifest · Hold stale, unsupported and boundary-ambiguous captures**


| Work item | Specification |
| --- | --- |
| BRD references | M12.1, M12.2, M12.3, M12.4 |
| Prerequisites | BR-10, BR-11, supported device and consent policy |
| Estimate | 10-17 person-days |
| Affected source | `backend/Evidence.cs` · `frontend/src/components/evidence/EvidenceUploadPanel.js` · `frontend/src/pages/EvidencePage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` · `frontend/src/utils/imageAuthenticity.js` |
| Proposed new files | frontend/src/features/captures/captures.component.ts, backend/Features/Captures/CapturesService.cs, backend/Migrations/<stamp>_Captures.cs, tests/captures-12.spec.ts |
| Angular | Extend Guided camera, required views and location review. |
| ASP.NET Core | Implement POST /api/v1/captures/guide, POST /api/v1/captures/locate, POST /api/v1/captures/bind, POST /api/v1/captures/admit. |
| SQL Server and EF | capture_manifests → work_evidence + segments, capture_challenges → work_assignments. Single use nonce, index digest within scope. |
| FastAPI and OpenCV | Record sensor support and block invented values. Do not infer GPS confidence from model confidence. |
| Tests | T12 and U04 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | A gallery photo cannot clear a mandatory live view without a recorded exception. Show the next missing view. Disable motion access. Preserve unavailable status rather than sample numbers. Store fix age and uncertainty per photo. Replay a challenge on different bytes. Reject the mismatch. Preserve capture time separately from server receipt. An uncertainty circle crossing the edge cannot auto-pass. Show a recapture or documented review path. |

### BR-13 · P0 · Sprint 07

**Encrypt issued-task drafts and preserve upload sequence · Revalidate scope, task, time and submission ID on sync · Retain all evidence versions with restricted original access · Link supersession to pending decision invalidation**


| Work item | Specification |
| --- | --- |
| BRD references | M13.1, M13.2, M13.3, M13.4 |
| Prerequisites | BR-12 |
| Estimate | 9-16 person-days |
| Affected source | `backend/Evidence.cs` · `backend/Quality.cs` · `frontend/src/pages/EvidencePage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` |
| Proposed new files | frontend/src/features/submissions/submissions.component.ts, backend/Features/Submissions/SubmissionsService.cs, backend/Migrations/<stamp>_Submissions.cs, tests/submissions-13.spec.ts |
| Angular | Extend Encrypted draft queue, sync receipts and revision viewer. |
| ASP.NET Core | Implement POST /api/v1/submissions/queue, POST /api/v1/submissions/sync, POST /api/v1/submissions/replace, POST /api/v1/submissions/supersede. |
| SQL Server and EF | submissions → work_assignments, evidence_revisions → submissions + work_evidence, sync_receipts → submissions. One active revision and unique client ID per party. |
| FastAPI and OpenCV | Bind analysis to original digests and current revision. |
| Tests | T13 and U04 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Restart offline for 24 hours. Draft order survives and final start, approval and payout remain disabled. Replay one upload twice. Return one receipt. Revoked or changed task produces a review hold and no new acceptance. Download authorised old and new originals. Each digest matches. A different vendor cannot retrieve either. Replace an image after review begins. Flag similarity and reject approval of the prior packet without deleting its history. |

### BR-14 · P0 · Sprint 08

**Enqueue an immutable packet screening on every submission · Link observable criteria to validated detections and required views · Require approved scale and fail closed on absent model or evidence · Separate rubric score, evidence flags, tests and independent signature**


| Work item | Specification |
| --- | --- |
| BRD references | M14.1, M14.2, M14.3, M14.4 |
| Prerequisites | BR-05, BR-06, BR-13, approved rubric and labelled evaluation set |
| Estimate | 10-18 person-days |
| Affected source | `ai-service/app/services/detection_service.py` · `ai-service/app/services/inference_pipeline.py` · `backend/Milestones.cs` · `backend/Quality.cs` · `backend/Reviews.cs` · `backend/Vision.cs` · `frontend/src/pages/EvidencePage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/QualityInspectionPage.js` |
| Proposed new files | frontend/src/features/screenings/screenings.component.ts, backend/Features/Screenings/ScreeningsService.cs, backend/Migrations/<stamp>_Screenings.cs, tests/screenings-14.spec.ts |
| Angular | Extend Screening queue, score breakdown and blocked criteria. |
| ASP.NET Core | Implement POST /api/v1/screenings/enqueue, POST /api/v1/screenings/assess, POST /api/v1/screenings/qualify, POST /api/v1/screenings/decide. |
| SQL Server and EF | screening_jobs → evidence_revisions, criterion_scores → ai_inferences + stage_plans. One effective run per revision, model and rubric. |
| FastAPI and OpenCV | Version rubric in ai-service/app/services/inference_pipeline.py. Return criterion scores or abstention with causes. |
| Tests | T14 and U05 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | One job exists for each effective revision with model, rubric, findings and uncertainty. Retry creates no duplicate pass. A missing barrier appears as a specific finding. Unsupported classes and unusable images never score as present. An unscaled image gives no certified dimension. Missing views and unavailable model withhold OK and show different reasons. 84.99 goes to review. 85.00 advances only with other gates met. 92 plus failed density test causes rework, never OK. |

### BR-15 · P0 · Sprint 08

**Bind samples and lab signatures to the exact inspected layer · Require current revision and an owned, dated return action · Open a linked nonconformance, correction and retest cycle · Assign an independent appeal and create a new assessment**


| Work item | Specification |
| --- | --- |
| BRD references | M15.1, M15.2, M15.3, M15.4 |
| Prerequisites | BR-14 |
| Estimate | 9-15 person-days |
| Affected source | `backend/CorrectiveActions.cs` · `backend/DefectService.cs` · `backend/Defects.cs` · `backend/IntelligenceOrchestration.cs` · `backend/Measurements.cs` · `backend/Quality.cs` · `backend/Reviews.cs` · `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/HumanReviewQueuePage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/QualityInspectionPage.js` · `frontend/src/pages/VendorCorrectiveActionsPage.js` |
| Proposed new files | frontend/src/features/inspections/inspections.component.ts, backend/Features/Inspections/InspectionsService.cs, backend/Migrations/<stamp>_Inspections.cs, tests/inspections-15.spec.ts |
| Angular | Extend Lab register, decision panel, rework and appeal queue. |
| ASP.NET Core | Implement POST /api/v1/inspections/sample, POST /api/v1/inspections/return, POST /api/v1/inspections/retest, POST /api/v1/inspections/appeal. |
| SQL Server and EF | lab_results → stage_plans + evidence_revisions, inspection_signatures → human_inspection_decisions, appeal_cases → inspection_escalations. Unique sample revision. |
| FastAPI and OpenCV | Keep suggestion and signed confirmation separate. Reassess corrected revisions only. |
| Tests | T15 and U05 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | A passing result from another batch cannot clear this stage. Corrected signed report retains its predecessor. A missing view returns to its author with due date. A signature against a superseded packet fails. Fail A2 density, submit revised evidence and pass the retest. Preserve both results and the initial defect. The original signer cannot decide the appeal. New assessment links to the immutable earlier score and lab report. |

### BR-16 · P0 · Sprint 09

**Emit one verification and initiate separate eligibility and handover checks · Project a minimal handover record to the named receiver · Collect acceptance or joint review of a location-specific objection · Make discharge conditional on policy, access and current incoming order**


| Work item | Specification |
| --- | --- |
| BRD references | M16.1, M16.2, M16.3, M16.4 |
| Prerequisites | BR-15, receiving and issuing authorities |
| Estimate | 8-14 person-days |
| Affected source | `backend/Assignments.cs` · `backend/Milestones.cs` · `backend/Reviews.cs` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` |
| Proposed new files | frontend/src/features/handovers/handovers.component.ts, backend/Features/Handovers/HandoversService.cs, backend/Migrations/<stamp>_Handovers.cs, tests/handovers-16.spec.ts |
| Angular | Extend Verification events, receiver inbox and joint objections. |
| ASP.NET Core | Implement POST /api/v1/handovers/verify, POST /api/v1/handovers/offer, POST /api/v1/handovers/acknowledge, POST /api/v1/handovers/release. |
| SQL Server and EF | verification_events → project_milestones, handover_offers → verification_events + receiver order, responses → offers. One effective transfer per extent and revision. |
| FastAPI and OpenCV | Consume signed current verification without inference calls. |
| Tests | T16 and U06 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Retry approval. One verification event exists, with no successor start or credit posted by the decision. Receiver sees approved extent, stage, risk, conditions and inspection reference without other contract prices or raw files. A2 objection creates one joint case. Silence leaves A1 waiting indefinitely until an authorised response. Segment mode opens accepted A1 alone. Whole-zone mode holds both. A reversal notifies both teams. |

### BR-27a · P0 · Sprint 09

**Consolidate scoped tasks and source links for each accountable role · Deliver one task per event and escalate to alternate then owner · Scope metric definitions, filter dimensions and drill-down queries**


| Work item | Specification |
| --- | --- |
| BRD references | M27.1, M27.2, M27.3 |
| Prerequisites | BR-01, BR-03, BR-10, BR-15, later BR-23 event feed |
| Estimate | 5-8 person-days |
| Affected source | `backend/Analytics.cs` · `backend/CorrectiveActions.cs` · `backend/Dashboard.cs` · `backend/Finance.cs` · `backend/Reports.cs` · `backend/Reviews.cs` · `backend/Risk.cs` · `frontend/src/pages/AnalyticsPage.js` · `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/HumanReviewQueuePage.js` · `frontend/src/pages/OverviewPage.js` · `frontend/src/pages/ProjectAnalyticsPage.js` · `frontend/src/pages/ReportsPage.js` |
| Proposed new files | frontend/src/features/queues/queues.component.ts, backend/Features/Queues/QueuesService.cs, backend/Migrations/<stamp>_Queues.cs, tests/queues-27a.spec.ts |
| Angular | Implement the scoped operational inbox, escalation indicators and traceable live metrics. |
| ASP.NET Core | Implement GET /api/v1/queues?view=inbox, POST /api/v1/queues/escalate, GET /api/v1/queues?view=metrics. |
| SQL Server and EF | operational_tasks → controlled events, delivery_attempts → operational_tasks, report_scopes → analytics_report_jobs. Unique event, recipient and escalation level. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T27 and U12 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Each overdue permit, disputed bill and unmatched receipt appears exactly once for its owner, never to another party. Replay the event. At one window notify alternate and at two notify owner. No duplicate task or automatic approval. Combine PIN, period, vendor, stage and currency. Displayed sum equals permitted detail and shows last refresh. |

### BR-19 · P0 · Sprint 10

**Create signed dimensions linked to BOQ, drawing and accepted limits · Route contested quantities for separate measurement · Check intervals, units, verification and variation authority · Version signed certificates and supporting exports**


| Work item | Specification |
| --- | --- |
| BRD references | M19.1, M19.2, M19.3, M19.4 |
| Prerequisites | BR-06, BR-16, BR-24a |
| Estimate | 9-16 person-days |
| Affected source | `backend/Measurements.cs` · `backend/Milestones.cs` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/QualityInspectionPage.js` |
| Proposed new files | frontend/src/features/measurement-books/measurement-books.component.ts, backend/Features/MeasurementBooks/MeasurementBooksService.cs, backend/Migrations/<stamp>_MeasurementBooks.cs, tests/measurement-books-19.spec.ts |
| Angular | Extend Measurement Book, contractor objections and certificates. |
| ASP.NET Core | Implement POST /api/v1/measurement-books/measure, POST /api/v1/measurement-books/check, POST /api/v1/measurement-books/validate, POST /api/v1/measurement-books/certify. |
| SQL Server and EF | measurement_lines → boq_lines + verification_events, check_measurements → measurement_lines, certificates → accepted lines. Prevent overlapping certified intervals per scope. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T19 and U07 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Recompute area from recorded dimensions and unit. Missing drawing or signer prevents certification. Contractor claims 420 m², checker supports 400 m². Keep 20 m² contested and certify at most 400 m². Reject overlapping lengths, incompatible units and one excess metre unless a valid variation covers it. Correct one line. Both signed versions remain accessible and only the current certificate can support a new bill. |

### BR-20 · P0 · Sprint 10

**Build Angular claim preparation, return, correction and certification · Subtract all earlier certified quantities irrespective of cash received · Version calculation basis and explain rounded line components · Keep returned line revisions and enforce invoice uniqueness across the buyer pair**


| Work item | Specification |
| --- | --- |
| BRD references | M20.1, M20.2, M20.3, M20.4 |
| Prerequisites | BR-19 |
| Estimate | 10-17 person-days |
| Affected source | `backend/Agreements.cs` · `backend/Finance.cs` · `backend/PaymentRequests.cs` · `finance-browser-test.mjs` · `frontend/src/pages/MilestonesPage.js` |
| Proposed new files | frontend/src/features/bills/bills.component.ts, backend/Features/Bills/BillsService.cs, backend/Migrations/<stamp>_Bills.cs, tests/bills-20.spec.ts |
| Angular | Extend Running bill editor, attachments, return history and certification. |
| ASP.NET Core | Implement POST /api/v1/bills/submit, POST /api/v1/bills/calculate, POST /api/v1/bills/price, POST /api/v1/bills/revise. |
| SQL Server and EF | bill_revisions → certificates, bill_lines → measurement_lines, invoice_returns → bill_revisions. Unique payer, supplier and invoice family plus revision. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T20 and U07 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Submit without an order reference, receive a return, correct it and certify on screen. Retain issuer, payer and both versions. After 80 m certified and only partly paid, 120 m cumulative gives 40 m new. Negative delta goes to correction. At INR 2,000 per metre and 5% retention on 40 m, show 80,000 gross, 4,000 retained and 76,000 net. Resubmission stays in the original family. A second active copy for the same supplier and buyer fails. |

### BR-21 · P0 · Sprint 11

**Recompute eligibility for the exact current bill and payee · Sign with an independent approver and invalidate material changes · Create scoped holds with explicit resolution owners · Bind retries to scope, amount, beneficiary and instalment identity**


| Work item | Specification |
| --- | --- |
| BRD references | M21.1, M21.2, M21.3, M21.4 |
| Prerequisites | BR-20 |
| Estimate | 9-15 person-days |
| Affected source | `backend/Finance.cs` · `backend/Milestones.cs` · `frontend/src/pages/MilestonesPage.js` |
| Proposed new files | frontend/src/features/eligibility/eligibility.component.ts, backend/Features/Eligibility/EligibilityService.cs, backend/Migrations/<stamp>_Eligibility.cs, tests/eligibility-21.spec.ts |
| Angular | Extend Finance workbench, funding holds and independent approval. |
| ASP.NET Core | Implement POST /api/v1/eligibility/evaluate, POST /api/v1/eligibility/approve, POST /api/v1/eligibility/hold, POST /api/v1/eligibility/authorise. |
| SQL Server and EF | eligibility_snapshots → bill_revisions, funding_holds and instalments → snapshots, approval_signatures → instalments. One active authorisation per instalment. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T21 and U07 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | A verified but unfunded bill stays certified and unpaid. Funding and a current mandate enable only its open amount. Same person in two roles cannot approve. Payee change after approval requires a fresh decision before dispatch. Disputed, unfunded, reversed, stale and zero amounts each produce a reason, owner and next action without dispatch. Two concurrent approvals for one instalment yield one authorisation. Changed payload with reused key conflicts. |

### BR-22a · P0 · Sprint 11

**Verify the sandbox is isolated across UI, routes, ledger and reports · Bind a sandbox instruction to all financial versions before sending · Add pending, enquiry, verified callback and suspension states to the sandbox**


| Work item | Specification |
| --- | --- |
| BRD references | M22.1, M22.3, M22.4 |
| Prerequisites | BR-21 |
| Estimate | 7-13 person-days |
| Affected source | `backend/Finance.cs` · `frontend/src/pages/MilestonesPage.js` · `payments-test.mjs` |
| Proposed new files | frontend/src/features/instructions/instructions.component.ts, backend/Features/Instructions/InstructionsService.cs, backend/Migrations/<stamp>_Instructions.cs, tests/instructions-22a.spec.ts |
| Angular | Show sandbox mode, pending, confirmed and mismatch states throughout. |
| ASP.NET Core | Implement POST /api/v1/instructions/simulate, POST /api/v1/instructions/dispatch, POST /api/v1/instructions/reconcile. |
| SQL Server and EF | settlement_instructions → instalments + payment_authorizations, partner_events → instructions. Unique mode, partner reference and event identity. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T22 and U08 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | With no partner credentials, settle once in sandbox. Every view says simulated and no live instruction exists. Place a hold after authorisation. No simulated dispatch occurs. Changing the beneficiary invalidates the old instruction. Drop the response. Keep the amount reserved, query the original reference, accept one confirmed result and quarantine inconsistent repeats. |

### BR-23 · P0 · Sprint 12

**Partition obligations by payer, payee, contract and currency · Append linked failed, partial, full and reversal entries · Track separate retention liabilities and once-only releases · Produce scoped ageing and close reconciliation**


| Work item | Specification |
| --- | --- |
| BRD references | M23.1, M23.2, M23.3, M23.4 |
| Prerequisites | BR-22a |
| Estimate | 10-16 person-days |
| Affected source | `backend/Finance.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/ReportsPage.js` |
| Proposed new files | frontend/src/features/balances/balances.component.ts, backend/Features/Balances/BalancesService.cs, backend/Migrations/<stamp>_Balances.cs, tests/balances-23.spec.ts |
| Angular | Extend Receipt matching, ageing, retention and reversals. |
| ASP.NET Core | Implement POST /api/v1/balances/allocate, POST /api/v1/balances/reverse, POST /api/v1/balances/retain, POST /api/v1/balances/close. |
| SQL Server and EF | ledger_accounts → party pair + contract, receipt_allocations → instructions + bill_lines, reversals → allocations, retention_lots → bill_lines. Unique posting reference. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T23 and U08 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Pay the prime. The specialist account at INR 84,000 less 50,000 still shows INR 34,000 due. Reverse one confirmed partial credit. Reopen exactly that amount and keep the original credit and unrelated invoices intact. After two bills are paid, INR 12,000 retention remains. Before expiry or during defect hold refuse release. Retry cannot pay twice. One unmatched reference prevents close. Separate currencies and disputes, then reconcile to zero unexplained difference. |

### BR-28b · P0 · Sprint 12

**Restore a consistent checkpoint and quarantine open instructions**


| Work item | Specification |
| --- | --- |
| BRD references | M28.4 |
| Prerequisites | BR-01, BR-28a, BR-22a, BR-23 |
| Estimate | 4-7 person-days |
| Affected source | `backend/Audit.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `frontend/src/pages/AuditTrailPage.js` · `frontend/src/pages/ReportsPage.js` · `restart-check.py` · `transfer.py` |
| Proposed new files | frontend/src/features/assurance/assurance.component.ts, backend/Features/Assurance/AssuranceService.cs, backend/Migrations/<stamp>_Assurance.cs, tests/assurance-28b.spec.ts |
| Angular | Display isolation, reconciliation and reopening approval in recovery console. |
| ASP.NET Core | Implement POST /api/v1/assurance/restore. |
| SQL Server and EF | transition_outbox → command ID, event_context → audit_events, record_holds → retained objects, recovery_runs → environment checkpoint. Unique event sequence per chain. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T28 and U12 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | In an authorised restore drill recover both photo revisions, audit and outstanding instructions. Dispatch stays disabled until reconciliation. |

### EN-03 · P0 · Sprint 13

**Release, outage, performance and recovery qualification**


| Work item | Specification |
| --- | --- |
| BRD references | M08.2, M13.1, M14.1, M22.4, M27.2, M28.4 · N01–07 |
| Prerequisites | BR-23, BR-28b, BR-27a, approved test hosts and phones |
| Estimate | 9-16 person-days |
| Affected source | backend/Program.cs, backend/Vision.cs, proxy.json, restart-check.py, sql-workflow.mjs |
| Proposed new files | ops/staging-runbook.md, tests/reliability.spec.ts, tests/pilot.spec.ts |
| Angular | Display freshness, queued jobs, offline and recovery status. Automate full role journey. |
| ASP.NET Core | Configure service identities, TLS, tokens and rotation, exact origins, bounded inputs, telemetry, queue health and rollback. |
| SQL Server and EF | Restore an authorised staging copy and reconcile checkpoint, outbox, journal, originals and open instructions. |
| FastAPI and OpenCV | Private endpoint, queue timeout and redacted outage telemetry. |
| Tests | N01–07 plus U01–08, U12–13. Capture p95, RTO, RPO and unresolved job ages. |
| Done when | Independent evidence accepted for every applicable release gate. No access, technical safety or money blocker remains. |

### BR-17 · P1 · Sprint 14

**Approve buyer-specific supply order with delivery terms · Separate short delivery, rejects, replacements and certificates · Record segment stock movements and quarantine · Enforce three-way match and referenced credit notes**


| Work item | Specification |
| --- | --- |
| BRD references | M17.1, M17.2, M17.3, M17.4 |
| Prerequisites | BR-02, BR-06 |
| Estimate | 11-18 person-days |
| Affected source | No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs. |
| Proposed new files | frontend/src/features/stores/stores.component.ts, backend/Features/Stores/StoresService.cs, backend/Migrations/<stamp>_Stores.cs, tests/stores-17.spec.ts |
| Angular | Extend Requisitions, supplier selection, goods receipts and stock movements. |
| ASP.NET Core | Implement POST /api/v1/stores/order, POST /api/v1/stores/receive, POST /api/v1/stores/issue, POST /api/v1/stores/match. |
| SQL Server and EF | purchase_orders → parties, goods_receipts → purchase_lines, stock_events → goods_receipts + segments, invoice_matches → goods_receipts. Unique delivery line. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T17 and U09 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | An unapproved quote cannot create a purchase commitment. Approved order preserves comparison, units, price and date. Receive 96 of 100 and reject 4. Exactly 92 are accepted and 8 remain open. A quarantined batch cannot be issued. After release, transfers, waste and returns reconcile to accepted balance. Hold eight units on a 100-unit invoice against 92 accepted units. Link replacement or credit exactly once. |

### BR-18 · P1 · Sprint 14

**Associate attendance with agency output and authorised reviewers · Register equipment hire, operator and standby terms · Match approved hours and split standby disputes · Record non-duplicating cost movements by lifecycle stage**


| Work item | Specification |
| --- | --- |
| BRD references | M18.1, M18.2, M18.3, M18.4 |
| Prerequisites | BR-02, BR-06, BR-11 |
| Estimate | 9-15 person-days |
| Affected source | `backend/Workers.cs` · `frontend/src/pages/workertrust/WorkerTrustDashboardPage.js` |
| Proposed new files | frontend/src/features/costs/costs.component.ts, backend/Features/Costs/CostsService.cs, backend/Migrations/<stamp>_Costs.cs, tests/costs-18.spec.ts |
| Angular | Extend Agency shifts, plant hire, idle disputes and package costs. |
| ASP.NET Core | Implement POST /api/v1/costs/shift, POST /api/v1/costs/hire, POST /api/v1/costs/approve-hours, POST /api/v1/costs/recognise. |
| SQL Server and EF | agency_orders → parties, shift_costs → worker_site_access, plant_hires → project_packages, cost_entries → source lines. One recognition per cost event. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T18 and U09 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Check in a worker, dispute a shift and approve only eligible output. Unassigned staff cannot see individual details. Reject overlapping hire and decreasing meter readings. Capture operator, location, idle hours and fuel responsibility. Approve six worked hours and hold two idle hours. Agency payables include only the six approved hours. Convert an existing commitment to an equal invoice. Total incurred cost does not double and paid balance remains separate. |

### BR-24b · P1 · Sprint 15

**Record a revision-specific change and instruction · Capture delay evidence and separate schedule and price adjudication · Separate notices, contested balances, appeal dates and settlements**


| Work item | Specification |
| --- | --- |
| BRD references | M24.1, M24.3, M24.4 |
| Prerequisites | BR-06, BR-10, BR-24a, BR-20 |
| Estimate | 5-9 person-days |
| Affected source | `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js` |
| Proposed new files | frontend/src/features/variations/variations.component.ts, backend/Features/Variations/VariationsService.cs, backend/Migrations/<stamp>_Variations.cs, tests/variations-24b.spec.ts |
| Angular | Extend Change quote, impact review, notices and dispute decisions. |
| ASP.NET Core | Implement POST /api/v1/variations/quote, POST /api/v1/variations/adjudicate, POST /api/v1/variations/resolve. |
| SQL Server and EF | change_requests → work_orders, impact_reviews and dispute_notices → changes, claim_decisions → disputes. One authorised variation per revision. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T24 and U10 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | A proposed 12 m detour shows INR 24,000 estimated impact at the sample rate and no payable increase. Approve a weather extension and deny cost. Dates change only after replanning and billable value stays fixed. Under permitted partial certification isolate the contested line. Otherwise hold the entire claim and retain appeal history. |

### BR-27b · P1 · Sprint 15

**Generate four projections with the same permissions as screen reads**


| Work item | Specification |
| --- | --- |
| BRD references | M27.4 |
| Prerequisites | BR-01, BR-03, BR-27a, BR-23 |
| Estimate | 2-4 person-days |
| Affected source | `backend/Analytics.cs` · `backend/CorrectiveActions.cs` · `backend/Dashboard.cs` · `backend/Finance.cs` · `backend/Reports.cs` · `backend/Reviews.cs` · `backend/Risk.cs` · `frontend/src/pages/AnalyticsPage.js` · `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/HumanReviewQueuePage.js` · `frontend/src/pages/OverviewPage.js` · `frontend/src/pages/ProjectAnalyticsPage.js` · `frontend/src/pages/ReportsPage.js` |
| Proposed new files | frontend/src/features/queues/queues.component.ts, backend/Features/Queues/QueuesService.cs, backend/Migrations/<stamp>_Queues.cs, tests/queues-27b.spec.ts |
| Angular | Add the four report selections, permission feedback and download history. |
| ASP.NET Core | Implement POST /api/v1/queues/export. |
| SQL Server and EF | operational_tasks → controlled events, delivery_attempts → operational_tasks, report_scopes → analytics_report_jobs. Unique event, recipient and escalation level. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T27 and U12 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Compare each report to the filtered UI. Vendor export excludes unrelated firms, restricted amounts and originals. |

### BR-25 · P1 · Sprint 16

**Enforce complete as-built, inspection, permit and custody evidence · Issue a dated taking-over certificate and liability schedule · Link post-payment defects to assets and responsibility periods · Check signed dispositions and keep continuing obligations**


| Work item | Specification |
| --- | --- |
| BRD references | M25.1, M25.2, M25.3, M25.4 |
| Prerequisites | BR-16, BR-23, BR-24b |
| Estimate | 8-14 person-days |
| Affected source | `backend/Defects.cs` · `backend/Portfolio.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/ProjectDetailPage.js` · `frontend/src/pages/intelligence/IntelligenceSuitePage.js` |
| Proposed new files | frontend/src/features/assets/assets.component.ts, backend/Features/Assets/AssetsService.cs, backend/Migrations/<stamp>_Assets.cs, tests/assets-25.spec.ts |
| Angular | Extend Closeout checklist, taking-over certificate and warranty service. |
| ASP.NET Core | Implement POST /api/v1/assets/inspect, POST /api/v1/assets/transfer, POST /api/v1/assets/repair, POST /api/v1/assets/finalise. |
| SQL Server and EF | assets → segments, taking_over_records → assets, warranty_cases → assets + infrastructure_defects, closing_statements → ledger_accounts. Persist owner periods. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T25 and U11 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Omit permit closure or a maintenance owner. No taking-over record may issue until corrected. Retrieve owner, duties, warranty and defect liability dates after completion. No retention releases solely on transfer. A later excavation triggers investigation before assignment. Require new evidence and reinspection while prior receipt remains intact. One unresolved claim blocks close unless formally disposed. Warranties and legal holds remain queryable afterwards. |

### BR-26 · P1 · Sprint 16

**Publish whitelisted progress fields through an isolated read model · Create a complaint with opaque private tracking proof · Route to current responsible authority and review intervening works · Keep private and publishable case histories separate**


| Work item | Specification |
| --- | --- |
| BRD references | M26.1, M26.2, M26.3, M26.4 |
| Prerequisites | BR-25 |
| Estimate | 7-13 person-days |
| Affected source | No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs. |
| Proposed new files | frontend/src/features/concerns/concerns.component.ts, backend/Features/Concerns/ConcernsService.cs, backend/Migrations/<stamp>_Concerns.cs, tests/concerns-26.spec.ts |
| Angular | Extend Redacted public map, private complaint tracker and resolution desk. |
| ASP.NET Core | Implement POST /api/v1/concerns/publish, POST /api/v1/public/concerns/file, POST /api/v1/concerns/route, POST /api/v1/concerns/reopen. |
| SQL Server and EF | public_notices → assets, complaints → segments, complaint_history → complaints. Separate private reporter data and public projection. Unique opaque tracking reference. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T26 and U11 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | An anonymous visitor sees approved location, dates, contact and disruption only. Draft edits remain private. A mapped complaint works without a photo. A different reader with only the public reference cannot see the reporter. A trench concern shows a later utility cut to the case officer before any vendor attribution. Resolve and reopen once. The public response excludes raw media, personal identifiers and financial details. |

### BR-28c · P2 · Sprint 17

**Prepare isolated reconciliation and obtain separate import approval**


| Work item | Specification |
| --- | --- |
| BRD references | M28.3 |
| Prerequisites | BR-01, EN-03, data owner, source inventory and written rehearsal authority |
| Estimate | 5-10 person-days |
| Affected source | `backend/Audit.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `frontend/src/pages/AuditTrailPage.js` · `frontend/src/pages/ReportsPage.js` · `restart-check.py` · `transfer.py` |
| Proposed new files | ops/import-rehearsal.md, tests/transfer-reconciliation.py |
| Angular | Read-only reconciliation status. No import button. |
| ASP.NET Core | Implement Gated operator procedure. |
| SQL Server and EF | Quarantine mapped exceptions in an isolated target. No primary edits. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T28 and U12 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Without approval no historical run starts. An authorised rehearsal must reconcile counts, keys, files, exceptions and currency totals before sign-off. |

### BR-22b · P3 · Sprint 18

**Keep any future live adapter disabled pending separate approval**


| Work item | Specification |
| --- | --- |
| BRD references | M22.2 |
| Prerequisites | BR-21, BR-22a, BR-23, EN-03, finance mandate and partner agreement |
| Estimate | 5-10 person-days |
| Affected source | `backend/Finance.cs` · `frontend/src/pages/MilestonesPage.js` · `payments-test.mjs` |
| Proposed new files | docs/partner-mandate.md, tests/partner-contract.spec.ts |
| Angular | No live button in pilot. Document the separate mandate and cap review. |
| ASP.NET Core | Define a disabled, separately approved partner boundary. Verify capped request semantics with synthetic messages. Live delivery requires later approval and re-estimation. |
| SQL Server and EF | Design isolated mandate, key reference and cap records only. No live enablement. |
| FastAPI and OpenCV | No AI code change. Keep decisions deterministic. |
| Tests | T22 and U08 for linked rules, plus invalid scope, stale revision and duplicate command checks where applicable. |
| Done when | Without a mandate or above its cap, dispatch remains impossible. Only an authorised future conformance environment may test the adapter. |
