# SRS implementation gap analysis

InfraPulse-Migrated · 14 December 2026 · 0a2aa5a · SRS v1.0 review

[Trace data](SRS_REQUIREMENTS_TRACEABILITY.json) · [Modules](MODULE_COMPLETION_REPORT.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Status](UPDATED_PROJECT_STATUS.md)

The source baseline for this edition is the available 48-page **InfraPulse_SRS_v1.0.pdf** and 33-page **InfraPulse_BRD_v1.0.pdf**, both dated 14 December 2026. The named DOCX originals and companion input JSON were unavailable for comparison. This is a provisional reconstruction. SRS p. 2 explicitly pairs each F rule with its same-numbered M rule. Each of the 112 table rows and its observable outcome was extracted, joined to its BRD text and checked for uniqueness. Reconcile any supplied originals by ID and wording before treating this as the final controlled baseline. No equivalence to unseen versions is claimed.

**SRS acceptance coverage is 0/112 (0.0%).** SRS pp. 45–48 require current evidence for the complete behaviour and observable result of a unique F rule. No rule has a complete passing evidence packet in this review. This measures acceptance proof, not the amount of working software. The current evidence register has two failed rule probes, two blocked rules and 108 untested full outcomes. Of six broken classifications, four are source contradictions without a new dynamic test. Do not count these as four executed failures.

**Earlier technical audit** — 86 of 130 criteria, 66.2%, across 26 capabilities. **Prior BRD estimate** — 27.75 weighted points out of 112, 24.8%, across 28 modules. The SRS uses its own acceptance criteria and counting method. The SRS numerator counts current passes once each. Unit passes, nearby routes and historical write results contribute zero without a complete current rule check. Seven service targets, 28 module scenarios and 14 integrated scripts are reported separately.

| Code | Classification | Count | Evidence threshold |
| --- | --- | --- | --- |
| V | Fully implemented and verified | 0 | Current positive and negative evidence covers the entire outcome. |
| U | Implemented but unverified | 1 | The core capability appears present but current proof is incomplete. |
| P | Partially implemented | 46 | Real controls cover only part of the required behaviour. |
| B | Backend only | 4 | Relevant API operations exist. The required UI workflow is absent or disconnected, and server checks may still be incomplete. |
| F | Frontend only | 0 | A presentation path lacks server enforcement. |
| S | Simulated | 2 | A sandbox effect substitutes for a more extensive required behaviour. |
| M | Missing | 51 | No matching business operation was found after checking equivalent code. |
| X | Broken | 6 | A fresh failed probe or direct control-flow conflict contradicts the SRS. |
| K | Blocked | 2 | External approval or evidence needed for the requested capability is missing. |
## Current verification and earlier evidence

| Work performed this phase | Result and boundary |
|---|---|
| Source and document check | Archived HEAD and compared all 264 tracked text files with the inspected tree. Reviewed the full five audit reports, 48 SRS and 33 BRD PDF pages. Static import graph reached 97 of 118 non-test Angular JS and TS sources. Parsed 267 unique ASP.NET method/path pairs in 31 controllers, including aliases, and mapped 64 EF entities. |
| Production Angular build | `npm.cmd run build` succeeded in 33.228 s. Leaflet CommonJS warning. Used installed dependencies linked into an isolated Git archive. This is not a fresh package installation. |
| EX-01 · F01.1 and N01 | Restricted Chromium /login to the newly built assets. Missing paths returned 404. The application tried to read admin from an undefined object, with zero #email controls after 1.2 seconds. No credentials were used. |
| Frontend regression | Installed reference Vitest runner, frontend/src/tests plus both auth suites, one worker. 12 files, 128 passes in 6.61 s. Five overlapping auth cases and test fixtures limit interpretation. No tracked Vitest script in package.json. |
| .NET Release and EF Core | Local cache restore with package auditing disabled, `dotnet build backend -c Release --no-restore` succeeded in 30.11 s, zero warnings or errors. EF pending model check returned no changes. No .NET unit project identified. |
| SQL Server 2022 Express | Read-only `SSMS-Verify.sql` via sqlcmd and `transfer.check` via ODBC on both migrated catalogs. 64 tables, 837 columns, 169 FKs, 315 secondary indexes, 33 unique indexes, 3 checks, 21 sequences and 4 applied migrations per database. Primary had 8 projects, 14 assignments, 0 evidence and 0 milestones. QA had 14 projects, 17 assignments, 10 evidence files with matching hashes, 10 previews, 3 matching contract documents and 8 milestones. |
| Python regression | `python -m pytest -p no:cacheprovider -q` from the archive passed 22 cases in 7.03 s with one TestClient deprecation warning. Synthetic positives do not establish field accuracy. |
| EX-02 · F05.2 | FastAPI TestClient posted “Agenda for a team meeting. No construction requirements supplied.” to the extraction handler. HTTP 200 returned pavement and excavation terms instead of zero. Whitespace was rejected with 400. No document was approved or inserted into an application database. |

The earlier 14 December audit, not this run, recorded 204 routed visits, 457 successful browser GETs on 53 patterns, 16 selected SQL/API/display matches, 628 HTTP checks including 548 successes and 80 expected errors, historical write flows and database OFFLINE/ONLINE digests. The earlier mobile sample had 33 overflowing admin pages out of 34 at 390 px. No fresh authenticated business journey, access-revocation exercise, race, mobile capture, import, restore, bank integration or owner review is claimed. No application source or production records were changed.

## Architecture and shared contract gaps

| Layer | Reuse | Remaining SRS obligation |
|---|---|---|
| Angular | `frontend/src/main.ts`, `page.ts`, `routes.ts`, `view.js` and existing HTTP adapters in `frontend/src/services`. Preserve 35 component routes including aliases, login and wildcard. | Stop eager demo reads before routing. Add a scoped organisation selector, blocked-action explanations, grant-aware navigation, field usability and offline receipt states. |
| ASP.NET Core | `backend/Program.cs` reloads SQL users and builds role claims. `Identity.cs` implements sign-in, refresh and logout. `Permissions.cs` maps five roles. | SRS p. 4 requires effective organisation, grant period, object scope and independent natural persons on every action and download. Privileged actions need MFA. Use non-disclosing 404 for foreign objects and 403 for known prohibited actions. |
| API conventions | Keep envelope, current call sites and aliases. Program.cs:26–32 uses 400 for binding and validation. Existing pagination often accepts page and size. | Migrate clients compatibly to 400 malformed, 422 field issues, 412 stale version, 409 conflict or changed replay content, 503 transient. Return field, code, safe message and correlation. Default cursor limit 25, maximum 100, stable ID ordering. Use 200 for decisions, 201 creations, 202 plus status link for jobs. |
| EF Core and SQL Server | Extend `backend/InfraDb.cs` and its versioned migrations. Keep SQL as the sole primary database, including stored originals. Protect existing IDs and signed histories. | SRS pp. 6–8 require server revision tokens, scoped uniqueness and transactionally coordinated state, audit and outgoing event. `Portfolio.cs:26–41` calls `Audit.cs:29–55` through a separate transaction. Resolve this before relying on cross-service history. |
| Validation | `backend/Requests.cs` and Angular forms already validate dates, PIN, budget and names. | Reconcile the SRS’s trimmed name 160, reference 100, reason 1,000 and proposed decimal(19,4) rates and quantities with existing data before constraints. Keep PIN as six-digit text. Store UTC plus site time zone and half-open windows. Never silently truncate or reinterpret old values. |
| FastAPI and OpenCV | Existing extraction, image checks and analysis under `ai-service/app/api`, called from `Contracts.cs` and `Vision.cs`. | Validate input and abstain on unsupported work. Queue immutable revisions and handle worker failures. Store the raw visual rubric separately from completeness and confidence. Keep service identities private and avoid transactions spanning long HTTP analysis. |
| Background and operations | Existing scripts start local Angular, Kestrel and Uvicorn. Worker notifications, risk records and immediate CSV creation cover narrow needs. | No general durable hosted queue processor for scoring, notifications or settlement recovery identified. Add deduplication, controlled retries and telemetry. Environment and release authority must be explicit. |

The SRS paths under /api/v1 and the screen and record names are design proposals. Do not duplicate a verified endpoint or table just to match spelling. Reuse or wrap the existing operation and close the control gap, retaining consumer compatibility. Where no connector exists, record a verified manual source, verifier, time and digest. Pending authority decisions stay pending.

## How to read the mapping

Each module provides the actual component paths, current data model and service context inherited by its four rules. Each rule adds its controller, action, policy, evidence, gap, delivery dependency, acceptance and test references. Nearby endpoints and UI views in a missing rule are reuse candidates only. File-level test references denote related coverage and may not test that rule. No direct caller means no corresponding call was verified. Read the JSON for HTTP counts, individual route claims, EF keys and the full SRS design text. Server policy names are declarative checks, not proof of object isolation. All new names are proposals until implemented.

## M01 · Sign-in and delegated access

SRS p. 9 · BRD p. 7 · Platform owner · T01 · U01

**Required authority.** Admin provisions accounts. Organisation officer grants scope. Independent alternate signs after revocation.

**Existing Angular candidates.** `frontend/src/pages/LoginPage.js`, `frontend/src/pages/UserManagementPage.js`, `frontend/src/pages/ProfilePage.js`

**Server and business logic.** backend/Identity.cs · IdentityService and AuthController, Program.cs token validation, frontend/src/services/authService.js

**Existing SQL context.** users (root) · refresh_tokens → users · authentication_audit (root). **AI scope.** None required.

**Target behaviour.** Unauthenticated to authenticated to scoped. Expiry or revocation returns the session to a restricted state and requires fresh authorisation. “Setup is incomplete. Contact the administrator with this reference.” Return a support code without private configuration values.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /login, /workspaces and /admin/access. Show setup status, sign-in, context switch and delegation history. |
| Input rules | Login identifier, credential or identity-provider result, organisation ID, role code, start and expiry instants. Credentials must never appear in logs. |
| API operations | GET /bootstrap, POST /sessions, POST /sessions/refresh, DELETE /sessions/current, POST /grants/{id}/revoke. |
| Logical records | User, Membership, Delegation and Session. Bind each grant to the effective party and permitted actions. |

<a id="f01-1"></a>

### F01.1 · Broken · P0

Load documented defaults or a public runtime file. Display setup errors before routing.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M01.1 · DEV-01-1 · S01 |
| Current frontend context | `/login` LoginPage |
| API, source and declared access | `GET /api/health` · HealthController.Health · backend/Identity.cs:94 · public |
| Existing implementation, checks and defects | frontend/index.html:30 references local.js. LoginPage.js:15–55 constructs demo roles eagerly. start-api.ps1:8–14 reads an ignored reference input. |
| Required change | Load safe public defaults before route initialization. Show a reference-only error for bad required settings. Keep local role shortcuts optional. |
| Depends on | Safe public startup contract, no database requirement for rendering login. |
| Related test files | frontend/src/auth/auth.test.ts, frontend/src/auth/auth.test.js |
| Current outcome | FAILED · Fresh Chromium failure. LoginPage.js requires the ignored script before rendering. |
| Accept when | A fresh checkout reaches login without copying an ignored private file. |

<a id="f01-2"></a>

### F01.2 · Partially implemented · P0

Validate identity, rotate renewed sessions and challenge privileged actions.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M01.2 · DEV-01-2 · S02 |
| Current frontend context | `/login` LoginPage, `/profile` ProfilePage |
| API, source and declared access | `POST /api/auth/login` · AuthController.Login · backend/Identity.cs:107 · public<br>`POST /api/auth/refresh` · AuthController.Refresh · backend/Identity.cs:121 · public<br>`POST /api/auth/logout` · AuthController.Logout · backend/Identity.cs:151 · public |
| Existing implementation, checks and defects | Identity.cs:107–167 authenticates and rotates refresh state. Logout clears refresh authority. Active accounts are checked per token. No privileged challenge identified. |
| Required change | Check active sessions after logout as well as disabled users. Require step-up verification on privileged actions and verify session rotation and invalidation. |
| Depends on | Public configuration and a verified QA target. Grant-dependent actions require verified parties. |
| Related test files | frontend/src/auth/auth.test.ts, frontend/src/auth/auth.test.js, analytics-test.mjs, api-test.mjs, concurrency-test.mjs, coverage-test.mjs, evidence-test.mjs, finance-test.mjs, intelligence-test.mjs, payments-test.mjs, persistence-test.mjs, portfolio-test.mjs, quality-test.mjs, reviews-test.mjs, worker-test.mjs |
| Current outcome | UNTESTED · Identity.cs:151–167 revokes the refresh record. Program.cs:46–66 checks active user and roles without a visible session revocation check. Verify existing bearer invalidation separately. |
| Accept when | A signed-out or disabled user cannot continue a session. |

<a id="f01-3"></a>

### F01.3 · Partially implemented · P0

Resolve scope on each view, command, download and export.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M01.3 · DEV-01-3 · S02 |
| Current frontend context | `/login` LoginPage, `/users` UserManagementPage, `/profile` ProfilePage, `/reports` ReportsPage, `/analytics/projects` ProjectAnalyticsPage |
| API, source and declared access | `GET /api/users` · UserController.List · backend/Identity.cs:219 · MANAGE_USERS<br>`GET /api/v1/reports/jobs/{reportId}/download` · ReportExportController.Download · backend/Reports.cs:86 · VIEW_ANALYTICS |
| Existing implementation, checks and defects | Permission claims and some ownership checks exist. Analytics.cs:120 reads all projects. No temporal party policy. |
| Required change | Resolve party, record, time and delegated action at read and mutation. Test response metadata and private downloads as well as record bodies. |
| Depends on | Public configuration and a verified QA target. Grant-dependent actions require verified parties. |
| Related test files | frontend/src/auth/auth.test.ts, frontend/src/auth/auth.test.js, analytics-test.mjs, api-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A guessed foreign record reveals no content or private metadata. |

<a id="f01-4"></a>

### F01.4 · Partially implemented · P0

Revoke access and transfer pending tasks to an active delegate.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M01.4 · DEV-01-4 · S02 |
| Current frontend context | `/login` LoginPage, `/users` UserManagementPage, `/profile` ProfilePage, `/human-review` HumanReviewQueuePage |
| API, source and declared access | `PATCH /api/users/{id}/status` · UserController.Status · backend/Identity.cs:222 · MANAGE_USERS<br>`PATCH /api/users/{id}/role` · UserController.Role · backend/Identity.cs:223 · MANAGE_USERS |
| Existing implementation, checks and defects | Global role and status changes lack mandate history or pending-task diversion. |
| Required change | End active grants at effective time and reassign unfinished reviews once. Bind old signatures to their original grant. |
| Depends on | Public configuration and a verified QA target. Grant-dependent actions require verified parties. |
| Related test files | frontend/src/auth/auth.test.ts, frontend/src/auth/auth.test.js, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An open review cannot be signed after revocation. History retains its original signer. |

**Planned module exercise.** Sign in from a clean checkout. Revoke an inspector while a review is open. The next signature must fail and the original decisions must remain.

## M02 · Organisation and vendor register

SRS p. 10 · BRD p. 7 · Contract manager · T02 · U01

**Required authority.** Department officer verifies the party. Prime proposes a specialist. Contract manager approves scope independently.

**Existing Angular candidates.** `frontend/src/pages/VendorsPage.js`, `frontend/src/pages/VendorDetailPage.js`, `frontend/src/pages/UserManagementPage.js`

**Server and business logic.** backend/Vendors.cs · Apply and status, backend/Assignments.cs · create guard

**Existing SQL context.** vendors → users · vendor_service_categories → vendors · project_vendors → projects,users,vendors · users (root). **AI scope.** None required.

**Target behaviour.** Invited to under review to approved. Expiry or suspension ends new allocations. Reactivation requires renewed review. “Specialist scope exceeds the signed order.” Return the offending line or date to the prime and retain a draft.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /organisations, /vendors/{id} and /subcontracts. Show qualification, members, scopes, expiry and pending approvals. |
| Input rules | Party reference, name, party type, work categories, service areas, proof reference, expiry date and parent order ID for specialists. |
| API operations | POST /parties, POST /parties/{id}/invites, POST /subcontracts, POST /subcontracts/{id}/decision, POST /parties/{id}/suspend. |
| Logical records | Party, Qualification, Membership and Subcontract. Enforce a unique issuer and registered party reference. |

<a id="f02-1"></a>

### F02.1 · Partially implemented · P0

Check for an existing party before creating a record and track qualification expiry.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M02.1 · DEV-02-1 · S02 |
| Current frontend context | `/vendors` VendorsPage, `/vendors/:id` VendorDetailPage, `/users` UserManagementPage |
| API, source and declared access | `POST /api/v1/vendors` · VendorController.Create · backend/Vendors.cs:92 · VENDOR_CREATE<br>`PUT /api/v1/vendors/{id}` · VendorController.Update · backend/Vendors.cs:109 · PLATFORM_ADMIN,VENDOR |
| Existing implementation, checks and defects | Vendors.cs:60 tests normalised email and :100 ensures vendor-code uniqueness. Neither establishes legal issuer identity or expiry. |
| Required change | Resolve issuer and registration number before creation. Send possible duplicates to confidential review and expire qualifications automatically. |
| Depends on | F01 scoped access. Parent limit checks also need signed orders from F06 before final acceptance. |
| Related test files | frontend/src/tests/projectVendor.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A duplicate resolves to review of the existing party without merging private data. |

<a id="f02-2"></a>

### F02.2 · Missing · P0

Require a verified representative to accept the scoped invitation.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M02.2 · DEV-02-2 · S02 |
| Current frontend context | `/vendors` VendorsPage, `/vendors/:id` VendorDetailPage, `/users` UserManagementPage |
| API, source and declared access | `POST /api/auth/register` · AuthController.Register · backend/Identity.cs:105 · public<br>`POST /api/v1/projects/{projectId}/vendors` · ProjectController.Associate · backend/Portfolio.cs:234 · PLATFORM_ADMIN,PROJECT_MANAGER |
| Existing implementation, checks and defects | Self-registration and project association exist. No scoped invitation or accepting-representative verification found. |
| Required change | Issue scoped one-use invitations with representative proof. Gate vendor order acceptance on that proof. |
| Depends on | F01 scoped access. Parent limit checks also need signed orders from F06 before final acceptance. |
| Related test files | frontend/src/tests/projectVendor.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An unverified invite cannot activate an order. |

<a id="f02-3"></a>

### F02.3 · Missing · P0

