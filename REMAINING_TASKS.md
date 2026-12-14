# Remaining work and release decisions

**InfraPulse · 14 December 2026 · main @ 0a2aa5a**  
[Status](PROJECT_STATUS_REPORT.md) · [Stack and schema](TECH_STACK_REPORT.md) · [Feature matrix](FEATURE_COMPLETION_MATRIX.md) · [Tests](TESTING_REPORT.md) · [Work queue](REMAINING_TASKS.md)

## Recommended sequence

Start with a working clean sign-in and an independently provisioned QA environment. These remove the largest source of false confidence. Next agree who may see each record, establish secure service boundaries and protect the accuracy of evidence and audit records. Only then use a new project to test allocation, inspection, corrective action, claims and settlement as one cross-role scenario.

The following tasks are recommendations. No fixes were made. Effort is estimated in **person-days** including implementation, review and associated tests, assuming an engineer familiar with the current stack. Ranges are planning judgments. They exclude external approvals, infrastructure provisioning delays, acquiring historical data and collecting field labels. A dependency is an input or predecessor. Tasks in each table are in recommended order, with independent tasks available for parallel scheduling. M numbers refer to the [feature matrix](FEATURE_COMPLETION_MATRIX.md).

## P0 — Critical blockers

These block unrestricted release. A prepared, explicitly limited desktop demo may proceed under the conditions in the status report.

| ID | Area | Action | Dependencies | Person-days | Acceptance evidence | Source anchors |
| --- | --- | --- | --- | --- | --- | --- |
| A1 | M01, M03, M26 | Remove mandatory demo configuration from normal sign-in. Separate opt-in demo data, a safe first-admin process and ordinary user sessions. | None | 2–4 | Build from Git without reference/ or local.js. Render the form, provision a first admin, sign in, refresh and sign out. Verify the release contains no demo account data. | frontend/index.html:30, LoginPage.js:15, start-api.ps1:8-14, Bootstrap.cs |
| A2 | M24, M26 | Provide an isolated repeatable SQL 2022 QA environment, pinned test tools and redistributable non-sensitive fixtures. Guard write suites against unintended targets. | A1 for browser setup | 3–6 | From an empty test database, apply four migrations, confirm no drift, run seeds only in test mode, create fixtures in dependency order and run without ignored files. Repeat independently. | qa-client.mjs, sql-browser.mjs, IntelligenceSeed.cs, dotnet-tools.json |
| A3 | M01–M23 | Obtain signed-off role and resource visibility rules. Test owner, non-owner, inactive account, project membership and administrative overrides in API and UI. | A2, business access matrix | 5–9 | Every protected operation has an allowed case and a denial where applicable. Validate list, detail, download and aggregate scoping. Resolve unexpected visibility before release. | Permissions.cs, Program.cs, Dashboard.cs, Analytics.cs, Milestones.cs, Audit.cs |
| A4 | M01, M11, M26 | Define secure production configuration for TLS, SQL identity, trusted certificates, token validation and rotation, cookie security, exact origins, private AI access, upload limits and redacted errors. | A1, deployment environment | 4–8 | Prove session expiry, revocation, key rotation, controlled origin access, private inference routing and enforced input size limits in staging. | Program.cs, Identity.cs, proxy.json, ai-service/app/main.py and api/ |
| A5 | M10–M12, M18–M20 | Prevent fabricated or ambiguous evidence. Separate illustrative views from measurements, algorithm suggestions from human confirmations, and missing images from actual submitted photos. | Domain reviewer, A2 | 4–8 | Unrelated text produces no claimed requirement. Missing originals remain visibly unavailable. Human confirmation requires a recorded human action. Unsupported document formats fail visibly. | EvidencePage.js, imageAuthenticity.js, QualityInspectionPage.js, DefectService.cs:55, contract_document_extractor.py:167 |
| A6 | M08, M13–M15, M23 | Guarantee atomic or reliably reconciled business events. Address ambiguous legacy audit codes without altering historical integrity. | A2, retention and audit policy | 4–8 | Exercise aborts before and after event creation, replay and concurrent work. Reconcile event and entity state. Verify one unambiguous identifier per event and a valid chain. | Portfolio.cs:26-41, Audit.cs:29-55 and 208-249, concurrency-test.mjs |
| A7 | M24, M26 | Prepare a staging deployment, rollback and database recovery procedure. Set backup frequency, recovery objectives and service ownership. | A2, A4, A6, approved staging hosts | 4–8 | Deploy a versioned package with no dev server dependency. Restore to an isolated target, verify table and media digests, restart app and database services in staging, then repeat authenticated reads. | start-local.ps1, migrate.ps1, restart-check.py, SSMS-Verify.sql |

