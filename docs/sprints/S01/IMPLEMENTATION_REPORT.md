# Sprint 01 implementation report

14 December 2026 - InfraPulse-Migrated - main at 0a2aa5a plus the local patch

**Decision - INCOMPLETE for full technical acceptance.** The automated QA launch and reviewer change work on real SQL Server 2022. An approved production factor, broader authenticated authorization evidence and independent acceptance remain outstanding. No release, commit, push, live transfer, historical import or Sprint 02 implementation took place.

[Operator setup](SETUP.md) - [Access matrix](ACCESS_MATRIX.md) - [Verification](VERIFICATION.md)

## Starting point

The repository copy of the implementation brief was absent. The complete user-supplied download of the same name governed the work. The current Git branch and HEAD matched the historic baseline. There were many pre-existing untracked reports, assets and local scripts. The tracked tree was initially clean. Existing reports, the ignored local.js, the separate source checkout and already running listeners were left alone. The referenced analysis reports were available under docs/analysis. Historical metrics remain 66.2% engineering audit, 24.8% weighted BRD, 29.2% weighted P0 and 0/112 previously accepted SRS rules. No new acceptance credit is awarded here.

## EN-01

The archived production bundle crashed during module evaluation because LoginPage.js read the administrator property of an absent demo global. The old launcher extracted passwords from an ignored reference tree and wrote a public script. Angular now excludes that file even when it exists, removes the mandatory script, renders labelled inputs before readiness and uses a bounded same-origin setup request. A retry keeps email and clears password. The profile no longer advertises simulated operator identities. Only QA shows the QA marker.

Host validation requires an explicit SQL connection and signing material. Invalid startup exits with a safe code. GET /api/health/setup checks pending migrations and identity reads, returns READY or SETUP_REQUIRED with a safe action and request reference, and excludes advisory AI from login readiness. The ordinary host never runs demo provisioning. The QA script requires operator selection, Windows authentication, exact local instance and catalog, live major version and a database ownership marker. Separate QA ports and build output let existing processes continue. Local credentials are generated once and protected by Windows DPAPI.

The synthetic manifest covers nine baseline accounts, three parties, three projects, two contractors, two work zones, two assignments, two stored evidence items with known checksum, eleven mandates, one pending task and one prior signature. Additional transition scenarios use unique names and append test history. Permit, lab, bill and historical references are reserved only. A neutral agenda is provided without modifying extraction.

## BR-01

The existing BCrypt and JWT flow remains. Each access token now identifies its SQL refresh row. Rotation, logout and user changes end its use. One concurrent rotation succeeds. The other cannot invalidate the winner. The server reloads current status, role and active grants. Public registration has no membership or operational grant. Administrative management requires its own explicit authority. The mobile header wraps on narrow screens. Profile contains live scope, alternate, UTC validity displayed in local time, issuance, reasons, revocation, task decisions and history.

An MVC filter combines existing controllers and permission aliases with context-level SQL filters and authorization checks. Protected report jobs retain a fingerprint of the generating grants. The decision guard binds the user, session, party, grant and revision, HTTP operation, target URL, expected revision and content digest. QA uses an isolated time-varying factor keyed outside the repo. An unavailable real factor fails closed. A transaction-owned SQL application lock serializes competing privileged operations and expiry reconciliation. Proof consumption, operation digest, grant event, authentication audit and task disposition are committed together. Existing domain audit recording also has a separate context. A timed sweep processes expiry without a login. Completed task signatures and grant event history have database immutability triggers. Concurrent replay and a changed payload were exercised.

### Schema and API delta

The additive EF migration `20261214140510_ScopedDelegations` adds access_parties, access_grants, grant_events, delegated_tasks and decision_proofs, plus a nullable ScopeDigest on analytics_report_jobs. It creates typed foreign keys, validity and scope constraints, lookup and filtered uniqueness indexes, and history triggers. Equivalent overlap is checked in the serialized application transaction. Direct SQL outside the application must remain restricted. Existing migrations are unchanged. No automatic grants were given to existing deployments. Old sessions without the server-side binding must authenticate again. Older exports without a matching scope must be regenerated.

| New endpoint | Purpose |
| --- | --- |
| GET /api/health/setup | Redacted readiness |
| GET /api/v1/delegations | Own grants and tasks or officer's scoped queue |
| GET /api/v1/delegations/history | Authorized grant history |
| POST /api/v1/delegations | Issue an authorized project mandate |
| POST /api/v1/delegations/step-up | Mint a short-lived decision-bound proof |
| POST /api/v1/delegations/revoke | Revoke with reason and dispose of pending tasks |

Existing decision requests use X-Grant-Id, X-Operation-Id, X-Revision and X-Proof. Clients must reverify after session rotation. No public permission-check endpoint exists.

## Evidence and remaining boundaries