Compare dates, quantities and delegated work types with the parent agreement.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M02.3 · DEV-02-3 · S02 |
| Current frontend context | `/vendors` VendorsPage, `/vendors/:id` VendorDetailPage, `/users` UserManagementPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Assignment vendor reference cannot represent a bounded subcontract. No parent-order approval found. |
| Required change | Compare the proposed specialist’s work types, quantity and time against the signed parent lines. Keep violations blocked. |
| Depends on | F01 scoped access. Parent limit checks also need signed orders from F06 before final acceptance. |
| Related test files | frontend/src/tests/projectVendor.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A subcontract outside its parent scope remains blocked. |

<a id="f02-4"></a>

### F02.4 · Partially implemented · P0

Suspend new commitments and list existing obligations for a continuity decision.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M02.4 · DEV-02-4 · S02 |
| Current frontend context | `/vendors` VendorsPage, `/vendors/:id` VendorDetailPage, `/users` UserManagementPage |
| API, source and declared access | `PATCH /api/v1/vendors/{id}/status` · VendorController.Status · backend/Vendors.cs:119 · VENDOR_STATUS_MANAGE<br>`POST /api/v1/work-assignments` · WorkAssignmentController.Create · backend/Assignments.cs:144 · AssignmentCreate |
| Existing implementation, checks and defects | Assignments.cs:167 checks ACTIVE and membership. Existing work lacks a continuity decision. |
| Required change | Retain active-vendor checks. Suspend all new commitments and create one continuity disposition per open obligation. |
| Depends on | F01 scoped access. Parent limit checks also need signed orders from F06 before final acceptance. |
| Related test files | frontend/src/tests/projectVendor.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Current work remains traceable and no new booking can be issued. |

**Planned module exercise.** A prime assigns part of a package to a specialist. An unauthorised subcontract stays pending and the specialist cannot open unrelated orders.

## M03 · Project, budget and package register

SRS p. 11 · BRD p. 8 · Project sponsor · T03 · U02

**Required authority.** Sponsor approves funds. Manager maintains package dates. Other authorities see shared dates only.

**Existing Angular candidates.** `frontend/src/pages/ProjectsPage.js`, `frontend/src/pages/ProjectDetailPage.js`, `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** backend/Portfolio.cs · Operations.Manages, project status and manager assignment, Milestones.cs

**Existing SQL context.** projects → users · project_manager_assignments → projects,users · project_vendors → projects,users,vendors · project_milestones → projects,users,vendor_agreements,vendors. **AI scope.** None required.

**Target behaviour.** Draft to sanctioned to active to closing to archived. A funding hold restricts new commitments without erasing certified balances. “Commitment exceeds available approval.” Present the excess and route a revision to the budget owner.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /projects, /projects/{id}/packages and /budgets. Show funding, timeline, revision history and separate package totals. |
| Input rules | Project reference, sponsor ID, manager ID, date range, currency code, sanctioned amount, funding status and corridor ID. Dates must fit the programme. |
| API operations | POST /projects, POST /projects/{id}/packages, POST /budgets/{id}/changes, GET /projects/{id}/totals, POST /projects/{id}/archive. |
| Logical records | Project, Package, FundingRevision, BudgetPosting and Milestone. Keep commitments and actual payments in distinct categories. |

<a id="f03-1"></a>

### F03.1 · Partially implemented · P0

Validate the sanction record and assigned manager before activation.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M03.1 · DEV-03-1 · S04 |
| Current frontend context | `/projects` ProjectsPage, `/projects/:id` ProjectDetailPage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/projects` · ProjectController.Create · backend/Portfolio.cs:173 · PLATFORM_ADMIN<br>`PUT /api/v1/projects/{id}/manager` · ProjectController.Reassign · backend/Portfolio.cs:222 · PLATFORM_ADMIN<br>`PATCH /api/v1/projects/{id}/status` · ProjectController.Status · backend/Portfolio.cs:201 · PLATFORM_ADMIN,PROJECT_MANAGER |
| Existing implementation, checks and defects | Portfolio.cs:201–221 checks management and allowed status pairs. ACTIVE is not gated on a funding sanction in this action. |
| Required change | Check current manager assignment, funding and sanction before activation. Preserve existing project editing and status rules. |
| Depends on | M02 |
| Related test files | frontend/src/tests/projectVendor.test.ts, frontend/src/tests/milestones.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Missing sanction details prevent funded status. |

<a id="f03-2"></a>

### F03.2 · Backend only · P0

Allocate dated packages to named authorities and map milestones to owners.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M03.2 · DEV-03-2 · S04 |
| Current frontend context | `/projects` ProjectsPage, `/projects/:id` ProjectDetailPage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/milestones` · ProjectMilestoneController.Create · backend/Milestones.cs:174 · MANAGE_MILESTONES<br>`POST /api/v1/milestones/{milestoneId}/assignments` · ProjectMilestoneController.Associate · backend/Milestones.cs:222 · MANAGE_MILESTONES |
| Existing implementation, checks and defects | Milestones can link assignments. No commercial package editor or approved measures by package. |
| Required change | Add package authority, programme bounds and owner links to milestones. Expose dates through a shared view stripped of rates. |
| Depends on | M02 |
| Related test files | frontend/src/tests/projectVendor.test.ts, frontend/src/tests/milestones.test.ts, concurrency-test.mjs, finance-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A planner sees shared activity dates but no other party’s rates. |

<a id="f03-3"></a>

### F03.3 · Missing · P0

Recompute current commitments with concurrent changes inside the transaction.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M03.3 · DEV-03-3 · S04 |
| Current frontend context | `/projects` ProjectsPage, `/projects/:id` ProjectDetailPage, `/milestones` MilestonesPage |
| API, source and declared access | `GET /api/v1/finance/dashboard/summary` · FinanceReviewController.Dashboard · backend/Finance.cs:96 · VIEW_MILESTONES<br>`POST /api/v1/projects` · ProjectController.Create · backend/Portfolio.cs:173 · PLATFORM_ADMIN |
| Existing implementation, checks and defects | Project budgets and finance totals exist without transactionally enforced concurrent commitments. |
| Required change | Lock the sanctioned balance while recalculating commitments. Verify two simultaneous proposals cannot overcommit a budget. |
| Depends on | M02 |
| Related test files | frontend/src/tests/projectVendor.test.ts, frontend/src/tests/milestones.test.ts, concurrency-test.mjs, coverage-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Two simultaneous orders cannot both consume the same remaining budget. |

<a id="f03-4"></a>

### F03.4 · Missing · P0

Check order closure or signed transfer before archival.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M03.4 · DEV-03-4 · S04 |
| Current frontend context | `/projects` ProjectsPage, `/projects/:id` ProjectDetailPage, `/milestones` MilestonesPage |
| API, source and declared access | `PATCH /api/v1/projects/{id}/status` · ProjectController.Status · backend/Portfolio.cs:201 · PLATFORM_ADMIN,PROJECT_MANAGER |
| Existing implementation, checks and defects | Portfolio.cs:201–221 handles completion and cancellation. No order-transfer-aware archival path identified. |
| Required change | Introduce an archive guard over open orders and transfer documents with responsible-party links. Preserve status history. |
| Depends on | M02 |
| Related test files | frontend/src/tests/projectVendor.test.ts, frontend/src/tests/milestones.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An unresolved order links directly to the party responsible for closure. |

**Planned module exercise.** Create two packages under different authorities on one corridor. Each party sees the shared dates and only its own commercial terms.

## M04 · PIN-based tender discovery and award

SRS p. 12 · BRD p. 8 · Tender officer · T04 · U02

**Required authority.** Tender officer verifies notices. Bidders see public fields. Delegated officer confirms award.

**Existing Angular candidates.** No corresponding view located.

**Server and business logic.** No tender service. Project postal codes are adjacent data only.

**Existing SQL context.** No supporting domain relationship found. **AI scope.** None required.

**Target behaviour.** Draft to published to closed to awarded. Amendments supersede earlier versions. Withdrawal or cancellation ends eligibility. “Notice is no longer current.” Display the active revision and require the officer to reconfirm any draft award.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /tenders, /tenders/{id}/revisions and /awards. Show map, watchlist, issuer, status, closing date and last source check. |
| Input rules | Issuer ID, reference, revision, PIN array, title, category, eligibility text, source link, closing instant and award proof when applicable. |
| API operations | GET /tenders?pin=400001, POST /tenders, POST /tenders/{id}/revisions, POST /tenders/{id}/watch, POST /awards. |
| Logical records | Tender, TenderPIN, NoticeRevision, Subscription and Award. Enforce unique issuer, tender reference and revision. |

<a id="f04-1"></a>

### F04.1 · Missing · P0

Validate source, freshness and PIN membership before publishing a revision.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M04.1 · DEV-04-1 · S04 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Project PIN has no official notice, issuer revision or verified timestamp. |
| Required change | Register official revisions with verification timestamp, unique issuer reference and a many-to-many PIN index. Deduplicate search results. |
| Depends on | M02, M03 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | One notice covering two PINs is returned once per search. |

<a id="f04-2"></a>

### F04.2 · Missing · P0

Filter by status, deadline, category and location. Show stale-source warnings.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M04.2 · DEV-04-2 · S04 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Project filtering and the zone map do not search tenders. |
| Required change | Add authorised filters and freshness policy. Simulate an outage and retain the last verified timestamp on screen. |
| Depends on | M02, M03 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A feed outage leaves a visible last-check timestamp. |

<a id="f04-3"></a>

### F04.3 · Missing · P0

Preserve amendment, bid reference and replacement history without copying sealed offers.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M04.3 · DEV-04-3 · S04 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No tender amendment, withdrawal or re-tender lineage. |
| Required change | Link immutable revisions, subscribers and bid references. Send one deadline-change event without copying sealed bid content. |
| Depends on | M02, M03 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A subscriber receives one alert for a changed deadline. |

<a id="f04-4"></a>

### F04.4 · Missing · P0

Verify award amount, recipient and signed version before order creation.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M04.4 · DEV-04-4 · S04 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No signed award precondition on ordinary assignments. |
| Required change | Verify amount, signed scope, recipient and current revision before issuing any new order. Block withdrawn revisions. |
| Depends on | M02, M03 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Neither a watchlist nor a cancelled notice can authorise work. |

**Planned module exercise.** An amended deadline replaces the visible date. The prior notice remains traceable and a cancelled version cannot be converted to an order.

## M05 · Agreements and document extraction

SRS p. 13 · BRD p. 9 · Contract officer · T05 · U02

**Required authority.** Officer uploads. Qualified reviewer confirms sources. Author cannot publish their own proposal.

**Existing Angular candidates.** `frontend/src/pages/intelligence/IntelligenceSuitePage.js`, `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** backend/Agreements.cs · Version, backend/Contracts.cs · Upload, ai-service/app/services/contract_document_extractor.py

**Existing SQL context.** vendor_agreements → projects,users,vendors · vendor_agreement_versions → users,vendor_agreements · project_contracts → projects,users,vendors · contract_documents → project_contracts,users · contract_requirements → project_contracts,projects,users,work_zones. **AI scope.** Extraction and document relevance · FastAPI intelligence.

**Target behaviour.** Uploaded to classified to review to published. Unsupported input stops before activation. A replacement starts a new revision. “This document does not establish contract requirements.” Preserve the upload. Do not insert guessed clauses or default construction quantities.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /agreements/{id}, /documents/review. Show original page, highlighted passage, candidate value, unit, confidence and reviewer decision. |
| Input rules | Document type, contract ID, file digest, revision, effective date and language. A proposed field needs page, source span, value and unit where applicable. |
| API operations | POST /documents, POST /documents/{id}/extract, GET /extractions/{id}, POST /clauses/{id}/review, POST /agreements/{id}/publish. |
| Logical records | DocumentVersion, ExtractionJob, ClauseCandidate, ClauseDecision and AgreementVersion. Reference the exact file digest. |

<a id="f05-1"></a>

### F05.1 · Partially implemented · P0

Store the original and prevent edits to published content.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M05.1 · DEV-05-1 · S03 |
| Current frontend context | `/intelligence` IntelligenceSuitePage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/vendor-agreements` · VendorAgreementController.Create · backend/Agreements.cs:46 · MANAGE_AGREEMENTS<br>`GET /api/v1/vendor-agreements/{agreementId}/versions` · VendorAgreementController.Versions · backend/Agreements.cs:91 · VIEW_AGREEMENTS<br>`POST /api/v1/intelligence/contracts/{id}/documents` · ContractIntelligenceController.Upload · backend/Contracts.cs:123 · CONTRACT_MANAGE |
| Existing implementation, checks and defects | Agreement versions and contract bytes exist in distinct models. No proven drawing-to-clause publication lock. |
| Required change | Anchor agreement and drawing revisions to private digest-verified originals. Enforce effective dates and append-only publication. |
| Depends on | Approved document samples and F02 party authority for extraction. Link F04 award before order issue in S05. |
| Related test files | frontend/src/tests/intelligence.test.ts, ai-service/tests/test_intelligence.py, concurrency-test.mjs, finance-test.mjs, intelligence-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An updated drawing receives its own digest and effective date. |

<a id="f05-2"></a>

### F05.2 · Broken · P0

Classify before extraction and reject unrelated or unreadable input.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M05.2 · DEV-05-2 · S03 |
| Current frontend context | `/intelligence` IntelligenceSuitePage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/intelligence/contracts/{id}/documents` · ContractIntelligenceController.Upload · backend/Contracts.cs:123 · CONTRACT_MANAGE |
| Existing implementation, checks and defects | ai-service/app/api/intelligence.py:31–45 decodes submitted bytes and services/contract_document_extractor.py:167 inserts defaults on no match. Fresh probe generated false candidates. |
| Required change | Reject or abstain before creating any clause on unsupported content. Remove fallback construction terms and show a safe review reason. |
| Depends on | Approved document samples and F02 party authority for extraction. Link F04 award before order issue in S05. |
| Related test files | frontend/src/tests/intelligence.test.ts, ai-service/tests/test_intelligence.py, intelligence-test.mjs |
| Current outcome | FAILED · Fresh TestClient agenda probe returned 200 and two candidates. Whitespace returned 400. test_intelligence.py:25–28 covers positive extraction. |
| Accept when | The audit’s meeting agenda yields zero proposed or active construction rules. |

<a id="f05-3"></a>

### F05.3 · Partially implemented · P0

Require traceable passages and mark conflicting or missing values unresolved.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M05.3 · DEV-05-3 · S03 |
| Current frontend context | `/intelligence` IntelligenceSuitePage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/intelligence/contracts/{id}/documents` · ContractIntelligenceController.Upload · backend/Contracts.cs:123 · CONTRACT_MANAGE<br>`GET /api/v1/intelligence/contracts/{id}/requirements` · ContractIntelligenceController.ForContract · backend/Contracts.cs:182 · CONTRACT_VIEW |
| Existing implementation, checks and defects | Contracts.cs:151-160 reads a preview and maps proposed values with defaults. Page-level provenance is incomplete. |
| Required change | Persist source page, exact span, measurement unit and uncertainty with each candidate. Preserve null values and flag conflicting clauses. |
| Depends on | Approved document samples and F02 party authority for extraction. Link F04 award before order issue in S05. |
| Related test files | frontend/src/tests/intelligence.test.ts, ai-service/tests/test_intelligence.py, intelligence-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Each accepted term opens its source page. Unknown depth stays empty. |

<a id="f05-4"></a>

### F05.4 · Partially implemented · P0

Publish confirmed terms only and list orders affected by changes.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M05.4 · DEV-05-4 · S03 |
| Current frontend context | `/intelligence` IntelligenceSuitePage, `/milestones` MilestonesPage |
| API, source and declared access | `PATCH /api/v1/intelligence/requirements/{id}/approve` · ContractIntelligenceController.Review · backend/Contracts.cs:196 · CONTRACT_MANAGE<br>`PATCH /api/v1/intelligence/requirements/{id}/reject` · ContractIntelligenceController.Review · backend/Contracts.cs:196 · CONTRACT_MANAGE |
| Existing implementation, checks and defects | Named approval and rejection exist without dependent impact traversal. |
| Required change | Require authorised confirmation and mark affected live orders, tests and unsent releases for impact review. |
| Depends on | Approved document samples and F02 party authority for extraction. Link F04 award before order issue in S05. |
| Related test files | frontend/src/tests/intelligence.test.ts, ai-service/tests/test_intelligence.py, intelligence-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A revised test rule triggers review of open work and unsent payments. |

**Planned module exercise.** Process the unrelated agenda and an authentic agreement. The first produces no active clauses. The second supplies reviewable source references.

## M06 · Work orders, BOQ and quality plan

SRS p. 14 · BRD p. 9 · Authorised engineer · T06 · U02

**Required authority.** Contract officer issues. Engineer approves the plan. Assigned vendor accepts or seeks clarification.

**Existing Angular candidates.** `frontend/src/pages/WorkAllocationPage.js`, `frontend/src/pages/WorkAssignmentDetailPage.js`, `frontend/src/pages/VendorWorkPage.js`, `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** backend/Assignments.cs · vendor and linkage checks, Milestones.cs, Quality.cs

**Existing SQL context.** work_assignments → projects,users,vendors,work_zones · milestone_work_assignments → project_milestones,work_assignments · project_milestones → projects,users,vendor_agreements,vendors · quality_inspection_templates (root) · quality_inspection_criteria → quality_inspection_templates. **AI scope.** None required.

**Target behaviour.** Draft to issued to acknowledged to ready for scheduling. Clarification returns a draft to the officer without editing the issued copy. “Define the required test, acceptance range and signer before issuing this stage.” Link the precise incomplete checklist item.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /orders/{id}, /boq and /quality-plans. Edit lines, hold points, evidence templates, signers and pricing methods. |
| Input rules | Vendor and agreement IDs, segment ID, dates, unit, quantity, rate, pricing code, tolerances, stage sequence, required views, tests and signers. |
| API operations | POST /orders, POST /orders/{id}/lines, POST /quality-plans, POST /orders/{id}/issue, POST /orders/{id}/acknowledge. |
| Logical records | WorkOrder, BOQLine, QualityPlanVersion, Stage, HoldPoint, Milestone and Acknowledgement. Orders pin the approved plan version. |

<a id="f06-1"></a>

### F06.1 · Partially implemented · P0

