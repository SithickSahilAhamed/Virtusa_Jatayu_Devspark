# Sprint execution plan

InfraPulse-Migrated · 14 December 2026 · 0a2aa5a · SRS v1.0 review

[Gap analysis](SRS_IMPLEMENTATION_GAP_ANALYSIS.md) · [Trace data](SRS_REQUIREMENTS_TRACEABILITY.json) · [Modules](MODULE_COMPLETION_REPORT.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Status](UPDATED_PROJECT_STATUS.md)

## Dependency order

Sprint numbers are proposed execution order. Team velocity, infrastructure dates and authorised field availability are unknown. Use a sprint as a delivery objective, splitting it if it exceeds capacity. No dates or production authority are implied. Implement foundations in the sequence shown and keep downstream decisions disabled until all producers exist. Where a later capability is needed for final acceptance, recheck the earlier ticket during integration.

| Sprint | Objective | Primary rules | Prerequisites | Exit evidence |
| --- | --- | --- | --- | --- |
| S01 | Startup and QA identity | F01.1 | None | The eight S1 steps below are the complete Sprint 1 scope. A colleague must reach the right test project from a clean checkout. |
| S02 | Access, mobile and audit foundation | F01.2–F01.4, F02.1–F02.4, F28.1–F28.2 | S01 | U01 including revoked signatures, MFA and independent roles. Recheck N02 and N03 on the shell. Establish an atomic audit pattern for later changes. |
| S03 | Test consistency and document accuracy | F05.1–F05.4 | S01 S02 | Rebuild isolated fixtures repeatably and prove zero agenda candidates. Test a real, approved document with page-level provenance. Freeze version rules before orders. |
| S04 | Funding, PIN discovery and GIS | F03.1–F03.4, F04.1–F04.4, F07.1–F07.4 | S02 S03 | Two authorities can share the corridor without leaking rates. Prove concurrency on budget and revision control on notices and geometry. |
| S05 | Orders, permissions and spatial locking | F06.1–F06.4, F08.1–F08.4, F09.1–F09.4 | S03 S04 | U02 and spatial part of U03. Recheck subcontract limits against issued orders. Race two bookings for the same junction across PINs. |
| S06 | Scheduling, dispatch and operational holds | F10.1–F10.4, F11.1–F11.4, F24.2 | S05 | Finish U03. Exercise stale readiness, a cycle, expired permit, unapproved change and daily correction. Receiver-dependent starts stay blocked until S09. |
| S07 | Capture and offline evidence | F12.1–F12.4, F13.1–F13.4 | S06 | U04 on a supported phone with a restart and two sync attempts. Retrieve original and replacement by revision. Verify N05. |
| S08 | Vision and human inspection | F14.1–F14.4, F15.1–F15.4 | S03 S07 | U05. Test exact thresholds, no result, failed lot, stale revision, correction, retest, appeal and independence. |
| S09 | Receiver handover and queues | F16.1–F16.4, F27.1–F27.3 | S06 S08 | U06 across both allocation policies. Rerun S06 dispatch after withdrawal. Reconcile scoped operational queues and add finance events as delivered. |
| S10 | Measurement and Angular bills | F19.1–F19.4, F20.1–F20.4 | S05 S06 S09 | U07 through bill certification. No API fixture may move an invoice between UI stages. Confirm 40 m and INR 76,000. |
| S11 | Funding, approval and sandbox instructions | F21.1–F21.4, F22.1, F22.3, F22.4 | S10 | Finish U07. Verify fresh mandate and payee checks. Start U08 and keep a lost response pending without duplicate sends. |
| S12 | Ledgers and recovery | F23.1–F23.4, F28.4 | S11 | U08 and initial U12. Reconcile balances, duplicate events and reversal. Demonstrate restore and controlled reopening. Test service limits before pilot. |
| S13 | Suppliers and equipment | F17.1–F17.4, F18.1–F18.4 | S05 S06 S12 | U09. Confirm 92 accepted units at INR 500, six active hours and two disputed. Keep subcontract balances independent. |
| S14 | Claims and extended reports | F24.1, F24.3, F24.4, F27.4 | S06 S10 S12 S13 | U10 and U12. Prevent repeated certification, prove redaction at export and denial after scope revocation. |
| S15 | Asset transfer and public cases | F25.1–F25.4, F26.1–F26.4 | S09 S12 S14 | U11. Verify later work, privacy, reopening, post-payment repair and surviving duties. |
| S16 | Operational release assessment | No new functional IDs | S01–S15 | Repeat U01–U13, N01–N07 and the same-record demonstration on one build. No production release without owner decisions. |
| S17 | Conditional data rehearsal | F28.3 | S16 and data-owner authority | U14 rollback and isolated mapping rehearsal only under approved scope. Historical transfer needs separate written authorisation. |
| S18 | Conditional partner assessment | F22.2 | S16 and finance authority | U14 mandate suspension and partner contract validation using a non-live harness. No enabled live transactions. |

