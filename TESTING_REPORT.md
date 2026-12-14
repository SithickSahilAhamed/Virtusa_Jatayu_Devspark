# Verification and testing report

**InfraPulse · 14 December 2026 · main @ 0a2aa5a**  
[Status](PROJECT_STATUS_REPORT.md) · [Stack and schema](TECH_STACK_REPORT.md) · [Feature matrix](FEATURE_COMPLETION_MATRIX.md) · [Tests](TESTING_REPORT.md) · [Work queue](REMAINING_TASKS.md)

## Decision and evidence levels

**Builds pass. Standalone login fails.** The configured desktop passed a role-based read test against SQL Server. End-to-end business writes, most negative authorization paths and database recovery are supported only by earlier local evidence or remain open.

- **Fresh** means executed against this checkout, a temporary Git archive of HEAD, or an explicitly identified running local service during this audit.
- **Historical** means a script and earlier output were inspected. These results were not regenerated. Local outputs can be changed independently of the commit.
- **Source finding** means the relevant logic or missing connection was examined. An unexercised risk is not reported as an observed incident.
- **Unverified** means the necessary input, environment, approval or test evidence was absent.

## Controls and reproducibility

The builds ran in a temporary `git archive HEAD` extraction. Installed packages were linked from the supplied installation. No application source was changed. The clean code build still used installed dependencies, so it cannot certify a first installation on a new computer. Existing processes served the development site, default API and FastAPI. A separate audit API ran the newly compiled Release assembly on 8084 with demo seeding disabled and a connection override for the existing QA database.

Automatic approval review rejected the initial combined temporary database creation, seeded startup and launch action before execution. No more specific reason was supplied. No new database was created for the audit. The replacement browser harness allowed local API reads and normal authentication, blocked other write methods and external assets, and used QA. Normal sign-ins may persist refresh tokens and authentication events. The audit did not deliberately write project, finance, worker or other business records. No historical transfer, schema application, destructive reset, outage or forced disconnect was performed.

## Fresh command results

Commands describe the actual operations with local paths shortened. The Python and .NET commands used the installed isolated environments. The audit-only Playwright harnesses were temporary. Their observations and reproduction steps are recorded below. No audit harness was added to application source.

| Action | Result | Scope |
|---|---|---|
| `git status`, `git ls-files`, `git log --oneline` and source inventory | Pass | 264 tracked files, three commits. Tracked content clean at entry. |
| `npm.cmd run build` from extracted source | Pass with warning | 26.564 s. Main 1.27 MB, styles 127.60 kB, total 1.39 MB, estimated transfer 245.05 kB. Leaflet CommonJS warning in WorkZoneMap.js. |
| Production bundle login without ignored assets | **Fail** | No email input. Page exception reading the admin property of an undefined object. |
| `dotnet restore backend` using only the local NuGet cache, NuGetAudit disabled | Pass | Dependency restore only. No advisory check. |
| `dotnet build backend -c Release --no-restore` | Pass | 23.12 s, zero warnings and zero errors. |
| `dotnet tool run dotnet-ef migrations has-pending-model-changes --no-build --configuration Release` in backend | Pass | No pending model changes. Both live histories separately contained all four migrations. |
| Vitest 4.1.12 via installed reference runner, `run frontend/src/tests frontend/src/auth/auth.test.ts --maxWorkers=1` | Pass | 123 tests in 11 files, 7.34 s. |
| Same run including `frontend/src/auth/auth.test.js` | Pass | **128 tests in 12 files, 7.63 s.** Includes the first run. Five auth names duplicate the TS suite. Do not add the two totals. |
| In ai-service, `python -m pytest -p no:cacheprovider -q` | Pass with warning | **22 passed in 3.23 s**. Starlette warned that TestClient use of httpx is deprecated. |
| Direct and proxied health requests | Pass | 3000 frontend, 8080 /api/health, 8014 /health and development proxies returned 200. SQL-backed health calls CanConnectAsync and queries system metadata in backend/Identity.cs:94-100. |
| `sqlcmd` with Windows authentication and `SSMS-Verify.sql` plus `transfer.check` through ODBC | Pass | Primary and QA catalogs agreed with expected keys, relationships, columns, named indexes, checks and sequences. Media counts and digests below. |
| Role and viewport route pass | Desktop pass for navigation, phone layout fail | 204 route visits. 457 successful GETs across 53 method/path patterns. No captured route JS errors, matching console exceptions or role=alert elements. |
| Browser response and SQL value comparison | Pass on sample | At least one matched value on each of 16 screens. No field-by-field equivalence assertion. |
| Project search, detail and empty forms | Pass | Query matched a database code, one API result and one card. Clicking the card reached the matching ID and displayed its code. Empty project and vendor submissions showed their respective required-name messages. |
| FastAPI POST /api/v1/inference/detect | Pass for response contract | Repository test image factory, clear scene returned 5 detections and dark scene returned 0. No field accuracy claim. |
| Neutral text submitted to FastAPI extraction | **Fail for content fidelity** | A meeting agenda yielded two construction requirements. This POST was directly to the stateless Python service. |

