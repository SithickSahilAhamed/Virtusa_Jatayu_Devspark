# Sprint 03 verification

See PREREQUISITES.md for the clean pre-change run.

## Initial implementation checks
First GIS build failed CS1061 on LineString.IsCCW. Switched to Polygon.Shell.IsCCW and rebuilt (0 warnings or errors). Fixture insertion first failed SQL 547. Separated parent inserts and supplied a positive proposed project budget to meet chk_project_budget. Insert then passed in a transaction. All fixtures use TEST labels, distinct actor sessions with a run-local QA password and different actor-bound factors, and an existing database marker guard. No real tender or financial event.

## Commands and observed results on 14 December 2026
Local Windows QA, repository SDK .NET 10.0.405, EF Core 10.0.16, Angular 20, Node 22.16.0, Playwright Chromium, existing Python virtual environment. Only the guarded SQL Express sandbox. No production instance, payment processor or notification service.

| Command from repository root | Result | Evidence |
|---|---|---|
| Clean copy npm.cmd ci --prefer-offline --no-fund --no-audit and npm.cmd run build | PASS, exit 0 | 503 installed. No local.js. Offline retry rendered |
| Clean copy powershell -NoProfile -File scripts/Verify.ps1 -Browser -Transitions -Handoff -SprintTwo | PASS, exit 0 | 27 PASS log lines including 279 protected method/path probes before S03 |
| dotnet ef migrations add CapitalNoticeExtents --project backend --configuration S02 --no-build | PASS, exit 0 | Generated new migration and snapshot. See DATABASE_AND_ROLLBACK.md |
| powershell -NoProfile -File scripts/Verify.ps1 -Full -SprintTwo | PASS, exit 0 | 29 PASS log lines including login, actual proof expiry, authorization, handoff and 311 protected route probes. 12 frontend files with 128 tests at this stage |
| ai-service virtual environment python.exe -m pytest -q | PASS, exit 0 via Full | 22 passed. One Starlette httpx deprecation warning |
| dotnet build backend -c Release -o backend/bin/S02/net10.0 | PASS, exit 0 | Zero warnings and errors. SQL API served 8182. Earlier regression host used 8181 |
| dotnet ef migrations has-pending-model-changes --project backend --configuration S01 --no-build | PASS, exit 0 via Full | No pending changes |
| powershell -NoProfile -File scripts/Sprint03.ps1 -Build -Browser | PASS, exit 0 | Fresh fixture, real SQL API, browser before and after restart, journal and audit rollback, no external source |
| npm.cmd test | PASS, exit 0 | Final 13 files and 138 Vitest tests, including 10 new register validation tests |
| npm.cmd run build -- --delete-output-path=false | PASS, exit 0 | Final Angular production build. Leaflet CommonJS optimization warning |
| PowerShell parse of scripts/Qa03Input.ps1 | PASS | Zero syntax errors. Clipboard actions NOT RUN |

Earlier frontend test files include unit fixtures. Their counts do not prove persistence. SQL acceptance uses tests/s03.mjs and backend/Scenario03.cs. The .NET suite runs tests/PolicyChecks.cs through the QA executable. There is no separately counted xUnit suite here.

## Integrated T03, T04 and T07 cases
All IDs below refer to the integrated synthetic acceptance paths. The scripts assert outcomes against actual API returns. They do not automate every form or prove business-owner acceptance.

