# Implementation backlog

InfraPulse-Migrated · 14 December 2026 · 0a2aa5a · SRS v1.0 review

[Gap analysis](SRS_IMPLEMENTATION_GAP_ANALYSIS.md) · [Trace data](SRS_REQUIREMENTS_TRACEABILITY.json) · [Modules](MODULE_COMPLETION_REPORT.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Status](UPDATED_PROJECT_STATUS.md)

## Work allocation

Every F rule has one primary delivery ticket. Repeated IDs in integration tests do not duplicate work. Recognition of an existing method is a reason to extend or verify it before adding a new abstraction. The SRS design names below are proposals. They are not a list of new files, screens or tables that must all be created. Use the linked source comparison for precise current routes, declared permissions and affected files. No task here was executed as a product change.

**Definition of done for every ticket.** Preserve current supported routes, validate inputs and scoped permissions at the server, verify the normal outcome and one denied or exceptional path, test stale revision and replay where applicable, verify stored state, and capture audit and response evidence. For a refusal prove the protected state was unchanged. Include migration rehearsal and compatibility tests when schema changes are needed. Attach the build and fixture IDs, environment, redacted screens, request IDs, SQL verification, failure references, date and independent reviewer. Resolve access, quality or money defects before the affected release.

**Architecture constraint.** Extend Angular, ASP.NET Core, EF Core, SQL Server 2022 and FastAPI/OpenCV. Use adapters or aliases only where a caller needs them. Do not duplicate authentication, project, worker, evidence, assessment or financial processing. SQL schema changes must be versioned and additive where possible. Do not reinterpret legacy values or treat any pilot instruction as a real debit.

## Cross-cutting engineering work

| ID | Window | Trace | Lead | Work | Acceptance |
| --- | --- | --- | --- | --- | --- |
| EN-A | S02 | F01.2–4, F27.4, N02–03 | API and web leads | Apply permission checks before filters, aggregate queries, file reads, job creation and download. Test multiple roles for one person, revoked tokens, private records, approved origins and secure transport. Correct the shared layout, contained grids, accessible errors and keyboard focus. | U01, four phone widths and crew language walkthrough. No forbidden response or unintended document scroll. |
| EN-B | S03 | N01, N07, F28.1 | Build and data leads | Pin dependencies, remove remaining ignored test inputs, check catalog and fixture identity, bind trace IDs and instrument dependency outages. Provision synthetic data only under authorised QA controls. | Repeat builds and tests on clean agents. No state leakage. Alert ownership and outage recovery logged. |
| EN-C | S06 | F08, F10, F28.1 | Backend and database leads | Apply server version tokens, idempotency scope, immutable command fingerprints and coordinated event writes to existing and new paths. Retest release from every alias. | Same command replays without side effects. 409 for changed payload or conflict, 412 stale revision. |
| EN-D | S07–09 | F12–16, N04–05 | Field, AI and QA leads | Validate a physical device, offline encryption and retry, capture uncertainty, supported models and error limits on independent sites. Measure queue age and abstentions. | U04–06 and crew demonstration. No unsupported observation clears quality. |
| EN-E | S11–12 | F21–23, F28.4, N06 | Finance, operations and QA | Keep sandbox dispatch isolated. Use authenticated synthetic partner events, controlled response loss, pending inquiries and reversal. Restore an authorised test copy and reconcile before reopening. | U08 and U12 with before/after digest and outstanding instruction counts. |
| EN-F | S16 | N01–07, U01–13 | Independent QA and owners | Qualify staging using named volumes, devices and separate users. Test rollback, disclosure, load, browser usability, queue failure and monitoring. Reconcile results to individual F IDs. | No unresolved critical issue and signed decision per applicable release scope. U14 remains separately gated. |

## S01 · Startup and QA identity

**Prior work** — None. **Exit check** — The eight S1 steps below are the complete Sprint 1 scope. A colleague must reach the right test project from a clean checkout.

### M01 · Sign-in and delegated access

**Responsible reviewer** — Platform owner. **Candidate integration points** — `backend/Identity.cs` · `backend/Permissions.cs` · `backend/Program.cs` · `backend/Reports.cs` · `frontend/index.html` · `frontend/src/page.ts` · `frontend/src/pages/LoginPage.js` · `frontend/src/pages/ProfilePage.js` · `frontend/src/pages/UserManagementPage.js` · `start-api.ps1`

**Reuse decision.** backend/Identity.cs · IdentityService and AuthController, Program.cs token validation, frontend/src/services/authService.js. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /login, /workspaces and /admin/access. Show setup status, sign-in, context switch and delegation history. |
| API operations | GET /bootstrap, POST /sessions, POST /sessions/refresh, DELETE /sessions/current, POST /grants/{id}/revoke. |
| Logical records | User, Membership, Delegation and Session. Bind each grant to the effective party and permitted actions. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-01-1 · [F01.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f01-1) | P0 | Load safe public defaults before route initialization. Show a reference-only error for bad required settings. Keep local role shortcuts optional. | Safe public startup contract, no database requirement for rendering login. | A fresh checkout reaches login without copying an ignored private file. |

**Test** — T01 with U01. Sign in from a clean checkout. Revoke an inspector while a review is open. The next signature must fail and the original decisions must remain. Only this sprint’s linked rules are in scope for a split module.
## Sprint 1 execution tickets

**Objective.** An independent operator installs the tracked revision on a clean machine, reaches login without an ignored file, enters an authorised QA workspace and opens the intended project. SRS p. 47 identifies F01.1 and N01 as the first issue. DEV-01-1 is the parent. S1-01 through S1-08 decompose the work. Partial F01.2 and F01.3 smoke checks do not close their S02 tickets. The environment check does not authorise any part of a historical import.


| Order | Ticket | Lead | Depends on | Person-days |
| --- | --- | --- | --- | --- |
| S1-01 | Reproduce and freeze the failure | QA lead | None | 1–1.5 |
| S1-02 | Define the public configuration contract | Platform owner and API lead | 01 | 1–2 |
| S1-03 | Make normal login independent of demo data | Angular lead | 02 | 1.5–2.5 |
| S1-04 | Make installation and launch repeatable | Build engineer | 02 | 1.5–2.5 |
| S1-05 | Prepare a guarded synthetic QA baseline | SQL and QA leads | 02 and 04 | 2–3 |
| S1-06 | Prove the real session lifecycle | Identity lead | 03 and 05 | 2–3 |
| S1-07 | Automate clean and negative startup paths | QA automation | 03, 04 and 06 | 1.5–2.5 |
| S1-08 | Independent handoff and sign-off | Independent tester and platform owner | 07 | 1–1.5 |

### S1-01 · Reproduce and freeze the failure

**Trace** — F01.1, N01. **Lead** — QA lead. **Predecessors** — None.

**Inspect or change** — frontend/index.html:30, frontend/src/pages/LoginPage.js:9–55, .gitignore:13, start-api.ps1:8–14.

Create a tracked-files-only test workspace and production-build Playwright smoke case. Route /login to index.html and serve only actual built assets. Preserve a redacted failing result before changing startup.

**Acceptance** — With reference/ and frontend/public/local.js absent, record build ID, console outcome, visible email field count and network status. Never record credentials.

### S1-02 · Define the public configuration contract

**Trace** — F01.1, N01, N07. **Lead** — Platform owner and API lead. **Predecessors** — 01.

**Inspect or change** — backend/Program.cs, backend/Identity.cs:91–100, proxy.json, LOCAL_SETUP.md.

Specify safe same-origin API defaults, an approved environment label and optional public flags. Use existing health and deployment configuration when sufficient. If bootstrap metadata is needed, return a whitelisted public projection only. Document required server settings and safe diagnostics.

**Acceptance** — A missing optional file is harmless. Required setup failure produces a stable support reference. No keys, credentials, internal connection details or fixture values are returned.

### S1-03 · Make normal login independent of demo data

**Trace** — F01.1, N01. **Lead** — Angular lead. **Predecessors** — 02.

**Inspect or change** — frontend/index.html:30, frontend/src/main.ts, frontend/src/routes.ts, frontend/src/pages/LoginPage.js:9–55, frontend/src/page.ts.

Remove eager demo-global access from page registration. Resolve public settings before normal routing. Keep a normal manual login and explicitly opt-in synthetic demo shortcuts on a separate test profile. Add a pre-routing error view and retry.

**Acceptance** — Clean production assets render an enabled login form without local.js. Invalid required configuration shows “Setup is incomplete. Contact the administrator with this reference.” with a code, no blank page and no redirect loop.

### S1-04 · Make installation and launch repeatable

**Trace** — F01.1, N01. **Lead** — Build engineer. **Predecessors** — 02.

**Inspect or change** — start-local.ps1, start-api.ps1:8–14, package.json, package-lock.json, dotnet-tools.json, ai-service/requirements.txt, LOCAL_SETUP.md.

Document and automate dependency and EF tool setup from version control. Declare the frontend test runner. Remove normal launch and smoke-test reads of ignored reference source. Check listener ownership, version and selected environment. Preserve existing dev profile.

**Acceptance** — A second operator installs prerequisites using documented versions and runs builds and tests without copying a private file. An unexpected running service or environment mismatch blocks the test with a diagnostic.

### S1-05 · Prepare a guarded synthetic QA baseline

**Trace** — F01.1, F28.3 environment only, N01. **Lead** — SQL and QA leads. **Predecessors** — 02 and 04.

**Inspect or change** — backend/Bootstrap.cs, backend/ProjectSeed.cs, backend/IntelligenceSeed.cs, migrate.ps1, SSMS-Verify.sql, qa-client.mjs, sql-browser.mjs.