### Unit coverage and test infrastructure

| Frontend file | Declared test cases | Scope |
| --- | --- | --- |
| frontend/src/auth/auth.test.js | 5 | Auth assertions and memory token, overlapping pair |
| frontend/src/auth/auth.test.ts | 5 | Auth assertions and memory token, overlapping pair |
| frontend/src/tests/analytics.test.ts | 14 | Logic or service fixtures, no live SQL guarantee |
| frontend/src/tests/dashboard.test.ts | 8 | Logic or service fixtures, no live SQL guarantee |
| frontend/src/tests/evidence.test.ts | 9 | Logic or service fixtures, no live SQL guarantee |
| frontend/src/tests/humanReview.test.ts | 8 | Logic or service fixtures, no live SQL guarantee |
| frontend/src/tests/intelligence.test.ts | 14 | Logic or service fixtures, no live SQL guarantee |
| frontend/src/tests/milestones.test.ts | 9 | Logic or service fixtures, no live SQL guarantee |
| frontend/src/tests/projectVendor.test.ts | 18 | Logic or service fixtures, no live SQL guarantee |
| frontend/src/tests/workAllocation.test.ts | 14 | Logic or service fixtures, no live SQL guarantee |
| frontend/src/tests/workZoneMap.test.ts | 9 | Logic or service fixtures, no live SQL guarantee |
| frontend/src/tests/workertrust.test.ts | 27 | Logic or service fixtures, no live SQL guarantee |

`frontend/src/tests/data` contains fallback and mock data used for testing. Several tests replace dependencies. The role test fixtures even describe a 13-permission set while the live server declares 63 admin grants. Use the issued claims and server checks for current access decisions. The root manifest defines start and build scripts only. Vitest is available through an ignored dependency tree. No tracked .NET unit-test project or coverage threshold was identified. The HTTP harnesses are integration tests.

| Python test file under ai-service/tests | Cases | Scope |
|---|---:|---|
| test_health.py | 2 | Root and readiness |
| test_intelligence.py | 3 | Module readiness, positive text extraction and recurrence |
| test_resilience_and_security.py | 8 | Health, format handling, missing model, invalid input, concurrent calls and schema |
| test_vision.py | 9 | Health, model lookup, synthetic image quality, analysis, corruption and perceptual hash |

A passing test of a synthetic scene does not certify image interpretation, distance accuracy or operator safety. The extraction failure was outside the existing positive examples.

## Fresh workflow evidence

### Tracked bundle versus installed site

1. Extract the tracked revision, use the installed dependency versions and run the Angular production build.
2. Resolve /login to `dist/frontend/browser/index.html` and restrict assets to files in that output, returning 404 for missing files. Playwright served these files by request interception. No backend login is required to render the form.
3. At 1.2 seconds the page had zero `#email` controls and raised `TypeError Cannot read properties of undefined (reading 'admin')`. `frontend/index.html:30` references /local.js. `frontend/src/pages/LoginPage.js:15,25,35,45,55` assumes the demo global exists. `.gitignore` excludes it and `start-api.ps1:8-14` depends on an ignored reference page to generate it.
4. On the already configured site at 3000, using its local role controls reached the SQL-backed QA API. This explains the different outcomes. No demo values are included in this report.

### Roles and routing