| ID | Result | Observed outcome |
|---|---|---|
| S03-01 | PASS | Missing proof 403. Missing sanction, inverted dates and wrong currency 422. Distinct managers and sponsors. Partner dates matched and foreign detail returned 404. Restricted viewer could not obtain the controlled budget |
| S03-02 | PASS | Two P1 packages in separate projects on one corridor. Duplicate within a project returned 409. Invalid stage returned 422 and each scoped read still showed one package and one stage |
| S03-03 | PASS | On 100000 approved and 80000 committed, 20001 was held with excess 1. Owner approval before increase failed. Approved increase to 110000 plus package revision allowed 100001 total. One linked reversal succeeded, over-reversal failed. Independent fresh B ledger race posted one of two 15000 requests. Net 95000, other held then rejected. Replay did not double-post. Three unlinked billing balances displayed Unavailable |
| S03-04 | PASS | Open obligation blocked archive. Exact work code, partner, effective time, source version and sponsor signature allowed archive with cancellation reason and transfer preserved |
| S03-05 | PASS | Invalid leading zero refused. Trimmed duplicate PIN suppressed. 400001 and 400002 found the same revision once. Duplicate reference failed |
| S03-06 | PASS | Issuer, PIN, category, status, bounding box and deadline worked together. Used real 4.2 second wait beyond a 4 second due time. Stale warning and source remained. No private source decision or bid fields in the public projection |
| S03-07 | PASS | Corrected deadline became current, older history retained. Exact replay generated one alert for the follower and none for a different contractor. Stale edit 409. Linked withdrawal and re-tender preserved |
| S03-08 | PASS | Watch, bid, missing signature, withdrawn and cancelled notice, incorrect amount and wrong vendor refused. Verified match returned draftOnly, issuance false, occupancy false, payment false and no new assignment |
| S03-09 | PASS | Inverted chainage, invalid polygon, reversed coordinates and external child refused. A1 returned LEFT, 400001, 0 to 80 and edition 1 |
| S03-10 | PASS | Pending and one-signature decisions remained closed. Two independent approvals. Shared junction appeared on comparison with 400002 |
| S03-11 | PASS | Whole-zone self comparison required review. Independent approved segments had a SQL distance of 22.120546813689987 m. PIN alone failed. No booking or start rights |
| S03-12 | PASS | A1 0–80 became 0–85. Original polygon preserved. Planned work placed on HOLD. Active work got NOTIFY. Vendor PATCH start refused with 422 and revalidation message |
| S03-13 | PASS | First signer revoked between approvals. Second approval failed. Returned submission remained in history. Changed replay and stale revision 409. Explicit SQL rollback removed both observed synthetic movement and audit event |
| S03-14 | PASS | Stopped API and Chromium then reopened both. Compared JSON of both schedules, tender history, alerts and maps with saved synthetic results. Browser confirmed 100001 and 95000, both notice versions, both map editions and HOLD. Browser submitted an over-limit request through the verification dialog and reread the hold |

The fictional corridor has 120 m nominal chainage. A1 and A2 touch at 80 m. SHARED endpoint policy cannot override a shared junction buffer. The neighbouring zone has PIN 400002. A separate street in 400001 contains the positive segment comparison. The synthetic acceptance fixture uses explicitly verified contractors to exercise the BR-02 gate. The prerequisite suite separately exercises onboarding, revocation and requalification.

## Failures and corrections
- The first clean dependency wrapper treated an npm warning as fatal. Retried using npm exit status. The initial GIS compile and fixture failures are recorded above.
- An early ledger retry included an extra null field. Matched ASP.NET null suppression in serialized command receipts and reran the equality and conflict tests. An incremental run attempted a reopen before the complete test had written its state. Closed its QA child, then ran the full script from a new synthetic fixture.
- A browser assertion omitted the PUBLICATION status shown on the version label. Updated the locator to include PUBLISHED. The next run passed all 50 viewport checks. Earlier missing or incomplete runs were excluded from passing counts.

## Coverage limits
U02 and U03 are partial. Later contractual orders, spatial reservation, release, permits, dispatch and handover are BLOCKED on future integration. Live notice imports, third-party signatures, real billing and payments NOT RUN. Browser coverage includes actual record reads, stronger verification for a held commitment, status handling, keyboard and layout checks. Other workflow writes are largely API-tested. Individual command variants such as external source re-verification, unwatch and explicit award revocation were not separately exercised. No exhaustive accessibility audit, high-load test, disaster recovery exercise or production sign-off.

## Final retest
- PASS, exit 0. Rebuilt the Release API after legacy budget masking. Ran dotnet ef migrations has-pending-model-changes --project backend --configuration S01 --no-build and powershell -NoProfile -File scripts/Verify.ps1 -SprintTwo -Browser -Transitions -Handoff. No drift, 311 protected routes and persistent transitions verified.
- PASS, exit 0. After adding client rules, ran powershell -NoProfile -File scripts/Sprint03.ps1 -Browser -Reuse. Rechecked rollback, persisted state, visible loading while the public request was paused, failed network request and retry, empty result, invalid PIN, stale source, denied viewer, revision comparison, browser commitment with unique reference, reload and navigation to maps.
- MOBILE_MATRIX.csv contains 50 PASS rows for 10 route/actor combinations at 320, 360, 390, 768 and 1280 CSS pixels. Each checked page-specific content, URL, page width, action visibility, keyboard focus and focus styling. Each reference resolves in the operator's local application data folder under InfraPulse QA S03/mobile. Only synthetic masked captures are referenced. Screenshots and logs stay local. The Tamil project label and guidance are present. Complete translation and human field review are outstanding.