Use an expressly authorised isolated SQL Server 2022 QA target and verify identity before any future test writes. Apply existing migrations only to that approved target if required. Provision two distinct vendor users, independent reviewer and a named visible test project using existing domain paths. Version the fixture manifest and private test identity injection. Fail closed on primary, unknown environment or stale media pairing.

**Acceptance** — Two QA initialisations converge on the same references without duplicate rows. Record the four migration IDs, fixture ID and counts. No migration of source data or copying existing QA to primary. New release types such as permits remain out of scope here.

### S1-06 · Prove the real session lifecycle

**Trace** — F01.2 foundation, F01.3 smoke, U01 subset. **Lead** — Identity lead. **Predecessors** — 03 and 05.

**Inspect or change** — frontend/src/services/authService.js:44–70, frontend/src/services/api.js:6–29, frontend/src/auth/AuthProvider.js, backend/Identity.cs:107–167, backend/Program.cs:34–81.

Reuse login, refresh, logout and active-user lookup. Verify sign-out invalidates server session authority as well as the refresh token. Bind issued access to revocable session state if the test shows a gap. Test the disabled-user path and preserve generic denial responses.

**Acceptance** — Two vendor sessions and an independent reviewer can sign in separately. Refresh rotates once, logout or disable ends protected access, and project data comes from the labelled QA database. Privileged MFA, full delegation and exhaustive cross-party tests remain in S02.

### S1-07 · Automate clean and negative startup paths

**Trace** — F01.1, F01.2 subset, N01, N02 baseline. **Lead** — QA automation. **Predecessors** — 03, 04 and 06.

**Inspect or change** — package.json, angular.json, frontend/src/auth/auth.test.ts, frontend/src/auth/auth.test.js, sql-browser.mjs, qa-client.mjs.

Add a tracked smoke suite for absent demo file, approved defaults, invalid setup, service unavailability, retry, role entry, refresh, logout and expected project. Collect current 34-route width measurements as a baseline for S02. Keep business writes disabled outside approved QA.

**Acceptance** — Repeat in a fresh workspace with no developer-specific files. Assert the visible DOM, response contract, role-specific destination, expected record and unchanged protected state after refusal. Rerun frontend and Python suites and both builds.

### S1-08 · Independent handoff and sign-off

**Trace** — F01.1, N01, U01 partial. **Lead** — Independent tester and platform owner. **Predecessors** — 07.

**Inspect or change** — LOCAL_SETUP.md, test evidence and release checklist.

Run the instructions on an independent machine or clean agent. Save revision, tool versions, environment and fixture IDs, redacted install output, screenshots, API references, outcomes and reviewer. Record outstanding U01 scope separately.

**Acceptance** — Approve F01.1 and N01 only on demonstrated expected and negative behaviour. A successful build alone is insufficient. Unresolved setup failure blocks Sprint 1 exit.

### QA runbook for Sprint 1

1. Use a clean checkout on a separate agent with no ignored reference project, copied demo credentials or local.js. Record SHA, runtime versions, package lock, migrations and the authorised QA identity. The current development launcher assumes local tool folders. Document installation steps and reject an existing listener that reports the wrong build or environment.
2. From the repository root verify `npm.cmd ci` and `npm.cmd run build` with the declared dependencies. Restore backend dependencies and the EF tool. Build Release, inspect model drift, run the pinned frontend tests and run the Python suite from ai-service. Add a tracked clean-install smoke entry point. These are target steps. The present verification used installed dependencies.
3. Test normal defaults and an explicit valid public override in isolated contexts. For each, confirm a visible enabled email control, manual sign-in and a project loaded from SQL via the actual API. Inspect compiled assets and logs for fixture leakage without recording values.
4. Test invalid required configuration and backend outage independently. Before routing show a safe setup reference for invalid settings. For a transient outage show retry. Neither may yield a blank document, a false success or demo data. Prove recovery without editing the application.
5. Check refresh, sign-out and disable using controlled test identities only. Assert protected access ends and any denied request leaves the protected business object unchanged. Verify no fixture provisioning occurs against a non-QA target.
6. Attach environment, fixture manifest, screenshots, console summary, status and correlation references, sanitised SQL counts, regression results, owner and reviewer. Replay from a second clean workspace. Sign off only the checked behaviour.

**Planning range.** 11.5–18.5 person-days across engineering, database and independent QA work. The range is the sum of the eight tickets, excluding access and infrastructure lead time. S1-03 and S1-04 can proceed concurrently once S1-02 is agreed. Do not close the sprint on build success alone.

## S02 · Access, mobile and audit foundation

**Prior work** — S01. **Exit check** — U01 including revoked signatures, MFA and independent roles. Recheck N02 and N03 on the shell. Establish an atomic audit pattern for later changes.

### M01 · Sign-in and delegated access

**Responsible reviewer** — Platform owner. **Candidate integration points** — `backend/Identity.cs` · `backend/Permissions.cs` · `backend/Program.cs` · `backend/Reports.cs` · `frontend/index.html` · `frontend/src/page.ts` · `frontend/src/pages/LoginPage.js` · `frontend/src/pages/ProfilePage.js` · `frontend/src/pages/UserManagementPage.js` · `start-api.ps1`

**Reuse decision.** backend/Identity.cs · IdentityService and AuthController, Program.cs token validation, frontend/src/services/authService.js. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /login, /workspaces and /admin/access. Show setup status, sign-in, context switch and delegation history. |
| API operations | GET /bootstrap, POST /sessions, POST /sessions/refresh, DELETE /sessions/current, POST /grants/{id}/revoke. |
| Logical records | User, Membership, Delegation and Session. Bind each grant to the effective party and permitted actions. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-01-2 · [F01.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f01-2) | P0 | Check active sessions after logout as well as disabled users. Require step-up verification on privileged actions and verify session rotation and invalidation. | Public configuration and a verified QA target. Grant-dependent actions require verified parties. | A signed-out or disabled user cannot continue a session. |
| DEV-01-3 · [F01.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f01-3) | P0 | Resolve party, record, time and delegated action at read and mutation. Test response metadata and private downloads as well as record bodies. | Public configuration and a verified QA target. Grant-dependent actions require verified parties. | A guessed foreign record reveals no content or private metadata. |
| DEV-01-4 · [F01.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f01-4) | P0 | End active grants at effective time and reassign unfinished reviews once. Bind old signatures to their original grant. | Public configuration and a verified QA target. Grant-dependent actions require verified parties. | An open review cannot be signed after revocation. History retains its original signer. |

**Test** — T01 with U01. Sign in from a clean checkout. Revoke an inspector while a review is open. The next signature must fail and the original decisions must remain. Only this sprint’s linked rules are in scope for a split module.

### M02 · Organisation and vendor register

**Responsible reviewer** — Contract manager. **Candidate integration points** — `backend/Assignments.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `backend/Vendors.cs` · `frontend/src/pages/UserManagementPage.js` · `frontend/src/pages/VendorDetailPage.js` · `frontend/src/pages/VendorsPage.js`

**Reuse decision.** backend/Vendors.cs · Apply and status, backend/Assignments.cs · create guard. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /organisations, /vendors/{id} and /subcontracts. Show qualification, members, scopes, expiry and pending approvals. |
| API operations | POST /parties, POST /parties/{id}/invites, POST /subcontracts, POST /subcontracts/{id}/decision, POST /parties/{id}/suspend. |
| Logical records | Party, Qualification, Membership and Subcontract. Enforce a unique issuer and registered party reference. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-02-1 · [F02.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f02-1) | P0 | Resolve issuer and registration number before creation. Send possible duplicates to confidential review and expire qualifications automatically. | F01 scoped access. Parent limit checks also need signed orders from F06 before final acceptance. | A duplicate resolves to review of the existing party without merging private data. |
| DEV-02-2 · [F02.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f02-2) | P0 | Issue scoped one-use invitations with representative proof. Gate vendor order acceptance on that proof. | F01 scoped access. Parent limit checks also need signed orders from F06 before final acceptance. | An unverified invite cannot activate an order. |
| DEV-02-3 · [F02.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f02-3) | P0 | Compare the proposed specialist’s work types, quantity and time against the signed parent lines. Keep violations blocked. | F01 scoped access. Parent limit checks also need signed orders from F06 before final acceptance. | A subcontract outside its parent scope remains blocked. |
| DEV-02-4 · [F02.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f02-4) | P0 | Retain active-vendor checks. Suspend all new commitments and create one continuity disposition per open obligation. | F01 scoped access. Parent limit checks also need signed orders from F06 before final acceptance. | Current work remains traceable and no new booking can be issued. |

**Test** — T02 with U01. A prime assigns part of a package to a specialist. An unauthorised subcontract stays pending and the specialist cannot open unrelated orders. Only this sprint’s linked rules are in scope for a split module.

### M28 · Audit, data migration and recovery

**Responsible reviewer** — Data owner. **Candidate integration points** — `backend/Audit.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `frontend/src/pages/AuditTrailPage.js` · `frontend/src/pages/ReportsPage.js` · `restart-check.py` · `transfer.py`

**Reuse decision.** backend/Audit.cs · AuditService.Record, Portfolio.cs · Save, transfer.py, restart-check.py. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /audit, /admin/imports and /admin/recovery. Show environment, source checksum, exceptions, reconciliation and release authority. |
| API operations | GET /audit-events, POST /import-runs/validate, GET /import-runs/{id}/differences, POST /recovery-checks, GET /recovery-checks/{id}. |
| Logical records | AuditEvent, RetentionHold, ImportBatch, IdentityMap, ImportException and RecoveryCheck. Administrative checks cannot directly erase evidence. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-28-1 · [F28.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f28-1) | P0 | Bind before and after versions, party, grant and correlation to each write. Commit a consistent audit entry and outgoing event with the transition. | F01 identity and scoped event attribution | The reviewer can reconstruct a release after staff or version changes. |
| DEV-28-2 · [F28.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f28-2) | P0 | Restrict audit reads and exports by grant. Add retention and dispute holds, independent chain checks and prohibited rewrite tests. | F28.1, retention schedule and hold owner | An ordinary administrator cannot rewrite an accepted decision. |