Use one fresh Chromium page per role at 1366 × 768. Log in via the visible role selector, collect current record IDs from permitted list responses, substitute them into each route in `frontend/src/routes.ts` and navigate with history and a popstate event. Check the final destination against the permission in the login response. Include the unauthorized destination deliberately and an unmatched path for the wildcard. Wait for outstanding requests, sample document width, rendered images, alerts and exceptions. Repeat as admin at 390 × 844. This validates routed views. It does not exercise every sidebar click, hard refresh or touch interaction.


| Desktop role | Visits | Reached | Redirected | GET 200 | Denied destinations |
| --- | --- | --- | --- | --- | --- |
| PLATFORM_ADMIN | 34 | 34 | 0 | 78 | — |
| PROJECT_MANAGER | 34 | 33 | 1 | 78 | users |
| FINANCE_OFFICER | 34 | 22 | 12 | 77 | work-allocation, work-allocation/:id, work-assignments/:id, my-work, vendors/:id/activity, quality-inspection, human-review, human-review/:reviewId, corrective-actions, my-corrective-actions, evidence, users |
| FIELD_ENGINEER | 34 | 32 | 2 | 71 | evidence, users |
| VENDOR | 34 | 24 | 10 | 75 | overview, work-zones, quality-inspection, human-review, human-review/:reviewId, corrective-actions, audit-trail, audit-logs, reports, users |

**Desktop.** 170 visits, 145 reached including five direct access-denied visits, 25 permission redirects, 379 GET 200s. Counting all access-denied pages gives 30 and overstates redirects by five. No page-width overflow was detected. All expected route permissions agreed with observed destinations. This is a comparison with issued claims. It does not establish that the grant design is correct or prove an independent server-side denial.

**Phone.** 34 admin visits, 78 GET 200s. The unauthorized page fit. 32 other pages measured 455 px across a 390 px viewport and work dependencies measured 571 px. This is document-level overflow. Root cause was not instrumented. No physical phone, GPS, camera or external map tiles were tested. Six successful sign-ins belong to this route pass alone. The binding and form checks used separate sessions.

### SQL → HTTP → rendered values

For each admin page at 1440 × 900, query distinct codes or display names in QA with sqlcmd. Compare strings longer than three characters against the matching successful list response and visible main content. Open Worker Directory and select a project with contracts before opening Contract Intelligence. A follow-up used the whole main element for nested text. Counts represent distinct strings, not necessarily unique records. Pagination, filters, a selected detail and duplicate codes explain why a match count need not equal the table size. No identifiers, personal names or credentials are included.


| Screen | SQL source | GET under /api/v1 | SQL distinct | In response | Also visible |
| --- | --- | --- | --- | --- | --- |
| projects | projects.project_code | projects | 14 | 8 | 8 |
| vendors | vendors.vendor_code | vendors | 9 | 8 | 8 |
| work-zones | work_zones.zone_code | work-zones | 20 | 20 | 20 |
| work-allocation | work_assignments.assignment_code | work-assignments | 17 | 10 | 10 |
| evidence | work_evidence.evidence_code | evidence | 10 | 7 | 7 |
| milestones | project_milestones.milestone_code | milestones | 8 | 8 | 8 |
| human-review | human_inspection_reviews.review_code | human-reviews | 13 | 13 | 13 |
| quality-inspection | human_inspection_reviews.review_code | human-reviews | 13 | 13 | 1 |
| corrective-actions | corrective_actions.action_code | corrective-actions | 3 | 3 | 3 |
| audit-trail | audit_events.event_code | audit-events | 225 | 15 | 15 |
| reports | analytics_report_jobs.report_code | reports/jobs | 21 | 20 | 20 |
| analytics/vendors | vendors.vendor_code | analytics/vendors | 9 | 9 | 9 |
| analytics/projects | projects.project_code | analytics/projects | 14 | 14 | 14 |
| users | users.full_name | users | 5 | 5 | 5 |
| workertrust | workers.worker_code | workertrust/workers | 13 | 13 | 13 |
| intelligence | project_contracts.contract_code | intelligence/contracts | 4 | 4 | 4 |