**Sequencing detail.** S01 verifies a minimal guarded fixture. S03 makes the wider database and test environment repeatable. Document relevance can be tested before S04 awards exist. Revalidate published terms against awards during S05. Qualifying a specialist in S02 needs a final parent-order test in S05. For S06 implement a blocking receiver precondition, never a placeholder success. Rerun it in S09. S06 also blocks unsigned variation scope before the S14 claims UI exists. Extend queues as producers arrive. Recheck report access immediately in S02 and deliver the remaining exports in S14. Run service and contract regressions continuously. S17 and S18 have independent approvals and are outside the sandbox release.

## Pilot proof sequence

Use PIN 400001 with separate legal buyers and signed WO-01 and WO-02. Run the same records through these actions with two active vendors, independent engineer, lab, finance preparer and separate approver. The numbers are synthetic acceptance inputs.

1. Publish current tender revisions, reject withdrawn terms, verify order limits and approved segment geometry. Race incompatible cross-PIN reservations. Test a shared junction and independent streets, half-open time and uncleared overrun. Use a point 3 m inside an edge with 8 m uncertainty as a hold case, not a policy threshold.
2. Deny the second crew’s early A2 start with 409, PREDECESSOR_NOT_RELEASED, permitted reason, actor, next action and correlation ID. Prove no occupancy change. A1 covers 0–80 m and scores 91 with passing lab. A2 covers 80–120 m and scores 92 with failed density. Only A1 can transfer in segment mode. In whole-zone mode both wait.
3. Capture a new A2 revision, finalise with 202 and a status link. Replay retains the same job. Return 412 on stale sign-off. After score 89 and passing retest, sign and collect fresh receiver acceptance. Recheck permit and occupancy at commit. A valid start returns 200, ACTIVE and one interval. A restart must preserve both evidence versions.
4. Complete bill preparation, return, revision, independent certificate and approval using Angular. Cumulative 120 m less 80 already certified gives 40 new metres regardless of money received. At INR 2,000/m less 5% retention Bill 2 nets INR 76,000. Bill 1 has INR 52,000 open after a 100,000 credit. Deduct net confirmed allocations, pending reservations and disjoint holds once. Do not subtract retention twice.
5. Simulate lost partner response. Reserve the original amount, reconcile the same reference and record one credit. A linked reversal restores only the affected debt. When both credits match, outstanding current balance is zero, retention remains INR 12,000 and the separate specialist balance remains INR 34,000. Reconcile the restore, histories and one effective instruction before reopening.

## Integrated scripts from SRS pp. 45–46

These are planned exercises. An earlier successful status code cannot replace proof of the required stored state.