**Test** — T28 with U12, U14. Restore an authorised test snapshot. Retrieve both photo versions, reconstruct the decision log and reconcile the outstanding balance without issuing another release. Only this sprint’s linked rules are in scope for a split module.

## S03 · Test consistency and document accuracy

**Prior work** — S01 S02. **Exit check** — Rebuild isolated fixtures repeatably and prove zero agenda candidates. Test a real, approved document with page-level provenance. Freeze version rules before orders.

### M05 · Agreements and document extraction

**Responsible reviewer** — Contract officer. **Candidate integration points** — `ai-service/app/api/intelligence.py` · `ai-service/app/services/contract_document_extractor.py` · `backend/Agreements.cs` · `backend/Contracts.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/intelligence/IntelligenceSuitePage.js`

**Reuse decision.** backend/Agreements.cs · Version, backend/Contracts.cs · Upload, ai-service/app/services/contract_document_extractor.py. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /agreements/{id}, /documents/review. Show original page, highlighted passage, candidate value, unit, confidence and reviewer decision. |
| API operations | POST /documents, POST /documents/{id}/extract, GET /extractions/{id}, POST /clauses/{id}/review, POST /agreements/{id}/publish. |
| Logical records | DocumentVersion, ExtractionJob, ClauseCandidate, ClauseDecision and AgreementVersion. Reference the exact file digest. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-05-1 · [F05.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f05-1) | P0 | Anchor agreement and drawing revisions to private digest-verified originals. Enforce effective dates and append-only publication. | Approved document samples and F02 party authority for extraction. Link F04 award before order issue in S05. | An updated drawing receives its own digest and effective date. |
| DEV-05-2 · [F05.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f05-2) | P0 | Reject or abstain before creating any clause on unsupported content. Remove fallback construction terms and show a safe review reason. | Approved document samples and F02 party authority for extraction. Link F04 award before order issue in S05. | The audit’s meeting agenda yields zero proposed or active construction rules. |
| DEV-05-3 · [F05.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f05-3) | P0 | Persist source page, exact span, measurement unit and uncertainty with each candidate. Preserve null values and flag conflicting clauses. | Approved document samples and F02 party authority for extraction. Link F04 award before order issue in S05. | Each accepted term opens its source page. Unknown depth stays empty. |
| DEV-05-4 · [F05.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f05-4) | P0 | Require authorised confirmation and mark affected live orders, tests and unsent releases for impact review. | Approved document samples and F02 party authority for extraction. Link F04 award before order issue in S05. | A revised test rule triggers review of open work and unsent payments. |

**Test** — T05 with U02. Process the unrelated agenda and an authentic agreement. The first produces no active clauses. The second supplies reviewable source references. Only this sprint’s linked rules are in scope for a split module.

## S04 · Funding, PIN discovery and GIS

**Prior work** — S02 S03. **Exit check** — Two authorities can share the corridor without leaking rates. Prove concurrency on budget and revision control on notices and geometry.

### M03 · Project, budget and package register

**Responsible reviewer** — Project sponsor. **Candidate integration points** — `backend/Finance.cs` · `backend/Milestones.cs` · `backend/Portfolio.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/ProjectDetailPage.js` · `frontend/src/pages/ProjectsPage.js`

**Reuse decision.** backend/Portfolio.cs · Operations.Manages, project status and manager assignment, Milestones.cs. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /projects, /projects/{id}/packages and /budgets. Show funding, timeline, revision history and separate package totals. |
| API operations | POST /projects, POST /projects/{id}/packages, POST /budgets/{id}/changes, GET /projects/{id}/totals, POST /projects/{id}/archive. |
| Logical records | Project, Package, FundingRevision, BudgetPosting and Milestone. Keep commitments and actual payments in distinct categories. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-03-1 · [F03.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-1) | P0 | Check current manager assignment, funding and sanction before activation. Preserve existing project editing and status rules. | M02 | Missing sanction details prevent funded status. |
| DEV-03-2 · [F03.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-2) | P0 | Add package authority, programme bounds and owner links to milestones. Expose dates through a shared view stripped of rates. | M02 | A planner sees shared activity dates but no other party’s rates. |
| DEV-03-3 · [F03.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-3) | P0 | Lock the sanctioned balance while recalculating commitments. Verify two simultaneous proposals cannot overcommit a budget. | M02 | Two simultaneous orders cannot both consume the same remaining budget. |
| DEV-03-4 · [F03.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-4) | P0 | Introduce an archive guard over open orders and transfer documents with responsible-party links. Preserve status history. | M02 | An unresolved order links directly to the party responsible for closure. |

**Test** — T03 with U02. Create two packages under different authorities on one corridor. Each party sees the shared dates and only its own commercial terms. Only this sprint’s linked rules are in scope for a split module.

### M04 · PIN-based tender discovery and award

**Responsible reviewer** — Tender officer. **Candidate integration points** — No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs.

**Reuse decision.** No tender service. Project postal codes are adjacent data only.. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /tenders, /tenders/{id}/revisions and /awards. Show map, watchlist, issuer, status, closing date and last source check. |
| API operations | GET /tenders?pin=400001, POST /tenders, POST /tenders/{id}/revisions, POST /tenders/{id}/watch, POST /awards. |
| Logical records | Tender, TenderPIN, NoticeRevision, Subscription and Award. Enforce unique issuer, tender reference and revision. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-04-1 · [F04.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f04-1) | P0 | Register official revisions with verification timestamp, unique issuer reference and a many-to-many PIN index. Deduplicate search results. | M02, M03 | One notice covering two PINs is returned once per search. |
| DEV-04-2 · [F04.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f04-2) | P0 | Add authorised filters and freshness policy. Simulate an outage and retain the last verified timestamp on screen. | M02, M03 | A feed outage leaves a visible last-check timestamp. |
| DEV-04-3 · [F04.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f04-3) | P0 | Link immutable revisions, subscribers and bid references. Send one deadline-change event without copying sealed bid content. | M02, M03 | A subscriber receives one alert for a changed deadline. |
| DEV-04-4 · [F04.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f04-4) | P0 | Verify amount, signed scope, recipient and current revision before issuing any new order. Block withdrawn revisions. | M02, M03 | Neither a watchlist nor a cancelled notice can authorise work. |

**Test** — T04 with U02. An amended deadline replaces the visible date. The prior notice remains traceable and a cancelled version cannot be converted to an order. Only this sprint’s linked rules are in scope for a split module.

### M07 · GIS work areas and geofences

**Responsible reviewer** — Spatial planner. **Candidate integration points** — `backend/Assignments.cs` · `backend/Zones.cs` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkZonesPage.js`

**Reuse decision.** backend/Zones.cs · Apply, backend/Evidence.cs · EvidenceImages.Coordinates, WorkZoneMap.js. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /map, /zones/{id}/edit and /segments. Display active geometry, shared access, buffers and revision differences. |
| API operations | POST /zones, POST /zones/{id}/versions, POST /zones/{id}/validate, POST /zones/{id}/approve, GET /zones/{id}/impacts. |
| Logical records | Zone, BoundaryVersion, Segment and AccessArea. Store current approved limits separately from drafts with a spatial lookup. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-07-1 · [F07.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f07-1) | P0 | Retain coordinate checks. Validate WGS 84 polygon integrity, metric buffers, increasing chainage and corridor containment. | M03 | An invalid polygon or reversed extent cannot be approved. |
| DEV-07-2 · [F07.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f07-2) | P0 | Model shared-access and junction footprints across authorities. Render overlap outside the centreline. | M03 | The review shows conflicts beyond the centreline. |
| DEV-07-3 · [F07.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f07-3) | P0 | Require a signed choice of whole-zone or separated segments. Reject postal exclusivity without approved geometry. | M03 | A full-PIN reservation without approved limits is rejected. |
| DEV-07-4 · [F07.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f07-4) | P0 | Store and compare boundary revisions. Queue revalidation of dependent bookings and retain original transfer maps. | M03 | Past handovers still open their original maps. |

**Test** — T07 with U03. Two packages in different PINs share a junction. The planner sees the conflict. Two independent streets in one PIN can proceed in segment mode. Only this sprint’s linked rules are in scope for a split module.

## S05 · Orders, permissions and spatial locking

**Prior work** — S03 S04. **Exit check** — U02 and spatial part of U03. Recheck subcontract limits against issued orders. Race two bookings for the same junction across PINs.

### M06 · Work orders, BOQ and quality plan

**Responsible reviewer** — Authorised engineer. **Candidate integration points** — `backend/Agreements.cs` · `backend/Assignments.cs` · `backend/Milestones.cs` · `backend/Quality.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js`

**Reuse decision.** backend/Assignments.cs · vendor and linkage checks, Milestones.cs, Quality.cs. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /orders/{id}, /boq and /quality-plans. Edit lines, hold points, evidence templates, signers and pricing methods. |
| API operations | POST /orders, POST /orders/{id}/lines, POST /quality-plans, POST /orders/{id}/issue, POST /orders/{id}/acknowledge. |
| Logical records | WorkOrder, BOQLine, QualityPlanVersion, Stage, HoldPoint, Milestone and Acknowledgement. Orders pin the approved plan version. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-06-1 · [F06.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f06-1) | P0 | Bind assignment to the approved award, ordered scope, map revision, terms, contractor eligibility and dates. Refuse excess scope. | M03, M05, M07 | A scope beyond the award cannot be issued. |
| DEV-06-2 · [F06.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f06-2) | P0 | Validate rate basis, unit dimension and limits on BOQ entry and subsequent claims. Reject incompatible units. | M03, M05, M07 | A measured item cannot switch from metres to square metres in a claim. |
| DEV-06-3 · [F06.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f06-3) | P0 | Pin templates and mandatory signed test definitions to ordered stages. Block concealment and readiness until the witness point clears. | M03, M05, M07 | A stage with missing mandatory tests cannot become ready. |
| DEV-06-4 · [F06.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f06-4) | P0 | Persist acknowledgement or clarification for the issued revision. Material changes require fresh acceptance. | M03, M05, M07 | A later material change requires fresh acknowledgement. |

**Test** — T06 with U02. An order lacking the required density test definition cannot start. Publishing an approved plan creates a traceable milestone and resubmission path. Only this sprint’s linked rules are in scope for a split module.

### M08 · Spatial locks and conflict resolution

**Responsible reviewer** — Project manager. **Candidate integration points** — `backend/Assignments.cs` · `backend/Dependencies.cs` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` · `frontend/src/pages/WorkZonesPage.js`