Check vendor eligibility and ensure geometry, dates and references match the agreement.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M06.1 · DEV-06-1 · S05 |
| Current frontend context | `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/my-work` VendorWorkPage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/work-assignments` · WorkAssignmentController.Create · backend/Assignments.cs:144 · AssignmentCreate<br>`POST /api/v1/vendor-agreements` · VendorAgreementController.Create · backend/Agreements.cs:46 · MANAGE_AGREEMENTS |
| Existing implementation, checks and defects | Assignment verifies active vendor, zone, dates and linkage. No issued legal order with pricing and acceptance mandate. |
| Required change | Bind assignment to the approved award, ordered scope, map revision, terms, contractor eligibility and dates. Refuse excess scope. |
| Depends on | M03, M05, M07 |
| Related test files | frontend/src/tests/workAllocation.test.ts, concurrency-test.mjs, coverage-test.mjs, finance-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A scope beyond the award cannot be issued. |

<a id="f06-2"></a>

### F06.2 · Missing · P0

Require an approved pricing method and compatible quantity and unit.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M06.2 · DEV-06-2 · S05 |
| Current frontend context | `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/my-work` VendorWorkPage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Milestone value is a lump amount. No priced BOQ line model found. |
| Required change | Validate rate basis, unit dimension and limits on BOQ entry and subsequent claims. Reject incompatible units. |
| Depends on | M03, M05, M07 |
| Related test files | frontend/src/tests/workAllocation.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A measured item cannot switch from metres to square metres in a claim. |

<a id="f06-3"></a>

### F06.3 · Partially implemented · P0

Schedule witness points before work is concealed and assign test criteria.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M06.3 · DEV-06-3 · S05 |
| Current frontend context | `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/my-work` VendorWorkPage, `/milestones` MilestonesPage |
| API, source and declared access | `GET /api/v1/quality/templates` · QualityInspectionController.Templates · backend/Quality.cs:96 · QualityRead<br>`POST /api/v1/milestones` · ProjectMilestoneController.Create · backend/Milestones.cs:174 · MANAGE_MILESTONES<br>`POST /api/v1/milestones/{milestoneId}/assignments` · ProjectMilestoneController.Associate · backend/Milestones.cs:222 · MANAGE_MILESTONES |
| Existing implementation, checks and defects | Templates, criteria and milestone links coexist without stage-specific witness and concealment gates. |
| Required change | Pin templates and mandatory signed test definitions to ordered stages. Block concealment and readiness until the witness point clears. |
| Depends on | M03, M05, M07 |
| Related test files | frontend/src/tests/workAllocation.test.ts, concurrency-test.mjs, finance-test.mjs, payments-test.mjs, quality-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A stage with missing mandatory tests cannot become ready. |

<a id="f06-4"></a>

### F06.4 · Partially implemented · P0

Record acceptance or clarification against a specific order version.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M06.4 · DEV-06-4 · S05 |
| Current frontend context | `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/my-work` VendorWorkPage, `/milestones` MilestonesPage |
| API, source and declared access | `PATCH /api/v1/work-assignments/{id}/status` · WorkAssignmentController.Status · backend/Assignments.cs:253 · AssignmentStatus |
| Existing implementation, checks and defects | Assignment accepts or rejects work. The vendor start branch checks ACCEPTED without validating a complete issued plan. |
| Required change | Persist acknowledgement or clarification for the issued revision. Material changes require fresh acceptance. |
| Depends on | M03, M05, M07 |
| Related test files | frontend/src/tests/workAllocation.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A later material change requires fresh acknowledgement. |

**Planned module exercise.** An order lacking the required density test definition cannot start. Publishing an approved plan creates a traceable milestone and resubmission path.

## M07 · GIS work areas and geofences

SRS p. 15 · BRD p. 10 · Spatial planner · T07 · U03

**Required authority.** Planner proposes. Named road and utility authorities approve their boundaries.

**Existing Angular candidates.** `frontend/src/pages/WorkZonesPage.js`, `frontend/src/pages/WorkAllocationPage.js`

**Server and business logic.** backend/Zones.cs · Apply, backend/Evidence.cs · EvidenceImages.Coordinates, WorkZoneMap.js

**Existing SQL context.** work_zones → projects,users · projects → users. **AI scope.** None required.

**Target behaviour.** Draft to validated to approved. A superseding map sets affected plans to review required until the owner resolves impacts. “The segment falls outside the approved corridor.” Highlight the offending extent. A postal label cannot substitute for geometry.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /map, /zones/{id}/edit and /segments. Display active geometry, shared access, buffers and revision differences. |
| Input rules | Boundary type, coordinates, coordinate reference, optionally chainage start and end, road side, buffer in metres, PINs, mode and authority ID. |
| API operations | POST /zones, POST /zones/{id}/versions, POST /zones/{id}/validate, POST /zones/{id}/approve, GET /zones/{id}/impacts. |
| Logical records | Zone, BoundaryVersion, Segment and AccessArea. Store current approved limits separately from drafts with a spatial lookup. |

<a id="f07-1"></a>

### F07.1 · Partially implemented · P0

Validate coordinate ranges, shape integrity and increasing chainage.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M07.1 · DEV-07-1 · S04 |
| Current frontend context | `/work-zones` WorkZonesPage, `/work-allocation` WorkAllocationPage |
| API, source and declared access | `POST /api/v1/work-zones` · WorkZoneController.Create · backend/Zones.cs:84 · PLATFORM_ADMIN,PROJECT_MANAGER<br>`PUT /api/v1/work-zones/{id}` · WorkZoneController.Update · backend/Zones.cs:105 · PLATFORM_ADMIN,PROJECT_MANAGER |
| Existing implementation, checks and defects | Zones.cs:69–81 checks centre coordinates. Creation at :99 defaults radius to 500 m. No approved shape and chainage validation located. |
| Required change | Retain coordinate checks. Validate WGS 84 polygon integrity, metric buffers, increasing chainage and corridor containment. |
| Depends on | M03 |
| Related test files | frontend/src/tests/workZoneMap.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An invalid polygon or reversed extent cannot be approved. |

<a id="f07-2"></a>

### F07.2 · Missing · P0

Overlay shared junctions, access routes and approved buffers.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M07.2 · DEV-07-2 · S04 |
| Current frontend context | `/work-zones` WorkZonesPage, `/work-allocation` WorkAllocationPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Zone status is not joint map approval. No exclusions or shared junction registry found. |
| Required change | Model shared-access and junction footprints across authorities. Render overlap outside the centreline. |
| Depends on | M03 |
| Related test files | frontend/src/tests/workZoneMap.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The review shows conflicts beyond the centreline. |

<a id="f07-3"></a>

### F07.3 · Partially implemented · P0

Require an explicit choice between whole-zone and segment allocation.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M07.3 · DEV-07-3 · S04 |
| Current frontend context | `/work-zones` WorkZonesPage, `/work-allocation` WorkAllocationPage |
| API, source and declared access | `POST /api/v1/work-zones` · WorkZoneController.Create · backend/Zones.cs:84 · PLATFORM_ADMIN,PROJECT_MANAGER<br>`POST /api/v1/work-assignments` · WorkAssignmentController.Create · backend/Assignments.cs:144 · AssignmentCreate |
| Existing implementation, checks and defects | IsExclusiveLockEnabled controls one zone. No approved segment policy or explicit postal area geometry. |
| Required change | Require a signed choice of whole-zone or separated segments. Reject postal exclusivity without approved geometry. |
| Depends on | M03 |
| Related test files | frontend/src/tests/workZoneMap.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A full-PIN reservation without approved limits is rejected. |

<a id="f07-4"></a>

### F07.4 · Missing · P0

Compare new and old geometry before activation and queue impact checks.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M07.4 · DEV-07-4 · S04 |
| Current frontend context | `/work-zones` WorkZonesPage, `/work-allocation` WorkAllocationPage |
| API, source and declared access | `PUT /api/v1/work-zones/{id}` · WorkZoneController.Update · backend/Zones.cs:105 · PLATFORM_ADMIN,PROJECT_MANAGER |
| Existing implementation, checks and defects | Zone updates have no identified impact graph or previous-map binding. |
| Required change | Store and compare boundary revisions. Queue revalidation of dependent bookings and retain original transfer maps. |
| Depends on | M03 |
| Related test files | frontend/src/tests/workZoneMap.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Past handovers still open their original maps. |

**Planned module exercise.** Two packages in different PINs share a junction. The planner sees the conflict. Two independent streets in one PIN can proceed in segment mode.

## M08 · Spatial locks and conflict resolution

SRS p. 16 · BRD p. 10 · Project manager · T08 · U03

**Required authority.** Planner requests a slot. Manager authorises resolution. Loser sees minimum conflict data.

**Existing Angular candidates.** `frontend/src/pages/WorkZonesPage.js`, `frontend/src/pages/WorkAllocationPage.js`, `frontend/src/pages/WorkAssignmentDetailPage.js`

**Server and business logic.** backend/Dependencies.cs · SchedulingService.Evaluate, backend/Assignments.cs · creation transaction

**Existing SQL context.** work_zones → projects,users · work_assignments → projects,users,vendors,work_zones. **AI scope.** None required.

**Target behaviour.** Proposed to reserved to occupied to released. Overdue unfinished work remains occupied. A draft conflict check does not reserve a slot. “Area occupied. Review the conflicting window.” Return 409, permitted conflict details and the next feasible slot if known.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /reservations/calendar and /conflicts/{id}. Show footprint, active hours, priority reason and eligible alternatives. |
| Input rules | Segment and order IDs, vendor, activity type, start, end, access buffer, allocation mode and boundary revision. Require end after start. |
| API operations | POST /reservations/check, POST /reservations, POST /reservations/{id}/reschedule, POST /reservations/{id}/release. |
| Logical records | Reservation, Occupancy, Conflict and Resolution. Serialize conflicts over intersecting work areas, including cross-PIN geometry. |

<a id="f08-1"></a>

### F08.1 · Partially implemented · P0

Compare effective footprint, activity compatibility and overlapping time.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M08.1 · DEV-08-1 · S05 |
| Current frontend context | `/work-zones` WorkZonesPage, `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage |
| API, source and declared access | `POST /api/v1/work-assignments/validate` · WorkDependencyController.Validate · backend/Dependencies.cs:190 · ValidateAssignment<br>`POST /api/v1/work-assignments` · WorkAssignmentController.Create · backend/Assignments.cs:144 · AssignmentCreate |
| Existing implementation, checks and defects | Dependencies.cs:42-79 checks same project and zone with dates or exclusivity. Intersections across IDs are missed. |
| Required change | Use buffered physical intersection across PINs, half-open windows, actual overrun and explicit compatibility under current policy. |
| Depends on | M06, M07 |
| Related test files | frontend/src/tests/workAllocation.test.ts, coverage-test.mjs, portfolio-test.mjs |
| Current outcome | UNTESTED · portfolio-test.mjs:38 checks a duplicate activity. No cross-PIN booking race proof. |
| Accept when | Independent streets can proceed when policy and access allow. |

<a id="f08-2"></a>

### F08.2 · Partially implemented · P0

Recheck the conflict set atomically before committing occupancy.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M08.2 · DEV-08-2 · S05 |
| Current frontend context | `/work-zones` WorkZonesPage, `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage |
| API, source and declared access | `POST /api/v1/work-assignments` · WorkAssignmentController.Create · backend/Assignments.cs:144 · AssignmentCreate |
| Existing implementation, checks and defects | Assignments.cs:149 takes an update lock on one zone. No spatial contention key, safe retry or next-slot guarantee. |
| Required change | Lock the shared conflict domain in stable order and re-read reservations before insert. Return a scoped 409 refusal to the loser. |
| Depends on | M06, M07 |
| Related test files | frontend/src/tests/workAllocation.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · concurrency-test.mjs:56 races payment approval, not spatial reservations. |
| Accept when | Two competing requests produce one winner and one clear refusal. |

<a id="f08-3"></a>

### F08.3 · Backend only · P0

Offer an approved split, later slot or reassignment and revalidate impacts.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M08.3 · DEV-08-3 · S05 |
| Current frontend context | `/work-zones` WorkZonesPage, `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage |
| API, source and declared access | `PUT /api/v1/work-assignments/{id}` · WorkAssignmentController.Update · backend/Assignments.cs:232 · WORK_ASSIGNMENT_UPDATE<br>`POST /api/v1/work-assignments/{id}/cancel` · WorkAssignmentController.Cancel · backend/Assignments.cs:334 · WORK_ASSIGNMENT_CANCEL |
| Existing implementation, checks and defects | Assignments.cs:232–251 checks terminal state and date ordering. The edit lacks equivalent scheduling checks and a confirmed client caller. |
| Required change | Add proposed replacement with authorised split or later slot. Commit only after conflict recheck and preserve prior slot on failure. |
| Depends on | M06, M07 |
| Related test files | frontend/src/tests/workAllocation.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The previous slot is retained if its replacement fails. |

<a id="f08-4"></a>

### F08.4 · Partially implemented · P0

Require explicit completion or authorised transfer before releasing an overrun.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M08.4 · DEV-08-4 · S05 |
| Current frontend context | `/work-zones` WorkZonesPage, `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage |
| API, source and declared access | `POST /api/v1/work-assignments` · WorkAssignmentController.Create · backend/Assignments.cs:144 · AssignmentCreate<br>`POST /api/v1/work-assignments/{id}/release` · WorkAssignmentController.Release · backend/Assignments.cs:351 · WORK_ASSIGNMENT_RELEASE<br>`POST /api/v1/work-assignments/validate` · WorkDependencyController.Validate · backend/Dependencies.cs:190 · ValidateAssignment |
| Existing implementation, checks and defects | Active exclusive assignments block others. Other checks depend on planned dates. No overrun decision workflow. |
| Required change | Carry physical occupancy past window expiry until documented completion or authorised transfer, including nonexclusive schedules. |
| Depends on | M06, M07 |
| Related test files | frontend/src/tests/workAllocation.test.ts, concurrency-test.mjs, coverage-test.mjs, payments-test.mjs, portfolio-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Calendar expiry alone never makes the area free. |

**Planned module exercise.** Two planners request the same zone simultaneously. Only one booking succeeds. A retry cannot create a duplicate or displace the winner.

## M09 · Permissions and site access

SRS p. 17 · BRD p. 11 · Permit coordinator · T09 · U03

**Required authority.** Permit coordinator records. Issuer or delegated verifier confirms. Site lead records response.

**Existing Angular candidates.** No corresponding view located.

**Server and business logic.** No permit service. Worker access checks apply to people.

**Existing SQL context.** No supporting domain relationship found. **AI scope.** None required.

**Target behaviour.** Pending to valid to expired or withdrawn. Renewals create linked versions. Emergency records do not permanently waive routine permissions. “No active permission covers A2 for this work window.” Name the issuer and renewal action without exposing private documents.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /permits, /permits/{id}/renew and /emergency-access. Show issuing body, covered map, restrictions, expiry and renewal queue. |
| Input rules | Type, issuer, reference, valid extent, activity, party, date range, permitted hours and proof. Emergency action needs authoriser, reason and expiry. |
| API operations | POST /permits, POST /permits/{id}/verify, POST /permits/{id}/revoke, POST /permits/{id}/renew, POST /access-incidents. |
| Logical records | Permit, PermitVersion, PermitScope and EmergencyRecord. Link each start check to the versions actually evaluated. |

<a id="f09-1"></a>

### F09.1 · Missing · P0

Validate the issuer, effective version, reference and supporting record.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M09.1 · DEV-09-1 · S05 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Worker site access is attendance. No issuer-specific permit register. |
| Required change | Version issuer and proof records with validity and permitted extent. Only a verified issue may enable dispatch. |
| Depends on | M06, M07 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A pending request does not count as issued permission. |

<a id="f09-2"></a>

### F09.2 · Missing · P0

Check activity, location, contractor and permitted hours on every start.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M09.2 · DEV-09-2 · S05 |
| Current frontend context | `/my-work` VendorWorkPage |
| API, source and declared access | `PATCH /api/v1/work-assignments/{id}/status` · WorkAssignmentController.Status · backend/Assignments.cs:253 · AssignmentStatus |
| Existing implementation, checks and defects | No permit validation in assignment start. |
| Required change | Check activity, approved footprint, contractor and working hours during every start transaction. |
| Depends on | M06, M07 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A permit valid only for A1 cannot start A2. |

<a id="f09-3"></a>

### F09.3 · Missing · P0

Withdraw access for new starts and notify the site lead about active work.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M09.3 · DEV-09-3 · S05 |
| Current frontend context | `/my-work` VendorWorkPage |
| API, source and declared access | `PATCH /api/v1/work-assignments/{id}/status` · WorkAssignmentController.Status · backend/Assignments.cs:253 · AssignmentStatus |
| Existing implementation, checks and defects | No permit expiry worker or active-site response record. |
| Required change | Invalidate any cached clearance on withdrawal and notify active supervisors, with a recorded decision for ongoing work. |
| Depends on | M06, M07 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An open phone session cannot reuse a revoked permit. |

<a id="f09-4"></a>

### F09.4 · Missing · P0

Record authority-directed emergency access and post-event reassessment.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M09.4 · DEV-09-4 · S05 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No emergency decision log or temporary geography. |
| Required change | Record limited emergency authority, reason and expiry without impeding response. Require a new routine-access review. |
| Depends on | M06, M07 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Emergency response remains possible outside the app. Routine work needs renewed clearance. |

**Planned module exercise.** A renewed permit covers A1 only. A2 remains blocked and the site lead sees which permission must be extended.

## M10 · Sequencing and work dispatch

SRS p. 18 · BRD p. 11 · Planning lead · T10 · U03

**Required authority.** Planning lead approves edges. Assigned supervisor requests a start. All start paths use one server decision.

**Existing Angular candidates.** `frontend/src/pages/WorkAllocationPage.js`, `frontend/src/pages/WorkAssignmentDetailPage.js`, `frontend/src/pages/WorkDependenciesPage.js`, `frontend/src/pages/VendorWorkPage.js`

**Server and business logic.** backend/Dependencies.cs · SchedulingService, backend/Assignments.cs · status and release

**Existing SQL context.** work_type_dependencies → projects · work_assignments → projects,users,vendors,work_zones · work_zones → projects,users. **AI scope.** None required.

**Target behaviour.** Planned to blocked or ready to active. A pause requires renewed start checks. Reopening an earlier stage triggers downstream review. “Waiting for the signed handover of A2.” Identify the missing decision and responsible team. An attempted start must not change occupancy.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /schedule, /activities/{id}/dependencies and /my-work. Show planned dates, predecessor status, blockers, ready time and actions. |
| Input rules | Activity ID, segment, order, planned window, predecessor IDs, release requirements, receiving party, crew and actual start instant. |
| API operations | POST /activities, POST /dependencies, GET /activities/{id}/readiness, POST /activities/{id}/start, POST /activities/{id}/pause. |
| Logical records | Activity, Dependency, ReadinessDecision and WorkInterval. Unique predecessor and successor pairs per extent. |

<a id="f10-1"></a>

### F10.1 · Partially implemented · P0

Validate the dependency graph and require all mandatory predecessors.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M10.1 · DEV-10-1 · S06 |
| Current frontend context | `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/work-dependencies` WorkDependenciesPage, `/my-work` VendorWorkPage |
| API, source and declared access | `POST /api/v1/work-dependencies` · WorkDependencyController.Create · backend/Dependencies.cs:147 · DEPENDENCY_MANAGE<br>`POST /api/v1/work-assignments/validate` · WorkDependencyController.Validate · backend/Dependencies.cs:190 · ValidateAssignment |
| Existing implementation, checks and defects | Dependencies.cs:27-55 traverses prerequisites and :164 rejects self-edges. No general cycle rejection or segment dates. |
| Required change | Reject general directed cycles, missing prerequisites and infeasible windows by segment. Evaluate all required predecessors, not a single convenient completed row. |
| Depends on | F08 reservations and F09 permits. Fail closed until the F16 receiver decision is available where applicable. |
| Related test files | frontend/src/tests/workAllocation.test.ts, coverage-test.mjs, portfolio-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Self-reference, missing edges and cycles are rejected. |

<a id="f10-2"></a>

### F10.2 · Broken · P0

Recheck scope, permission, order, occupancy and handover at commit.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M10.2 · DEV-10-2 · S06 |
| Current frontend context | `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/work-dependencies` WorkDependenciesPage, `/my-work` VendorWorkPage |
| API, source and declared access | `PATCH /api/v1/work-assignments/{id}/status` · WorkAssignmentController.Status · backend/Assignments.cs:253 · AssignmentStatus |
| Existing implementation, checks and defects | Assignments.cs:291-320 permits start on accepted status or manager update. Creation checks are not repeated here. |
| Required change | Enforce one transactional start check across vendor, manager and resume paths. Recheck new holds after readiness was displayed. |
| Depends on | F08 reservations and F09 permits. Fail closed until the F16 receiver decision is available where applicable. |
| Related test files | frontend/src/tests/workAllocation.test.ts, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An earlier readiness screen cannot bypass a new hold. |

<a id="f10-3"></a>

### F10.3 · Partially implemented · P0

Return a scoped explanation and actionable owner for every blocked start.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M10.3 · DEV-10-3 · S06 |
| Current frontend context | `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/work-dependencies` WorkDependenciesPage, `/my-work` VendorWorkPage |
| API, source and declared access | `POST /api/v1/work-assignments/validate` · WorkDependencyController.Validate · backend/Dependencies.cs:190 · ValidateAssignment<br>`PATCH /api/v1/work-assignments/{id}/status` · WorkAssignmentController.Status · backend/Assignments.cs:253 · AssignmentStatus |
| Existing implementation, checks and defects | Blocked DTO carries reason and action. Actual start and planned dates exist without dated pauses or accountable queue. |
| Required change | Return a non-disclosing blocker code, owner, safe action and correlation ID with every refusal. Keep occupancy unchanged. |
| Depends on | F08 reservations and F09 permits. Fail closed until the F16 receiver decision is available where applicable. |
| Related test files | frontend/src/tests/workAllocation.test.ts, coverage-test.mjs, portfolio-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An affected crew can see what must change without opening private evidence. |

<a id="f10-4"></a>

### F10.4 · Missing · P0

Invalidate future readiness when a predecessor is reopened.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M10.4 · DEV-10-4 · S06 |
| Current frontend context | `/work-allocation` WorkAllocationPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/work-dependencies` WorkDependenciesPage, `/my-work` VendorWorkPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No downstream revocation or segment-specific replanning operation. |
| Required change | Invalidate downstream readiness at reopening. Hold unstarted work and route active affected work to site assessment. |
| Depends on | F08 reservations and F09 permits. Fail closed until the F16 receiver decision is available where applicable. |
| Related test files | frontend/src/tests/workAllocation.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Unstarted work freezes. Active work triggers a site-authority assessment. |

