# Sprint 01 verification

14 December 2026 - Windows - isolated QA - main at 0a2aa5a

## Tested patch

Both independent copies matched the working tree on the 49 application and build inputs changed by this patch. SHA-256 `7e5c799c104b17df620594f26d970a972d3199fef545f1532f38493c3acfc2b5`. Compute by sorting the paths in the implementation report under Modified and Added, excluding scripts/ and tests/ except tests/PolicyChecks.cs. For each file concatenate its lowercase raw SHA-256, two spaces, the slash-separated relative path and LF. Hash the concatenation. The digest excludes mutable logs and independent test scripts.

The earlier production archive failed the new Playwright regression with `Cannot read properties of undefined (reading 'admin')`. The email control did not mount within five seconds. First install attempts ran out of disk space. After space was recovered, the first staging list also omitted two new JavaScript modules. Both were added to the packaged file selection before successful builds. An initial proof serialization error came from duplicate revision property names. A mobile header exceeded the page by 135 CSS pixels at width 320. The administrator's header attempted a project request and sent the browser away from the users page on reload. All were corrected and rerun.

## Commands and observed results

The two source directories were constructed from the changed working copies of tracked files plus intended new files. Neither directory contained the private reference checkout, local.js, application caches or pre-existing build output. Each used npm ci and its own node_modules, production bundle and Release API. The packages shared one machine, installed tools, the operator vault and the expressly authorized sandbox. These were automated runs by the same operator. This is not independent human sign-off.

| Area | Result | Evidence |
| --- | --- | --- |
| Dependencies | PASS | Node 22.16.0, npm 10.9.2, .NET SDK 10.0.405, EF CLI 10.0.16, Python 3.14.3. Each clean npm install added 503 packages. A new Python environment installed the pinned test file. |
| Production Angular 20.3.36 | PASS | `npm.cmd run build` in both copies. Leaflet CommonJS warning remains. |
| Frontend regression | PASS | `npm.cmd test` with Vitest 3.2.7. 128 executions in 12 files, retaining five overlapping JavaScript and TypeScript auth cases. Local fixture tests do not establish SQL behavior. |
| API | PASS | `dotnet build backend -c Release -o backend/bin/S01/net10.0`, zero compiler warnings and errors. Separate output avoids the existing running host. |
| Python | PASS | In ai-service, `..\.venv\Scripts\python.exe -m pytest -q`. 22 passed. One Starlette TestClient deprecation warning. AI behavior unchanged. |
| EF model | PASS | `dotnet ef migrations has-pending-model-changes --project backend --configuration S01 --no-build` against the isolated Release output. No drift. |
| Provisioning | PASS | Dry run verified identity. A wrong database was rejected before connection. First apply used -Rehearse. SQL Server major 16. Five migrations applied, rolled back to four, then five reapplied before seeding. A later apply preserved the baseline password checksum and seed counts. |
| Schema | PASS | sqlcmd against the sandbox found 69 application tables, 5 migration history entries, 183 foreign keys and zero disabled or untrusted foreign keys. 400 non-heap indexes including system-generated and history table keys. |
| Launch | PASS | `powershell -NoProfile -File start-local.ps1 -Qa -Smoke`. API setup and health returned 200 at 8181, AI health at 8114, login and proxied readiness at 3101. QA listeners released after smoke. Existing normal ports were left alone. |
| Fatal setting | PASS | Removing the signing setting from the validation process returned SETUP_INVALID and exit code 2. No environment values returned. |
| Protected inventory | PASS | Runtime endpoint metadata enumerated 273 pairs across 32 controllers. tests/routes.mjs sent anonymous requests to all 267 protected pairs. All returned 401 without data. Six public pairs cover health, setup, registration, login, refresh and logout. |
| Full record-level coverage | NOT RUN | See ACCESS_MATRIX.md for specific authenticated probes and gaps. Anonymous rejection does not establish resource isolation. |
| Production factor | BLOCKED | No approved IdP or factor configuration supplied. The isolated test provider is only enabled in the marker-checked QA environment. |

## Redacted run summary

The packaged `scripts/Verify.ps1 -Full` process returned exit 0. The independent `-Browser -Transitions` and `-Browser` runs returned 0. The registration and open-session tests were additionally run on the same application and then included in the repeatable verifier. The inventory links dedicated scenarios to 40 runtime pairs. The remaining 233 have the anonymous probe only. A dedicated scenario can represent a single branch, including a denial.

| Evidence | Observed |
| --- | --- |
| Clean copy A | 503 npm packages, Release build, production Angular bundle, offline recovery, authenticated browser, SQL transitions, expiry and restart passed |
| Clean copy B | 503 npm packages, Release build, production Angular bundle, offline recovery, authenticated browser, SQL isolation and model drift check passed |
| Repeated provision | The checksum over the nine original identity keys and password hashes remained unchanged. Baseline grant, event and task counts remained unchanged. No hashes were exported. |
| Service stop | After the final runs, no QA listener remained on 3101, 8181 or 8114. |
| Script checks | Eight PowerShell files parsed. The repository SDK resolver selected .NET 10.0.405 on a host whose default SDK was 9. |

## Acceptance scenarios