**Reuse decision.** backend/Dependencies.cs · SchedulingService.Evaluate, backend/Assignments.cs · creation transaction. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /reservations/calendar and /conflicts/{id}. Show footprint, active hours, priority reason and eligible alternatives. |
| API operations | POST /reservations/check, POST /reservations, POST /reservations/{id}/reschedule, POST /reservations/{id}/release. |
| Logical records | Reservation, Occupancy, Conflict and Resolution. Serialize conflicts over intersecting work areas, including cross-PIN geometry. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-08-1 · [F08.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f08-1) | P0 | Use buffered physical intersection across PINs, half-open windows, actual overrun and explicit compatibility under current policy. | M06, M07 | Independent streets can proceed when policy and access allow. |
| DEV-08-2 · [F08.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f08-2) | P0 | Lock the shared conflict domain in stable order and re-read reservations before insert. Return a scoped 409 refusal to the loser. | M06, M07 | Two competing requests produce one winner and one clear refusal. |
| DEV-08-3 · [F08.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f08-3) | P0 | Add proposed replacement with authorised split or later slot. Commit only after conflict recheck and preserve prior slot on failure. | M06, M07 | The previous slot is retained if its replacement fails. |
| DEV-08-4 · [F08.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f08-4) | P0 | Carry physical occupancy past window expiry until documented completion or authorised transfer, including nonexclusive schedules. | M06, M07 | Calendar expiry alone never makes the area free. |

**Test** — T08 with U03. Two planners request the same zone simultaneously. Only one booking succeeds. A retry cannot create a duplicate or displace the winner. Only this sprint’s linked rules are in scope for a split module.

### M09 · Permissions and site access

**Responsible reviewer** — Permit coordinator. **Candidate integration points** — No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs.

**Reuse decision.** No permit service. Worker access checks apply to people.. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /permits, /permits/{id}/renew and /emergency-access. Show issuing body, covered map, restrictions, expiry and renewal queue. |
| API operations | POST /permits, POST /permits/{id}/verify, POST /permits/{id}/revoke, POST /permits/{id}/renew, POST /access-incidents. |
| Logical records | Permit, PermitVersion, PermitScope and EmergencyRecord. Link each start check to the versions actually evaluated. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-09-1 · [F09.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f09-1) | P0 | Version issuer and proof records with validity and permitted extent. Only a verified issue may enable dispatch. | M06, M07 | A pending request does not count as issued permission. |
| DEV-09-2 · [F09.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f09-2) | P0 | Check activity, approved footprint, contractor and working hours during every start transaction. | M06, M07 | A permit valid only for A1 cannot start A2. |
| DEV-09-3 · [F09.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f09-3) | P0 | Invalidate any cached clearance on withdrawal and notify active supervisors, with a recorded decision for ongoing work. | M06, M07 | An open phone session cannot reuse a revoked permit. |
| DEV-09-4 · [F09.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f09-4) | P0 | Record limited emergency authority, reason and expiry without impeding response. Require a new routine-access review. | M06, M07 | Emergency response remains possible outside the app. Routine work needs renewed clearance. |

**Test** — T09 with U03. A renewed permit covers A1 only. A2 remains blocked and the site lead sees which permission must be extended. Only this sprint’s linked rules are in scope for a split module.

## S06 · Scheduling, dispatch and operational holds

**Prior work** — S05. **Exit check** — Finish U03. Exercise stale readiness, a cycle, expired permit, unapproved change and daily correction. Receiver-dependent starts stay blocked until S09.

### M10 · Sequencing and work dispatch

**Responsible reviewer** — Planning lead. **Candidate integration points** — `backend/Assignments.cs` · `backend/Dependencies.cs` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` · `frontend/src/pages/WorkDependenciesPage.js`

**Reuse decision.** backend/Dependencies.cs · SchedulingService, backend/Assignments.cs · status and release. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /schedule, /activities/{id}/dependencies and /my-work. Show planned dates, predecessor status, blockers, ready time and actions. |
| API operations | POST /activities, POST /dependencies, GET /activities/{id}/readiness, POST /activities/{id}/start, POST /activities/{id}/pause. |
| Logical records | Activity, Dependency, ReadinessDecision and WorkInterval. Unique predecessor and successor pairs per extent. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-10-1 · [F10.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f10-1) | P0 | Reject general directed cycles, missing prerequisites and infeasible windows by segment. Evaluate all required predecessors, not a single convenient completed row. | F08 reservations and F09 permits. Fail closed until the F16 receiver decision is available where applicable. | Self-reference, missing edges and cycles are rejected. |
| DEV-10-2 · [F10.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f10-2) | P0 | Enforce one transactional start check across vendor, manager and resume paths. Recheck new holds after readiness was displayed. | F08 reservations and F09 permits. Fail closed until the F16 receiver decision is available where applicable. | An earlier readiness screen cannot bypass a new hold. |
| DEV-10-3 · [F10.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f10-3) | P0 | Return a non-disclosing blocker code, owner, safe action and correlation ID with every refusal. Keep occupancy unchanged. | F08 reservations and F09 permits. Fail closed until the F16 receiver decision is available where applicable. | An affected crew can see what must change without opening private evidence. |
| DEV-10-4 · [F10.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f10-4) | P0 | Invalidate downstream readiness at reopening. Hold unstarted work and route active affected work to site assessment. | F08 reservations and F09 permits. Fail closed until the F16 receiver decision is available where applicable. | Unstarted work freezes. Active work triggers a site-authority assessment. |

**Test** — T10 with U03. Try to start resurfacing before inspection, during rework and after release. Only the eligible segment opens, even through a direct start request. Only this sprint’s linked rules are in scope for a split module.

### M11 · Shift planning and daily progress

**Responsible reviewer** — Site supervisor. **Candidate integration points** — `backend/Assignments.cs` · `backend/CorrectiveActions.cs` · `frontend/src/pages/VendorCorrectiveActionsPage.js` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js`

**Reuse decision.** backend/Assignments.cs and CorrectiveActions.cs supply lists only. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /field/today, /shifts/{id}/log and /shifts/{id}/close. Show offline status, progress, open corrections and handover notes. |
| API operations | POST /shifts, POST /shifts/{id}/entries, POST /shifts/{id}/pause, POST /shifts/{id}/resume, POST /shifts/{id}/confirm. |
| Logical records | Shift, DailyEntry, DelayInterval and SupervisorRevision. Keep reported, measured and certified quantities independent. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-11-1 · [F11.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f11-1) | P0 | Combine assigned work, current permissions, latest drawings and open corrections in the crew’s authorised daily view. | M10 | A worker sees only tasks covered by their assignment. |
| DEV-11-2 · [F11.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f11-2) | P0 | Reject negative or overlapping activity, batch and equipment entries. Exclude superseded versions from totals. | M10 | The daily total excludes superseded entries. |
| DEV-11-3 · [F11.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f11-3) | P0 | Record dated pause and resume events with reasons. Compute idle duration independently of output and claims. | M10 | An idle interval cannot add to completed quantity. |
| DEV-11-4 · [F11.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f11-4) | P0 | Require independent supervisor confirmation for the current daily version. Corrections reopen review. | M10 | A changed quantity reopens confirmation and leaves earlier values visible. |

**Test** — T11 with U04. Complete one daily report on a phone with an interruption, idle hire and a revised quantity. All actions remain reachable without page overflow. Only this sprint’s linked rules are in scope for a split module.

### M24 · Changes, delays and claim decisions

**Responsible reviewer** — Contract manager. **Candidate integration points** — `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js`

**Reuse decision.** No commercial variation service. Inspection escalation in Reviews.cs is separate.. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /changes, /claims/{id}, /delays and /disputes. Compare original scope, proposed map, dated notices and adjudicated values. |
| API operations | POST /changes, POST /changes/{id}/decision, POST /delays, POST /disputes, POST /disputes/{id}/resolve. |
| Logical records | Variation, ScopeDelta, DelayNotice, Dispute, Determination and Adjustment. Attach approved deltas to the new baseline only once. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-24-2 · [F24.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f24-2) | P0 | Bind signed scope delta to the new baseline and recheck affected drawings, permits, spatial slots and graph before execution. | F06 current order, F07 map, F09 permits, F10 dispatch. Extend in S14 with full change case. | Changed work remains blocked until affected permissions are valid. |