**Planned module exercise.** Try to start resurfacing before inspection, during rework and after release. Only the eligible segment opens, even through a direct start request.

## M11 · Shift planning and daily progress

SRS p. 19 · BRD p. 12 · Site supervisor · T11 · U04

**Required authority.** Foreperson logs work. Supervisor confirms. Discrepancy owner corrects a new version.

**Existing Angular candidates.** `frontend/src/pages/VendorWorkPage.js`, `frontend/src/pages/WorkAssignmentDetailPage.js`, `frontend/src/pages/VendorCorrectiveActionsPage.js`

**Server and business logic.** backend/Assignments.cs and CorrectiveActions.cs supply lists only

**Existing SQL context.** work_assignments → projects,users,vendors,work_zones · corrective_actions → quality_assessment_findings,quality_assessments,users,vendors,work_assignments · worker_site_access → projects,users,work_zones,workers. **AI scope.** None required.

**Target behaviour.** Open to paused or submitted to confirmed. A corrected entry links to the original and returns to the supervisor. “This shift already contains those equipment hours.” Show the conflicting interval and allow a correction without discarding the form.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /field/today, /shifts/{id}/log and /shifts/{id}/close. Show offline status, progress, open corrections and handover notes. |
| Input rules | Site date, activity, crew IDs, completed units, quantity, equipment intervals, batches used, weather, idle reason and supervisor. Require reason for pauses. |
| API operations | POST /shifts, POST /shifts/{id}/entries, POST /shifts/{id}/pause, POST /shifts/{id}/resume, POST /shifts/{id}/confirm. |
| Logical records | Shift, DailyEntry, DelayInterval and SupervisorRevision. Keep reported, measured and certified quantities independent. |

<a id="f11-1"></a>

### F11.1 · Partially implemented · P0

Load current drawings, active permissions, assigned work and corrections.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M11.1 · DEV-11-1 · S06 |
| Current frontend context | `/my-work` VendorWorkPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/my-corrective-actions` VendorCorrectiveActionsPage |
| API, source and declared access | `GET /api/v1/vendors/me/work-assignments` · WorkAssignmentController.Mine · backend/Assignments.cs:123 · VENDOR<br>`GET /api/v1/vendors/me/corrective-actions` · CorrectiveActionController.Mine · backend/CorrectiveActions.cs:35 · SUBMIT_EVIDENCE |
| Existing implementation, checks and defects | Personal assignments and corrective actions load separately. No complete shift packet. |
| Required change | Combine assigned work, current permissions, latest drawings and open corrections in the crew’s authorised daily view. |
| Depends on | M10 |
| Related test files | dashboard-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A worker sees only tasks covered by their assignment. |

<a id="f11-2"></a>

### F11.2 · Missing · P0

Validate non-negative progress and map each batch and machine interval to its segment.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M11.2 · DEV-11-2 · S06 |
| Current frontend context | `/my-work` VendorWorkPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/my-corrective-actions` VendorCorrectiveActionsPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No activity-level daily output and weather record. |
| Required change | Reject negative or overlapping activity, batch and equipment entries. Exclude superseded versions from totals. |
| Depends on | M10 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The daily total excludes superseded entries. |

<a id="f11-3"></a>

### F11.3 · Missing · P0

Record pause reason and exact duration independently of payable delay claims.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M11.3 · DEV-11-3 · S06 |
| Current frontend context | `/my-work` VendorWorkPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/my-corrective-actions` VendorCorrectiveActionsPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Assignment status has start and submission dates. No pause and resume event ledger. |
| Required change | Record dated pause and resume events with reasons. Compute idle duration independently of output and claims. |
| Depends on | M10 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An idle interval cannot add to completed quantity. |

<a id="f11-4"></a>

### F11.4 · Missing · P0

Require supervisor confirmation of the current daily log.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M11.4 · DEV-11-4 · S06 |
| Current frontend context | `/my-work` VendorWorkPage, `/work-allocation/:id` WorkAssignmentDetailPage, `/my-corrective-actions` VendorCorrectiveActionsPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No supervisor confirmation or discrepancy routing on daily logs. |
| Required change | Require independent supervisor confirmation for the current daily version. Corrections reopen review. |
| Depends on | M10 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A changed quantity reopens confirmation and leaves earlier values visible. |

**Planned module exercise.** Complete one daily report on a phone with an interruption, idle hire and a revised quantity. All actions remain reachable without page overflow.

## M12 · Geofenced photographic proof

SRS p. 20 · BRD p. 12 · Field lead · T12 · U04

**Required authority.** Assigned crew captures. Site lead reviews uncertain fixes. Only scoped reviewers may retrieve originals.

**Existing Angular candidates.** `frontend/src/pages/WorkAssignmentDetailPage.js`, `frontend/src/pages/EvidencePage.js`

**Server and business logic.** backend/Evidence.cs · EvidenceImages.Coordinates and Detect, frontend/src/components/evidence/EvidenceUploadPanel.js

**Existing SQL context.** work_evidence → projects,users,vendors,work_assignments,work_evidence,work_zones · work_assignments → projects,users,vendors,work_zones · work_zones → projects,users. **AI scope.** Capture admissibility before optional image screening.

**Target behaviour.** Task issued to captured to received. Weak or missing required signals produce provisional evidence. Only validated views count towards completion. “Location cannot be confirmed near this boundary.” Keep the draft and request another fix or an authorised site review. Never assert certainty from EXIF alone.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /capture/{stageId}, /capture/review and /capture/receipt. Use live camera, view prompts, position status and a recapture action. |
| Input rules | Stage, shot type, task challenge, original bytes, capture time, GPS pair, fix time and accuracy. Add orientation, gyroscope and attestation or a reason unavailable. |
| API operations | POST /capture-tasks, POST /captures, POST /captures/{id}/complete, GET /captures/{id}/receipt. |
| Logical records | CaptureTask, OriginalObject, SensorManifest and LocationAssessment. Link the shot list to the quality plan and map version. |

<a id="f12-1"></a>

### F12.1 · Missing · P0

Guide prescribed overview, detail and scale views. Flag imported media.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M12.1 · DEV-12-1 · S07 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/work-assignments/{assignmentId}/evidence` · EvidenceController.Upload · backend/Evidence.cs:290 · SUBMIT_EVIDENCE |
| Existing implementation, checks and defects | Uploads and manual GPS are available. An enforceable live-view sequence or supplementary flag was not identified. |
| Required change | Create guided live views with import provenance. Ordinary gallery uploads remain supplementary. |
| Depends on | M10, M11 |
| Related test files | frontend/src/tests/evidence.test.ts, coverage-test.mjs, evidence-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An ordinary gallery upload cannot satisfy a mandatory live view. |

<a id="f12-2"></a>

### F12.2 · Partially implemented · P0

Record location uncertainty, fix age, orientation and missing-sensor status.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M12.2 · DEV-12-2 · S07 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/work-assignments/{assignmentId}/evidence` · EvidenceController.Upload · backend/Evidence.cs:290 · SUBMIT_EVIDENCE |
| Existing implementation, checks and defects | EvidencePage.js:120-144 requests high accuracy. Orientation UI includes fallback values at 663-667. Complete per-file sensor records were not demonstrated. |
| Required change | Preserve fix age, accuracy, orientation and unsupported sensors per shot. Hold uncertain boundaries and stale fixes. |
| Depends on | M10, M11 |
| Related test files | frontend/src/tests/evidence.test.ts, coverage-test.mjs, evidence-test.mjs |
| Current outcome | UNTESTED · EvidenceUploadPanel.js:153 offers manual GPS override. No physical sensor trial. |
| Accept when | A stale fix or uncertainty crossing the boundary cannot auto-pass. |

<a id="f12-3"></a>

### F12.3 · Partially implemented · P0

Bind each original to the task, device signals, capture time, digest and server receipt.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M12.3 · DEV-12-3 · S07 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/work-assignments/{assignmentId}/evidence` · EvidenceController.Upload · backend/Evidence.cs:290 · SUBMIT_EVIDENCE<br>`GET /api/v1/evidence/{evidenceId}/integrity` · EvidenceController.Integrity · backend/Evidence.cs:402 · REVIEW_EVIDENCE |
| Existing implementation, checks and defects | Evidence links assignment, actor and hash. No single-use server challenge and complete device attestation binding. |
| Required change | Bind one-time task challenges to actor, assignment, device evidence and SHA-256 digest. Store a distinct server receipt. |
| Depends on | M10, M11 |
| Related test files | frontend/src/tests/evidence.test.ts, coverage-test.mjs, evidence-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A challenge issued to another order cannot validate this shot. |

<a id="f12-4"></a>

### F12.4 · Partially implemented · P0

Compare capture with the approved stage and time policy.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M12.4 · DEV-12-4 · S07 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/work-assignments/{assignmentId}/evidence` · EvidenceController.Upload · backend/Evidence.cs:290 · SUBMIT_EVIDENCE<br>`POST /api/v1/evidence/{evidenceId}/review` · EvidenceController.Review · backend/Evidence.cs:420 · REVIEW_EVIDENCE |
| Existing implementation, checks and defects | Evidence.cs:35-45 flags low accuracy above 50 m and radius failures. Uncertain boundary treatment is incomplete. |
| Required change | Check approved segment, applicable time window and challenge validity. Route disputed locations for review with original retained. |
| Depends on | M10, M11 |
| Related test files | frontend/src/tests/evidence.test.ts, coverage-test.mjs, evidence-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A disputed location goes to review with the original retained. |

**Planned module exercise.** Record a genuine on-site capture and an uncertain fix near the boundary. Show the reason for each outcome. Metadata alone cannot certify location.

## M13 · Offline queue and evidence register

SRS p. 21 · BRD p. 13 · Evidence custodian · T13 · U04

**Required authority.** Crew owns draft. Evidence custodian resolves duplicates. Scoped reviewer reads versions.

**Existing Angular candidates.** `frontend/src/pages/WorkAssignmentDetailPage.js`, `frontend/src/pages/EvidencePage.js`

**Server and business logic.** backend/Evidence.cs · downloads and integrity, Quality.cs assessment revisions

**Existing SQL context.** work_evidence → projects,users,vendors,work_assignments,work_evidence,work_zones · human_inspection_reviews → quality_assessments,users,work_assignments. **AI scope.** Digest and similarity indicators only.

**Target behaviour.** Local draft to queued to received to screened. Replacements create a new active revision. Connectivity alone never implies completion. “The order changed while this device was offline.” Retain the packet and route reassignment to a reviewer. Do not rewrite its original task.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /field/outbox, /evidence/{id}/history and /evidence/compare. Show local, uploading, received, flagged and superseded records. |
| Input rules | Local submission ID, task revision, file digests, ordered view IDs, capture sequence, signed manifest when supported, predecessor ID for replacement and reason. |
| API operations | POST /submissions, POST /submissions/{id}/finalise, GET /submissions/{id}/history, GET /evidence/{id}/original. |
| Logical records | Submission, EvidenceRevision, FileLink, SyncAttempt and DuplicateReview. Unique submission key per party and task. |

<a id="f13-1"></a>

### F13.1 · Missing · P0

Persist encrypted drafts and upload progress across application restarts.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M13.1 · DEV-13-1 · S07 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/evidence` EvidencePage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No durable encrypted task queue in the reachable browser import graph. |
| Required change | Persist encrypted issued-task drafts, ordered media and resumable upload progress through 24 hours offline and restart. |
| Depends on | M12 |
| Related test files | frontend/src/tests/evidence.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A disconnected shift retains its full capture sequence. |

<a id="f13-2"></a>

### F13.2 · Partially implemented · P0

Validate assignment, permit history, digest and active revision during sync.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M13.2 · DEV-13-2 · S07 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/work-assignments/{assignmentId}/evidence` · EvidenceController.Upload · backend/Evidence.cs:290 · SUBMIT_EVIDENCE |
| Existing implementation, checks and defects | Upload validates assignment and duplicate indicators but no stable offline replay contract was found. |
| Required change | Recheck permit history, assignment, digest and version at sync. Keep one scoped receipt with separate attempt records. |
| Depends on | M12 |
| Related test files | frontend/src/tests/evidence.test.ts, coverage-test.mjs, evidence-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Repeated delivery returns one receipt and distinct attempt logs. |

<a id="f13-3"></a>

### F13.3 · Partially implemented · P0

Keep immutable originals and private version-specific downloads.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M13.3 · DEV-13-3 · S07 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/evidence` EvidencePage |
| API, source and declared access | `GET /api/v1/evidence/{evidenceId}/file` · EvidenceController.Download · backend/Evidence.cs:387 · VisionRead<br>`GET /api/v1/evidence/{evidenceId}/integrity` · EvidenceController.Integrity · backend/Evidence.cs:402 · REVIEW_EVIDENCE<br>`POST /api/v1/evidence/{evidenceId}/review` · EvidenceController.Review · backend/Evidence.cs:420 · REVIEW_EVIDENCE |
| Existing implementation, checks and defects | SQL stores originals and previews. Integrity endpoint exists. No complete replacement chain or party mandate proof. |
| Required change | Retain immutable private originals for every revision. Verify byte-identical retrieval after restart and denial after revocation. |
| Depends on | M12 |
| Related test files | frontend/src/tests/evidence.test.ts, evidence-test.mjs, persistence-test.mjs |
| Current outcome | UNTESTED · Fresh SQL checks compared 10 QA hashes. Historical database cycling does not prove current revision isolation. |
| Accept when | An authorised reviewer retrieves identical original bytes after restart. |

<a id="f13-4"></a>

### F13.4 · Partially implemented · P0