A separate interaction used the project list search, observed the search query returning one matching code, checked the code against SQL, clicked the result and verified the API ID in the detail URL and the code on screen. Both registration dialogs rejected blank names in-browser. No valid project or vendor submission was attempted. Seven loaded blob images were observed on the evidence route for each allowed desktop role.

### Storage and AI checks

The [full catalog](TECH_STACK_REPORT.md) reports 64 application tables per migrated database. Both had 837 columns, 169 FKs, 315 secondary indexes and zero untrusted or disabled FK/check constraints. QA had 10/10 stored evidence originals with matching SHA-256, 10 previews and 3/3 contract documents with matching SHA-256. The primary had zero evidence and zero contract document uploads, although it had a contract header. `SSMS-Verify.sql` hashes originals and documents, not preview correctness. SSMS GUI access was not exercised.

The Python service reported readiness on CPU. Using `tests/test_vision.py` synthetic JPEGs against the live detection endpoint confirmed a structured response for two cases. Sending the text “Agenda for a team meeting. No construction requirements supplied.” to `/api/v1/intelligence/extract-contract-requirements` produced “Pavement Surface Uniformity & Quality” and “Excavation Depth and Sub-grade Conformance”. These requirements do not occur in the text. See `ai-service/app/services/contract_document_extractor.py:167`. No database persistence of that probe was requested.

## Historical HTTP and workflow evidence

I compared C# HTTP attribute routes, `endpoints.json`, `sql-endpoint-coverage.csv` and the local result files consumed by `sql-results.py`. Each earlier record's expected status matched the recorded status and its ok flag was true. The 263 baseline pairs plus four additions produce 267 distinct pairs. Each had at least one earlier success. Aliases count individually. Local result files are outside the tracked tree. This reconstruction checks prior results, not a new replay.


| Earlier harness | Local result file | Scope | Checks | Expected 4xx |
| --- | --- | --- | --- | --- |
| api-test.mjs | api-results.json | Authentication, accounts and denials | 51 | 19 |
| portfolio-test.mjs | portfolio-results.json | Projects, vendors, associations and zones | 47 | 4 |
| dashboard-test.mjs | dashboard-results.json | Dashboard, work and search | 58 | 8 |
| evidence-test.mjs | evidence-results.json | Upload, media and analysis | 15 | 0 |
| quality-test.mjs | quality-results.json | Assessment creation and findings | 14 | 2 |
| reviews-test.mjs | reviews-results.json | Review, measurements and corrections | 55 | 8 |
| finance-test.mjs | finance-results.json | Agreements and milestone links | 23 | 3 |
| payments-test.mjs | payments-results.json | Request lifecycle and simulation | 43 | 6 |
| concurrency-test.mjs | concurrency-results.json | Contended operations and idempotency | 51 | 6 |
| analytics-test.mjs | analytics-results.json | Scoring, dashboards and CSV | 72 | 7 |
| worker-test.mjs | worker-results.json | Workers, consents, attendance and incidents | 78 | 10 |
| intelligence-test.mjs | intelligence-results.json | Contracts, defects and risk | 38 | 3 |
| coverage-test.mjs | coverage-results.json | Additional verbs, aliases and gaps | 49 | 0 |
| persistence-test.mjs | persistence-before.json | Write and negative checks before restart | 24 | 4 |
| persistence-test.mjs | persistence-after.json | Readback after restart | 10 | 0 |

**Earlier totals.** 628 recorded requests. DELETE × 6, GET × 333, PATCH × 35, POST × 237, PUT × 17. HTTP results were 200 × 492, 201 × 56, 400 × 34, 401 × 6, 403 × 30, 404 × 5, 409 × 5.

548 earlier 2xx and 80 expected 4xx responses include 6 unauthorized and 30 forbidden outcomes. The six DELETE pairs cover evidence withdrawal, milestone unlinking, project/vendor unlinking and worker assignment cancellation including aliases. They do not prove generic delete support for all entities. For a method-level index with policy, static client, controller line, observed GET count and historical suite, see [the feature matrix](FEATURE_COMPLETION_MATRIX.md).