**Test** — T24 with U10. A detour adds 12 m. Hold the excess until a signed variation is linked. Reject a second claim for the same length under the previous revision. Only this sprint’s linked rules are in scope for a split module.

## S07 · Capture and offline evidence

**Prior work** — S06. **Exit check** — U04 on a supported phone with a restart and two sync attempts. Retrieve original and replacement by revision. Verify N05.

### M12 · Geofenced photographic proof

**Responsible reviewer** — Field lead. **Candidate integration points** — `backend/Evidence.cs` · `frontend/src/components/evidence/EvidenceUploadPanel.js` · `frontend/src/pages/EvidencePage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` · `frontend/src/utils/imageAuthenticity.js`

**Reuse decision.** backend/Evidence.cs · EvidenceImages.Coordinates and Detect, frontend/src/components/evidence/EvidenceUploadPanel.js. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /capture/{stageId}, /capture/review and /capture/receipt. Use live camera, view prompts, position status and a recapture action. |
| API operations | POST /capture-tasks, POST /captures, POST /captures/{id}/complete, GET /captures/{id}/receipt. |
| Logical records | CaptureTask, OriginalObject, SensorManifest and LocationAssessment. Link the shot list to the quality plan and map version. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-12-1 · [F12.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f12-1) | P0 | Create guided live views with import provenance. Ordinary gallery uploads remain supplementary. | M10, M11 | An ordinary gallery upload cannot satisfy a mandatory live view. |
| DEV-12-2 · [F12.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f12-2) | P0 | Preserve fix age, accuracy, orientation and unsupported sensors per shot. Hold uncertain boundaries and stale fixes. | M10, M11 | A stale fix or uncertainty crossing the boundary cannot auto-pass. |
| DEV-12-3 · [F12.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f12-3) | P0 | Bind one-time task challenges to actor, assignment, device evidence and SHA-256 digest. Store a distinct server receipt. | M10, M11 | A challenge issued to another order cannot validate this shot. |
| DEV-12-4 · [F12.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f12-4) | P0 | Check approved segment, applicable time window and challenge validity. Route disputed locations for review with original retained. | M10, M11 | A disputed location goes to review with the original retained. |

**Test** — T12 with U04. Record a genuine on-site capture and an uncertain fix near the boundary. Show the reason for each outcome. Metadata alone cannot certify location. Only this sprint’s linked rules are in scope for a split module.

### M13 · Offline queue and evidence register

**Responsible reviewer** — Evidence custodian. **Candidate integration points** — `backend/Evidence.cs` · `backend/Quality.cs` · `frontend/src/pages/EvidencePage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js`

**Reuse decision.** backend/Evidence.cs · downloads and integrity, Quality.cs assessment revisions. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /field/outbox, /evidence/{id}/history and /evidence/compare. Show local, uploading, received, flagged and superseded records. |
| API operations | POST /submissions, POST /submissions/{id}/finalise, GET /submissions/{id}/history, GET /evidence/{id}/original. |
| Logical records | Submission, EvidenceRevision, FileLink, SyncAttempt and DuplicateReview. Unique submission key per party and task. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-13-1 · [F13.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f13-1) | P0 | Persist encrypted issued-task drafts, ordered media and resumable upload progress through 24 hours offline and restart. | M12 | A disconnected shift retains its full capture sequence. |
| DEV-13-2 · [F13.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f13-2) | P0 | Recheck permit history, assignment, digest and version at sync. Keep one scoped receipt with separate attempt records. | M12 | Repeated delivery returns one receipt and distinct attempt logs. |
| DEV-13-3 · [F13.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f13-3) | P0 | Retain immutable private originals for every revision. Verify byte-identical retrieval after restart and denial after revocation. | M12 | An authorised reviewer retrieves identical original bytes after restart. |
| DEV-13-4 · [F13.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f13-4) | P0 | Reuse duplicate signals. Link replacement to superseded evidence and reject outdated decisions with 412. | M12 | Suspected reuse is flagged for review. An older approval request fails. |

**Test** — T13 with U04. Reconnect after a phone restart, submit twice and replace a photo. Retrieve the original and revision separately with only one active submission. Only this sprint’s linked rules are in scope for a split module.

## S08 · Vision and human inspection

**Prior work** — S03 S07. **Exit check** — U05. Test exact thresholds, no result, failed lot, stale revision, correction, retest, appeal and independence.

### M14 · Computer vision quality audit

**Responsible reviewer** — Quality lead. **Candidate integration points** — `ai-service/app/services/detection_service.py` · `ai-service/app/services/inference_pipeline.py` · `backend/Milestones.cs` · `backend/Quality.cs` · `backend/Reviews.cs` · `backend/Vision.cs` · `frontend/src/pages/EvidencePage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/QualityInspectionPage.js`

**Reuse decision.** backend/Vision.cs · named HTTP client, backend/Quality.cs · assessment rules, ai-service/app/services/inference_pipeline.py. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /quality/jobs and /quality/{id}/findings. Display original, overlay, missing views, criterion results, score, uncertainty and version. |
| API operations | POST /quality-jobs, GET /quality-jobs/{id}, POST /quality-jobs/{id}/retry. Internal worker operation POST /vision/evaluate. |
| Logical records | QualityJob, ModelRelease, CriterionResult and VisualAssessment. Unique active evaluation per input and policy version. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-14-1 · [F14.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f14-1) | P0 | Queue one job per finalised revision and policy. Store immutable provenance. Reject late output as authority for the next revision. | M05, M06, M13 | A job on an obsolete revision cannot verify the new one. |
| DEV-14-2 · [F14.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f14-2) | P0 | Bind usability checks, relevant work mask and visible detections to the exact image or missing required view. | M05, M06, M13 | Every failed observable criterion identifies the relevant image or missing view. |
| DEV-14-3 · [F14.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f14-3) | P0 | Enforce supported calibration and abstention. Keep physical quality decisions independent of image cues. | M05, M06, M13 | Unsupported depth or missing evidence gives an explicit indeterminate result. |
| DEV-14-4 · [F14.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f14-4) | P0 | Evaluate the raw visual rubric before rounding. Check every mandatory view, test and independent signature separately. | M05, M06, M13 | 84.99 fails. A score of 85 can proceed only with the other gates satisfied. |

**Test** — T14 with U05. Exercise 84.99, 85.00, a model outage and a high score with a failed test. Only a complete and independently accepted packet may verify. Only this sprint’s linked rules are in scope for a split module.

### M15 · Inspection, laboratory results and defects

**Responsible reviewer** — Authorised engineer. **Candidate integration points** — `backend/CorrectiveActions.cs` · `backend/DefectService.cs` · `backend/Defects.cs` · `backend/IntelligenceOrchestration.cs` · `backend/Measurements.cs` · `backend/Quality.cs` · `backend/Reviews.cs` · `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/HumanReviewQueuePage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/QualityInspectionPage.js` · `frontend/src/pages/VendorCorrectiveActionsPage.js`

**Reuse decision.** backend/Reviews.cs, Measurements.cs · ReviewOps, CorrectiveActions.cs. IntelligenceOrchestration.cs is registered but callers were not found.. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /inspections, /tests/{id}, /defects/{id} and /appeals. Compare original findings, repeat tests and corrections side by side. |
| API operations | POST /tests, POST /inspections/{id}/decision, POST /defects/{id}/corrections, POST /appeals, POST /appeals/{id}/resolve. |
| Logical records | Sample, LabReportVersion, Inspection, Defect, Correction and Appeal. Link every retest to the same affected layer and sample scope. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-15-1 · [F15.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f15-1) | P0 | Require laboratory signature, lot, unit, method and exact site layer before applying a sample to a stage. | M14 | The wrong sample does not satisfy a mandatory result. |
| DEV-15-2 · [F15.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f15-2) | P0 | Bind decisions to current revision and independent signer. Require return reason, owner, next action and due date. Reject stale signatures. | M14 | A stale signature receives a conflict response. |
| DEV-15-3 · [F15.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f15-3) | P0 | Link signed failing sample, defect, correction, replacement and new retest. Reject a pass derived solely from image score. | M14 | A high visual score cannot cancel a failed critical test. |
| DEV-15-4 · [F15.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f15-4) | P0 | Assign appeals to an independent authorised reviewer and record both opinions and assessment revisions. | M14 | Resolution preserves both opinions and any new assessment version. |

**Test** — T15 with U05. A2 scores 92 but fails the density test. Reject it, record the repair, accept the new passing result and retain both assessments. Only this sprint’s linked rules are in scope for a split module.

## S09 · Receiver handover and queues

**Prior work** — S06 S08. **Exit check** — U06 across both allocation policies. Rerun S06 dispatch after withdrawal. Reconcile scoped operational queues and add finance events as delivered.

### M16 · Segment verification and handover