Compare hashes and visual similarity. Invalidate open decisions on replaced revisions.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M13.4 · DEV-13-4 · S07 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/work-assignments/{assignmentId}/evidence` · EvidenceController.Upload · backend/Evidence.cs:290 · SUBMIT_EVIDENCE<br>`GET /api/v1/quality/assessments/{assessmentId}/revisions` · QualityInspectionController.Revisions · backend/Quality.cs:109 · QualityRead |
| Existing implementation, checks and defects | Evidence.cs:166-184 flags exact, similar and stale captures. Assessment predecessors alone do not invalidate pending signatures. |
| Required change | Reuse duplicate signals. Link replacement to superseded evidence and reject outdated decisions with 412. |
| Depends on | M12 |
| Related test files | frontend/src/tests/evidence.test.ts, coverage-test.mjs, evidence-test.mjs, quality-test.mjs |
| Current outcome | UNTESTED · quality-test.mjs:14–17 checks assessment history rather than stale decision refusal. |
| Accept when | Suspected reuse is flagged for review. An older approval request fails. |

**Planned module exercise.** Reconnect after a phone restart, submit twice and replace a photo. Retrieve the original and revision separately with only one active submission.

## M14 · Computer vision quality audit

SRS p. 22 · BRD p. 13 · Quality lead · T14 · U05

**Required authority.** Machine identity scores only. Inspector reviews flags. Independent engineer signs technical decisions.

**Existing Angular candidates.** `frontend/src/pages/QualityInspectionPage.js`, `frontend/src/pages/InspectionWorkspacePage.js`, `frontend/src/pages/EvidencePage.js`

**Server and business logic.** backend/Vision.cs · named HTTP client, backend/Quality.cs · assessment rules, ai-service/app/services/inference_pipeline.py

**Existing SQL context.** ai_inferences → projects,users,work_assignments,work_evidence · ai_detections → ai_inferences · ai_image_quality → ai_inferences · quality_assessments → quality_assessments,quality_inspection_templates,users,work_assignments · quality_assessment_findings → quality_assessments,quality_inspection_criteria,work_evidence. **AI scope.** OpenCV inference and rule comparison.

**Target behaviour.** Queued to processing to assessed or indeterminate. A failed worker leaves a retryable job. The human review remains independent. “The model cannot assess this view.” Offer recapture or review. A low-confidence result cannot silently become an 85% pass.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /quality/jobs and /quality/{id}/findings. Display original, overlay, missing views, criterion results, score, uncertainty and version. |
| Input rules | Submission ID, revision, checklist and model versions, view links, detectable criteria and calibration where required. Scores range from 0 to 100. |
| API operations | POST /quality-jobs, GET /quality-jobs/{id}, POST /quality-jobs/{id}/retry. Internal worker operation POST /vision/evaluate. |
| Logical records | QualityJob, ModelRelease, CriterionResult and VisualAssessment. Unique active evaluation per input and policy version. |

<a id="f14-1"></a>

### F14.1 · Partially implemented · P0

Queue every completion revision and retain its model, policy, input and output.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M14.1 · DEV-14-1 · S08 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review/:reviewId` InspectionWorkspacePage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/evidence/{evidenceId}/analyze` · AiProcessingController.Analyze · backend/Vision.cs:94 · VisionRead + VisionWrite<br>`POST /api/v1/work-assignments/{assignmentId}/quality-assessments` · QualityInspectionController.Check · backend/Quality.cs:113 · Inspect |
| Existing implementation, checks and defects | Manual evidence analysis persists detections and quality. No compulsory whole-packet job on completion. |
| Required change | Queue one job per finalised revision and policy. Store immutable provenance. Reject late output as authority for the next revision. |
| Depends on | M05, M06, M13 |
| Related test files | frontend/src/tests/evidence.test.ts, ai-service/tests/test_vision.py, ai-service/tests/test_resilience_and_security.py, concurrency-test.mjs, evidence-test.mjs, payments-test.mjs, quality-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A job on an obsolete revision cannot verify the new one. |

<a id="f14-2"></a>

### F14.2 · Partially implemented · P0

Check usability, segment the work and detect specified visible features.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M14.2 · DEV-14-2 · S08 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review/:reviewId` InspectionWorkspacePage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/evidence/{evidenceId}/analyze` · AiProcessingController.Analyze · backend/Vision.cs:94 · VisionRead + VisionWrite<br>`GET /api/v1/quality/templates` · QualityInspectionController.Templates · backend/Quality.cs:96 · QualityRead |
| Existing implementation, checks and defects | OpenCV assesses usability and regions. Checklist comparison is template-driven and lacks validated scene coverage. |
| Required change | Bind usability checks, relevant work mask and visible detections to the exact image or missing required view. |
| Depends on | M05, M06, M13 |
| Related test files | frontend/src/tests/evidence.test.ts, ai-service/tests/test_vision.py, ai-service/tests/test_resilience_and_security.py, evidence-test.mjs, quality-test.mjs |
| Current outcome | UNTESTED · Quality.cs:162 can set PASS when no matching detection is present. Missing inference must remain distinct from absence of a defect. |
| Accept when | Every failed observable criterion identifies the relevant image or missing view. |

<a id="f14-3"></a>

### F14.3 · Partially implemented · P0

Require supported calibration for dimensional estimates. Do not infer hidden material properties.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M14.3 · DEV-14-3 · S08 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review/:reviewId` InspectionWorkspacePage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/work-assignments/{assignmentId}/quality-assessments` · QualityInspectionController.Check · backend/Quality.cs:113 · Inspect<br>`POST /api/v1/human-reviews/{reviewId}/decisions` · HumanReviewController.Decide · backend/Reviews.cs:229 · APPROVE_QUALITY_REVIEW |
| Existing implementation, checks and defects | Reviews.cs:220-226 blocks some unresolved findings. Depth rendering is illustrative. No validated method registry. |
| Required change | Enforce supported calibration and abstention. Keep physical quality decisions independent of image cues. |
| Depends on | M05, M06, M13 |
| Related test files | frontend/src/tests/evidence.test.ts, ai-service/tests/test_vision.py, ai-service/tests/test_resilience_and_security.py, concurrency-test.mjs, payments-test.mjs, quality-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Unsupported depth or missing evidence gives an explicit indeterminate result. |

<a id="f14-4"></a>

### F14.4 · Broken · P0

Compare the raw score to 85 and independently evaluate mandatory gates.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M14.4 · DEV-14-4 · S08 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review/:reviewId` InspectionWorkspacePage, `/evidence` EvidencePage |
| API, source and declared access | `POST /api/v1/work-assignments/{assignmentId}/quality-assessments` · QualityInspectionController.Check · backend/Quality.cs:113 · Inspect<br>`POST /api/v1/human-reviews/{reviewId}/decisions` · HumanReviewController.Decide · backend/Reviews.cs:229 · APPROVE_QUALITY_REVIEW<br>`GET /api/v1/milestones/{milestoneId}/eligibility` · ProjectMilestoneController.Check · backend/Milestones.cs:238 · VIEW_MILESTONES |
| Existing implementation, checks and defects | Quality.cs:126 computes completeness from distinct evidence divided by three. Milestones.cs:55 and Reviews.cs:255-263 do not enforce the required unrounded visual gate. |
| Required change | Evaluate the raw visual rubric before rounding. Check every mandatory view, test and independent signature separately. |
| Depends on | M05, M06, M13 |
| Related test files | frontend/src/tests/evidence.test.ts, ai-service/tests/test_vision.py, ai-service/tests/test_resilience_and_security.py, concurrency-test.mjs, finance-test.mjs, payments-test.mjs, quality-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | 84.99 fails. A score of 85 can proceed only with the other gates satisfied. |

**Planned module exercise.** Exercise 84.99, 85.00, a model outage and a high score with a failed test. Only a complete and independently accepted packet may verify.

## M15 · Inspection, laboratory results and defects

SRS p. 23 · BRD p. 14 · Authorised engineer · T15 · U05

**Required authority.** Lab signs its own tests. Inspector records findings. Independent engineer decides. Alternate hears appeal.

**Existing Angular candidates.** `frontend/src/pages/QualityInspectionPage.js`, `frontend/src/pages/HumanReviewQueuePage.js`, `frontend/src/pages/InspectionWorkspacePage.js`, `frontend/src/pages/CorrectiveActionsPage.js`, `frontend/src/pages/VendorCorrectiveActionsPage.js`

**Server and business logic.** backend/Reviews.cs, Measurements.cs · ReviewOps, CorrectiveActions.cs. IntelligenceOrchestration.cs is registered but callers were not found.

**Existing SQL context.** physical_measurements → quality_assessment_findings,quality_assessments,users · human_inspection_reviews → quality_assessments,users,work_assignments · human_inspection_decisions → human_inspection_decisions,human_inspection_reviews,quality_assessments,users,work_assignments · corrective_actions → quality_assessment_findings,quality_assessments,users,vendors,work_assignments · inspection_escalations → human_inspection_reviews,quality_assessments,users. **AI scope.** Read-only model results for appeal and reinspection.

**Target behaviour.** Pending to accepted, returned or rework required. A correction creates a new review. An appeal receives an independent disposition. “The report covers a different layer.” Keep the requirement pending. A later photograph of the finished surface cannot fill the gap.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /inspections, /tests/{id}, /defects/{id} and /appeals. Compare original findings, repeat tests and corrections side by side. |
| Input rules | Stage revision, sample and lot IDs, location, method, measured value and unit, acceptable bounds, issuer, signer, result, reason and due date on return. |
| API operations | POST /tests, POST /inspections/{id}/decision, POST /defects/{id}/corrections, POST /appeals, POST /appeals/{id}/resolve. |
| Logical records | Sample, LabReportVersion, Inspection, Defect, Correction and Appeal. Link every retest to the same affected layer and sample scope. |

<a id="f15-1"></a>

### F15.1 · Partially implemented · P0

Check method, lot, location, unit and signature before counting a test.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M15.1 · DEV-15-1 · S08 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review` HumanReviewQueuePage, `/human-review/:reviewId` InspectionWorkspacePage, `/corrective-actions` CorrectiveActionsPage, `/my-corrective-actions` VendorCorrectiveActionsPage |
| API, source and declared access | `POST /api/v1/quality/assessments/{assessmentId}/measurements` · PhysicalMeasurementController.Create · backend/Measurements.cs:77 · Inspect<br>`POST /api/v1/quality/measurements/{measurementId}/verify` · PhysicalMeasurementController.Verify · backend/Measurements.cs:92 · APPROVE_QUALITY_REVIEW |
| Existing implementation, checks and defects | Measurements.cs records method, value, unit and limits. No signed lab, lot and stage chain. |
| Required change | Require laboratory signature, lot, unit, method and exact site layer before applying a sample to a stage. |
| Depends on | M14 |
| Related test files | frontend/src/tests/humanReview.test.ts, concurrency-test.mjs, payments-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The wrong sample does not satisfy a mandatory result. |

<a id="f15-2"></a>

### F15.2 · Partially implemented · P0

Sign the current revision or return it with an action, owner and due date.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M15.2 · DEV-15-2 · S08 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review` HumanReviewQueuePage, `/human-review/:reviewId` InspectionWorkspacePage, `/corrective-actions` CorrectiveActionsPage, `/my-corrective-actions` VendorCorrectiveActionsPage |
| API, source and declared access | `POST /api/v1/human-reviews/{reviewId}/decisions` · HumanReviewController.Decide · backend/Reviews.cs:229 · APPROVE_QUALITY_REVIEW<br>`POST /api/v1/human-reviews/{reviewId}/assign` · HumanReviewController.Assign · backend/Reviews.cs:192 · APPROVE_QUALITY_REVIEW |
| Existing implementation, checks and defects | Review decisions record reason and time. Current packet binding and complete return routing are open. |
| Required change | Bind decisions to current revision and independent signer. Require return reason, owner, next action and due date. Reject stale signatures. |
| Depends on | M14 |
| Related test files | frontend/src/tests/humanReview.test.ts, concurrency-test.mjs, payments-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A stale signature receives a conflict response. |

<a id="f15-3"></a>

### F15.3 · Partially implemented · P0

Record the failed test, remedy and linked retest without overwriting the first result.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M15.3 · DEV-15-3 · S08 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review` HumanReviewQueuePage, `/human-review/:reviewId` InspectionWorkspacePage, `/corrective-actions` CorrectiveActionsPage, `/my-corrective-actions` VendorCorrectiveActionsPage |
| API, source and declared access | `POST /api/v1/quality/assessments/{assessmentId}/corrective-actions` · CorrectiveActionController.Create · backend/CorrectiveActions.cs:41 · Inspect<br>`POST /api/v1/corrective-actions/{actionId}/submit` · CorrectiveActionController.Submit · backend/CorrectiveActions.cs:78 · SUBMIT_EVIDENCE<br>`POST /api/v1/corrective-actions/{actionId}/verify` · CorrectiveActionController.Verify · backend/CorrectiveActions.cs:96 · APPROVE_QUALITY_REVIEW<br>`POST /api/v1/intelligence/defects` · DefectIntelligenceController.Create · backend/Defects.cs:47 · PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + DEFECT_MANAGE<br>`POST /api/v1/human-reviews/{reviewId}/decisions` · HumanReviewController.Decide · backend/Reviews.cs:229 · APPROVE_QUALITY_REVIEW |
| Existing implementation, checks and defects | Corrective actions support resubmission. IntelligenceOrchestration.cs has no observed caller creating defects from failures. |
| Required change | Link signed failing sample, defect, correction, replacement and new retest. Reject a pass derived solely from image score. |
| Depends on | M14 |
| Related test files | frontend/src/tests/humanReview.test.ts, concurrency-test.mjs, intelligence-test.mjs, payments-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A high visual score cannot cancel a failed critical test. |

<a id="f15-4"></a>

### F15.4 · Partially implemented · P0

Give disputed findings to a different authorised reviewer.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M15.4 · DEV-15-4 · S08 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review` HumanReviewQueuePage, `/human-review/:reviewId` InspectionWorkspacePage, `/corrective-actions` CorrectiveActionsPage, `/my-corrective-actions` VendorCorrectiveActionsPage |
| API, source and declared access | `POST /api/v1/human-reviews/{reviewId}/escalate` · HumanReviewController.Escalate · backend/Reviews.cs:296 · Inspect<br>`POST /api/v1/quality/assessments/{assessmentId}/reassess` · QualityInspectionController.Repeat · backend/Quality.cs:111 · Inspect |
| Existing implementation, checks and defects | Escalation and reassessment exist without a proven independent appeal disposition. |
| Required change | Assign appeals to an independent authorised reviewer and record both opinions and assessment revisions. |
| Depends on | M14 |
| Related test files | frontend/src/tests/humanReview.test.ts, quality-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Resolution preserves both opinions and any new assessment version. |

**Planned module exercise.** A2 scores 92 but fails the density test. Reject it, record the repair, accept the new passing result and retain both assessments.

## M16 · Segment verification and handover

SRS p. 24 · BRD p. 14 · Receiving authority · T16 · U06

**Required authority.** Independent engineer verifies. Receiving contractor accepts extent or objects. Planner dispatches separately.

**Existing Angular candidates.** `frontend/src/pages/WorkAssignmentDetailPage.js`, `frontend/src/pages/VendorWorkPage.js`, `frontend/src/pages/InspectionWorkspacePage.js`, `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** backend/Reviews.cs and Assignments.cs implement current release behaviour, Milestones.cs · Evaluate

**Existing SQL context.** work_assignments → projects,users,vendors,work_zones · milestone_verifications → project_milestones,users · human_inspection_decisions → human_inspection_decisions,human_inspection_reviews,quality_assessments,users,work_assignments. **AI scope.** Only consume validated revision and signed outcome.

**Target behaviour.** Verified to offered to accepted or objected. Accepted work becomes eligible for successor checks. Reopening freezes unstarted dependants. “This offer no longer matches the approved work area.” Refresh the signed extent before authorising a new transfer.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /handover/inbox, /handover/{id}/map and /handover/{id}/receipt. Display approved limits, release conditions and responsible parties. |
| Input rules | Verification ID, evidence revision, segment, map version, predecessor and receiving order IDs, decision, signer and objection reason when declined. |
| API operations | POST /milestones/{id}/verify, POST /handovers, POST /handovers/{id}/decision, POST /handovers/{id}/withdraw. |
| Logical records | Verification, HandoverOffer, ReceiverDecision and ReleaseRecord. Enforce one effective verification per milestone revision. |

<a id="f16-1"></a>

### F16.1 · Broken · P0

Commit a single verified event only after all gates pass and trigger two separate evaluations.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M16.1 · DEV-16-1 · S09 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/my-work` VendorWorkPage, `/human-review/:reviewId` InspectionWorkspacePage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/human-reviews/{reviewId}/decisions` · HumanReviewController.Decide · backend/Reviews.cs:229 · APPROVE_QUALITY_REVIEW<br>`POST /api/v1/milestones/{milestoneId}/evaluate-eligibility` · ProjectMilestoneController.Check · backend/Milestones.cs:238 · VIEW_MILESTONES |
| Existing implementation, checks and defects | Reviews.cs:255-263 sets COMPLETED and RELEASED during approval. No separate once-only segment verification. |
| Required change | Commit one immutable verification per current milestone revision. Emit independent dispatch-readiness and finance evaluations exactly once. |
| Depends on | F15 current signature, F07 map, F08 occupancy, F09 permits and F10 dispatch guard. |
| Related test files | frontend/src/tests/humanReview.test.ts, concurrency-test.mjs, finance-test.mjs, payments-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · reviews-test.mjs:51 explicitly expects release after review. Revise that expectation with the handover changes. |
| Accept when | A repeated decision creates no duplicate bill or release. |

<a id="f16-2"></a>

### F16.2 · Missing · P0

Share the accepted area and authorised evidence summary with the receiving party.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M16.2 · DEV-16-2 · S09 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/my-work` VendorWorkPage, `/human-review/:reviewId` InspectionWorkspacePage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No receiver-facing packet with bounded sharing. |
| Required change | Present an extent-limited receiver packet with approved references and risks. Strip all negotiated rates and restricted originals. |
| Depends on | F15 current signature, F07 map, F08 occupancy, F09 permits and F10 dispatch guard. |
| Related test files | frontend/src/tests/humanReview.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The receiver cannot open the predecessor’s negotiated rates. |

<a id="f16-3"></a>

### F16.3 · Missing · P0

Capture acceptance or a location-specific objection and schedule joint review.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M16.3 · DEV-16-3 · S09 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/my-work` VendorWorkPage, `/human-review/:reviewId` InspectionWorkspacePage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Vendor acceptance of own assignment cannot acknowledge a different contractor’s extent. |
| Required change | Require explicit scoped acknowledgement or a located objection. Open one joint review. Silence is never consent. |
| Depends on | F15 current signature, F07 map, F08 occupancy, F09 permits and F10 dispatch guard. |
| Related test files | frontend/src/tests/humanReview.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An overdue response never counts as consent. |

<a id="f16-4"></a>

### F16.4 · Broken · P0

Check occupancy transfer, receiving permit and approved split at actual start.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M16.4 · DEV-16-4 · S09 |
| Current frontend context | `/work-allocation/:id` WorkAssignmentDetailPage, `/my-work` VendorWorkPage, `/human-review/:reviewId` InspectionWorkspacePage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/work-assignments/{id}/release` · WorkAssignmentController.Release · backend/Assignments.cs:351 · WORK_ASSIGNMENT_RELEASE<br>`POST /api/v1/human-reviews/{reviewId}/decisions` · HumanReviewController.Decide · backend/Reviews.cs:229 · APPROVE_QUALITY_REVIEW |
| Existing implementation, checks and defects | Assignment-level release lacks a receiver and separate segment checks. Whole and partial cases are conflated. |
| Required change | Check predecessor clearance, permit, receiver, split policy and map version at actual start. Notify both teams of any withdrawal. |
| Depends on | F15 current signature, F07 map, F08 occupancy, F09 permits and F10 dispatch guard. |
| Related test files | frontend/src/tests/humanReview.test.ts, concurrency-test.mjs, payments-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Only eligible segments open. Both teams see any withdrawal. |

**Planned module exercise.** Vendor 2 accepts A1 and objects to A2. Only A1 opens under segment mode. In whole-zone mode both wait until the entire zone is released.

## M17 · Procurement, stores and materials

SRS p. 25 · BRD p. 15 · Stores lead · T17 · U09

**Required authority.** Buyer approves order. Storekeeper receives. Independent quality officer releases quarantine. Accounts match invoice.

**Existing Angular candidates.** No corresponding view located.