| ID | Scope | Action | Expected result |
| --- | --- | --- | --- |
| U01 | M01–M02 | Install cleanly. Sign in as two vendors and a reviewer. Try an unrelated record and revoke the reviewer mid-session. | Login works. Foreign data stays private. The stale sign-off fails and a scoped audit record remains. |
| U02 | M03–M06 | Set up two packages. Amend a tender, process the meeting agenda, approve a real agreement and try an incomplete quality plan. | Only the latest signed award can create an active order. Unsupported input produces no live terms. |
| U03 | M07–M10 | Reserve a shared junction from two PINs simultaneously. Introduce a cycle and let one permit expire. | One valid slot wins. The graph rejects the cycle. No forbidden start succeeds. |
| U04 | M11–M13 | Capture required views on a physical phone. Restart offline. Reconnect twice with one uncertain fix and a corrected image. | Each submission has one receipt. Uncertain evidence is held. Both revisions remain retrievable after restart. |
| U05 | M14–M15 | Run 84.99 and 85.00 cases, unavailable inference, missing evidence and a 92 score with a failed density test. Correct and retest. | Only a qualified, independently signed current revision verifies. Older decisions and failed tests remain traceable. |
| U06 | M16 | Try both segment and whole-zone allocation. Vendor 2 attempts an early start and accepts only A1 at first. | A1 opens early only in approved segment mode. A2 remains held until corrected and accepted. |
| U07 | M19–M21 | From Angular, measure, return and resubmit an invoice. Certify the two bills. Change the payee before dispatch. | Bill 2 contains 40 m and INR 76,000 net. Payee change invalidates the earlier approval. |
| U08 | M22–M23 | Send an authorised simulated instalment. Lose a reply, replay a known confirmation and reverse one credit. | One effective instruction, one original receipt and one linked reversal. The correct balance reopens. |
| U09 | M17–M18 | Order 100 units at INR 500. Receive 96, reject four, log six active machine hours and dispute two idle hours. | Accept 92 units worth INR 46,000. Hold eight and keep disputed standby outside approved cost. |
| U10 | M24 | Request an added 12 m at INR 2,000 per metre. Decline the first proposal and approve a new revision. | The INR 24,000 estimate is never payable twice. Permit and time decisions remain separate. |
| U11 | M25–M26 | Take over the asset. File a complaint after payment, investigate a later utility cut and reopen the resident case. | The repair trail retains the original receipt. The public result reveals no private contact or financial data. |
| U12 | M27–M28 | Reconcile a dashboard with source rows, export under different roles and restore an approved snapshot. | Scope, versions, totals and original digests match. Restoring pending events causes no repeated release. |
| U13 | N01–N07 | Exercise clean setup, physical devices, all route widths, offline recovery, timing, alerting and restore. | Record denominators, durations and failures per target. Browsing alone cannot clear any write path. |
| U14 | M22, M28 | Rehearse a suspended mandate, substitute payee, repeated outcome and historical rollback under controlled conditions. | Dispatch remains blocked when required. Record finance and data-owner decisions separately before live operation. |

## Service verification from SRS p. 43

| ID | Target | Evidence | Present limit |
| --- | --- | --- | --- |
| N01 | A clean checkout reaches login using documented setup and safe public defaults. Missing required settings produce an actionable diagnostic. | Record a clean install, sign-in, refresh and sign-out without private copied files. | Login form did not mount in the fresh tracked bundle. |
| N02 | Retest the 34 audited routes and new screens at 320, 360, 390 and 768 CSS pixels. No unintended page overflow or inaccessible controls. | Capture evidence with keyboard, rotation, contained grids and a physical camera. | Historical 33/34 phone routes overflowed. No new device trial. |
| N03 | Use visible keyboard focus, text equivalents for colour, labelled inputs and actionable errors. Support English and the selected crew language. | A crew member captures, corrects and locates a receipt unaided. Confirm local terminology. | No current crew accessibility or language trial. |
| N04 | With 50 concurrent pilot users, at least 95% of start checks finish within two seconds. At least 95% of received packets show a result or explicit queue status within one minute. | Measure uploads separately. Report actual inference latency, errors and oldest queued job. | No 50-user performance run. |
| N05 | Retain encrypted drafts through 24 hours offline and an app restart. Never grant an offline release or payment. | Reconnect twice, change a permit and verify one receipt plus the required conflict. | No encrypted offline reboot and conflict run. |
| N06 | Proposed recovery time is four hours and operational recovery point is 15 minutes. Reconcile all uncertain financial instructions before resuming. | Time a controlled restore and verify records, original digests, versions and balances. | Prior database cycling did not restore a backup. |
| N07 | Monitor setup failure, blocked starts, stale feeds, queue age, job errors and financial mismatches. Keep secrets out of telemetry. | Exercise an integration outage and prove alert delivery, named ownership and resolution. | No integrated failure-injection and escalation run. |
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