**Responsible reviewer** — Receiving authority. **Candidate integration points** — `backend/Assignments.cs` · `backend/Milestones.cs` · `backend/Reviews.cs` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js`

**Reuse decision.** backend/Reviews.cs and Assignments.cs implement current release behaviour, Milestones.cs · Evaluate. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /handover/inbox, /handover/{id}/map and /handover/{id}/receipt. Display approved limits, release conditions and responsible parties. |
| API operations | POST /milestones/{id}/verify, POST /handovers, POST /handovers/{id}/decision, POST /handovers/{id}/withdraw. |
| Logical records | Verification, HandoverOffer, ReceiverDecision and ReleaseRecord. Enforce one effective verification per milestone revision. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-16-1 · [F16.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f16-1) | P0 | Commit one immutable verification per current milestone revision. Emit independent dispatch-readiness and finance evaluations exactly once. | F15 current signature, F07 map, F08 occupancy, F09 permits and F10 dispatch guard. | A repeated decision creates no duplicate bill or release. |
| DEV-16-2 · [F16.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f16-2) | P0 | Present an extent-limited receiver packet with approved references and risks. Strip all negotiated rates and restricted originals. | F15 current signature, F07 map, F08 occupancy, F09 permits and F10 dispatch guard. | The receiver cannot open the predecessor’s negotiated rates. |
| DEV-16-3 · [F16.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f16-3) | P0 | Require explicit scoped acknowledgement or a located objection. Open one joint review. Silence is never consent. | F15 current signature, F07 map, F08 occupancy, F09 permits and F10 dispatch guard. | An overdue response never counts as consent. |
| DEV-16-4 · [F16.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f16-4) | P0 | Check predecessor clearance, permit, receiver, split policy and map version at actual start. Notify both teams of any withdrawal. | F15 current signature, F07 map, F08 occupancy, F09 permits and F10 dispatch guard. | Only eligible segments open. Both teams see any withdrawal. |

**Test** — T16 with U06. Vendor 2 accepts A1 and objects to A2. Only A1 opens under segment mode. In whole-zone mode both wait until the entire zone is released. Only this sprint’s linked rules are in scope for a split module.

### M27 · Notifications, analytics and reporting

**Responsible reviewer** — Project controls lead. **Candidate integration points** — `backend/Analytics.cs` · `backend/CorrectiveActions.cs` · `backend/Dashboard.cs` · `backend/Finance.cs` · `backend/Reports.cs` · `backend/Reviews.cs` · `backend/Risk.cs` · `frontend/src/pages/AnalyticsPage.js` · `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/HumanReviewQueuePage.js` · `frontend/src/pages/OverviewPage.js` · `frontend/src/pages/ProjectAnalyticsPage.js` · `frontend/src/pages/ReportsPage.js`

**Reuse decision.** backend/Dashboard.cs, Analytics.cs, Reports.cs, Risk.cs and worker notification records. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /dashboard, /tasks, /alerts and /reports. Filter by PIN, project, vendor, date range, currency, work state and responsible party. |
| API operations | GET /metrics, GET /tasks, POST /alerts/{id}/acknowledge, POST /exports, GET /exports/{id}, GET /exports/{id}/download. |
| Logical records | Task, Notification, DeliveryAttempt, MetricSnapshot and ExportJob. Unique notification per event, recipient and channel. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-27-1 · [F27.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f27-1) | P0 | Unify scoped queue entries with current decision IDs, owners, due times and permitted next actions. | F01 record policies and event producers. Retest later finance and changes feeds when available. | Each row links to the precise current decision and its owner. |
| DEV-27-2 · [F27.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f27-2) | P0 | Use transactional events and one task identity across delivery attempts. Escalate to alternate then owner on approved windows. | F01 record policies and event producers. Retest later finance and changes feeds when available. | Retrying delivery creates no additional open task. |
| DEV-27-3 · [F27.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f27-3) | P0 | Apply scope before aggregation and expose versioned definitions, period and last refresh. Reconcile drill-down under identical filters. | F01 record policies and event producers. Retest later finance and changes feeds when available. | Drill-down totals match the dashboard under identical filters. |

**Test** — T27 with U12. Reconcile counts to a named set of test records. A repeated alert must not create another task. A vendor export must omit other firms’ financial data. Only this sprint’s linked rules are in scope for a split module.

## S10 · Measurement and Angular bills

**Prior work** — S05 S06 S09. **Exit check** — U07 through bill certification. No API fixture may move an invoice between UI stages. Confirm 40 m and INR 76,000.

### M19 · Measurement Book and certification

**Responsible reviewer** — Measuring engineer. **Candidate integration points** — `backend/Measurements.cs` · `backend/Milestones.cs` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/QualityInspectionPage.js`

**Reuse decision.** backend/Measurements.cs and Milestones.cs are adjacent QA and commercial functions only. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /measurements, /measurements/{id}/check and /certificates. Show a dimension sheet, evidence links and previous certified extents. |
| API operations | POST /measurements, POST /measurements/{id}/acknowledge, POST /measurements/{id}/check, POST /measurement-certificates. |
| Logical records | MeasurementLine, Extent, CheckReading, Objection and MeasurementCertificate. Preserve revision-level allocations. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-19-1 · [F19.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f19-1) | P0 | Create Measurement Book lines keyed to drawing, BOQ, extent, approved formula, dimensions and signer. | M06, M16 | Recomputing the signed dimensions reproduces the recorded quantity. |
| DEV-19-2 · [F19.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f19-2) | P0 | Preserve contractor objections and an independently signed check reading, including differences after resolution. | M06, M16 | Differences remain visible even if the parties later agree. |
| DEV-19-3 · [F19.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f19-3) | P0 | Validate eligible stage revision, disjoint intervals and permitted quantity. Hold excess without consuming authorised balance. | M06, M16 | Unauthorised excess is held without consuming unused approved scope. |
| DEV-19-4 · [F19.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f19-4) | P0 | Issue signed versioned measurement certificates with correction deltas and approved export layout. | M06, M16 | A correction creates a traceable delta and retains the original certificate. |

**Test** — T19 with U07. A contractor claims 420 m². Check measurement supports 400 m². Certify only the allowed quantity and leave 20 m² in dispute. Only this sprint’s linked rules are in scope for a split module.

### M20 · Running bills and vendor invoices

**Responsible reviewer** — Commercial lead. **Candidate integration points** — `backend/Agreements.cs` · `backend/Finance.cs` · `backend/PaymentRequests.cs` · `finance-browser-test.mjs` · `frontend/src/pages/MilestonesPage.js`

**Reuse decision.** backend/PaymentRequests.cs · FinanceOps and request processing, Finance.cs · review decisions. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /bills, /bills/{id}/edit, /bills/{id}/review and /bills/{id}/certificate. Include attachments, line decisions and history. |
| API operations | POST /bills, PATCH /bills/{id}, POST /bills/{id}/submit, POST /bills/{id}/return, POST /bills/{id}/certify. |
| Logical records | BillRevision, BillLine, Deduction, BillDecision and PaymentCertificate. Keep measurement certification distinct from financial certification. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-20-1 · [F20.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f20-1) | P0 | Wire existing request and review endpoints into Angular from draft through reasoned return, resubmission and certification. Keep all versions. | M19 | Every transition works through the UI without direct data edits. |
| DEV-20-2 · [F20.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f20-2) | P0 | Derive net new quantity from cumulative acceptance less prior certificates irrespective of receipt. Route negative deltas to adjustment. | M19 | An unpaid older bill cannot make a quantity newly claimable. |
| DEV-20-3 · [F20.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f20-3) | P0 | Apply versioned rates, variations, deductions and rounding per line. Reconcile display, stored lines and financial certificate. | M19 | The displayed net value reconciles to stored lines and the certificate. |
| DEV-20-4 · [F20.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f20-4) | P0 | Use the existing clarification operation. Add invoice-family uniqueness by payer and seller, dispute holds and explicit recertification. | M19 | A returned bill cannot enter approval until resubmitted and certified. |

**Test** — T20 with U07. Submit through Angular, return one line, correct it and certify. A previous 80 m certificate leaves 40 m billable when the accepted total reaches 120 m. Only this sprint’s linked rules are in scope for a split module.

## S11 · Funding, approval and sandbox instructions

**Prior work** — S10. **Exit check** — Finish U07. Verify fresh mandate and payee checks. Start U08 and keep a lost response pending without duplicate sends.

### M21 · Approval and payment eligibility

**Responsible reviewer** — Finance approver. **Candidate integration points** — `backend/Finance.cs` · `backend/Milestones.cs` · `frontend/src/pages/MilestonesPage.js`

**Reuse decision.** backend/Milestones.cs · Evaluate, backend/Finance.cs · Decide and Issue. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /finance/eligibility, /finance/holds and /finance/approvals. Display available balance, beneficiary version, mandate and decision history. |
| API operations | GET /certificates/{id}/eligibility, POST /authorisations, POST /authorisations/{id}/approve, POST /authorisations/{id}/hold. |
| Logical records | EligibilitySnapshot, Hold, Authorisation and ReservationAmount. Bind one active reservation to an approved instalment. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-21-1 · [F21.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f21-1) | P0 | Extend milestone checks to the exact current bill certificate, remaining payable balance, due date, validated payee and funding. | F16 verification and F20 certificate. Re-evaluate on changes to either. | A verified stage without a certified claim produces no release. |
| DEV-21-2 · [F21.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f21-2) | P0 | Enforce distinct natural persons for preparation and approval, effective limits and mandate scope. Invalidate material changes. | F16 verification and F20 certificate. Re-evaluate on changes to either. | Self-approval and an expired mandate are refused. |
| DEV-21-3 · [F21.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f21-3) | P0 | Preserve verified work while creating reasoned amount-specific holds with current owners and a release decision. | F16 verification and F20 certificate. Re-evaluate on changes to either. | A funding delay leaves the verified work intact. |
| DEV-21-4 · [F21.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f21-4) | P0 | Serialize by business instalment and eligible balance. Check access before replay and compare payload digest. Test distinct keys racing for the same funds. | F16 verification and F20 certificate. Re-evaluate on changes to either. | Retries and concurrent requests cannot increase the authorised total. |

**Test** — T21 with U07. A verified but unfunded bill stays certified and unpaid. After funding, two approval attempts produce one authorisation and one audit trail. Only this sprint’s linked rules are in scope for a split module.

### M22 · Settlement and escrow integration