**Server and business logic.** No matched purchase and receipt process

**Existing SQL context.** No supporting domain relationship found. **AI scope.** None required.

**Target behaviour.** Requested to ordered to partially or fully received. Batches enter accepted, quarantined or returned status. Invoice discrepancies remain held. “The invoice exceeds accepted delivery by eight units.” Show the withheld amount and request a corrected invoice, replacement or credit.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /purchasing, /goods-receipts, /stock/batches and /supplier-invoices. Match order, accepted receipts and invoice lines. |
| Input rules | Buyer and supplier IDs, quote, purchase order, unit, ordered and delivered quantities, rejected quantity, batch, receipt time, price, certificate and invoice reference. |
| API operations | POST /purchase-orders, POST /goods-receipts, POST /stock-movements, POST /material-invoices/{id}/match, POST /returns. |
| Logical records | PurchaseLine, ReceiptLine, Batch, Movement, InvoiceMatch and Credit. Keep inventory movement history, including approved corrections. |

<a id="f17-1"></a>

### F17.1 · Missing · P1

Compare authorised supplier quotes and retain the purchase decision.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M17.1 · DEV-17-1 · S13 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No supplier selection, requisition or purchase order ledger. |
| Required change | Record quote alternatives and buyer authority. Retain the signed supplier choice and price basis. |
| Depends on | M02, M06 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Only the approved buyer can commit the order. |

<a id="f17-2"></a>

### F17.2 · Missing · P1

Compute accepted quantity from delivery less rejects and link evidence.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M17.2 · DEV-17-2 · S13 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No batch-aware goods receipt model. |
| Required change | Validate accepted equals delivered minus rejects, bound rejects and preserve linked evidence and unfilled balance. |
| Depends on | M02, M06 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Rejects cannot exceed delivery. Partial delivery leaves the balance open. |

<a id="f17-3"></a>

### F17.3 · Missing · P1

Validate stock, custody and inspection before issue or transfer.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M17.3 · DEV-17-3 · S13 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No inventory movements or batch release checks. |
| Required change | Validate stock, inspection status, custody and approved release before movement. Prevent charging a quarantined batch. |
| Depends on | M02, M06 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Quarantined stock cannot be charged as installed. |

<a id="f17-4"></a>

### F17.4 · Missing · P1

Match billed units against accepted, unbilled quantities and link credits.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M17.4 · DEV-17-4 · S13 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No supply invoice matching against accepted quantities. |
| Required change | Reserve only accepted, still-unbilled units. Apply linked returns and credits without double allocation. |
| Depends on | M02, M06 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The same receipt cannot settle two invoice lines for the same units. |

**Planned module exercise.** Order 100 units, receive 96 and reject four. Only 92 qualify for payment. Track eight outstanding until replacement, credit or cancellation.

## M18 · Workforce, plant and subcontract costs

SRS p. 26 · BRD p. 15 · Contractor operations lead · T18 · U09

**Required authority.** Agency sends time. Supervisor validates output. Buyer approves undisputed items. Crew cannot view pricing.

**Existing Angular candidates.** `frontend/src/pages/workertrust/WorkerTrustDashboardPage.js`

**Server and business logic.** backend/Workers.cs · assignment, site access and attendance

**Existing SQL context.** workers → users · worker_project_assignments → projects,users,vendors,work_zones,workers · worker_site_access → projects,users,work_zones,workers · worker_incidents → projects,users,work_zones,workers. **AI scope.** None required.

**Target behaviour.** Booked to logged to approved or disputed to invoiced to paid. Changes after approval require an adjustment. “These hours overlap another assignment.” Show the interval to the authorised supervisor. Preserve undisputed hours separately.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /crews/attendance, /plant/hire, /costs and /subcontract-ledger. Review approval, idle time and accepted units separately. |
| Input rules | Worker or equipment ID, hiring party, order, date, shift start and end, meter start and end, unit, approved rate and disputed standby reason as applicable. |
| API operations | POST /attendance, POST /hire-logs, POST /cost-lines/{id}/decision, GET /packages/{id}/costs, GET /subcontracts/{id}/balance. |
| Logical records | Attendance, HireBooking, MeterInterval, AgencyCharge and CostPosting. Link costs to one source line and allocation. |

<a id="f18-1"></a>

### F18.1 · Partially implemented · P1

Check agency scope and nonoverlapping shifts before attendance approval.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M18.1 · DEV-18-1 · S13 |
| Current frontend context | `/workertrust` WorkerTrustDashboardPage |
| API, source and declared access | `POST /api/v1/workertrust/workers` · WorkerTrustController.Register · backend/Workers.cs:226 · PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR<br>`POST /api/v1/workertrust/site-access/check-in` · WorkerTrustController.CheckIn · backend/Workers.cs:470 · WORKER_SITE_ACCESS<br>`GET /api/v1/workertrust/site-access/attendance` · WorkerTrustController.Attendance · backend/Workers.cs:558 · WORKER_VIEW |
| Existing implementation, checks and defects | Workers.cs checks overlapping assignments and refuses a second open site entry at :502. This does not prevent duplicate agency billing. |
| Required change | Check agency mandate and overlapping paid intervals before approval. Preserve current site check-in and assignment controls. |
| Depends on | M02, M06, M11 |
| Related test files | frontend/src/tests/workertrust.test.ts, worker-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A crew member cannot be charged twice for the same period. |

<a id="f18-2"></a>

### F18.2 · Missing · P1

Separate active time from standby, fuel and operator terms.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M18.2 · DEV-18-2 · S13 |
| Current frontend context | `/workertrust` WorkerTrustDashboardPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No plant reservation or meter-based hire agreement. |
| Required change | Version hire terms and meter readings. Validate monotonic usage. Separate standby, operator and fuel costs. |
| Depends on | M02, M06, M11 |
| Related test files | frontend/src/tests/workertrust.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A reversed meter reading is rejected with the original entry retained. |

<a id="f18-3"></a>

### F18.3 · Missing · P1

Apply the agreed hire basis only to approved units and hours.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M18.3 · DEV-18-3 · S13 |
| Current frontend context | `/workertrust` WorkerTrustDashboardPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Attendance is not an approved cost input for an agency order. |
| Required change | Reconcile approved hours or output against the exact hire line. Refer disputed standby separately. |
| Depends on | M02, M06, M11 |
| Related test files | frontend/src/tests/workertrust.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Disputed standby does not enter the undisputed invoice. |

<a id="f18-4"></a>

### F18.4 · Missing · P1

Reclassify commitments as invoiced costs and payments against the same obligation.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M18.4 · DEV-18-4 · S13 |
| Current frontend context | `/workertrust` WorkerTrustDashboardPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No package cost journal linking commitments to invoices. |
| Required change | Maintain a unique obligation across commitment, invoice recognition and payment. Reconcile package totals. |
| Depends on | M02, M06, M11 |
| Related test files | frontend/src/tests/workertrust.test.ts |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The cost ledger never adds an order and its replacement invoice twice. |

**Planned module exercise.** A machine works six hours and waits two. Approve six hours, refer standby to the hire agreement and show the unresolved cost separately.

## M19 · Measurement Book and certification

SRS p. 27 · BRD p. 16 · Measuring engineer · T19 · U07

**Required authority.** Measuring engineer records. Contractor acknowledges. Separate checker verifies. Delegated engineer certifies.

**Existing Angular candidates.** `frontend/src/pages/QualityInspectionPage.js`, `frontend/src/pages/InspectionWorkspacePage.js`, `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** backend/Measurements.cs and Milestones.cs are adjacent QA and commercial functions only

**Existing SQL context.** physical_measurements → quality_assessment_findings,quality_assessments,users · project_milestones → projects,users,vendor_agreements,vendors · milestone_work_assignments → project_milestones,work_assignments. **AI scope.** None required.

**Target behaviour.** Measured to acknowledged or disputed to checked to certified. A linked adjustment corrects a signed quantity. “This interval has already been certified.” Show the permitted balance and underlying certificate. Reject overlapping measured scope.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /measurements, /measurements/{id}/check and /certificates. Show a dimension sheet, evidence links and previous certified extents. |
| Input rules | BOQ line, chainage, dimensions, formula, unit, date, stage verification, signed measurement and check officer where required. Use approved units. |
| API operations | POST /measurements, POST /measurements/{id}/acknowledge, POST /measurements/{id}/check, POST /measurement-certificates. |
| Logical records | MeasurementLine, Extent, CheckReading, Objection and MeasurementCertificate. Preserve revision-level allocations. |

<a id="f19-1"></a>

### F19.1 · Missing · P0

Calculate dimensions using the agreed drawing, unit and formula.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M19.1 · DEV-19-1 · S10 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review/:reviewId` InspectionWorkspacePage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/quality/assessments/{assessmentId}/measurements` · PhysicalMeasurementController.Create · backend/Measurements.cs:77 · Inspect |
| Existing implementation, checks and defects | Physical QA readings have no BOQ detail, formula or signed Measurement Book entry. |
| Required change | Create Measurement Book lines keyed to drawing, BOQ, extent, approved formula, dimensions and signer. |
| Depends on | M06, M16 |
| Related test files | concurrency-test.mjs, payments-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Recomputing the signed dimensions reproduces the recorded quantity. |

<a id="f19-2"></a>

### F19.2 · Missing · P0

Record contractor objections and applicable independent check measurements.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M19.2 · DEV-19-2 · S10 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review/:reviewId` InspectionWorkspacePage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No contractor acknowledgement and independent check measurement workflow. |
| Required change | Preserve contractor objections and an independently signed check reading, including differences after resolution. |
| Depends on | M06, M16 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Differences remain visible even if the parties later agree. |

<a id="f19-3"></a>

### F19.3 · Missing · P0

Require accepted stage evidence and verify interval and quantity limits.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M19.3 · DEV-19-3 · S10 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review/:reviewId` InspectionWorkspacePage, `/milestones` MilestonesPage |
| API, source and declared access | `GET /api/v1/milestones/{milestoneId}/eligibility` · ProjectMilestoneController.Check · backend/Milestones.cs:238 · VIEW_MILESTONES |
| Existing implementation, checks and defects | Milestone eligibility has no spatial measurement interval or BOQ unit constraint. |
| Required change | Validate eligible stage revision, disjoint intervals and permitted quantity. Hold excess without consuming authorised balance. |
| Depends on | M06, M16 |
| Related test files | concurrency-test.mjs, finance-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Unauthorised excess is held without consuming unused approved scope. |

<a id="f19-4"></a>

### F19.4 · Missing · P0

Issue a versioned certificate for allowed quantities and export the approved layout.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M19.4 · DEV-19-4 · S10 |
| Current frontend context | `/quality-inspection` QualityInspectionPage, `/human-review/:reviewId` InspectionWorkspacePage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No immutable measurement certificate or linked correction export. |
| Required change | Issue signed versioned measurement certificates with correction deltas and approved export layout. |
| Depends on | M06, M16 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A correction creates a traceable delta and retains the original certificate. |

**Planned module exercise.** A contractor claims 420 m². Check measurement supports 400 m². Certify only the allowed quantity and leave 20 m² in dispute.

## M20 · Running bills and vendor invoices

SRS p. 28 · BRD p. 16 · Commercial lead · T20 · U07

**Required authority.** Vendor accounts submits. Billing engineer returns a line. Independent certifier approves the revision.

**Existing Angular candidates.** `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** backend/PaymentRequests.cs · FinanceOps and request processing, Finance.cs · review decisions

**Existing SQL context.** vendor_payment_requests → project_milestones,projects,users,vendor_agreements,vendors · payment_request_documents → users,vendor_payment_requests · invoice_verifications → users,vendor_payment_requests · vendor_agreements → projects,users,vendors. **AI scope.** None required.

**Target behaviour.** Draft to submitted to returned to revised to certified or rejected. Only certified undisputed amounts enter financial review. “Reference already used for this buyer and supplier.” Show the existing claim to an authorised user. A correction stays in its existing revision chain.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /bills, /bills/{id}/edit, /bills/{id}/review and /bills/{id}/certificate. Include attachments, line decisions and history. |
| Input rules | Buyer, seller, order, invoice reference and date, currency, pricing basis, measurement allocations, rate, cumulative claim, tax, retention and recoveries. |
| API operations | POST /bills, PATCH /bills/{id}, POST /bills/{id}/submit, POST /bills/{id}/return, POST /bills/{id}/certify. |
| Logical records | BillRevision, BillLine, Deduction, BillDecision and PaymentCertificate. Keep measurement certification distinct from financial certification. |

<a id="f20-1"></a>

### F20.1 · Backend only · P0

Provide an end-to-end claim editor, review queue and reasoned decisions.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M20.1 · DEV-20-1 · S10 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/payment-requests/milestone/{milestoneId}` · VendorPaymentRequestController.Submit · backend/PaymentRequests.cs:157 · SUBMIT_PAYMENT_REQUEST<br>`POST /api/v1/finance/payment-requests/{requestId}/decisions` · FinanceReviewController.Decide · backend/Finance.cs:26 · REVIEW_PAYMENT_REQUEST<br>`POST /api/v1/payment-requests/{requestId}/clarification` · VendorPaymentRequestController.Clarify · backend/PaymentRequests.cs:196 · SUBMIT_PAYMENT_REQUEST<br>`GET /api/v1/finance/review-queue` · FinanceReviewController.Queue · backend/Finance.cs:8 · REVIEW_PAYMENT_REQUEST<br>`POST /api/v1/finance/payment-requests/{requestId}/verify-invoice` · FinanceReviewController.Verify · backend/Finance.cs:12 · REVIEW_PAYMENT_REQUEST |
| Existing implementation, checks and defects | Claim and decision endpoints exist. MilestonesPage.js starts late in the process. No complete invoice editor. |
| Required change | Wire existing request and review endpoints into Angular from draft through reasoned return, resubmission and certification. Keep all versions. |
| Depends on | M19 |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, finance-browser-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · finance-browser-test.mjs:4–8 imports setup from payments-test.mjs before the two late UI operations. |
| Accept when | Every transition works through the UI without direct data edits. |

<a id="f20-2"></a>

### F20.2 · Missing · P0

Subtract previously certified quantities from accepted cumulative work.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M20.2 · DEV-20-2 · S10 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/payment-requests/milestone/{milestoneId}` · VendorPaymentRequestController.Submit · backend/PaymentRequests.cs:157 · SUBMIT_PAYMENT_REQUEST |
| Existing implementation, checks and defects | PaymentRequests.cs:146-151 caps money against balance, without cumulative measured deductions. |
| Required change | Derive net new quantity from cumulative acceptance less prior certificates irrespective of receipt. Route negative deltas to adjustment. |
| Depends on | M19 |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An unpaid older bill cannot make a quantity newly claimable. |

<a id="f20-3"></a>

### F20.3 · Missing · P0

Apply the approved price basis and itemise agreed deductions and rounding.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M20.3 · DEV-20-3 · S10 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/vendor-agreements` · VendorAgreementController.Create · backend/Agreements.cs:46 · MANAGE_AGREEMENTS |
| Existing implementation, checks and defects | Agreement and milestone amounts are not a line-level tax, retention and recovery engine. |
| Required change | Apply versioned rates, variations, deductions and rounding per line. Reconcile display, stored lines and financial certificate. |
| Depends on | M19 |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, finance-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The displayed net value reconciles to stored lines and the certificate. |

<a id="f20-4"></a>

### F20.4 · Backend only · P0

Preserve original and corrected versions with duplicate checks and dispute status.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M20.4 · DEV-20-4 · S10 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/payment-requests/{requestId}/clarification` · VendorPaymentRequestController.Clarify · backend/PaymentRequests.cs:196 · SUBMIT_PAYMENT_REQUEST<br>`POST /api/v1/payment-requests/milestone/{milestoneId}` · VendorPaymentRequestController.Submit · backend/PaymentRequests.cs:157 · SUBMIT_PAYMENT_REQUEST<br>`POST /api/v1/finance/payment-requests/{requestId}/decisions` · FinanceReviewController.Decide · backend/Finance.cs:26 · REVIEW_PAYMENT_REQUEST |
| Existing implementation, checks and defects | Clarification API and vendor/project invoice uniqueness exist at PaymentRequests.cs:154. Buyer-level lineage and UI remain open. |
| Required change | Use the existing clarification operation. Add invoice-family uniqueness by payer and seller, dispute holds and explicit recertification. |
| Depends on | M19 |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A returned bill cannot enter approval until resubmitted and certified. |

**Planned module exercise.** Submit through Angular, return one line, correct it and certify. A previous 80 m certificate leaves 40 m billable when the accepted total reaches 120 m.

## M21 · Approval and payment eligibility

SRS p. 29 · BRD p. 17 · Finance approver · T21 · U07

**Required authority.** Preparer assembles instruction. Separate mandated approver checks delegated limit. Submitter cannot approve.

**Existing Angular candidates.** `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** backend/Milestones.cs · Evaluate, backend/Finance.cs · Decide and Issue

**Existing SQL context.** milestone_verifications → project_milestones,users · vendor_payment_requests → project_milestones,projects,users,vendor_agreements,vendors · financial_approval_decisions → financial_approval_decisions,users,vendor_payment_requests · payment_authorizations → project_milestones,projects,users,vendor_payment_requests,vendors. **AI scope.** Read verification only. No AI money decision.

**Target behaviour.** Awaiting certificate to eligible or held to prepared to authorised. A material change invalidates the approval and requires independent review. “The beneficiary changed after review.” Prevent dispatch, freeze the old instruction and require independent confirmation of the new payee.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /finance/eligibility, /finance/holds and /finance/approvals. Display available balance, beneficiary version, mandate and decision history. |
| Input rules | Verification, certificate version, currency, instalment, payer, beneficiary reference, amount, funding source, due date, limits and approval identity. |
| API operations | GET /certificates/{id}/eligibility, POST /authorisations, POST /authorisations/{id}/approve, POST /authorisations/{id}/hold. |
| Logical records | EligibilitySnapshot, Hold, Authorisation and ReservationAmount. Bind one active reservation to an approved instalment. |

<a id="f21-1"></a>

### F21.1 · Partially implemented · P0

Check current technical status, certificate, available balance, due date and validated funding.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M21.1 · DEV-21-1 · S11 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `GET /api/v1/milestones/{milestoneId}/eligibility` · ProjectMilestoneController.Check · backend/Milestones.cs:238 · VIEW_MILESTONES<br>`POST /api/v1/milestones/{milestoneId}/evaluate-eligibility` · ProjectMilestoneController.Check · backend/Milestones.cs:238 · VIEW_MILESTONES<br>`POST /api/v1/finance/payment-requests/{requestId}/authorize` · FinanceReviewController.Issue · backend/Finance.cs:64 · AUTHORIZE_PAYMENTS |
| Existing implementation, checks and defects | Milestones.cs checks assignments, payments, physical tests and corrections. No combined funded, due and beneficiary snapshot. |
| Required change | Extend milestone checks to the exact current bill certificate, remaining payable balance, due date, validated payee and funding. |
| Depends on | F16 verification and F20 certificate. Re-evaluate on changes to either. |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, finance-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A verified stage without a certified claim produces no release. |

<a id="f21-2"></a>

### F21.2 · Partially implemented · P0

Enforce different preparer and approver identities with current limits.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M21.2 · DEV-21-2 · S11 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/finance/payment-requests/{requestId}/decisions` · FinanceReviewController.Decide · backend/Finance.cs:26 · REVIEW_PAYMENT_REQUEST<br>`POST /api/v1/finance/payment-requests/{requestId}/authorize` · FinanceReviewController.Issue · backend/Finance.cs:64 · AUTHORIZE_PAYMENTS |
| Existing implementation, checks and defects | Finance.cs:73 blocks the original requester. No independent finance preparer and delegated monetary mandate across changed revisions. |
| Required change | Enforce distinct natural persons for preparation and approval, effective limits and mandate scope. Invalidate material changes. |
| Depends on | F16 verification and F20 certificate. Re-evaluate on changes to either. |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Self-approval and an expired mandate are refused. |