| Flow | Earlier evidence | What remains unverified |
|---|---|---|
| Profile, checklist, photo, analysis and preview | `sql-workflow.mjs` and local `sql-workflow.json` report six steps and a pass | Fresh write and failure recovery from a new dataset |
| Commercial setup through payment | `finance-browser-test.mjs:4-8` imports setup from payments-test.mjs. Local finance-browser.log reports 33 supporting calls. The browser authorizes, confirms simulation and reloads the settled row. | Claim creation, clarification, invoice checks and approval through Angular. No live funds. |
| Persistence across database transitions | `restart-check.py` and local `sql-restart.json` show OFFLINE then ONLINE and matched ordered row counts and SHA-256 for 64/64 tables in each database. Earlier totals were 4,068 primary and 2,373 QA rows. | Not a SQL Server service reboot, backup restoration or crash test. Current session counts differ. |
| API restart and readback | `persistence-test.mjs` with 24 before and 10 after checks, plus the earlier SQL verification report | No fresh restart or failover. |
| Visual parity | `VISUAL_PARITY_REPORT.md` records 740 exact comparisons of 850, 55 involving HTTP errors | Baseline only, includes shared redirects. No new pixel comparison. |
| Transfer planning | `transfer.py` and `SQL_SERVER_VERIFICATION.md` describe a SQL-only rehearsal. This audit ran the catalog checker only. | No historical snapshot, import, sequence check against source, media reconciliation or cutover. |

### Test reproducibility gaps

`qa-client.mjs` depends on local reference inputs and vision-result.json. `sql-browser.mjs` expects routes.json. Several scripts use the ignored reference login source. Evidence fixtures rely on a supplied original screenshot. `intelligence-test.mjs` expects existing links. `backend/IntelligenceSeed.cs` depends on available evidence when assembling sample data. A previously populated environment can therefore conceal ordering problems. SQL report scripts can generate or update local artifacts. No unguarded write harness was run against the primary.

## Risks from code review

| Priority | Observation and path | Test or decision required |
|---|---|---|
| P0 | Browser demo account data and required local.js, LoginPage.js and start-api.ps1 | Keep production sign-in independent of demo assets. Verify no demo secrets in the release. |
| P0 | Program.cs signing fallback, issuer/audience disabled, Identity.cs cookie without explicit Secure, local HTTP and trusted SQL certificate | Validate deployed TLS, key rotation, session expiry, revocation and secure cookies. |
| P0 | Dashboard.cs uses role filtering. Analytics.cs:120 iterates projects, Milestones.cs:217-221 has differently scoped listings and Audit.cs:225-235 uses action-specific checks. | Obtain expected record visibility rules. Run permitted and denied resource tests per role. No unauthorized access incident is asserted. |
| P0 | ai-service/app/main.py broad CORS, no comparable bearer policy on AI routes, api/inference.py and api/intelligence.py read files before size checks | Demonstrate private service access, upload limits before buffering and controlled error disclosure. |
| P0 | DefectService.cs:55-58 sets HumanConfirmed from an algorithm. Neutral input creates requirements. EvidencePage.js may replace a missing photo. | Prove provenance, explicit reviewer decisions and a safe unavailable state before operational use. |
| P0 | Portfolio.cs:26-41 and Audit.cs:29-55 commit through different transactions. Legacy event display codes repeat. | Failure-injection and reconciliation tests. The catalog sample found 13 events with two distinct display codes in primary and 641 with 223 in QA. Event IDs remain distinct. Ambiguous lookup returns 409. |
| P1 | Reports.cs:12-26 CSV formatting, Workers.cs:266-279 document references | Confirm spreadsheet safety, access rights, retention and binary retrieval. No specific exploit is claimed. |
| P1 | JS conversion layer, strict checking disabled, empty type modules, no tracked runner for frontend tests | Make domain contracts and tests repeatable. Verify empty, delayed, error and partial-response screens. |
| P2 | Analytics.cs:120 per-project queries, Evidence.cs:163-173 and related lookups, records.js paging, EvidencePage.js sequential previews, Vision.cs transaction during HTTP call, Reports.cs synchronous CSV | Measure query counts, memory, connection wait, p95 and export duration on representative volumes. No throughput claim. |

No live attack, dependency advisory sweep, accessibility certification, device lab, stressed workload, restore, production deployment, independent user acceptance or external integration certification was performed. The security observations are source review findings. The supplied tests do not measure overall code coverage.