## P1 — Essential functionality

Complete the workflows that currently depend on API preparation or pre-existing records. Historical transfer becomes a cutover blocker if production requires legacy records.

| ID | Area | Action | Dependencies | Person-days | Acceptance evidence | Source anchors |
| --- | --- | --- | --- | --- | --- | --- |
| B1 | M02, M04, M05–M09 | Finish portfolio, search, zone updates, dependency edits and assignment actions. Clarify which edits should be intentionally restricted. | A2, A3 | 5–9 | From a new project, link a vendor, edit a zone and its status, apply dependencies, allocate and accept work, reject invalid changes and prove release after prerequisites. | WorkZonesPage.js, WorkDependenciesPage.js, WorkAllocationPage.js, projectService.js |
| B2 | M10–M13 | Connect initial assessment, inspector assignment, independent measurement verification, withdrawal where allowed, dispute/escalation resolution and rework closure. | B1, A5, A6, disposition policy | 7–13 | A vendor uploads a new file. QA reviews it, records measurements, issues a correction, receives rework and closes the case. Prove both acceptance and dispute paths after reload. | Evidence.cs, Quality.cs, Measurements.cs, Reviews.cs, CorrectiveActions.cs |
| B3 | M14–M15 | Complete the commercial browser sequence from agreement and milestone setup through claim submission, clarification, invoice checks and separate approval. Keep simulated settlement explicit. | B1, B2, A3, A6, finance owner | 9–16 | Complete without an API fixture. Deny unauthorized and duplicate approvals. Reconcile invoice amount, authorization, simulated ledger and milestone after reload. | Agreements.cs, PaymentRequests.cs, Finance.cs, MilestonesPage.js, finance-browser-test.mjs |
| B4 | M16–M17 | Complete worker documents, verification, certification review, credential use and incident resolution. Decide required gate hardware and document retention. | B1, A3, A4, device access | 6–11 | Test consent, review, assignment, entry and exit, duplicate entry, suspension, incident closure and headcount. Prove any advertised QR can be read on a real device. | Workers.cs, WorkerDetailModal.js, WorkerTrustDashboardPage.js |
| B5 | M18–M20 | Implement the accepted document formats and prove contract approval, requirement mapping, defect registration and recurrence review starting without seeded links. Resolve the unmatched getRequirement client. | A5, B2, sample specifications | 7–14 | Show source text and reviewer provenance. Submit new evidence, observe the intended link and an inspection-created defect, then evaluate and resolve a risk. Test negative and retry paths. | Contracts.cs, IntelligenceOrchestration.cs, Defects.cs, Risk.cs, intelligenceService.js |
| B6 | M02, M07, M10, M12, M17 | Resolve mobile document overflow and validate responsive field use. | A1, representative phones | 4–8 | No unintended horizontal document scrolling at 390 px and other supported widths. Check touch targets, keyboard focus, camera and location permission denial, slow uploads and unavailable map tiles. | DashboardLayout.js, PageContainer.js, WorkDependenciesPage.js, WorkZoneMap.js |
| B7 | M03, M04, M21–M23 | Validate profiles, user administration, dashboard totals, export protection and analytics against a small known dataset. Surface unavailable widgets. | A2, A3, A6 | 4–7 | Prove stale role invalidation, totals by scope, scoring weights, report ownership, CSV content and safe spreadsheet interpretation. Reconcile timeline and audit views. | OverviewPage.js, Users controller in Identity.cs, Analytics.cs, Reports.cs, Audit.cs |
| B8 | M01–M24 | Turn cross-role workflows into repeatable acceptance tests with a clean baseline and evidence capture. | A2, B1–B7 | 5–10 | Test each legal CRUD transition and prohibited change, verify response body and SQL state, reload, rerun after restart and publish sanitized results by role and revision. | *-test.mjs, sql-workflow.mjs, persistence-test.mjs, sql-results.py |
| B9 | M25 | Validate the one-time historical migration against an authorized representative snapshot and media inventory. Preserve an explicit execution approval gate. | A7, owner-provided snapshot and media, explicit approval before any historical transfer | 4–9 | Reconcile row counts, key and sequence positions, timezone and spatial fidelity, monetary totals, binary hashes and audit history. Rehearse rollback and application readback. Obtain separate cutover sign-off. | transfer.py, schema.json, schema.sql, DATABASE_MAPPING.md |