<a id="f21-3"></a>

### F21.3 · Partially implemented · P0

Keep disputed and unfunded amounts on reasoned holds with named owners.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M21.3 · DEV-21-3 · S11 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `GET /api/v1/milestones/{milestoneId}/eligibility` · ProjectMilestoneController.Check · backend/Milestones.cs:238 · VIEW_MILESTONES<br>`POST /api/v1/finance/payment-requests/{requestId}/authorize` · FinanceReviewController.Issue · backend/Finance.cs:64 · AUTHORIZE_PAYMENTS<br>`POST /api/v1/finance/payment-requests/{requestId}/decisions` · FinanceReviewController.Decide · backend/Finance.cs:26 · REVIEW_PAYMENT_REQUEST |
| Existing implementation, checks and defects | Finance.cs:26–55 has a HOLD decision and reason. No full owner-routed funding hold lifecycle identified. |
| Required change | Preserve verified work while creating reasoned amount-specific holds with current owners and a release decision. |
| Depends on | F16 verification and F20 certificate. Re-evaluate on changes to either. |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, finance-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A funding delay leaves the verified work intact. |

<a id="f21-4"></a>

### F21.4 · Partially implemented · P0

Reserve an instalment atomically against remaining eligibility.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M21.4 · DEV-21-4 · S11 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/finance/payment-requests/{requestId}/authorize` · FinanceReviewController.Issue · backend/Finance.cs:64 · AUTHORIZE_PAYMENTS |
| Existing implementation, checks and defects | Finance.cs:68 locks a supplied key then returns the prior record. No immutable instalment fingerprint match proven. |
| Required change | Serialize by business instalment and eligible balance. Check access before replay and compare payload digest. Test distinct keys racing for the same funds. |
| Depends on | F16 verification and F20 certificate. Re-evaluate on changes to either. |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · concurrency-test.mjs:56–60 tests four same-key requests. Independent keys and instalment scope remain open. |
| Accept when | Retries and concurrent requests cannot increase the authorised total. |

**Planned module exercise.** A verified but unfunded bill stays certified and unpaid. After funding, two approval attempts produce one authorisation and one audit trail.

## M22 · Settlement and escrow integration

SRS p. 30 · BRD p. 17 · Treasury lead · T22 · U08, U14

**Required authority.** Treasury operator runs sandbox. Only a separately approved partner identity could process a live mandate.

**Existing Angular candidates.** `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** backend/Finance.cs · transaction and simulate-settlement, frontend/src/pages/MilestonesPage.js

**Existing SQL context.** payment_authorizations → project_milestones,projects,users,vendor_payment_requests,vendors · financial_transactions → payment_authorizations. **AI scope.** None required.

**Target behaviour.** Authorised to sent to confirmed, failed or unknown. Resolve unknown by lookup. A confirmed reversal posts through M23. “Transfer outcome pending. Check the existing reference.” Keep the reservation. Never create a new debit because a response timed out.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /settlements, /settlements/{id}/events and /finance/suspend. Distinguish the sandbox on screens, exports and receipts. |
| Input rules | Mode, authorisation ID, instalment ID, certificate version, beneficiary version, currency, amount, mandate and partner reference when received. |
| API operations | POST /settlements, GET /settlements/{id}, POST /settlements/{id}/reconcile, POST /partner-events, POST /settlements/suspend. |
| Logical records | SettlementInstruction, DispatchAttempt, PartnerEvent and PartnerMandate. Unique effective release reference and partner event identity. |

<a id="f22-1"></a>

### F22.1 · Implemented but unverified · P0

Keep simulator credentials, transaction identifiers and history separate from live routes.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M22.1 · DEV-22-1 · S11 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/finance/payment-requests/{requestId}/authorize` · FinanceReviewController.Issue · backend/Finance.cs:64 · AUTHORIZE_PAYMENTS<br>`POST /api/v1/payments/{paymentId}/simulate-settlement` · PaymentAuthorizationController.Settle · backend/Finance.cs:172 · AUTHORIZE_PAYMENTS |
| Existing implementation, checks and defects | Finance.cs:172-189 labels simulation and earlier Angular reload passed. No live adapter identified. Isolation and downstream labels need fresh proof. |
| Required change | Retain isolated simulation. Prove absence of enabled dispatch and mode-specific identifiers, records, receipts and exports in a clean deployment. |
| Depends on | M21 |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, finance-browser-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · finance-browser-test.mjs previously checked simulated flags and reload. No current deployment isolation test. |
| Accept when | The pilot cannot dispatch a real payment. |

<a id="f22-2"></a>

### F22.2 · Blocked · P3

For approved live use, validate mandate, partner, release cap and suspension state.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M22.2 · DEV-22-2 · S18 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No approved partner, live mandate or capped release integration. Business authority explicitly pending. |
| Required change | Keep future partner dispatch disabled. Require separately approved mandate, partner, suspension control and capped non-live conformance tests. |
| Depends on | Written finance authority, partner terms, caps, suspension and independent reconciliation. |
| Related test files | frontend/src/tests/milestones.test.ts |
| Current outcome | BLOCKED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A missing mandate blocks automated or smart-contract dispatch. |

<a id="f22-3"></a>

### F22.3 · Simulated · P0

Recheck the immutable instalment, beneficiary, amount and holds before sending.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M22.3 · DEV-22-3 · S11 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/finance/payment-requests/{requestId}/authorize` · FinanceReviewController.Issue · backend/Finance.cs:64 · AUTHORIZE_PAYMENTS<br>`POST /api/v1/payments/{paymentId}/simulate-settlement` · PaymentAuthorizationController.Settle · backend/Finance.cs:172 · AUTHORIZE_PAYMENTS |
| Existing implementation, checks and defects | Simulated authorisation stores vendor, milestone, currency and amount. No independent instruction with a certificate revision and final hold check. |
| Required change | Pin beneficiary and certificate revisions, approved amount and instruction mode. Recheck all holds immediately before sandbox dispatch. |
| Depends on | M21 |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A new dispute stops an unsent payment. |

<a id="f22-4"></a>

### F22.4 · Missing · P0

Authenticate partner messages and apply each confirmed outcome once.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M22.4 · DEV-22-4 · S11 |
| Current frontend context | `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/payments/{paymentId}/simulate-settlement` · PaymentAuthorizationController.Settle · backend/Finance.cs:172 · AUTHORIZE_PAYMENTS |
| Existing implementation, checks and defects | Immediate simulated finalisation has no pending partner status, reference enquiry or mismatch breaker. |
| Required change | Verify event identity and amount. Deduplicate callbacks transactionally. Preserve unknown and conflicting outcomes for reconciliation. |
| Depends on | M21 |
| Related test files | frontend/src/tests/milestones.test.ts, concurrency-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A replayed event cannot post another credit. Conflicting outcomes require review. |

**Planned module exercise.** Lose the response after dispatch. Reconcile the original reference and replay confirmation. Show one financial effect and no second debit.

## M23 · Reconciliation, retention and ledgers

SRS p. 31 · BRD p. 18 · Accounts lead · T23 · U08

**Required authority.** Accounts allocates credits by payer. Second officer approves reversal or retention release.

**Existing Angular candidates.** `frontend/src/pages/MilestonesPage.js`, `frontend/src/pages/ReportsPage.js`

**Server and business logic.** backend/Finance.cs · simulated transactions and dashboard, Agreements.cs · Settled

**Existing SQL context.** financial_transactions → payment_authorizations · payment_authorizations → project_milestones,projects,users,vendor_payment_requests,vendors · vendor_payment_requests → project_milestones,projects,users,vendor_agreements,vendors. **AI scope.** None required.

**Target behaviour.** Outstanding to partly paid to paid. Reversal reopens the relevant debt. Retention follows a distinct held, due, authorised and released sequence. “Allocated amount exceeds available credit.” Leave unmatched funds unallocated for review. Never auto-apply across currencies or counterparties.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /ledgers, /receipts/match, /retention and /unmatched. Show balance by payer, payee, currency and due date. |
| Input rules | Partner reference, outcome date, payer, payee, currency, amount and invoice allocations. Reversal needs original receipt ID and reason. |
| API operations | POST /receipts, POST /receipts/{id}/allocate, POST /receipts/{id}/reverse, POST /retentions/{id}/release, GET /ledgers. |
| Logical records | Obligation, Receipt, Allocation, Adjustment and Retention. Never overwrite posted entries. Use linked signed corrections. |

<a id="f23-1"></a>

### F23.1 · Missing · P0

Use distinct counterparty ledgers and require matching invoice scope.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M23.1 · DEV-23-1 · S12 |
| Current frontend context | `/milestones` MilestonesPage, `/reports` ReportsPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Vendor payment history has no separate buyer-pair subledgers or receipt allocations. |
| Required change | Create obligations and invoice allocations by payer, payee and currency. Prevent upstream receipts from settling separate subcontract debt. |
| Depends on | M22 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An owner receipt leaves the prime’s supplier balance unchanged. |

<a id="f23-2"></a>

### F23.2 · Simulated · P0

Allocate confirmed credits once and preserve partial and reversed entries.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M23.2 · DEV-23-2 · S12 |
| Current frontend context | `/milestones` MilestonesPage, `/reports` ReportsPage |
| API, source and declared access | `POST /api/v1/payments/{paymentId}/simulate-settlement` · PaymentAuthorizationController.Settle · backend/Finance.cs:172 · AUTHORIZE_PAYMENTS<br>`GET /api/v1/payments/milestone/{milestoneId}` · PaymentAuthorizationController.ForMilestone · backend/Finance.cs:164 · VIEW_MILESTONES |
| Existing implementation, checks and defects | Finance.cs:185 updates paid or partially paid on simulation. No reversible receipt journal. |
| Required change | Use append-only partial credits and reference-bound reversals. Reject repeated credit and restore only the affected balance. |
| Depends on | M22 |
| Related test files | concurrency-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A reversal changes the open amount exactly once. |

<a id="f23-3"></a>

### F23.3 · Missing · P0

Check due conditions, defects, holds and earlier releases for each retained amount.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M23.3 · DEV-23-3 · S12 |
| Current frontend context | `/milestones` MilestonesPage, `/reports` ReportsPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No individually releasable retention lots tied to defect duties. |
| Required change | Track each retention lot separately. Require due condition, cleared holds and defect clearance. Enforce one effective release. |
| Depends on | M22 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | No retention is released before its authorised event. |

<a id="f23-4"></a>

### F23.4 · Missing · P0

Calculate ageing and report unmatched lines and discrepancies per currency.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M23.4 · DEV-23-4 · S12 |
| Current frontend context | `/milestones` MilestonesPage, `/reports` ReportsPage |
| API, source and declared access | `GET /api/v1/finance/dashboard/summary` · FinanceReviewController.Dashboard · backend/Finance.cs:96 · VIEW_MILESTONES<br>`GET /api/v1/payments` · PaymentAuthorizationController.List · backend/Finance.cs:160 · PLATFORM_ADMIN,PROJECT_MANAGER,FINANCE_OFFICER |
| Existing implementation, checks and defects | Finance.cs:96–159 aggregates status and amounts. No reconciled ageing or per-currency close control identified. |
| Required change | Age open items by counterparty and currency. Reconcile unmatched receipts and block closure on unexplained differences. |
| Depends on | M22 |
| Related test files | concurrency-test.mjs, payments-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A residual unexplained amount prevents final reconciliation. |

**Planned module exercise.** Match a partial receipt, reverse it and repay against the corrected balance. A government receipt must not clear the specialist’s separate invoice.

## M24 · Changes, delays and claim decisions

SRS p. 32 · BRD p. 18 · Contract manager · T24 · U10

**Required authority.** Contract officer binds approved scope. Engineer reviews quantities. Time and cost owners decide separately.