**Responsible reviewer** — Treasury lead. **Candidate integration points** — `backend/Finance.cs` · `frontend/src/pages/MilestonesPage.js` · `payments-test.mjs`

**Reuse decision.** backend/Finance.cs · transaction and simulate-settlement, frontend/src/pages/MilestonesPage.js. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /settlements, /settlements/{id}/events and /finance/suspend. Distinguish the sandbox on screens, exports and receipts. |
| API operations | POST /settlements, GET /settlements/{id}, POST /settlements/{id}/reconcile, POST /partner-events, POST /settlements/suspend. |
| Logical records | SettlementInstruction, DispatchAttempt, PartnerEvent and PartnerMandate. Unique effective release reference and partner event identity. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-22-1 · [F22.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f22-1) | P0 | Retain isolated simulation. Prove absence of enabled dispatch and mode-specific identifiers, records, receipts and exports in a clean deployment. | M21 | The pilot cannot dispatch a real payment. |
| DEV-22-3 · [F22.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f22-3) | P0 | Pin beneficiary and certificate revisions, approved amount and instruction mode. Recheck all holds immediately before sandbox dispatch. | M21 | A new dispute stops an unsent payment. |
| DEV-22-4 · [F22.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f22-4) | P0 | Verify event identity and amount. Deduplicate callbacks transactionally. Preserve unknown and conflicting outcomes for reconciliation. | M21 | A replayed event cannot post another credit. Conflicting outcomes require review. |

**Test** — T22 with U08, U14. Lose the response after dispatch. Reconcile the original reference and replay confirmation. Show one financial effect and no second debit. Only this sprint’s linked rules are in scope for a split module.

## S12 · Ledgers and recovery

**Prior work** — S11. **Exit check** — U08 and initial U12. Reconcile balances, duplicate events and reversal. Demonstrate restore and controlled reopening. Test service limits before pilot.

### M23 · Reconciliation, retention and ledgers

**Responsible reviewer** — Accounts lead. **Candidate integration points** — `backend/Finance.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/ReportsPage.js`

**Reuse decision.** backend/Finance.cs · simulated transactions and dashboard, Agreements.cs · Settled. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /ledgers, /receipts/match, /retention and /unmatched. Show balance by payer, payee, currency and due date. |
| API operations | POST /receipts, POST /receipts/{id}/allocate, POST /receipts/{id}/reverse, POST /retentions/{id}/release, GET /ledgers. |
| Logical records | Obligation, Receipt, Allocation, Adjustment and Retention. Never overwrite posted entries. Use linked signed corrections. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-23-1 · [F23.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f23-1) | P0 | Create obligations and invoice allocations by payer, payee and currency. Prevent upstream receipts from settling separate subcontract debt. | M22 | An owner receipt leaves the prime’s supplier balance unchanged. |
| DEV-23-2 · [F23.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f23-2) | P0 | Use append-only partial credits and reference-bound reversals. Reject repeated credit and restore only the affected balance. | M22 | A reversal changes the open amount exactly once. |
| DEV-23-3 · [F23.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f23-3) | P0 | Track each retention lot separately. Require due condition, cleared holds and defect clearance. Enforce one effective release. | M22 | No retention is released before its authorised event. |
| DEV-23-4 · [F23.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f23-4) | P0 | Age open items by counterparty and currency. Reconcile unmatched receipts and block closure on unexplained differences. | M22 | A residual unexplained amount prevents final reconciliation. |

**Test** — T23 with U08. Match a partial receipt, reverse it and repay against the corrected balance. A government receipt must not clear the specialist’s separate invoice. Only this sprint’s linked rules are in scope for a split module.

### M28 · Audit, data migration and recovery