| ID | Result | Executed evidence and limits |
| --- | --- | --- |
| S01-01 | PASS | Playwright 1.66.0 against both new production bundles. Labelled login, keyboard submission, SQL-backed session, reload and sign-out. No local.js. |
| S01-02 | PASS | Invalid key process, API unavailable when independently served, disabled submission, retry after restoration and sign-in with optional AI stopped. No real database outage was induced. That specific HTTP 503 drill is NOT RUN. |
| S01-03 | PASS | Positive allowlist, live identity check, rejected disallowed target, migration round trip and repeat seed checks. |
| S01-04 | PASS | tests/access.mjs, registration.mjs, browser.mjs and expiry.mjs. Invalid credentials, disabled user, profile update and activity, no public elevation, private direct navigation, reload, competing refresh with one winner, actual token expiry, rotation, logout and replay denial. |
| S01-05 | PASS | Sampled identities cover all five roles, vendor A and B, officer and scoped engineer. Lists, details, project analytics, media checksums, denied foreign withdrawal, administrator restrictions, reporting aliases and authorized downloads. Additional handler-specific checks are NOT RUN where marked. |
| S01-06 | PASS | Refresh then disable, old signature and refresh denied. Real elapsed two-minute proof expiration. Mismatched action content and target, stale revision, consumed proof, multi-role own submission and independent alternate tested. Approved real factor remains BLOCKED. |
| S01-07 | PASS | Officer revoked, identical retry had one effect, changed body conflicted. Concurrent overlap had one winner. SQL verified the revoke/sign race, independent alternate or a single HOLD, expiry on repeated sweeps and unchanged earlier signature. tests/handoff.mjs repeated the handoff through three independent Chromium contexts. |
| S01-08 | PASS | Export generated before revocation and denied on download. tests/open-session.mjs kept the profile open, changed role via the administration API, then confirmed login redirect, removed private controls and denied old file access. |
| S01-09 | PASS | QA API stopped and restarted. tests/PolicyChecks.cs queried stored tasks, grants, grant events, prior actor/version and media checksum. Browser reload was also tested. SQL Server service itself was not restarted. |
| S01-10 | PASS | Login, retry, profile, users and integrated delegation screen smoke at 320, 360, 390 and 768 CSS pixels with keyboard sign-in. No horizontal page overflow in these checks. No physical device or full-shell qualification. |

See [SETUP.md](SETUP.md) for commands. The .NET checks are executable assertions compiled into the guarded QA command, not a separate xUnit suite. The Node API and Playwright probes use assertions and fail on the first violation. No invented aggregate test count is assigned to them. The bulk verification run and the additional registration and role-change probes used the same application digest. These last two probes were run separately and are included in the repeatable verifier.

Independent operator acceptance and business sign-off are **pending**. The previous 66.2% engineering, 24.8% weighted BRD, 29.2% weighted P0 and 0/112 accepted baselines remain historical. No new acceptance points were inferred.

## Recovery check, 14 December 2026

Recovered from the untracked docs/sprints/S01 directory of InfraPulse-Migrated, main at 0a2aa5a. History contained no committed S01 handoff. The working tree included 35 modified tracked files and additional implementation and local files. The hash of all 49 recorded application and build inputs matched the earlier verification exactly. No prior report or unrelated changes were discarded.

Recovery run on 14 December 2026 using the exact working tree. The archived cleanA, cleanB and final-suite logs support the original T01 and U01 evidence. Source review confirms setup gating, BCrypt and rotating SQL sessions, user status checks, grant predicates, serialised proof consumption and immutable event history. The separate transaction in Audit.cs is a Sprint 02 integration issue.

| Current command or check | Result |
| --- | --- |
| scripts/ProvisionQa.ps1 with an intentionally wrong name | PASS, refused with exit 1 |
| Release host --validate with the signing setting removed | PASS, redacted exit 2 |
| QA host --dry-run then --provision twice | PASS, exits 0, 0, 0. Preserved the existing S01 fixture |
| npm.cmd run build, npm.cmd test, npm.cmd run startup | PASS, each exit 0. Production Angular, 128 executions in 12 files and usable offline login |
| ai-service pytest -q | PASS, exit 0. 22 passed, Starlette deprecation warning |
| scripts/Verify.ps1 -Full | PASS, exit 0. Release API zero warnings and errors. No EF drift. All registration, 267 protected pairs, both parties, five roles, media, 120-second proof expiry, handoff, race, self-denial, role change and restart tests above repeated successfully. |
| New isolated directories A and B | PASS. npm.cmd ci --prefer-offline --no-fund --no-audit, npm.cmd run build, node tests/startup.mjs and dotnet build backend -c Release -o backend/bin/S01/net10.0 each exited 0 for both. 503 packages each. No local.js. |
| Isolated scripts/Verify.ps1 -Browser | First launch FAIL exit 1 on both when SDK 10 was absent from PATH. Load scripts/Tools.ps1 in the original tools directory before starting the fresh shell, or install the SDK on PATH. Repeated A and B PASS exit 0 each, independent bundled runners, production login, retry, SQL scopes, 5 contexts and 4 viewport widths per run. |

Current redacted console logs were checked locally in the operator's InfraPulse Recovery 02 folder (phaseA.log, A-live.log and B-live.log). They are intentionally excluded from the archive. EN-01, BR-01 and the sampled N01/T01/U01 handoff prerequisites PASS on QA. No physical or independent business sign-off.