**Existing Angular candidates.** `frontend/src/pages/InspectionWorkspacePage.js`, `frontend/src/pages/CorrectiveActionsPage.js`, `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** No commercial variation service. Inspection escalation in Reviews.cs is separate.

**Existing SQL context.** inspection_escalations → human_inspection_reviews,quality_assessments,users · corrective_actions → quality_assessment_findings,quality_assessments,users,vendors,work_assignments · vendor_payment_requests → project_milestones,projects,users,vendor_agreements,vendors. **AI scope.** None required.

**Target behaviour.** Raised to under review to approved, amended or declined. A contested decision opens a separate appeal or settlement record. “Extra scope has no signed variation.” Block the added quantity, identify the officer and keep any separately eligible work available.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /changes, /claims/{id}, /delays and /disputes. Compare original scope, proposed map, dated notices and adjudicated values. |
| Input rules | Order and version, change type, location, quotation, quantity delta, time impact, affected parties, notice date, justification and decision reference. |
| API operations | POST /changes, POST /changes/{id}/decision, POST /delays, POST /disputes, POST /disputes/{id}/resolve. |
| Logical records | Variation, ScopeDelta, DelayNotice, Dispute, Determination and Adjustment. Attach approved deltas to the new baseline only once. |

<a id="f24-1"></a>

### F24.1 · Missing · P1

Record the change location, evidence, estimated value and programme impact.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M24.1 · DEV-24-1 · S14 |
| Current frontend context | `/human-review/:reviewId` InspectionWorkspacePage, `/corrective-actions` CorrectiveActionsPage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No scope-change quote and impact record. |
| Required change | Store located claims with dated evidence and schedule impacts. Include unsigned estimates in forecasts only. |
| Depends on | M06, M10 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Estimated extra work is visible in forecasts only. |

<a id="f24-2"></a>

### F24.2 · Missing · P0

Apply signed scope changes through a new version and reassess access and dependencies.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M24.2 · DEV-24-2 · S06 |
| Current frontend context | `/human-review/:reviewId` InspectionWorkspacePage, `/corrective-actions` CorrectiveActionsPage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Milestone caps do not establish a signed variation or permit recheck. |
| Required change | Bind signed scope delta to the new baseline and recheck affected drawings, permits, spatial slots and graph before execution. |
| Depends on | F06 current order, F07 map, F09 permits, F10 dispatch. Extend in S14 with full change case. |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Changed work remains blocked until affected permissions are valid. |

<a id="f24-3"></a>

### F24.3 · Missing · P1

Track delay responsibility, standby evidence and mitigation separately from entitlement.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M24.3 · DEV-24-3 · S14 |
| Current frontend context | `/human-review/:reviewId` InspectionWorkspacePage, `/corrective-actions` CorrectiveActionsPage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No separate extension and compensation decisions. |
| Required change | Record delay, attribution and mitigation. Adjudicate time separately from payable standby. |
| Depends on | M06, M10 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Approving an extension never automatically awards standby charges. |

<a id="f24-4"></a>

### F24.4 · Missing · P1

Isolate disputed value and retain decisions, appeals and credits.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M24.4 · DEV-24-4 · S14 |
| Current frontend context | `/human-review/:reviewId` InspectionWorkspacePage, `/corrective-actions` CorrectiveActionsPage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Quality escalation does not create a commercial claim ledger. |
| Required change | Separate disputed value, signed resolutions, appeals and credits. Guard unique additional quantities across revisions. |
| Depends on | M06, M10 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The same additional length cannot be certified under two revisions. |

**Planned module exercise.** A detour adds 12 m. Hold the excess until a signed variation is linked. Reject a second claim for the same length under the previous revision.

## M25 · Completion and defect liability

SRS p. 33 · BRD p. 19 · Asset owner · T25 · U11

**Required authority.** Engineer signs final inspection. Asset owner accepts custody. Maintenance officer investigates later defects.

**Existing Angular candidates.** `frontend/src/pages/ProjectDetailPage.js`, `frontend/src/pages/intelligence/IntelligenceSuitePage.js`, `frontend/src/pages/MilestonesPage.js`

**Server and business logic.** backend/Defects.cs and DefectService.cs handle project defects, Portfolio.cs handles status

**Existing SQL context.** projects → users · infrastructure_defects → projects,users,vendors,work_assignments,work_evidence,work_zones · defect_history_events → infrastructure_defects,users. **AI scope.** Optional similarity hints. Owner decides.

**Target behaviour.** Completion requested to inspected to taken over to aftercare to archived. Warranty issues may open after a paid certificate. “Outstanding items have no approved disposition.” Show the responsible contractor and each missing inspection or account decision.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /closeout, /assets/{id}, /warranties and /aftercare. Present outstanding defects, plans, certificates and retention references. |
| Input rules | Asset ID, approved segment, as-built version, certificates, maintenance contacts, effective transfer date, warranty period and defect deadline. |
| API operations | POST /completion-requests, POST /assets/{id}/takeover, POST /warranty-cases, POST /warranty-cases/{id}/close, POST /final-accounts/{id}/close. |
| Logical records | Asset, AsBuiltRevision, CompletionCertificate, Takeover, WarrantyCase and FinalAccount. Keep physical and financial closure separate. |

<a id="f25-1"></a>

### F25.1 · Missing · P1

Require an as-built record, test pack, completion evidence, permit closure and agreed outstanding list.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M25.1 · DEV-25-1 · S15 |
| Current frontend context | `/projects/:id` ProjectDetailPage, `/intelligence` IntelligenceSuitePage, `/milestones` MilestonesPage |
| API, source and declared access | `PATCH /api/v1/projects/{id}/status` · ProjectController.Status · backend/Portfolio.cs:201 · PLATFORM_ADMIN,PROJECT_MANAGER |
| Existing implementation, checks and defects | Project status alone lacks a final asset readiness checklist. |
| Required change | Require final evidence, mapped as-built revision, closed permits, lab pack and approved punch list. Return missing items to a named owner. |
| Depends on | M16, M23, M24 |
| Related test files | coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An incomplete request returns with a named correction owner. |

<a id="f25-2"></a>

### F25.2 · Missing · P1

Record the transfer date, receiver and continuing obligations.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M25.2 · DEV-25-2 · S15 |
| Current frontend context | `/projects/:id` ProjectDetailPage, `/intelligence` IntelligenceSuitePage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No effective transfer of maintenance duties or warranty calendar. |
| Required change | Create a signed, dated custody transfer to the maintenance owner with surviving obligations. |
| Depends on | M16, M23, M24 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The maintenance owner receives a dated acceptance record. |

<a id="f25-3"></a>

### F25.3 · Partially implemented · P1

Link a later defect to the correct installation, duty and reinspection.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M25.3 · DEV-25-3 · S15 |
| Current frontend context | `/projects/:id` ProjectDetailPage, `/intelligence` IntelligenceSuitePage, `/milestones` MilestonesPage |
| API, source and declared access | `POST /api/v1/intelligence/defects` · DefectIntelligenceController.Create · backend/Defects.cs:47 · PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + DEFECT_MANAGE<br>`PATCH /api/v1/intelligence/defects/{id}/status` · DefectIntelligenceController.Update · backend/Defects.cs:59 · PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + PLATFORM_ADMIN,PROJECT_MANAGER,FIELD_ENGINEER,VENDOR |
| Existing implementation, checks and defects | Defects and history exist by project. Later asset ownership, warranty deadline and retest routing are absent. |
| Required change | Link asset, installation, duty period and intervening work to a warranty defect, correction and reinspection. Preserve settled receipts. |
| Depends on | M16, M23, M24 |
| Related test files | intelligence-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A new complaint does not erase an earlier payment. |

<a id="f25-4"></a>

### F25.4 · Missing · P1

Verify balance reconciliation, remaining duties and any formal disposition before closure.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M25.4 · DEV-25-4 · S15 |
| Current frontend context | `/projects/:id` ProjectDetailPage, `/intelligence` IntelligenceSuitePage, `/milestones` MilestonesPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No final account gate tied to open claims and retention duties. |
| Required change | Require reconciliation or formal disposition before final closure. Keep warranty history accessible after archival. |
| Depends on | M16, M23, M24 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Active warranties remain searchable after project archival. |

**Planned module exercise.** A defect is reported after payment. Preserve the prior receipt, record the repair decision and release applicable retention only when its conditions pass.

## M26 · Public progress and complaints

SRS p. 34 · BRD p. 19 · Public service lead · T26 · U11

**Required authority.** Publication officer approves summaries. Resident tracks own reference. Help desk and asset owner investigate.

**Existing Angular candidates.** No corresponding view located.

**Server and business logic.** No matched public case service

**Existing SQL context.** No supporting domain relationship found. **AI scope.** None required.

**Target behaviour.** Received to acknowledged to investigating to resolved or reopened. Publishing updates requires an approved redacted summary. “We could not identify the exact segment.” Assign manual triage and give a reference. A shared PIN cannot establish liability.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /public/works, /public/report, /public/track and /helpdesk/cases. Show a redacted summary and reference-based status. |
| Input rules | Location, category and description. Photo and contact details are optional unless the selected response channel needs contact. Keep reporter access proof private. |
| API operations | GET /public/works, POST /public/cases, POST /public/cases/status, POST /cases/{id}/route, POST /cases/{id}/resolve, POST /cases/{id}/reopen. |
| Logical records | PublicProjection, Complaint, ReporterContact, Referral and PublicResponse. Isolate private contact and source image storage. |

<a id="f26-1"></a>

### F26.1 · Missing · P1

Publish approved location and progress fields through a restricted public projection.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M26.1 · DEV-26-1 · S15 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | Protected dashboards do not provide an approved public projection. |
| Required change | Create a public whitelist projection for approved progress and location data with no access to originals or finances. |
| Depends on | M25 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Public requests cannot retrieve private media or payment data. |

<a id="f26-2"></a>

### F26.2 · Missing · P1

Issue a case reference and separate tracking proof. Minimise reporter data.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M26.2 · DEV-26-2 · S15 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No mapped public case intake or private tracking interface. |
| Required change | Issue an opaque public case reference and separate private tracking proof. Minimise reporter data. |
| Depends on | M25 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A reference alone cannot retrieve restricted case details. |

<a id="f26-3"></a>

### F26.3 · Missing · P1

Inspect later utility works and map ownership before assigning a defect.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M26.3 · DEV-26-3 · S15 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No complaint routing or later-work ownership lookup. |
| Required change | Route to the responsible authority after reviewing intervening work. Send ambiguous geography to manual triage. |
| Depends on | M25 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The most recent contractor is not automatically blamed. |

<a id="f26-4"></a>

### F26.4 · Missing · P1

Record resolution, resident feedback and a reason for reopening.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M26.4 · DEV-26-4 · S15 |
| Current frontend context | None identified |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | No acknowledgement, reopening or complaint redaction lifecycle. |
| Required change | Retain internal findings and feedback, approve redaction separately, and require a reason for reopening. |
| Depends on | M25 |
| Related test files | No direct suite identified |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An internal finding appears publicly only in an approved redacted form. |

**Planned module exercise.** A resident reports subsidence along the trench. Route it to the road owner and check later work before assigning a defect to either vendor.

## M27 · Notifications, analytics and reporting

SRS p. 35 · BRD p. 20 · Project controls lead · T27 · U12

**Required authority.** Responsible officer acts. Alternate receives overdue work. Analyst reads permitted metrics. Auditor exports scoped summaries.

**Existing Angular candidates.** `frontend/src/pages/OverviewPage.js`, `frontend/src/pages/HumanReviewQueuePage.js`, `frontend/src/pages/CorrectiveActionsPage.js`, `frontend/src/pages/AnalyticsPage.js`, `frontend/src/pages/ProjectAnalyticsPage.js`, `frontend/src/pages/ReportsPage.js`

**Server and business logic.** backend/Dashboard.cs, Analytics.cs, Reports.cs, Risk.cs and worker notification records

**Existing SQL context.** project_risk_alerts → project_risk_assessments,projects,users,vendors,work_assignments,work_zones · worker_notifications → users · analytics_report_jobs → users. **AI scope.** None required.

**Target behaviour.** Task open to acknowledged to resolved. Export queued to ready to expired. Missed due times create escalation events without approving work. “Source data last updated at the displayed time.” Mark stale results visibly. An incomplete feed cannot imply zero outstanding work.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /dashboard, /tasks, /alerts and /reports. Filter by PIN, project, vendor, date range, currency, work state and responsible party. |
| Input rules | Role scope, reporting period, time zone, filters, metric version, as-of time, optional export format, alert event ID and recipient. |
| API operations | GET /metrics, GET /tasks, POST /alerts/{id}/acknowledge, POST /exports, GET /exports/{id}, GET /exports/{id}/download. |
| Logical records | Task, Notification, DeliveryAttempt, MetricSnapshot and ExportJob. Unique notification per event, recipient and channel. |

<a id="f27-1"></a>

### F27.1 · Partially implemented · P0

Build queues for blocked starts, inspections, permits, disputes and unpaid bills.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M27.1 · DEV-27-1 · S09 |
| Current frontend context | `/overview` OverviewPage, `/human-review` HumanReviewQueuePage, `/corrective-actions` CorrectiveActionsPage, `/analytics` AnalyticsPage, `/analytics/projects` ProjectAnalyticsPage, `/reports` ReportsPage |
| API, source and declared access | `GET /api/v1/human-reviews` · HumanReviewController.Queue · backend/Reviews.cs:73 · Inspect<br>`GET /api/v1/corrective-actions` · CorrectiveActionController.Queue · backend/CorrectiveActions.cs:17 · Inspect<br>`GET /api/v1/finance/review-queue` · FinanceReviewController.Queue · backend/Finance.cs:8 · REVIEW_PAYMENT_REQUEST<br>`GET /api/v1/intelligence/risk/alerts` · PredictiveRiskController.Alerts · backend/Risk.cs:55 · PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER |
| Existing implementation, checks and defects | Separate review, rework, finance and risk lists exist without permit and reconciliation queues. |
| Required change | Unify scoped queue entries with current decision IDs, owners, due times and permitted next actions. |
| Depends on | F01 record policies and event producers. Retest later finance and changes feeds when available. |
| Related test files | frontend/src/tests/analytics.test.ts, frontend/src/tests/dashboard.test.ts, concurrency-test.mjs, intelligence-test.mjs, payments-test.mjs, persistence-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Each row links to the precise current decision and its owner. |

<a id="f27-2"></a>

### F27.2 · Partially implemented · P0

Deduplicate notifications and trigger agreed escalation windows.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M27.2 · DEV-27-2 · S09 |
| Current frontend context | `/overview` OverviewPage, `/human-review` HumanReviewQueuePage, `/corrective-actions` CorrectiveActionsPage, `/analytics` AnalyticsPage, `/analytics/projects` ProjectAnalyticsPage, `/reports` ReportsPage |
| API, source and declared access | `GET /api/v1/intelligence/risk/alerts` · PredictiveRiskController.Alerts · backend/Risk.cs:55 · PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER<br>`PATCH /api/v1/intelligence/risk/alerts/{id}/status` · PredictiveRiskController.Update · backend/Risk.cs:59 · PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + RISK_MANAGE |
| Existing implementation, checks and defects | Risk alert state and worker notifications exist. No general delivery or timed escalation worker identified. |
| Required change | Use transactional events and one task identity across delivery attempts. Escalate to alternate then owner on approved windows. |
| Depends on | F01 record policies and event producers. Retest later finance and changes feeds when available. |
| Related test files | frontend/src/tests/analytics.test.ts, frontend/src/tests/dashboard.test.ts, intelligence-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Retrying delivery creates no additional open task. |

<a id="f27-3"></a>

### F27.3 · Partially implemented · P0

Calculate counts from scoped records with visible definitions and period.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M27.3 · DEV-27-3 · S09 |
| Current frontend context | `/overview` OverviewPage, `/human-review` HumanReviewQueuePage, `/corrective-actions` CorrectiveActionsPage, `/analytics` AnalyticsPage, `/analytics/projects` ProjectAnalyticsPage, `/reports` ReportsPage |
| API, source and declared access | `GET /api/v1/analytics/dashboard/summary` · OperationalAnalyticsController.Summary · backend/Analytics.cs:57 · VIEW_ANALYTICS<br>`GET /api/v1/dashboard/summary` · DashboardController.Summary · backend/Dashboard.cs:64 · sign-in |
| Existing implementation, checks and defects | Dashboards and filters exist without universal freshness, definition, currency and row-level drill-down. |
| Required change | Apply scope before aggregation and expose versioned definitions, period and last refresh. Reconcile drill-down under identical filters. |
| Depends on | F01 record policies and event producers. Retest later finance and changes feeds when available. |
| Related test files | frontend/src/tests/analytics.test.ts, frontend/src/tests/dashboard.test.ts, analytics-test.mjs, dashboard-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | Drill-down totals match the dashboard under identical filters. |

<a id="f27-4"></a>

### F27.4 · Partially implemented · P1

Apply current rights at export creation and download. Redact restricted fields.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M27.4 · DEV-27-4 · S14 |
| Current frontend context | `/overview` OverviewPage, `/human-review` HumanReviewQueuePage, `/corrective-actions` CorrectiveActionsPage, `/analytics` AnalyticsPage, `/analytics/projects` ProjectAnalyticsPage, `/reports` ReportsPage |
| API, source and declared access | `POST /api/v1/reports/export` · ReportExportController.Export · backend/Reports.cs:88 · EXPORT_REPORTS<br>`GET /api/v1/reports/jobs/{reportId}/download` · ReportExportController.Download · backend/Reports.cs:86 · VIEW_ANALYTICS<br>`GET /api/v1/reports/jobs` · ReportExportController.List · backend/Reports.cs:82 · VIEW_ANALYTICS |
| Existing implementation, checks and defects | Reports.cs:75–94 checks requester or admin and VIEW_ANALYTICS at download, EXPORT_REPORTS at generation. Full current row scope and redaction are unproved. |
| Required change | Revalidate full data scope and export rights at creation and retrieval. Deny revoked jobs, redact restricted fields and expire access. |
| Depends on | F01 record policies and event producers. Retest later finance and changes feeds when available. |
| Related test files | frontend/src/tests/analytics.test.ts, frontend/src/tests/dashboard.test.ts, analytics-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | A revoked user cannot download a previously queued report. |

**Planned module exercise.** Reconcile counts to a named set of test records. A repeated alert must not create another task. A vendor export must omit other firms’ financial data.

## M28 · Audit, data migration and recovery

SRS p. 36 · BRD p. 20 · Data owner · T28 · U12, U14

**Required authority.** Records officer manages holds. Auditor reads only. Data owner approves rehearsal. Operations restores into isolation.

**Existing Angular candidates.** `frontend/src/pages/AuditTrailPage.js`, `frontend/src/pages/AuditTrailPage.js`, `frontend/src/pages/ReportsPage.js`

**Server and business logic.** backend/Audit.cs · AuditService.Record, Portfolio.cs · Save, transfer.py, restart-check.py

**Existing SQL context.** audit_events → users · audit_chain_heads (root) · authentication_audit (root) · system_metadata (root). **AI scope.** None required.

**Target behaviour.** Proposed to validated to reconciled to approved or blocked. Restored services remain restricted until financial uncertainty is cleared. “Reconciliation incomplete. Dispatch remains suspended.” Show unmatched obligations, missing file digests and the accountable reviewer.


| SRS proposal | Design reference, subject to reuse |
| --- | --- |
| Angular views | /audit, /admin/imports and /admin/recovery. Show environment, source checksum, exceptions, reconciliation and release authority. |
| Input rules | Environment ID, actor, correlation ID, source version, action, reason, UTC time and object version. Import requires approved scope, mapping and rollback reference. |
| API operations | GET /audit-events, POST /import-runs/validate, GET /import-runs/{id}/differences, POST /recovery-checks, GET /recovery-checks/{id}. |
| Logical records | AuditEvent, RetentionHold, ImportBatch, IdentityMap, ImportException and RecoveryCheck. Administrative checks cannot directly erase evidence. |

<a id="f28-1"></a>

### F28.1 · Partially implemented · P0

Append a correlated before and after reference for every controlled action.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M28.1 · DEV-28-1 · S02 |
| Current frontend context | `/audit-trail` AuditTrailPage, `/audit-logs` AuditTrailPage, `/reports` ReportsPage |
| API, source and declared access | `GET /api/v1/audit-events` · AuditController.Search · backend/Audit.cs:174 · VIEW_AUDIT_TRAIL<br>`GET /api/v1/audit-events/entity/{entityType}/{entityId}` · AuditController.Entity · backend/Audit.cs:221 · VIEW_AUDIT_TRAIL |
| Existing implementation, checks and defects | Audit.cs:29 creates a separate transaction. Existing actor and object history lacks guaranteed correlated before and after scope. |
| Required change | Bind before and after versions, party, grant and correlation to each write. Commit a consistent audit entry and outgoing event with the transition. |
| Depends on | F01 identity and scoped event attribution |
| Related test files | api-test.mjs, concurrency-test.mjs, coverage-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | The reviewer can reconstruct a release after staff or version changes. |

<a id="f28-2"></a>

### F28.2 · Partially implemented · P0

Restrict audit export and enforce retention and dispute holds.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M28.2 · DEV-28-2 · S02 |
| Current frontend context | `/audit-trail` AuditTrailPage, `/audit-logs` AuditTrailPage, `/reports` ReportsPage |
| API, source and declared access | `GET /api/v1/audit-events/integrity` · AuditController.Integrity · backend/Audit.cs:239 · VIEW_AUDIT_TRAIL<br>`POST /api/v1/audit-events/integrity/verify` · AuditController.Verify · backend/Audit.cs:247 · VERIFY_AUDIT_INTEGRITY + PLATFORM_ADMIN |
| Existing implementation, checks and defects | Hash chains and verification exist. No complete retention schedule or dispute disposal lock. |
| Required change | Restrict audit reads and exports by grant. Add retention and dispute holds, independent chain checks and prohibited rewrite tests. |
| Depends on | F28.1, retention schedule and hold owner |
| Related test files | api-test.mjs, concurrency-test.mjs, coverage-test.mjs, evidence-test.mjs, payments-test.mjs, persistence-test.mjs, reviews-test.mjs |
| Current outcome | UNTESTED · Not rerun as an SRS scenario. Static checks, adjacent unit or prior HTTP evidence only. |
| Accept when | An ordinary administrator cannot rewrite an accepted decision. |

<a id="f28-3"></a>

### F28.3 · Blocked · P2

Rehearse mappings, deduplication and rollback in an approved environment.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M28.3 · DEV-28-3 · S17 |
| Current frontend context | `/audit-trail` AuditTrailPage, `/audit-logs` AuditTrailPage, `/reports` ReportsPage |
| API, source and declared access | No matching domain action identified |
| Existing implementation, checks and defects | transfer.py includes source checks and a gated import routine. Only the current SQL catalog was checked in this phase. |
| Required change | Maintain a controlled operator path. Require approved environment, identity mapping, quarantine, per-currency reconciliation and demonstrated rollback. |
| Depends on | Approved source and destination, mapping authority and rollback plan |
| Related test files | No direct suite identified |
| Current outcome | BLOCKED · transfer.py was inspected only. No business data moved. |
| Accept when | Schema migrations alone cannot mark historical import complete. |

<a id="f28-4"></a>

### F28.4 · Partially implemented · P0

Restore data, original files and outstanding instructions consistently.


| Review item | Evidence or action |
| --- | --- |
| BRD / planned delivery | M28.4 · DEV-28-4 · S12 |
| Current frontend context | `/audit-trail` AuditTrailPage, `/audit-logs` AuditTrailPage, `/reports` ReportsPage |
| API, source and declared access | `GET /api/health` · HealthController.Health · backend/Identity.cs:94 · public |
| Existing implementation, checks and defects | SQL media and earlier database offline/online digests exist. No coordinated restore and dispatch freeze proof. |
| Required change | Rehearse consistent restore of SQL, media, outbox and open instructions. Require finance reconciliation before reopening dispatch. |
| Depends on | F13 versions, F22 instructions and F23 allocations |
| Related test files | api-test.mjs, restart-check.py |
| Current outcome | UNTESTED · restart-check.py cycles databases. No recovery of pending events was demonstrated. |
| Accept when | All revisions remain available and replay cannot trigger duplicate settlement. |

**Planned module exercise.** Restore an authorised test snapshot. Retrieve both photo versions, reconstruct the decision log and reconcile the outstanding balance without issuing another release.