**Responsible reviewer** — Data owner. **Candidate integration points** — `backend/Audit.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `frontend/src/pages/AuditTrailPage.js` · `frontend/src/pages/ReportsPage.js` · `restart-check.py` · `transfer.py`

**Reuse decision.** backend/Audit.cs · AuditService.Record, Portfolio.cs · Save, transfer.py, restart-check.py. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /audit, /admin/imports and /admin/recovery. Show environment, source checksum, exceptions, reconciliation and release authority. |
| API operations | GET /audit-events, POST /import-runs/validate, GET /import-runs/{id}/differences, POST /recovery-checks, GET /recovery-checks/{id}. |
| Logical records | AuditEvent, RetentionHold, ImportBatch, IdentityMap, ImportException and RecoveryCheck. Administrative checks cannot directly erase evidence. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-28-4 · [F28.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f28-4) | P0 | Rehearse consistent restore of SQL, media, outbox and open instructions. Require finance reconciliation before reopening dispatch. | F13 versions, F22 instructions and F23 allocations | All revisions remain available and replay cannot trigger duplicate settlement. |

**Test** — T28 with U12, U14. Restore an authorised test snapshot. Retrieve both photo versions, reconstruct the decision log and reconcile the outstanding balance without issuing another release. Only this sprint’s linked rules are in scope for a split module.

## S13 · Suppliers and equipment

**Prior work** — S05 S06 S12. **Exit check** — U09. Confirm 92 accepted units at INR 500, six active hours and two disputed. Keep subcontract balances independent.

### M17 · Procurement, stores and materials

**Responsible reviewer** — Stores lead. **Candidate integration points** — No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs.

**Reuse decision.** No matched purchase and receipt process. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /purchasing, /goods-receipts, /stock/batches and /supplier-invoices. Match order, accepted receipts and invoice lines. |
| API operations | POST /purchase-orders, POST /goods-receipts, POST /stock-movements, POST /material-invoices/{id}/match, POST /returns. |
| Logical records | PurchaseLine, ReceiptLine, Batch, Movement, InvoiceMatch and Credit. Keep inventory movement history, including approved corrections. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-17-1 · [F17.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f17-1) | P1 | Record quote alternatives and buyer authority. Retain the signed supplier choice and price basis. | M02, M06 | Only the approved buyer can commit the order. |
| DEV-17-2 · [F17.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f17-2) | P1 | Validate accepted equals delivered minus rejects, bound rejects and preserve linked evidence and unfilled balance. | M02, M06 | Rejects cannot exceed delivery. Partial delivery leaves the balance open. |
| DEV-17-3 · [F17.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f17-3) | P1 | Validate stock, inspection status, custody and approved release before movement. Prevent charging a quarantined batch. | M02, M06 | Quarantined stock cannot be charged as installed. |
| DEV-17-4 · [F17.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f17-4) | P1 | Reserve only accepted, still-unbilled units. Apply linked returns and credits without double allocation. | M02, M06 | The same receipt cannot settle two invoice lines for the same units. |

**Test** — T17 with U09. Order 100 units, receive 96 and reject four. Only 92 qualify for payment. Track eight outstanding until replacement, credit or cancellation. Only this sprint’s linked rules are in scope for a split module.

### M18 · Workforce, plant and subcontract costs

**Responsible reviewer** — Contractor operations lead. **Candidate integration points** — `backend/Workers.cs` · `frontend/src/pages/workertrust/WorkerTrustDashboardPage.js`

**Reuse decision.** backend/Workers.cs · assignment, site access and attendance. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /crews/attendance, /plant/hire, /costs and /subcontract-ledger. Review approval, idle time and accepted units separately. |
| API operations | POST /attendance, POST /hire-logs, POST /cost-lines/{id}/decision, GET /packages/{id}/costs, GET /subcontracts/{id}/balance. |
| Logical records | Attendance, HireBooking, MeterInterval, AgencyCharge and CostPosting. Link costs to one source line and allocation. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-18-1 · [F18.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f18-1) | P1 | Check agency mandate and overlapping paid intervals before approval. Preserve current site check-in and assignment controls. | M02, M06, M11 | A crew member cannot be charged twice for the same period. |
| DEV-18-2 · [F18.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f18-2) | P1 | Version hire terms and meter readings. Validate monotonic usage. Separate standby, operator and fuel costs. | M02, M06, M11 | A reversed meter reading is rejected with the original entry retained. |
| DEV-18-3 · [F18.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f18-3) | P1 | Reconcile approved hours or output against the exact hire line. Refer disputed standby separately. | M02, M06, M11 | Disputed standby does not enter the undisputed invoice. |
| DEV-18-4 · [F18.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f18-4) | P1 | Maintain a unique obligation across commitment, invoice recognition and payment. Reconcile package totals. | M02, M06, M11 | The cost ledger never adds an order and its replacement invoice twice. |

**Test** — T18 with U09. A machine works six hours and waits two. Approve six hours, refer standby to the hire agreement and show the unresolved cost separately. Only this sprint’s linked rules are in scope for a split module.

## S14 · Claims and extended reports

**Prior work** — S06 S10 S12 S13. **Exit check** — U10 and U12. Prevent repeated certification, prove redaction at export and denial after scope revocation.

### M24 · Changes, delays and claim decisions

**Responsible reviewer** — Contract manager. **Candidate integration points** — `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js`

**Reuse decision.** No commercial variation service. Inspection escalation in Reviews.cs is separate.. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /changes, /claims/{id}, /delays and /disputes. Compare original scope, proposed map, dated notices and adjudicated values. |
| API operations | POST /changes, POST /changes/{id}/decision, POST /delays, POST /disputes, POST /disputes/{id}/resolve. |
| Logical records | Variation, ScopeDelta, DelayNotice, Dispute, Determination and Adjustment. Attach approved deltas to the new baseline only once. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-24-1 · [F24.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f24-1) | P1 | Store located claims with dated evidence and schedule impacts. Include unsigned estimates in forecasts only. | M06, M10 | Estimated extra work is visible in forecasts only. |
| DEV-24-3 · [F24.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f24-3) | P1 | Record delay, attribution and mitigation. Adjudicate time separately from payable standby. | M06, M10 | Approving an extension never automatically awards standby charges. |
| DEV-24-4 · [F24.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f24-4) | P1 | Separate disputed value, signed resolutions, appeals and credits. Guard unique additional quantities across revisions. | M06, M10 | The same additional length cannot be certified under two revisions. |

**Test** — T24 with U10. A detour adds 12 m. Hold the excess until a signed variation is linked. Reject a second claim for the same length under the previous revision. Only this sprint’s linked rules are in scope for a split module.

### M27 · Notifications, analytics and reporting

**Responsible reviewer** — Project controls lead. **Candidate integration points** — `backend/Analytics.cs` · `backend/CorrectiveActions.cs` · `backend/Dashboard.cs` · `backend/Finance.cs` · `backend/Reports.cs` · `backend/Reviews.cs` · `backend/Risk.cs` · `frontend/src/pages/AnalyticsPage.js` · `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/HumanReviewQueuePage.js` · `frontend/src/pages/OverviewPage.js` · `frontend/src/pages/ProjectAnalyticsPage.js` · `frontend/src/pages/ReportsPage.js`

**Reuse decision.** backend/Dashboard.cs, Analytics.cs, Reports.cs, Risk.cs and worker notification records. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /dashboard, /tasks, /alerts and /reports. Filter by PIN, project, vendor, date range, currency, work state and responsible party. |
| API operations | GET /metrics, GET /tasks, POST /alerts/{id}/acknowledge, POST /exports, GET /exports/{id}, GET /exports/{id}/download. |
| Logical records | Task, Notification, DeliveryAttempt, MetricSnapshot and ExportJob. Unique notification per event, recipient and channel. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-27-4 · [F27.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f27-4) | P1 | Revalidate full data scope and export rights at creation and retrieval. Deny revoked jobs, redact restricted fields and expire access. | F01 record policies and event producers. Retest later finance and changes feeds when available. | A revoked user cannot download a previously queued report. |

**Test** — T27 with U12. Reconcile counts to a named set of test records. A repeated alert must not create another task. A vendor export must omit other firms’ financial data. Only this sprint’s linked rules are in scope for a split module.

## S15 · Asset transfer and public cases

**Prior work** — S09 S12 S14. **Exit check** — U11. Verify later work, privacy, reopening, post-payment repair and surviving duties.

### M25 · Completion and defect liability

**Responsible reviewer** — Asset owner. **Candidate integration points** — `backend/Defects.cs` · `backend/Portfolio.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/ProjectDetailPage.js` · `frontend/src/pages/intelligence/IntelligenceSuitePage.js`

**Reuse decision.** backend/Defects.cs and DefectService.cs handle project defects, Portfolio.cs handles status. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /closeout, /assets/{id}, /warranties and /aftercare. Present outstanding defects, plans, certificates and retention references. |
| API operations | POST /completion-requests, POST /assets/{id}/takeover, POST /warranty-cases, POST /warranty-cases/{id}/close, POST /final-accounts/{id}/close. |
| Logical records | Asset, AsBuiltRevision, CompletionCertificate, Takeover, WarrantyCase and FinalAccount. Keep physical and financial closure separate. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-25-1 · [F25.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f25-1) | P1 | Require final evidence, mapped as-built revision, closed permits, lab pack and approved punch list. Return missing items to a named owner. | M16, M23, M24 | An incomplete request returns with a named correction owner. |
| DEV-25-2 · [F25.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f25-2) | P1 | Create a signed, dated custody transfer to the maintenance owner with surviving obligations. | M16, M23, M24 | The maintenance owner receives a dated acceptance record. |
| DEV-25-3 · [F25.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f25-3) | P1 | Link asset, installation, duty period and intervening work to a warranty defect, correction and reinspection. Preserve settled receipts. | M16, M23, M24 | A new complaint does not erase an earlier payment. |
| DEV-25-4 · [F25.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f25-4) | P1 | Require reconciliation or formal disposition before final closure. Keep warranty history accessible after archival. | M16, M23, M24 | Active warranties remain searchable after project archival. |

**Test** — T25 with U11. A defect is reported after payment. Preserve the prior receipt, record the repair decision and release applicable retention only when its conditions pass. Only this sprint’s linked rules are in scope for a split module.

### M26 · Public progress and complaints

**Responsible reviewer** — Public service lead. **Candidate integration points** — No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs.

**Reuse decision.** No matched public case service. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /public/works, /public/report, /public/track and /helpdesk/cases. Show a redacted summary and reference-based status. |
| API operations | GET /public/works, POST /public/cases, POST /public/cases/status, POST /cases/{id}/route, POST /cases/{id}/resolve, POST /cases/{id}/reopen. |
| Logical records | PublicProjection, Complaint, ReporterContact, Referral and PublicResponse. Isolate private contact and source image storage. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-26-1 · [F26.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f26-1) | P1 | Create a public whitelist projection for approved progress and location data with no access to originals or finances. | M25 | Public requests cannot retrieve private media or payment data. |
| DEV-26-2 · [F26.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f26-2) | P1 | Issue an opaque public case reference and separate private tracking proof. Minimise reporter data. | M25 | A reference alone cannot retrieve restricted case details. |
| DEV-26-3 · [F26.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f26-3) | P1 | Route to the responsible authority after reviewing intervening work. Send ambiguous geography to manual triage. | M25 | The most recent contractor is not automatically blamed. |
| DEV-26-4 · [F26.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f26-4) | P1 | Retain internal findings and feedback, approve redaction separately, and require a reason for reopening. | M25 | An internal finding appears publicly only in an approved redacted form. |

**Test** — T26 with U11. A resident reports subsidence along the trench. Route it to the road owner and check later work before assigning a defect to either vendor. Only this sprint’s linked rules are in scope for a split module.

## S16 · Operational release assessment

**Prior work** — S01–S15. **Exit check** — Repeat U01–U13, N01–N07 and the same-record demonstration on one build. No production release without owner decisions.

Execute EN-F. No new functional rule is assigned to a testing-only sprint. Reopen every affected ticket on contradictory evidence.

## S17 · Conditional data rehearsal

**Prior work** — S16 and data-owner authority. **Exit check** — U14 rollback and isolated mapping rehearsal only under approved scope. Historical transfer needs separate written authorisation.

### M28 · Audit, data migration and recovery

**Responsible reviewer** — Data owner. **Candidate integration points** — `backend/Audit.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `frontend/src/pages/AuditTrailPage.js` · `frontend/src/pages/ReportsPage.js` · `restart-check.py` · `transfer.py`

**Reuse decision.** backend/Audit.cs · AuditService.Record, Portfolio.cs · Save, transfer.py, restart-check.py. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /audit, /admin/imports and /admin/recovery. Show environment, source checksum, exceptions, reconciliation and release authority. |
| API operations | GET /audit-events, POST /import-runs/validate, GET /import-runs/{id}/differences, POST /recovery-checks, GET /recovery-checks/{id}. |
| Logical records | AuditEvent, RetentionHold, ImportBatch, IdentityMap, ImportException and RecoveryCheck. Administrative checks cannot directly erase evidence. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-28-3 · [F28.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f28-3) | P2 | Maintain a controlled operator path. Require approved environment, identity mapping, quarantine, per-currency reconciliation and demonstrated rollback. | Approved source and destination, mapping authority and rollback plan | Schema migrations alone cannot mark historical import complete. |

**Test** — T28 with U12, U14. Restore an authorised test snapshot. Retrieve both photo versions, reconstruct the decision log and reconcile the outstanding balance without issuing another release. Only this sprint’s linked rules are in scope for a split module.

The design table describes the whole module for context. Only the named rule and rehearsal evidence are planned. This package grants no execution authority. Keep the operational switch disabled.

## S18 · Conditional partner assessment

**Prior work** — S16 and finance authority. **Exit check** — U14 mandate suspension and partner contract validation using a non-live harness. No enabled live transactions.

### M22 · Settlement and escrow integration

**Responsible reviewer** — Treasury lead. **Candidate integration points** — `backend/Finance.cs` · `frontend/src/pages/MilestonesPage.js` · `payments-test.mjs`

**Reuse decision.** backend/Finance.cs · transaction and simulate-settlement, frontend/src/pages/MilestonesPage.js. Compare the existing paths with the SRS proposal below. Keep one implementation for equivalent behaviour.

| Design area | Required outcome or interface |
| --- | --- |
| Angular views | /settlements, /settlements/{id}/events and /finance/suspend. Distinguish the sandbox on screens, exports and receipts. |
| API operations | POST /settlements, GET /settlements/{id}, POST /settlements/{id}/reconcile, POST /partner-events, POST /settlements/suspend. |
| Logical records | SettlementInstruction, DispatchAttempt, PartnerEvent and PartnerMandate. Unique effective release reference and partner event identity. |

| Task and rule | Priority | Implementation change | Dependency | Required proof |
| --- | --- | --- | --- | --- |
| DEV-22-2 · [F22.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f22-2) | P3 | Keep future partner dispatch disabled. Require separately approved mandate, partner, suspension control and capped non-live conformance tests. | Written finance authority, partner terms, caps, suspension and independent reconciliation. | A missing mandate blocks automated or smart-contract dispatch. |

**Test** — T22 with U08, U14. Lose the response after dispatch. Reconcile the original reference and replay confirmation. Show one financial effect and no second debit. Only this sprint’s linked rules are in scope for a split module.

The design table describes the whole module for context. Only the named rule and rehearsal evidence are planned. This package grants no execution authority. Keep the operational switch disabled.