| Item | Technical evidence | Remaining work |
| --- | --- | --- |
| EN-01 / N01 / M01.1 | PASS for two automated source packages, QA and offline login, normal startup smoke, missing key and recovery | Independent operator run and actual unavailable-schema 503 rehearsal remain pending. |
| M01.2 | PASS for SQL session lifecycle, disabled users, registration restrictions, QA step-up binding and expiry | BLOCKED for a real approved provider. QA factor and password share the operator trust boundary. |
| M01.3 | PASS for sampled two-party reads, assignment and file boundaries, role denials, reporting aliases and anonymous inventory | NOT RUN for the full authenticated operation-by-record cross product. The model implements project and platform grants. Dedicated contract, assignment and partial-extent mandates and equivalent checks for all nested relationships remain incomplete. |
| M01.4 | PASS for synthetic grant, disable, role removal, expiry, reassignment, hold, replay and race checks | NOT RUN for every existing human inspection queue, legacy write alias, financial and worker approval combination. Subject and target-specific independence and revision checks require additional review outside the demonstrated paths. |
| T01 | PASS for officer revocation while a reviewer has the approval open, independent alternate acceptance and preserved prior signature | Independent business acceptance pending. |
| U01 | PASS for the S01 synthetic user and party journey | Repeat integrated U01 in S02 with qualified parties and the shared audit foundation. |

## Handoff

First retest in S02 should repeat U01 on the same build with qualified party memberships and the shared audit implementation, including revoked sign-off, former export access, protected originals and a held task. Preserve the denial evidence and verify historic signatures. The general mobile redesign, contract extractor correction, procurement, scheduling, billing and live AI remain outside this sprint. The previous agenda false positive is still open. Production must stay on hold.

## Changed files

The following are the tracked edits and intended additions. They exclude local logs, installed tools, ignored credentials, pre-existing untracked files and prior audit reports.

### Modified

- `angular.json`
- `backend/Analytics.cs`
- `backend/Assignments.cs`
- `backend/Bootstrap.cs`
- `backend/Dependencies.cs`
- `backend/Evidence.cs`
- `backend/Finance.cs`
- `backend/Identity.cs`
- `backend/InfraDb.cs`
- `backend/InfraPulse.csproj`
- `backend/Migrations/InfraDbModelSnapshot.cs`
- `backend/PaymentRequests.cs`
- `backend/Program.cs`
- `backend/Reports.cs`
- `backend/Reviews.cs`
- `frontend/index.html`
- `frontend/src/auth/AuthProvider.js`
- `frontend/src/components/layout/AppSidebar.js`
- `frontend/src/components/layout/MobileBottomNav.js`
- `frontend/src/components/layout/TopNavbar.js`
- `frontend/src/page.ts`
- `frontend/src/pages/EvidencePage.js`
- `frontend/src/pages/LoginPage.js`
- `frontend/src/pages/ProfilePage.js`
- `frontend/src/pages/UnauthorizedPage.js`
- `frontend/src/pages/UserManagementPage.js`
- `frontend/src/routes.ts`
- `frontend/src/services/api.js`
- `frontend/src/services/authService.js`
- `frontend/src/services/userService.js`
- `package-lock.json`
- `package.json`
- `qa-client.mjs`
- `start-api.ps1`
- `start-local.ps1`

### Added

- `ai-service/requirements-test.txt`
- `backend/AccessModel.cs`
- `backend/DecisionGuard.cs`
- `backend/Delegations.cs`
- `backend/Migrations/20261214140510_ScopedDelegations.Designer.cs`
- `backend/Migrations/20261214140510_ScopedDelegations.cs`
- `backend/QaAccess.cs`
- `backend/QaFixture.cs`
- `backend/RecordFilters.cs`
- `backend/ScopePolicy.cs`
- `frontend/src/pages/Delegations.js`
- `frontend/src/services/verification.js`
- `proxy.qa.json`
- `scripts/Launch.ps1`
- `scripts/ProvisionQa.ps1`
- `scripts/Qa.ps1`
- `scripts/QaInput.ps1`
- `scripts/Tools.ps1`
- `scripts/Verify.ps1`
- `scripts/settings.example.txt`
- `tests/PolicyChecks.cs`
- `tests/access.mjs`
- `tests/browser.mjs`
- `tests/expiry.mjs`
- `tests/fixtures/agenda.txt`
- `tests/fixtures/manifest.json`
- `tests/handoff.mjs`
- `tests/open-session.mjs`
- `tests/qa.mjs`
- `tests/registration.mjs`
- `tests/routes.mjs`
- `tests/startup.mjs`
- `tests/transitions.mjs`

### Sprint handoff

- `docs/sprints/S01/SETUP.md`
- `docs/sprints/S01/ACCESS_MATRIX.md`
- `docs/sprints/S01/VERIFICATION.md`
- `docs/sprints/S01/IMPLEMENTATION_REPORT.md`

## Recovery check, 14 December 2026

Recovered from the untracked docs/sprints/S01 directory of InfraPulse-Migrated, main at 0a2aa5a. History contained no committed S01 handoff. The working tree included 35 modified tracked files and additional implementation and local files. The hash of all 49 recorded application and build inputs matched the earlier verification exactly. No prior report or unrelated changes were discarded.

Sprint transition decision. PASS for the startup, scoped identity and reviewer-change prerequisites in the isolated test environment. Earlier run logs in both clean packages and final-suite.log were rechecked against the identical patch. This permits BR-02, BR-28a and EN-02 to proceed in QA. Real-factor approval, physical testing, full business acceptance and the independent operator run remain pending. No production release is recommended.