## P2 — Improvements

Use measurements and repeatable test coverage to guide these changes. Escalate performance issues if staging violates an agreed service objective.

| ID | Area | Action | Dependencies | Person-days | Acceptance evidence | Source anchors |
| --- | --- | --- | --- | --- | --- | --- |
| C1 | M04, M10, M11, M21–M23 | Profile per-record SQL queries, whole-file reads, preview fan-out, transaction duration during AI calls, chain contention and export memory. | A2, representative volumes | 4–8 | Capture query counts, memory, p95 response times and timeouts before and after targeted changes. Establish thresholds with operators. | Analytics.cs:120, Vision.cs, Evidence.cs, Reports.cs, records.js |
| C2 | M01–M26 | Add routine build, unit, contract, integration, dependency and accessibility checks to CI. Consolidate duplicated auth tests and introduce targeted .NET rule tests. | A2, source host runner | 4–8 | A fresh runner executes the release build and tests without local reference assets. Include a no-demo login smoke check and publish test counts and coverage. | package.json, backend/InfraPulse.csproj, frontend/src/auth, ai-service/requirements.txt |
| C3 | M02–M23 | Restore typed service contracts, separate complex UI state and verify keyboard navigation, loading, empty and failure states. | B1–B7, approved screen baselines | 6–12 | Type-check representative flows and run visual and accessibility regressions across supported roles and viewport sizes. Preserve currently working views. | frontend/tsconfig.json, page.ts, view.js, frontend/src/types |
| C4 | M11, M18–M20 | Benchmark image analysis, document extraction and risk scoring with reviewed examples. Document limits and confidence semantics. | A5, B5, approved labeled dataset | 5–10 | Publish per-class error rates, abstention results and calibration limits. Keep human review authoritative until targets are agreed and met. | ai-service/app/services, Risk.cs |

## P3 — Optional enhancements

These require an explicit product decision. They are outside the verified simulation and were not treated as mandatory feature scope.

| ID | Area | Action | Dependencies | Person-days | Acceptance evidence | Source anchors |
| --- | --- | --- | --- | --- | --- | --- |
| D1 | M15 | Explore an external treasury provider only if real settlement enters scope. | B3, finance and compliance approval | 3–6 for discovery | Document provider constraints, reconciliation responsibilities and sandbox acceptance criteria. No production funds movement in discovery. | Finance.cs |
| D2 | M11, M20 | Evaluate trained vision or forecasting models against the current heuristic baseline. | C4, consent and data governance | 5–10 for evaluation | Show measurable benefit on held-out data before proposing any release. | model_registry.py, detection_service.py, Risk.cs |
| D3 | M02, M26 | Decide whether to expose the unused landing health screen and provide a guided demonstration dataset. | A1, A2, product owner | 1–3 | Confirm route visibility and that no operational secrets or real identities reach public screens. | LandingPage.js, routes.ts, Bootstrap.cs |

## Release checkpoints

1. **Prepared demo.** Verify the exact connection and dataset, sign in on desktop, rehearse the visible sequence and label simulated or preconfigured steps. The current primary database cannot demonstrate populated evidence and milestone lists.
2. **Shareable build.** Require A1 and A2 and evidence from a new checkout. No local-only reference or hardcoded demo login dependency.
3. **Operational pilot.** Require all P0 controls, relevant P1 workflows, role-owner sign-off and the field device checks. Treat externally visible AI outputs as advisory until validated.
4. **Production.** Require a tested deployment and recovery plan, data-owner approval, authorized transfer reconciliation if historical data is needed, release monitoring, security review and agreed performance limits. A high completion score cannot waive a failed control.

**Open inputs.** Obtain a permission and record-visibility matrix, accepted document formats, device and retention policies, recovery objectives, staged deployment ownership, and an approved source snapshot before migration. Historical data transfer remains pending. No transfer command has been authorized or executed by this audit.
