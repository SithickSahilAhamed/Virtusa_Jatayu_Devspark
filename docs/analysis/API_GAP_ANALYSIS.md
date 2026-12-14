# API gap analysis

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Gaps](BRD_GAP_ANALYSIS.md) · [Traceability](REQUIREMENTS_TRACEABILITY_MATRIX.md) · [SRS](SOFTWARE_REQUIREMENTS_SPECIFICATION.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Permissions](ROLE_PERMISSION_MATRIX.md) · [Workflows](BUSINESS_WORKFLOW_ANALYSIS.md) · [Database](DATABASE_GAP_ANALYSIS.md) · [AI](AI_FEASIBILITY_AND_GAP_ANALYSIS.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

## Baseline and interpretation

A fresh static extraction of ASP.NET HTTP attributes found 267 distinct verb/path pairs across 31 controllers. These agree with `sql-endpoint-coverage.csv` and include aliases and absolute routes. The breakdown is 138 GET, 78 POST, 30 PATCH, 15 PUT and 6 DELETE. The 263-pair `endpoints.json` baseline lacks profile PATCH, personal activity GET, global evidence GET and checklist PUT. No fresh HTTP workflow replay was performed in this phase. Historical 2xx counts and the earlier 53 browser GET patterns indicate exercised paths, not business sign-off.

## Proposed conventions

The paths below are a design contract, not new code. Extend existing handlers when equivalent, preserving consumer compatibility. An action endpoint consumes the relevant subset of named SRS fields plus operation ID, target ID where applicable and expected revision. Identity, grant and authority are resolved server-side. Keep list and detail reads scoped at query time. For each operational resource propose GET collection and GET by ID on its base path, with allowlisted filters, stable sorting, bounded page size and an opaque next cursor. Private photos and approvals require explicit download or command permissions.

Use 200 for a completed action, 201 for a new persistent record and 202 with job ID, queue state and polling link for deferred work. Return current revision, state, actor-safe references, blocker codes, permitted next actions, due time and correlation ID. Use 400 for malformed input, 401 for missing identity, 403 or non-disclosing 404 for denied objects, 409 for version or allocation conflicts, 422 for failed business checks on new operations and 503 for temporary unavailability. Preserve existing 400 validation semantics for current clients. Never present an unavailable approval service as success.

POST requests require an idempotency key for side effects. Compare actor scope and canonical payload digest before replaying prior results. Validate any asynchronous completion against the exact originating revision. Verify uploads before decoding, retain original SHA-256 and keep analysis outside long-running business transactions. A true read must never create eligibility events, dispatch funds or reveal other parties’ records.

- M01.1 uses a public, redacted setup diagnostic separate from administrative configuration. M01.3 is an internal policy check on all reads and writes. It must not be a public authorisation oracle.
- M04 public search returns only approved notice fields. M26 public operations are restricted to redacted reads, complaint intake and private tracking with proof. Publication, routing and staff resolution run under authenticated `/api/v1/concerns`. Reopening by residents requires tracking proof. Do not expose generic private collections on the public path.
- M22 routes are sandbox-only by default. M22.2 is a future isolated connector contract. No enabled live route is proposed in the pilot. M28.1 is internal transactional recording. M28.3 is an offline controlled procedure. M28.4 records recovery validation with operator scope, never direct database restore over HTTP.

## Delta by business rule

The reference column shows existing related actions only. Absence indicates no supporting domain operation was identified. Read and mutation payloads follow the linked SRS module. Existing route details and checks follow below.

| Rule | Current nearest endpoint IDs | Required contract | Change |
| --- | --- | --- | --- |
| M01.1 | E115 | `GET /api/health/setup` | Decouple demo settings and report safe readiness |
| M01.2 | E115, E116, E117 | `POST /api/v1/delegations/step-up` | Bind a stronger challenge to each privileged decision |
| M01.3 | E121, E176 | `Internal only · check-scope` | Enforce scoped resource policies in every query and download |
| M01.4 | E124, E125 | `POST /api/v1/delegations/revoke` | Version delegations and reroute pending work on revocation |
| M02.1 | E209, E211 | `POST /api/v1/parties/qualify` | Add legal party identity, coverage and expiring qualifications |
| M02.2 | E114, E161 | `POST /api/v1/parties/invite` | Issue expiring invitations and check legal representation |
| M02.3 | — | `POST /api/v1/parties/delegate` | Validate delegated chain and buyer against parent limits |
| M02.4 | E213, E027 | `POST /api/v1/parties/suspend` | Route ineligible parties to continuity review |
| M03.1 | E153, E159 | `POST /api/v1/packages/sanction` | Add issuer and sanctioned funding metadata |
| M03.2 | E134, E140 | `POST /api/v1/packages/split` | Create owned packages and measured milestones |
| M03.3 | E108, E153 | `POST /api/v1/packages/commit` | Post distinct budget movements with prior overrun approval |
| M03.4 | E157 | `POST /api/v1/packages/archive` | Require closure or signed transfer and immutable reason history |
| M04.1 | — | `POST /api/v1/notices/publish` | Create a versioned official notice registry |
| M04.2 | — | `GET /api/v1/notices?view=search` | Expose public search facets and freshness warnings |
| M04.3 | — | `POST /api/v1/notices/amend` | Retain bid references and immutable notice revisions |
| M04.4 | — | `POST /api/v1/notices/confirm-award` | Gate issuance on an official signed award |
| M05.1 | E001, E005, E044 | `POST /api/v1/terms/version` | Link immutable approved terms, drawings and source revisions |
| M05.2 | E044 | `POST /api/v1/terms/classify` | Classify before extraction and abstain on unrelated content |
| M05.3 | E044, E046 | `POST /api/v1/terms/annotate` | Attach page, passage, unit and uncertainty to proposed values |
| M05.4 | E049, E050 | `POST /api/v1/terms/confirm` | Freeze impacted decisions and require named reconfirmation |
| M06.1 | E027, E001 | `POST /api/v1/orders/issue` | Bind order to award, agreement, officer and segment |
| M06.2 | — | `POST /api/v1/orders/boq` | Define controlled units, measurement method and tolerance |
| M06.3 | E165, E134, E140 | `POST /api/v1/orders/plan` | Publish a stage plan with named witnesses and mandatory tests |
| M06.4 | E029 | `POST /api/v1/orders/respond` | Require revision-specific acceptance or clarification |
| M07.1 | E265, E266 | `POST /api/v1/extents/map` | Model mapped limits and responsible authority |
| M07.2 | — | `POST /api/v1/extents/approve-map` | Approve conflict features separately from map drafts |
| M07.3 | E265, E027 | `POST /api/v1/extents/policy` | Separate zone, segment and geographic postal policies |
| M07.4 | E266 | `POST /api/v1/extents/revise` | Re-evaluate dependent reservations and handovers on revision |
| M08.1 | E092, E027 | `POST /api/v1/reservations/check` | Evaluate intersecting shapes, times and incompatible activities |
| M08.2 | E027 | `POST /api/v1/reservations/reserve` | Serialize competing spatial bookings and return safe alternatives |
| M08.3 | E028, E030 | `POST /api/v1/reservations/reschedule` | Revalidate reschedules, approved splits and transfers atomically |
| M08.4 | E027, E031 | `POST /api/v1/reservations/overrun` | Hold unfinished occupancy beyond the planned end |
| M09.1 | — | `POST /api/v1/permits/record` | Capture permit conditions, document and validity windows |
| M09.2 | — | `POST /api/v1/permits/validate` | Match vendor, task, location, hours and authority at start |
| M09.3 | — | `POST /api/v1/permits/withdraw` | Block future starts and escalate withdrawal to site lead |
| M09.4 | — | `POST /api/v1/permits/emergency` | Record authority-led emergency intervention and re-entry checks |
| M10.1 | E089, E092 | `POST /api/v1/dispatch/link` | Validate a segment-specific acyclic graph on every edit |
| M10.2 | E029 | `POST /api/v1/dispatch/start` | Use one atomic start guard across all status entry points |
| M10.3 | E092, E029 | `POST /api/v1/dispatch/explain` | Persist each blocked decision, owner and next step |
| M10.4 | — | `POST /api/v1/dispatch/freeze` | Freeze affected successors and alert operating crews |
| M11.1 | E025, E059 | `POST /api/v1/shifts/brief` | Combine current drawings, dependencies, inspections and actions |
| M11.2 | — | `POST /api/v1/shifts/report` | Record quantity, resources, downtime and previous shift |
| M11.3 | — | `POST /api/v1/shifts/pause` | Time-stamp interruptions separately from measured quantities |
| M11.4 | — | `POST /api/v1/shifts/confirm` | Require a supervisor disposition for each daily revision |
| M12.1 | E093 | `POST /api/v1/captures/guide` | Guide required views and restrict imported photos |
| M12.2 | E093 | `POST /api/v1/captures/locate` | Capture measured sensor values and explicit unavailable states |
| M12.3 | E093, E099 | `POST /api/v1/captures/bind` | Issue capture challenges and sign a manifest |
| M12.4 | E093, E100 | `POST /api/v1/captures/admit` | Hold stale, unsupported and boundary-ambiguous captures |
| M13.1 | — | `POST /api/v1/submissions/queue` | Encrypt issued-task drafts and preserve upload sequence |
| M13.2 | E093 | `POST /api/v1/submissions/sync` | Revalidate scope, task, time and submission ID on sync |
| M13.3 | E097, E099, E100 | `POST /api/v1/submissions/replace` | Retain all evidence versions with restricted original access |
| M13.4 | E093, E168 | `POST /api/v1/submissions/supersede` | Link supersession to pending decision invalidation |
| M14.1 | E218, E170 | `POST /api/v1/screenings/enqueue` | Enqueue an immutable packet screening on every submission |
| M14.2 | E218, E165 | `POST /api/v1/screenings/assess` | Link observable criteria to validated detections and required views |
| M14.3 | E170, E191 | `POST /api/v1/screenings/qualify` | Require approved scale and fail closed on absent model or evidence |
| M14.4 | E170, E191, E142 | `POST /api/v1/screenings/decide` | Separate rubric score, evidence flags, tests and independent signature |
| M15.1 | E127, E128 | `POST /api/v1/inspections/sample` | Bind samples and lab signatures to the exact inspected layer |
| M15.2 | E191, E185 | `POST /api/v1/inspections/return` | Require current revision and an owned, dated return action |
| M15.3 | E061, E066, E067, E078 | `POST /api/v1/inspections/retest` | Open a linked nonconformance, correction and retest cycle |
| M15.4 | E192, E169 | `POST /api/v1/inspections/appeal` | Assign an independent appeal and create a new assessment |
| M16.1 | E191, E143 | `POST /api/v1/handovers/verify` | Emit one verification and initiate separate eligibility and handover checks |
| M16.2 | — | `POST /api/v1/handovers/offer` | Project a minimal handover record to the named receiver |
| M16.3 | — | `POST /api/v1/handovers/acknowledge` | Collect acceptance or joint review of a location-specific objection |
| M16.4 | E031, E191 | `POST /api/v1/handovers/release` | Make discharge conditional on policy, access and current incoming order |
| M17.1 | — | `POST /api/v1/stores/order` | Approve buyer-specific supply order with delivery terms |
| M17.2 | — | `POST /api/v1/stores/receive` | Separate short delivery, rejects, replacements and certificates |
| M17.3 | — | `POST /api/v1/stores/issue` | Record segment stock movements and quarantine |
| M17.4 | — | `POST /api/v1/stores/match` | Enforce three-way match and referenced credit notes |
| M18.1 | E219, E247, E253 | `POST /api/v1/costs/shift` | Associate attendance with agency output and authorised reviewers |
| M18.2 | — | `POST /api/v1/costs/hire` | Register equipment hire, operator and standby terms |
| M18.3 | — | `POST /api/v1/costs/approve-hours` | Match approved hours and split standby disputes |
| M18.4 | — | `POST /api/v1/costs/recognise` | Record non-duplicating cost movements by lifecycle stage |
| M19.1 | E127 | `POST /api/v1/measurement-books/measure` | Create signed dimensions linked to BOQ, drawing and accepted limits |
| M19.2 | — | `POST /api/v1/measurement-books/check` | Route contested quantities for separate measurement |
| M19.3 | E142 | `POST /api/v1/measurement-books/validate` | Check intervals, units, verification and variation authority |
| M19.4 | — | `POST /api/v1/measurement-books/certify` | Version signed certificates and supporting exports |
| M20.1 | E144, E106, E148 | `POST /api/v1/bills/submit` | Build Angular claim preparation, return, correction and certification |
| M20.2 | E144 | `POST /api/v1/bills/calculate` | Subtract all earlier certified quantities irrespective of cash received |
| M20.3 | E001 | `POST /api/v1/bills/price` | Version calculation basis and explain rounded line components |
| M20.4 | E148, E144, E106 | `POST /api/v1/bills/revise` | Keep returned line revisions and enforce invoice uniqueness across the buyer pair |
| M21.1 | E142, E143, E107 | `POST /api/v1/eligibility/evaluate` | Recompute eligibility for the exact current bill and payee |
| M21.2 | E106, E107 | `POST /api/v1/eligibility/approve` | Sign with an independent approver and invalidate material changes |
| M21.3 | E142, E107 | `POST /api/v1/eligibility/hold` | Create scoped holds with explicit resolution owners |
| M21.4 | E107 | `POST /api/v1/eligibility/authorise` | Bind retries to scope, amount, beneficiary and instalment identity |
| M22.1 | E107, E112 | `POST /api/v1/instructions/simulate` | Verify the sandbox is isolated across UI, routes, ledger and reports |
| M22.2 | — | `P3 only · isolated mandate interface` | Keep any future live adapter disabled pending separate approval |
| M22.3 | E107, E112 | `POST /api/v1/instructions/dispatch` | Bind a sandbox instruction to all financial versions before sending |
| M22.4 | E112 | `POST /api/v1/instructions/reconcile` | Add pending, enquiry, verified callback and suspension states to the sandbox |
| M23.1 | — | `POST /api/v1/balances/allocate` | Partition obligations by payer, payee, contract and currency |
| M23.2 | E112, E111 | `POST /api/v1/balances/reverse` | Append linked failed, partial, full and reversal entries |
| M23.3 | — | `POST /api/v1/balances/retain` | Track separate retention liabilities and once-only releases |
| M23.4 | E108, E109 | `POST /api/v1/balances/close` | Produce scoped ageing and close reconciliation |
| M24.1 | — | `POST /api/v1/variations/quote` | Record a revision-specific change and instruction |
| M24.2 | — | `POST /api/v1/variations/authorise` | Hold altered work until written authority and full revalidation |
| M24.3 | — | `POST /api/v1/variations/adjudicate` | Capture delay evidence and separate schedule and price adjudication |
| M24.4 | — | `POST /api/v1/variations/resolve` | Separate notices, contested balances, appeal dates and settlements |
| M25.1 | E157 | `POST /api/v1/assets/inspect` | Enforce complete as-built, inspection, permit and custody evidence |
| M25.2 | — | `POST /api/v1/assets/transfer` | Issue a dated taking-over certificate and liability schedule |
| M25.3 | E078, E082 | `POST /api/v1/assets/repair` | Link post-payment defects to assets and responsibility periods |
| M25.4 | — | `POST /api/v1/assets/finalise` | Check signed dispositions and keep continuing obligations |
| M26.1 | — | `POST /api/v1/concerns/publish` | Publish whitelisted progress fields through an isolated read model |
| M26.2 | — | `POST /api/v1/public/concerns/file` | Create a complaint with opaque private tracking proof |
| M26.3 | — | `POST /api/v1/concerns/route` | Route to current responsible authority and review intervening works |
| M26.4 | — | `POST /api/v1/concerns/reopen` | Keep private and publishable case histories separate |
| M27.1 | E178, E056, E102, E195 | `GET /api/v1/queues?view=inbox` | Consolidate scoped tasks and source links for each accountable role |
| M27.2 | E195, E197 | `POST /api/v1/queues/escalate` | Deliver one task per event and escalate to alternate then owner |
| M27.3 | E010, E070 | `GET /api/v1/queues?view=metrics` | Scope metric definitions, filter dimensions and drill-down queries |
| M27.4 | E177, E176 | `POST /api/v1/queues/export` | Generate four projections with the same permissions as screen reads |
| M28.1 | E032, E034 | `Internal only · record` | Write a durable transactional event with effective grant and record versions |
| M28.2 | E038, E040 | `POST /api/v1/assurance/preserve` | Protect history, constrain exports and enforce legal holds |
| M28.3 | — | `Gated operator procedure` | Prepare isolated reconciliation and obtain separate import approval |
| M28.4 | E113 | `POST /api/v1/assurance/restore` | Restore a consistent checkpoint and quarantine open instructions |

## Full current ASP.NET Core ledger

Declared policies are from controller and method attributes, reconciled with the audit index. Sign-in also inherits the base controller. Role strings with commas are alternatives. In-action scope checks must be reviewed separately. The client column shows candidate calls, including dormant methods. Counts refer to the earlier audit only. A missing client does not mean a public API is required. Preserve aliases under the same policy.

| ID | Verb and route | Controller file and action | Access | Client candidate | Prior 2xx | Prior browser GET |
| --- | --- | --- | --- | --- | --- | --- |
| E001 | POST `/api/v1/vendor-agreements` | backend/Agreements.cs · Create:46 | MANAGE_AGREEMENTS | — | 3 | 0 |
| E002 | PUT `/api/v1/vendor-agreements/{agreementId}` | backend/Agreements.cs · Update:61 | MANAGE_AGREEMENTS | — | 1 | 0 |
| E003 | GET `/api/v1/vendor-agreements/{agreementId}` | backend/Agreements.cs · Get:87 | VIEW_AGREEMENTS | — | 2 | 0 |
| E004 | GET `/api/v1/vendor-agreements` | backend/Agreements.cs · List:89 | VIEW_AGREEMENTS | — | 1 | 0 |
| E005 | GET `/api/v1/vendor-agreements/{agreementId}/versions` | backend/Agreements.cs · Versions:91 | VIEW_AGREEMENTS | — | 1 | 0 |
| E006 | GET `/api/v1/analytics/dashboard/work-status` | backend/Analytics.cs · Statuses:49 | VIEW_ANALYTICS | — | 1 | 0 |
| E007 | GET `/api/v1/analytics/dashboard/quality` | backend/Analytics.cs · Quality:51 | VIEW_ANALYTICS | — | 1 | 0 |
| E008 | GET `/api/v1/analytics/dashboard/corrective-actions` | backend/Analytics.cs · Corrective:53 | VIEW_ANALYTICS | — | 1 | 0 |
| E009 | GET `/api/v1/analytics/dashboard/financial` | backend/Analytics.cs · Financial:55 | VIEW_ANALYTICS | — | 1 | 0 |
| E010 | GET `/api/v1/analytics/dashboard/summary` | backend/Analytics.cs · Summary:57 | VIEW_ANALYTICS | analyticsService:7 | 1 | 6 |
| E011 | GET `/api/v1/analytics/projects` | backend/Analytics.cs · All:116 | VIEW_ANALYTICS | analyticsService:47 | 1 | 6 |
| E012 | GET `/api/v1/analytics/projects/{projectId}` | backend/Analytics.cs · One:124 | VIEW_ANALYTICS | analyticsService:43 | 1 | 0 |
| E013 | GET `/api/v1/analytics/projects/{projectId}/performance` | backend/Analytics.cs · One:124 | VIEW_ANALYTICS | — | 1 | 0 |
| E014 | GET `/api/v1/analytics/scoring-configurations` | backend/Analytics.cs · All:137 | VIEW_ANALYTICS | — | 1 | 0 |
| E015 | GET `/api/v1/analytics/scoring-configs` | backend/Analytics.cs · All:137 | VIEW_ANALYTICS | analyticsService:51 | 1 | 6 |
| E016 | GET `/api/v1/analytics/scoring-configurations/active` | backend/Analytics.cs · Active:145 | VIEW_ANALYTICS | — | 1 | 0 |
| E017 | GET `/api/v1/analytics/scoring-configs/active` | backend/Analytics.cs · Active:145 | VIEW_ANALYTICS | analyticsService:55 | 2 | 12 |
| E018 | POST `/api/v1/analytics/scoring-configurations` | backend/Analytics.cs · Create:147 | MANAGE_SCORING_CONFIG | — | 1 | 0 |
| E019 | POST `/api/v1/analytics/scoring-configs` | backend/Analytics.cs · Create:147 | MANAGE_SCORING_CONFIG | analyticsService:59 | 1 | 0 |
| E020 | PATCH `/api/v1/analytics/scoring-configurations/{configurationId}/activate` | backend/Analytics.cs · Activate:169 | MANAGE_SCORING_CONFIG | — | 1 | 0 |
| E021 | PATCH `/api/v1/analytics/scoring-configs/{configurationId}/activate` | backend/Analytics.cs · Activate:169 | MANAGE_SCORING_CONFIG | analyticsService:63 | 1 | 0 |
| E022 | POST `/api/v1/analytics/scoring-configurations/{configurationId}/activate` | backend/Analytics.cs · Activate:169 | MANAGE_SCORING_CONFIG | — | 1 | 0 |
| E023 | POST `/api/v1/analytics/scoring-configs/{configurationId}/activate` | backend/Analytics.cs · Activate:169 | MANAGE_SCORING_CONFIG | — | 1 | 0 |
| E024 | GET `/api/v1/work-assignments` | backend/Assignments.cs · List:94 | AssignmentRead | EvidencePage:69, workAssignmentService:28 | 6 | 17 |
| E025 | GET `/api/v1/vendors/me/work-assignments` | backend/Assignments.cs · Mine:123 | VENDOR | EvidencePage:69, workAssignmentService:59 | 1 | 2 |
| E026 | GET `/api/v1/work-assignments/{id}` | backend/Assignments.cs · Detail:133 | AssignmentRead | workAssignmentService:34 | 12 | 5 |
| E027 | POST `/api/v1/work-assignments` | backend/Assignments.cs · Create:144 | AssignmentCreate | workAssignmentService:38 | 1 | 0 |
| E028 | PUT `/api/v1/work-assignments/{id}` | backend/Assignments.cs · Update:232 | WORK_ASSIGNMENT_UPDATE | workAssignmentService:42 | 1 | 0 |
| E029 | PATCH `/api/v1/work-assignments/{id}/status` | backend/Assignments.cs · Status:253 | AssignmentStatus | workAssignmentService:46 | 1 | 0 |
| E030 | POST `/api/v1/work-assignments/{id}/cancel` | backend/Assignments.cs · Cancel:334 | WORK_ASSIGNMENT_CANCEL | workAssignmentService:50 | 1 | 0 |
| E031 | POST `/api/v1/work-assignments/{id}/release` | backend/Assignments.cs · Release:351 | WORK_ASSIGNMENT_RELEASE | workAssignmentService:70 | 2 | 0 |
| E032 | GET `/api/v1/audit-events` | backend/Audit.cs · Search:174 | VIEW_AUDIT_TRAIL | auditService:27 | 6 | 5 |
| E033 | GET `/api/v1/audit-events/{eventId}` | backend/Audit.cs · Detail:219 | VIEW_AUDIT_TRAIL | auditService:32 | 1 | 0 |
| E034 | GET `/api/v1/audit-events/entity/{entityType}/{entityId}` | backend/Audit.cs · Entity:221 | VIEW_AUDIT_TRAIL | auditService:33 | 1 | 0 |
| E035 | GET `/api/v1/audit-events/users/{userId}` | backend/Audit.cs · UserLog:223 | VIEW_AUDIT_TRAIL | auditService:34 | 1 | 0 |
| E036 | GET `/api/v1/projects/{projectId}/activity` | backend/Audit.cs · Project:225 | session + in-action checks | auditService:35 | 1 | 6 |
| E037 | GET `/api/v1/vendors/{vendorId}/activity` | backend/Audit.cs · Vendor:232 | session + in-action checks | auditService:36 | 1 | 5 |
| E038 | GET `/api/v1/audit-events/integrity` | backend/Audit.cs · Integrity:239 | VIEW_AUDIT_TRAIL | auditService:38 | 8 | 0 |
| E039 | GET `/api/v1/audit-events/integrity/{eventId}` | backend/Audit.cs · Check:241 | VIEW_AUDIT_TRAIL | auditService:38 | 1 | 0 |
| E040 | POST `/api/v1/audit-events/integrity/verify` | backend/Audit.cs · Verify:247 | VERIFY_AUDIT_INTEGRITY + PLATFORM_ADMIN | auditService:37 | 1 | 0 |
| E041 | POST `/api/v1/intelligence/contracts` | backend/Contracts.cs · Create:96 | CONTRACT_MANAGE | intelligenceService:18 | 1 | 0 |
| E042 | GET `/api/v1/intelligence/contracts/{id}` | backend/Contracts.cs · Get:105 | CONTRACT_VIEW | intelligenceService:14 | 1 | 0 |
| E043 | GET `/api/v1/intelligence/contracts` | backend/Contracts.cs · List:107 | CONTRACT_VIEW | intelligenceService:10 | 1 | 6 |
| E044 | POST `/api/v1/intelligence/contracts/{id}/documents` | backend/Contracts.cs · Upload:123 | CONTRACT_MANAGE | intelligenceService:26 | 1 | 0 |
| E045 | POST `/api/v1/intelligence/contracts/{id}/requirements` | backend/Contracts.cs · CreateRequirement:175 | CONTRACT_MANAGE | — | 1 | 0 |
| E046 | GET `/api/v1/intelligence/contracts/{id}/requirements` | backend/Contracts.cs · ForContract:182 | CONTRACT_VIEW | — | 2 | 0 |
| E047 | GET `/api/v1/intelligence/projects/{projectId}/requirements` | backend/Contracts.cs · Requirements:190 | CONTRACT_VIEW | — | 1 | 0 |
| E048 | GET `/api/v1/intelligence/requirements` | backend/Contracts.cs · Requirements:190 | CONTRACT_VIEW | intelligenceService:32 | 1 | 6 |
| E049 | PATCH `/api/v1/intelligence/requirements/{id}/approve` | backend/Contracts.cs · Review:196 | CONTRACT_MANAGE | intelligenceService:40 | 1 | 0 |
| E050 | PATCH `/api/v1/intelligence/requirements/{id}/reject` | backend/Contracts.cs · Review:196 | CONTRACT_MANAGE | intelligenceService:46 | 1 | 0 |
| E051 | GET `/api/v1/intelligence/requirements/{requirementId}/evidence` | backend/Contracts.cs · EvidenceList:208 | CONTRACT_VIEW | intelligenceService:52 | 1 | 1 |
| E052 | POST `/api/v1/intelligence/requirements/evidence/{id}/measurement` | backend/Contracts.cs · Measure:216 | REVIEW_EVIDENCE | intelligenceService:56 | 1 | 0 |
| E053 | POST `/api/v1/intelligence/requirements/evidence/{id}/waive` | backend/Contracts.cs · Waive:231 | CONTRACT_MANAGE | intelligenceService:60 | 1 | 0 |
| E054 | GET `/api/v1/intelligence/projects/{projectId}/compliance` | backend/Contracts.cs · Summary:242 | CONTRACT_VIEW | — | 1 | 0 |
| E055 | GET `/api/v1/intelligence/contracts/summary` | backend/Contracts.cs · Summary:242 | CONTRACT_VIEW | intelligenceService:64 | 1 | 6 |
| E056 | GET `/api/v1/corrective-actions` | backend/CorrectiveActions.cs · Queue:17 | Inspect | humanReviewService:52 | 1 | 8 |
| E057 | GET `/api/v1/corrective-actions/{actionId}` | backend/CorrectiveActions.cs · Detail:26 | Rework | humanReviewService:56 | 1 | 0 |
| E058 | GET `/api/v1/quality/assessments/{assessmentId}/corrective-actions` | backend/CorrectiveActions.cs · List:33 | Inspect | humanReviewService:48 | 1 | 0 |
| E059 | GET `/api/v1/vendors/me/corrective-actions` | backend/CorrectiveActions.cs · Mine:35 | SUBMIT_EVIDENCE | — | 1 | 0 |
| E060 | GET `/api/v1/corrective-actions/my-actions` | backend/CorrectiveActions.cs · Mine:35 | SUBMIT_EVIDENCE | humanReviewService:68 | 1 | 1 |
| E061 | POST `/api/v1/quality/assessments/{assessmentId}/corrective-actions` | backend/CorrectiveActions.cs · Create:41 | Inspect | humanReviewService:44 | 1 | 0 |
| E062 | POST `/api/v1/corrective-actions/{actionId}/assign` | backend/CorrectiveActions.cs · Assign:51 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E063 | PATCH `/api/v1/corrective-actions/{actionId}/assign` | backend/CorrectiveActions.cs · Assign:51 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E064 | POST `/api/v1/corrective-actions/{actionId}/status` | backend/CorrectiveActions.cs · Change:61 | Rework | — | 1 | 0 |
| E065 | PATCH `/api/v1/corrective-actions/{actionId}/status` | backend/CorrectiveActions.cs · Change:61 | Rework | — | 1 | 0 |
| E066 | POST `/api/v1/corrective-actions/{actionId}/submit` | backend/CorrectiveActions.cs · Submit:78 | SUBMIT_EVIDENCE | humanReviewService:60 | 1 | 0 |
| E067 | POST `/api/v1/corrective-actions/{actionId}/verify` | backend/CorrectiveActions.cs · Verify:96 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E068 | PUT `/api/v1/corrective-actions/{actionId}/verify` | backend/CorrectiveActions.cs · Verify:96 | APPROVE_QUALITY_REVIEW | humanReviewService:64 | 1 | 0 |
| E069 | PATCH `/api/v1/corrective-actions/{actionId}/verify` | backend/CorrectiveActions.cs · Verify:96 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E070 | GET `/api/v1/dashboard/summary` | backend/Dashboard.cs · Summary:64 | sign-in | dashboardService:21 | 5 | 5 |
| E071 | GET `/api/v1/dashboard/assignment-distribution` | backend/Dashboard.cs · Distribution:89 | sign-in | dashboardService:42 | 5 | 5 |
| E072 | GET `/api/v1/dashboard/project-progress` | backend/Dashboard.cs · Progress:101 | sign-in | dashboardService:49 | 5 | 5 |
| E073 | GET `/api/v1/dashboard/work-zones` | backend/Dashboard.cs · Zones:129 | VIEW_OVERVIEW | dashboardService:70 | 4 | 5 |
| E074 | GET `/api/v1/dashboard/dependency-monitoring` | backend/Dashboard.cs · Dependencies:186 | sign-in | dashboardService:81 | 5 | 5 |
| E075 | GET `/api/v1/dashboard/vendor-workload` | backend/Dashboard.cs · Workload:256 | sign-in | dashboardService:88 | 5 | 5 |
| E076 | GET `/api/v1/dashboard/recent-activity` | backend/Dashboard.cs · Activity:314 | sign-in | dashboardService:95 | 5 | 36 |
| E077 | GET `/api/v1/dashboard/search` | backend/Dashboard.cs · Search:372 | sign-in | dashboardService:99 | 5 | 0 |
| E078 | POST `/api/v1/intelligence/defects` | backend/Defects.cs · Create:47 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + DEFECT_MANAGE | intelligenceService:77 | 2 | 0 |
| E079 | GET `/api/v1/intelligence/defects` | backend/Defects.cs · List:53 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:69 | 1 | 6 |
| E080 | GET `/api/v1/intelligence/defects/{id}` | backend/Defects.cs · Get:55 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:73 | 1 | 0 |
| E081 | GET `/api/v1/intelligence/defects/{id}/recurrence-candidates` | backend/Defects.cs · Candidates:57 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:85 | 1 | 0 |
| E082 | PATCH `/api/v1/intelligence/defects/{id}/status` | backend/Defects.cs · Update:59 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + PLATFORM_ADMIN,PROJECT_MANAGER,FIELD_ENGINEER,VENDOR | intelligenceService:81 | 1 | 0 |
| E083 | POST `/api/v1/intelligence/defects/recurrence/{candidateId}/confirm` | backend/Defects.cs · Confirm:74 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + DEFECT_MANAGE | intelligenceService:89 | 1 | 0 |
| E084 | GET `/api/v1/intelligence/defects/summary` | backend/Defects.cs · Summary:91 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:94 | 1 | 0 |
| E085 | GET `/api/v1/intelligence/defects/vendor-scorecard/{vendorId}` | backend/Defects.cs · Scorecard:115 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:98 | 1 | 1 |
| E086 | GET `/api/v1/work-dependencies` | backend/Dependencies.cs · List:107 | DEPENDENCY_VIEW | workDependencyService:12 | 1 | 6 |
| E087 | GET `/api/v1/work-dependencies/work-type/{workType}` | backend/Dependencies.cs · Applicable:117 | DEPENDENCY_VIEW | workDependencyService:19 | 1 | 0 |
| E088 | GET `/api/v1/work-dependencies/{id}` | backend/Dependencies.cs · Get:123 | DEPENDENCY_VIEW | — | 1 | 0 |
| E089 | POST `/api/v1/work-dependencies` | backend/Dependencies.cs · Create:147 | DEPENDENCY_MANAGE | workDependencyService:23 | 1 | 0 |
| E090 | PUT `/api/v1/work-dependencies/{id}` | backend/Dependencies.cs · Update:172 | DEPENDENCY_MANAGE | workDependencyService:27 | 1 | 0 |
| E091 | PATCH `/api/v1/work-dependencies/{id}/status` | backend/Dependencies.cs · Toggle:183 | DEPENDENCY_MANAGE | workDependencyService:31 | 1 | 0 |
| E092 | POST `/api/v1/work-assignments/validate` | backend/Dependencies.cs · Validate:190 | ValidateAssignment | workAssignmentService:66 | 2 | 0 |
| E093 | POST `/api/v1/work-assignments/{assignmentId}/evidence` | backend/Evidence.cs · Upload:290 | SUBMIT_EVIDENCE | evidenceService:17 | 3 | 0 |
| E094 | GET `/api/v1/work-assignments/{assignmentId}/evidence` | backend/Evidence.cs · List:358 | VisionRead | evidenceService:29 | 4 | 5 |
| E095 | GET `/api/v1/evidence` | backend/Evidence.cs · List:358 | VisionRead | EvidencePage:71 | 4 | 4 |
| E096 | GET `/api/v1/evidence/{evidenceId}` | backend/Evidence.cs · Detail:380 | VisionRead | evidenceService:33 | 1 | 0 |
| E097 | GET `/api/v1/evidence/{evidenceId}/file` | backend/Evidence.cs · Download:387 | VisionRead | EvidenceImage:5 | 3 | 0 |
| E098 | GET `/api/v1/evidence/{evidenceId}/preview` | backend/Evidence.cs · Preview:395 | VisionRead | EvidenceImage:5 | 1 | 32 |
| E099 | GET `/api/v1/evidence/{evidenceId}/integrity` | backend/Evidence.cs · Integrity:402 | REVIEW_EVIDENCE | evidenceService:37 | 1 | 0 |
| E100 | POST `/api/v1/evidence/{evidenceId}/review` | backend/Evidence.cs · Review:420 | REVIEW_EVIDENCE | evidenceService:41 | 1 | 0 |
| E101 | DELETE `/api/v1/evidence/{evidenceId}` | backend/Evidence.cs · Withdraw:435 | SUBMIT_EVIDENCE | evidenceService:45 | 1 | 0 |
| E102 | GET `/api/v1/finance/review-queue` | backend/Finance.cs · Queue:8 | REVIEW_PAYMENT_REQUEST | — | 2 | 0 |
| E103 | GET `/api/v1/finance/payment-requests/{requestId}` | backend/Finance.cs · Get:10 | REVIEW_PAYMENT_REQUEST | — | 2 | 0 |
| E104 | POST `/api/v1/finance/payment-requests/{requestId}/verify-invoice` | backend/Finance.cs · Verify:12 | REVIEW_PAYMENT_REQUEST | — | 2 | 0 |
| E105 | GET `/api/v1/finance/payment-requests/{requestId}/decision-history` | backend/Finance.cs · Decisions:24 | REVIEW_PAYMENT_REQUEST | — | 2 | 0 |
| E106 | POST `/api/v1/finance/payment-requests/{requestId}/decisions` | backend/Finance.cs · Decide:26 | REVIEW_PAYMENT_REQUEST | — | 4 | 0 |
| E107 | POST `/api/v1/finance/payment-requests/{requestId}/authorize` | backend/Finance.cs · Issue:64 | AUTHORIZE_PAYMENTS | MilestonesPage:52 | 7 | 0 |
| E108 | GET `/api/v1/finance/dashboard/summary` | backend/Finance.cs · Dashboard:96 | VIEW_MILESTONES | — | 2 | 0 |
| E109 | GET `/api/v1/payments` | backend/Finance.cs · List:160 | PLATFORM_ADMIN,PROJECT_MANAGER,FINANCE_OFFICER | MilestonesPage:26 | 2 | 3 |
| E110 | GET `/api/v1/payments/{paymentId}` | backend/Finance.cs · Get:162 | PLATFORM_ADMIN,PROJECT_MANAGER,FINANCE_OFFICER,VENDOR | — | 2 | 0 |
| E111 | GET `/api/v1/payments/milestone/{milestoneId}` | backend/Finance.cs · ForMilestone:164 | VIEW_MILESTONES | — | 2 | 0 |
| E112 | POST `/api/v1/payments/{paymentId}/simulate-settlement` | backend/Finance.cs · Settle:172 | AUTHORIZE_PAYMENTS | MilestonesPage:53 | 2 | 0 |
| E113 | GET `/api/health` | backend/Identity.cs · Health:94 | public | api:31 | 1 | 0 |
| E114 | POST `/api/auth/register` | backend/Identity.cs · Register:105 | public | authService:73 | 1 | 0 |
| E115 | POST `/api/auth/login` | backend/Identity.cs · Login:107 | public | authService:46 | 49 | 0 |
| E116 | POST `/api/auth/refresh` | backend/Identity.cs · Refresh:121 | public | authService:52 | 5 | 0 |
| E117 | POST `/api/auth/logout` | backend/Identity.cs · Logout:151 | public | authService:59 | 10 | 0 |
| E118 | GET `/api/auth/me` | backend/Identity.cs · Me:169 | sign-in | authService:69 | 8 | 0 |
| E119 | PATCH `/api/auth/me` | backend/Identity.cs · Edit:187 | sign-in | ProfilePage:239 | 1 | 0 |
| E120 | GET `/api/auth/me/activity` | backend/Identity.cs · Activity:207 | sign-in | ProfilePage:289 | 2 | 6 |
| E121 | GET `/api/users` | backend/Identity.cs · List:219 | MANAGE_USERS | userService:4 | 1 | 2 |
| E122 | GET `/api/users/{id}` | backend/Identity.cs · Get:220 | MANAGE_USERS | userService:8 | 1 | 0 |
| E123 | POST `/api/users` | backend/Identity.cs · Create:221 | MANAGE_USERS | userService:12 | 1 | 0 |
| E124 | PATCH `/api/users/{id}/status` | backend/Identity.cs · Status:222 | MANAGE_USERS | userService:16 | 1 | 0 |
| E125 | PATCH `/api/users/{id}/role` | backend/Identity.cs · Role:223 | MANAGE_USERS | userService:20 | 1 | 0 |
| E126 | GET `/api/v1/quality/assessments/{assessmentId}/measurements` | backend/Measurements.cs · List:75 | Inspect | humanReviewService:35 | 1 | 0 |
| E127 | POST `/api/v1/quality/assessments/{assessmentId}/measurements` | backend/Measurements.cs · Create:77 | Inspect | humanReviewService:31 | 4 | 0 |
| E128 | POST `/api/v1/quality/measurements/{measurementId}/verify` | backend/Measurements.cs · Verify:92 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E129 | POST `/api/v1/measurements/{measurementId}/verify` | backend/Measurements.cs · Verify:92 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E130 | PUT `/api/v1/quality/measurements/{measurementId}/verify` | backend/Measurements.cs · Verify:93 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E131 | PUT `/api/v1/measurements/{measurementId}/verify` | backend/Measurements.cs · Verify:93 | APPROVE_QUALITY_REVIEW | humanReviewService:39 | 1 | 0 |
| E132 | PATCH `/api/v1/quality/measurements/{measurementId}/verify` | backend/Measurements.cs · Verify:94 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E133 | PATCH `/api/v1/measurements/{measurementId}/verify` | backend/Measurements.cs · Verify:94 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E134 | POST `/api/v1/milestones` | backend/Milestones.cs · Create:174 | MANAGE_MILESTONES | — | 3 | 0 |
| E135 | PUT `/api/v1/milestones/{milestoneId}` | backend/Milestones.cs · Update:193 | MANAGE_MILESTONES | — | 1 | 0 |
| E136 | GET `/api/v1/milestones/{milestoneId}` | backend/Milestones.cs · Get:214 | VIEW_MILESTONES | — | 3 | 0 |
| E137 | GET `/api/v1/milestones` | backend/Milestones.cs · List:216 | VIEW_MILESTONES | MilestonesPage:24, OverviewPage:83 | 1 | 10 |
| E138 | GET `/api/v1/milestones/project/{projectId}` | backend/Milestones.cs · ByProject:218 | VIEW_MILESTONES | — | 1 | 0 |
| E139 | GET `/api/v1/milestones/vendor/me` | backend/Milestones.cs · Mine:220 | VENDOR,PLATFORM_ADMIN | MilestonesPage:24 | 1 | 1 |
| E140 | POST `/api/v1/milestones/{milestoneId}/assignments` | backend/Milestones.cs · Associate:222 | MANAGE_MILESTONES | — | 1 | 0 |
| E141 | DELETE `/api/v1/milestones/{milestoneId}/assignments/{assignmentId}` | backend/Milestones.cs · Remove:230 | MANAGE_MILESTONES | — | 1 | 0 |
| E142 | GET `/api/v1/milestones/{milestoneId}/eligibility` | backend/Milestones.cs · Check:238 | VIEW_MILESTONES | — | 3 | 0 |
| E143 | POST `/api/v1/milestones/{milestoneId}/evaluate-eligibility` | backend/Milestones.cs · Check:238 | VIEW_MILESTONES | — | 1 | 0 |
| E144 | POST `/api/v1/payment-requests/milestone/{milestoneId}` | backend/PaymentRequests.cs · Submit:157 | SUBMIT_PAYMENT_REQUEST | — | 2 | 0 |
| E145 | GET `/api/v1/payment-requests/{requestId}` | backend/PaymentRequests.cs · Get:180 | VENDOR,FINANCE_OFFICER,PROJECT_MANAGER,PLATFORM_ADMIN | — | 2 | 0 |
| E146 | GET `/api/v1/payment-requests` | backend/PaymentRequests.cs · List:188 | REVIEW_PAYMENT_REQUEST | MilestonesPage:25 | 5 | 4 |
| E147 | GET `/api/v1/payment-requests/vendor/me` | backend/PaymentRequests.cs · Mine:190 | PLATFORM_ADMIN,VENDOR | — | 2 | 0 |
| E148 | POST `/api/v1/payment-requests/{requestId}/clarification` | backend/PaymentRequests.cs · Clarify:196 | SUBMIT_PAYMENT_REQUEST | — | 2 | 0 |
| E149 | GET `/api/v1/projects` | backend/Portfolio.cs · List:99 | VIEW_PROJECTS | projectService:16 | 5 | 70 |
| E150 | GET `/api/projects` | backend/Portfolio.cs · List:99 | VIEW_PROJECTS | — | 1 | 0 |
| E151 | GET `/api/v1/projects/{id}` | backend/Portfolio.cs · Detail:126 | VIEW_PROJECTS | projectService:22 | 1 | 11 |
| E152 | GET `/api/projects/{id}` | backend/Portfolio.cs · Detail:126 | VIEW_PROJECTS | — | 6 | 0 |
| E153 | POST `/api/v1/projects` | backend/Portfolio.cs · Create:173 | PLATFORM_ADMIN | projectService:26 | 1 | 0 |
| E154 | POST `/api/projects` | backend/Portfolio.cs · Create:173 | PLATFORM_ADMIN | — | 1 | 0 |
| E155 | PUT `/api/v1/projects/{id}` | backend/Portfolio.cs · Update:191 | PLATFORM_ADMIN,PROJECT_MANAGER | projectService:30 | 1 | 0 |
| E156 | PUT `/api/projects/{id}` | backend/Portfolio.cs · Update:191 | PLATFORM_ADMIN,PROJECT_MANAGER | — | 1 | 0 |
| E157 | PATCH `/api/v1/projects/{id}/status` | backend/Portfolio.cs · Status:201 | PLATFORM_ADMIN,PROJECT_MANAGER | projectService:34 | 1 | 0 |
| E158 | PATCH `/api/projects/{id}/status` | backend/Portfolio.cs · Status:201 | PLATFORM_ADMIN,PROJECT_MANAGER | — | 1 | 0 |
| E159 | PUT `/api/v1/projects/{id}/manager` | backend/Portfolio.cs · Reassign:222 | PLATFORM_ADMIN | projectService:38 | 1 | 0 |
| E160 | PUT `/api/projects/{id}/manager` | backend/Portfolio.cs · Reassign:222 | PLATFORM_ADMIN | — | 1 | 0 |
| E161 | POST `/api/v1/projects/{projectId}/vendors` | backend/Portfolio.cs · Associate:234 | PLATFORM_ADMIN,PROJECT_MANAGER | projectService:42 | 1 | 0 |
| E162 | POST `/api/projects/{projectId}/vendors` | backend/Portfolio.cs · Associate:234 | PLATFORM_ADMIN,PROJECT_MANAGER | — | 1 | 0 |
| E163 | DELETE `/api/v1/projects/{projectId}/vendors/{vendorId}` | backend/Portfolio.cs · Remove:251 | PLATFORM_ADMIN,PROJECT_MANAGER | projectService:46 | 1 | 0 |
| E164 | DELETE `/api/projects/{projectId}/vendors/{vendorId}` | backend/Portfolio.cs · Remove:251 | PLATFORM_ADMIN,PROJECT_MANAGER | — | 1 | 0 |
| E165 | GET `/api/v1/quality/templates` | backend/Quality.cs · Templates:96 | QualityRead | — | 1 | 0 |
| E166 | GET `/api/v1/quality/assessments/{assessmentId}` | backend/Quality.cs · Get:98 | QualityRead | — | 5 | 0 |
| E167 | GET `/api/v1/work-assignments/{assignmentId}/quality-assessments` | backend/Quality.cs · History:107 | QualityRead | — | 1 | 0 |
| E168 | GET `/api/v1/quality/assessments/{assessmentId}/revisions` | backend/Quality.cs · Revisions:109 | QualityRead | humanReviewService:77 | 1 | 0 |
| E169 | POST `/api/v1/quality/assessments/{assessmentId}/reassess` | backend/Quality.cs · Repeat:111 | Inspect | humanReviewService:73 | 1 | 0 |
| E170 | POST `/api/v1/work-assignments/{assignmentId}/quality-assessments` | backend/Quality.cs · Check:113 | Inspect | — | 4 | 0 |
| E171 | GET `/api/v1/reports` | backend/Reports.cs · List:82 | VIEW_ANALYTICS | — | 1 | 0 |
| E172 | GET `/api/v1/reports/jobs` | backend/Reports.cs · List:82 | VIEW_ANALYTICS | analyticsService:75 | 1 | 5 |
| E173 | GET `/api/v1/reports/{reportId}` | backend/Reports.cs · Get:84 | VIEW_ANALYTICS | — | 7 | 0 |
| E174 | GET `/api/v1/reports/jobs/{reportId}` | backend/Reports.cs · Get:84 | VIEW_ANALYTICS | analyticsService:71 | 7 | 0 |
| E175 | GET `/api/v1/reports/{reportId}/download` | backend/Reports.cs · Download:86 | VIEW_ANALYTICS | — | 7 | 0 |
| E176 | GET `/api/v1/reports/jobs/{reportId}/download` | backend/Reports.cs · Download:86 | VIEW_ANALYTICS | analyticsService:79 | 7 | 0 |
| E177 | POST `/api/v1/reports/export` | backend/Reports.cs · Export:88 | EXPORT_REPORTS | analyticsService:67 | 7 | 0 |
| E178 | GET `/api/v1/human-reviews` | backend/Reviews.cs · Queue:73 | Inspect | QualityInspectionPage:40, humanReviewService:6 | 2 | 8 |
| E179 | PUT `/api/v1/human-reviews/{reviewId}/checklist` | backend/Reviews.cs · Checklist:170 | APPROVE_QUALITY_REVIEW | humanReviewService:3 | 1 | 0 |
| E180 | GET `/api/v1/human-reviews/{reviewId}` | backend/Reviews.cs · Get:183 | Inspect | humanReviewService:10 | 5 | 8 |
| E181 | GET `/api/v1/quality/assessments/{assessmentId}/review` | backend/Reviews.cs · ByAssessment:185 | Inspect | — | 3 | 0 |
| E182 | GET `/api/v1/quality/assessments/{assessmentId}/human-review` | backend/Reviews.cs · ByAssessment:185 | Inspect | — | 1 | 0 |
| E183 | GET `/api/v1/human-reviews/assessment/{assessmentId}` | backend/Reviews.cs · ByAssessment:185 | Inspect | humanReviewService:14 | 1 | 0 |
| E184 | POST `/api/v1/quality/assessments/{assessmentId}/human-review` | backend/Reviews.cs · ByAssessment:185 | Inspect | — | 1 | 0 |
| E185 | POST `/api/v1/human-reviews/{reviewId}/assign` | backend/Reviews.cs · Assign:192 | APPROVE_QUALITY_REVIEW | humanReviewService:18 | 1 | 0 |
| E186 | PATCH `/api/v1/human-reviews/{reviewId}/assign` | backend/Reviews.cs · Assign:192 | APPROVE_QUALITY_REVIEW | — | 1 | 0 |
| E187 | GET `/api/v1/human-reviews/{reviewId}/decisions` | backend/Reviews.cs · History:209 | Inspect | — | 1 | 0 |
| E188 | GET `/api/v1/human-reviews/{reviewId}/decision-history` | backend/Reviews.cs · History:209 | Inspect | — | 1 | 0 |
| E189 | GET `/api/v1/quality/assessments/{assessmentId}/decisions` | backend/Reviews.cs · Previous:211 | Inspect | — | 1 | 0 |
| E190 | GET `/api/v1/quality/assessments/{assessmentId}/decision-history` | backend/Reviews.cs · Previous:211 | Inspect | — | 1 | 0 |
| E191 | POST `/api/v1/human-reviews/{reviewId}/decisions` | backend/Reviews.cs · Decide:229 | APPROVE_QUALITY_REVIEW | humanReviewService:22 | 4 | 0 |
| E192 | POST `/api/v1/human-reviews/{reviewId}/escalate` | backend/Reviews.cs · Escalate:296 | Inspect | humanReviewService:26 | 1 | 0 |
| E193 | POST `/api/v1/intelligence/risk/evaluate` | backend/Risk.cs · Evaluate:11 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + RISK_MANAGE | intelligenceService:103 | 1 | 0 |
| E194 | GET `/api/v1/intelligence/risk/assessments/latest` | backend/Risk.cs · Latest:49 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:107 | 1 | 6 |
| E195 | GET `/api/v1/intelligence/risk/alerts` | backend/Risk.cs · Alerts:55 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:111 | 1 | 6 |
| E196 | GET `/api/v1/intelligence/risk/alerts/{id}` | backend/Risk.cs · Get:57 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:115 | 1 | 0 |
| E197 | PATCH `/api/v1/intelligence/risk/alerts/{id}/status` | backend/Risk.cs · Update:59 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + RISK_MANAGE | intelligenceService:119 | 1 | 0 |
| E198 | GET `/api/v1/intelligence/risk/dashboard` | backend/Risk.cs · Dashboard:71 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:123 | 1 | 6 |
| E199 | GET `/api/v1/intelligence/overview` | backend/Risk.cs · Get:101 | INTELLIGENCE_VIEW | intelligenceService:5 | 1 | 6 |
| E200 | GET `/api/v1/analytics/vendors` | backend/VendorAnalytics.cs · Vendors:72 | VIEW_ANALYTICS | analyticsService:25 | 4 | 12 |
| E201 | GET `/api/v1/analytics/vendors/{vendorId}` | backend/VendorAnalytics.cs · One:74 | VIEW_ANALYTICS | analyticsService:18 | 2 | 6 |
| E202 | GET `/api/v1/analytics/vendors/{vendorId}/performance` | backend/VendorAnalytics.cs · One:74 | VIEW_ANALYTICS | — | 1 | 0 |
| E203 | GET `/api/v1/analytics/vendors/comparison` | backend/VendorAnalytics.cs · Compare:76 | VIEW_ANALYTICS | analyticsService:39 | 1 | 10 |
| E204 | GET `/api/v1/analytics/vendors/rankings` | backend/VendorAnalytics.cs · Rankings:99 | VIEW_ANALYTICS | analyticsService:32 | 1 | 0 |
| E205 | GET `/api/v1/vendors` | backend/Vendors.cs · List:22 | VENDOR_VIEW | vendorService:18 | 5 | 17 |
| E206 | GET `/api/vendors` | backend/Vendors.cs · List:22 | VENDOR_VIEW | — | 1 | 0 |
| E207 | GET `/api/v1/vendors/{id}` | backend/Vendors.cs · Detail:46 | VENDOR_VIEW | vendorService:24 | 1 | 6 |
| E208 | GET `/api/vendors/{id}` | backend/Vendors.cs · Detail:46 | VENDOR_VIEW | — | 6 | 0 |
| E209 | POST `/api/v1/vendors` | backend/Vendors.cs · Create:92 | VENDOR_CREATE | vendorService:28 | 1 | 0 |
| E210 | POST `/api/vendors` | backend/Vendors.cs · Create:92 | VENDOR_CREATE | — | 1 | 0 |
| E211 | PUT `/api/v1/vendors/{id}` | backend/Vendors.cs · Update:109 | PLATFORM_ADMIN,VENDOR | vendorService:32 | 1 | 0 |
| E212 | PUT `/api/vendors/{id}` | backend/Vendors.cs · Update:109 | PLATFORM_ADMIN,VENDOR | — | 1 | 0 |
| E213 | PATCH `/api/v1/vendors/{id}/status` | backend/Vendors.cs · Status:119 | VENDOR_STATUS_MANAGE | vendorService:36 | 1 | 0 |
| E214 | PATCH `/api/vendors/{id}/status` | backend/Vendors.cs · Status:119 | VENDOR_STATUS_MANAGE | — | 1 | 0 |
| E215 | GET `/api/v1/ai/models` | backend/Vision.cs · Models:12 | VisionRead | aiVisionService:16 | 1 | 0 |
| E216 | GET `/api/v1/evidence/{evidenceId}/analysis` | backend/Vision.cs · List:40 | VisionRead | aiVisionService:8 | 1 | 0 |
| E217 | GET `/api/v1/ai/inferences/{inferenceId}` | backend/Vision.cs · Get:49 | VisionRead | aiVisionService:12 | 1 | 0 |
| E218 | POST `/api/v1/evidence/{evidenceId}/analyze` | backend/Vision.cs · Analyze:94 | VisionRead + VisionWrite | aiVisionService:4 | 1 | 0 |
| E219 | POST `/api/v1/workertrust/workers` | backend/Workers.cs · Register:226 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | workertrustService:23 | 1 | 0 |
| E220 | POST `/api/workertrust/workers` | backend/Workers.cs · Register:226 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | — | 1 | 0 |
| E221 | GET `/api/v1/workertrust/workers` | backend/Workers.cs · Workers:242 | WORKER_VIEW | workertrustService:13 | 1 | 2 |
| E222 | GET `/api/workertrust/workers` | backend/Workers.cs · Workers:242 | WORKER_VIEW | — | 1 | 0 |
| E223 | GET `/api/v1/workertrust/workers/{id}` | backend/Workers.cs · Detail:259 | WORKER_VIEW | workertrustService:19 | 2 | 0 |
| E224 | GET `/api/workertrust/workers/{id}` | backend/Workers.cs · Detail:259 | WORKER_VIEW | — | 2 | 0 |
| E225 | POST `/api/v1/workertrust/workers/{id}/documents` | backend/Workers.cs · Upload:266 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | workertrustService:34 | 1 | 0 |
| E226 | POST `/api/workertrust/workers/{id}/documents` | backend/Workers.cs · Upload:266 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | — | 1 | 0 |
| E227 | PATCH `/api/v1/workertrust/documents/{documentId}/review` | backend/Workers.cs · ReviewDocument:281 | WORKER_VERIFY | workertrustService:40 | 1 | 0 |
| E228 | PATCH `/api/workertrust/documents/{documentId}/review` | backend/Workers.cs · ReviewDocument:281 | WORKER_VERIFY | — | 1 | 0 |
| E229 | PATCH `/api/v1/workertrust/verifications/{verificationId}/review` | backend/Workers.cs · Verify:290 | WORKER_VERIFY | workertrustService:47 | 1 | 0 |
| E230 | PATCH `/api/workertrust/verifications/{verificationId}/review` | backend/Workers.cs · Verify:290 | WORKER_VERIFY | — | 1 | 0 |
| E231 | POST `/api/v1/workertrust/workers/{id}/certifications` | backend/Workers.cs · AddCertification:301 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | workertrustService:54 | 1 | 0 |
| E232 | POST `/api/workertrust/workers/{id}/certifications` | backend/Workers.cs · AddCertification:301 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | — | 1 | 0 |
| E233 | PATCH `/api/v1/workertrust/certifications/{certId}/verify` | backend/Workers.cs · VerifyCert:311 | WORKER_VERIFY | workertrustService:58 | 1 | 0 |
| E234 | PATCH `/api/workertrust/certifications/{certId}/verify` | backend/Workers.cs · VerifyCert:311 | WORKER_VERIFY | — | 1 | 0 |
| E235 | POST `/api/v1/workertrust/workers/{id}/approval` | backend/Workers.cs · Approve:322 | WORKER_APPROVE | workertrustService:64 | 1 | 0 |
| E236 | POST `/api/workertrust/workers/{id}/approval` | backend/Workers.cs · Approve:322 | WORKER_APPROVE | — | 1 | 0 |
| E237 | POST `/api/v1/workertrust/workers/{id}/suspend` | backend/Workers.cs · Suspend:336 | WORKER_SAFETY | workertrustService:68 | 1 | 0 |
| E238 | POST `/api/workertrust/workers/{id}/suspend` | backend/Workers.cs · Suspend:336 | WORKER_SAFETY | — | 1 | 0 |
| E239 | POST `/api/v1/workertrust/workers/{id}/reactivate` | backend/Workers.cs · Reactivate:353 | WORKER_SAFETY | workertrustService:72 | 1 | 0 |
| E240 | POST `/api/workertrust/workers/{id}/reactivate` | backend/Workers.cs · Reactivate:353 | WORKER_SAFETY | — | 1 | 0 |
| E241 | GET `/api/v1/workertrust/workers/{id}/qr-badge` | backend/Workers.cs · Qr:370 | WORKER_VIEW | workertrustService:76 | 1 | 0 |
| E242 | GET `/api/workertrust/workers/{id}/qr-badge` | backend/Workers.cs · Qr:370 | WORKER_VIEW | — | 1 | 0 |
| E243 | POST `/api/v1/workertrust/workers/{id}/assignments` | backend/Workers.cs · Assign:383 | WORKER_ASSIGN | workertrustService:80 | 1 | 0 |
| E244 | POST `/api/workertrust/workers/{id}/assignments` | backend/Workers.cs · Assign:383 | WORKER_ASSIGN | — | 1 | 0 |
| E245 | DELETE `/api/v1/workertrust/assignments/{assignmentId}` | backend/Workers.cs · Cancel:417 | WORKER_ASSIGN | workertrustService:84 | 1 | 0 |
| E246 | DELETE `/api/workertrust/assignments/{assignmentId}` | backend/Workers.cs · Cancel:417 | WORKER_ASSIGN | — | 1 | 0 |
| E247 | POST `/api/v1/workertrust/site-access/check-in` | backend/Workers.cs · CheckIn:470 | WORKER_SITE_ACCESS | workertrustService:88 | 6 | 0 |
| E248 | POST `/api/workertrust/site-access/check-in` | backend/Workers.cs · CheckIn:470 | WORKER_SITE_ACCESS | — | 6 | 0 |
| E249 | POST `/api/v1/workertrust/site-access/check-out` | backend/Workers.cs · CheckOut:510 | WORKER_SITE_ACCESS | workertrustService:92 | 1 | 0 |
| E250 | POST `/api/workertrust/site-access/check-out` | backend/Workers.cs · CheckOut:510 | WORKER_SITE_ACCESS | — | 1 | 0 |
| E251 | GET `/api/v1/workertrust/site-access/emergency-headcount` | backend/Workers.cs · Headcount:530 | WORKER_HEADCOUNT | workertrustService:96 | 4 | 2 |
| E252 | GET `/api/workertrust/site-access/emergency-headcount` | backend/Workers.cs · Headcount:530 | WORKER_HEADCOUNT | — | 4 | 0 |
| E253 | GET `/api/v1/workertrust/site-access/attendance` | backend/Workers.cs · Attendance:558 | WORKER_VIEW | workertrustService:102 | 1 | 0 |
| E254 | GET `/api/workertrust/site-access/attendance` | backend/Workers.cs · Attendance:558 | WORKER_VIEW | — | 1 | 0 |
| E255 | POST `/api/v1/workertrust/incidents` | backend/Workers.cs · Report:568 | WORKER_SAFETY | workertrustService:108 | 1 | 0 |
| E256 | POST `/api/workertrust/incidents` | backend/Workers.cs · Report:568 | WORKER_SAFETY | — | 1 | 0 |
| E257 | GET `/api/v1/workertrust/incidents` | backend/Workers.cs · Incidents:582 | WORKER_SAFETY | workertrustService:121 | 1 | 0 |
| E258 | GET `/api/workertrust/incidents` | backend/Workers.cs · Incidents:582 | WORKER_SAFETY | — | 1 | 0 |
| E259 | PATCH `/api/v1/workertrust/incidents/{id}/resolve` | backend/Workers.cs · Resolve:584 | WORKER_SAFETY | workertrustService:127 | 1 | 0 |
| E260 | PATCH `/api/workertrust/incidents/{id}/resolve` | backend/Workers.cs · Resolve:584 | WORKER_SAFETY | — | 1 | 0 |
| E261 | GET `/api/v1/workertrust/analytics` | backend/Workers.cs · Analytics:596 | WORKER_VIEW | workertrustService:131 | 1 | 10 |
| E262 | GET `/api/workertrust/analytics` | backend/Workers.cs · Analytics:596 | WORKER_VIEW | — | 1 | 0 |
| E263 | GET `/api/v1/work-zones` | backend/Zones.cs · List:23 | ReadZone | workZoneService:18 | 7 | 22 |
| E264 | GET `/api/v1/work-zones/{id}` | backend/Zones.cs · Detail:42 | ReadZone | workZoneService:24 | 8 | 0 |
| E265 | POST `/api/v1/work-zones` | backend/Zones.cs · Create:84 | PLATFORM_ADMIN,PROJECT_MANAGER | workZoneService:28 | 1 | 0 |
| E266 | PUT `/api/v1/work-zones/{id}` | backend/Zones.cs · Update:105 | PLATFORM_ADMIN,PROJECT_MANAGER | workZoneService:32 | 1 | 0 |
| E267 | PATCH `/api/v1/work-zones/{id}/status` | backend/Zones.cs · Status:114 | PLATFORM_ADMIN,PROJECT_MANAGER | workZoneService:36 | 1 | 0 |

## Python service operations

The ten Python actions are covered in [AI feasibility](AI_FEASIBILITY_AND_GAP_ANALYSIS.md). Isolate inference and extraction as machine-to-machine operations. Keep FastAPI stateless and SQL writes under .NET.
