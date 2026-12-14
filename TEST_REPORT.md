> **14 December 2026 update** | [SQL Server verification](SQL_SERVER_VERIFICATION.md) supersedes the earlier database, persistence, fallback and test status below. Earlier screenshots and parity counts are baseline evidence only. The current Angular build requires a real login. Historical data remains pending approval.

# Local verification

The Angular production build completed with a Leaflet CommonJS optimization warning. ASP.NET Core was compiled using the local .NET 10 SDK. EF Core applied both migrations on real SQL Server Express in the migrated and isolated QA databases. transfer.py verified the 64 tables, 831 columns, 169 foreign keys, 221 named indexes, 33 unique indexes, 3 checks and 21 sequences in the migrated database. It does not verify every constraint expression or row. The preserved Python service passed 22 pytest cases with a FastAPI TestClient deprecation warning.

The request logs below contain 593 matching HTTP status checks in 593 requests, including repeated authentication and denial paths. See the test scripts for content assertions. Test counts do not measure route or business-rule coverage.

| Log | Requests | Matching status |
|---|---|---|
| analytics-results.json | 70 | 70 |
| api-results.json | 51 | 51 |
| concurrency-results.json | 51 | 51 |
| coverage-results.json | 49 | 49 |
| dashboard-results.json | 58 | 58 |
| evidence-results.json | 15 | 15 |
| finance-results.json | 23 | 23 |
| intelligence-results.json | 38 | 38 |
| payments-results.json | 45 | 45 |
| portfolio-results.json | 47 | 47 |
| quality-results.json | 13 | 13 |
| reviews-results.json | 55 | 55 |
| worker-results.json | 78 | 78 |

The QA evidence test used a supplied 1440 × 900 screenshot solely as a transport fixture. The service stored the file, returned the original bytes, produced a preview, checked SHA-256, computed the geofence, identified a duplicate, called FastAPI, persisted detections and quality results and read them back. The real model returned 15 detections. This does not evaluate accuracy on construction photos. See vision-result.json.

The Java comparison, PostgreSQL transfer test, comprehensive concurrency suite and end-to-end certification remain open. Visual results are in VISUAL_PARITY_REPORT.md.

## Additional verification

The live-login.mjs run covered 10 browser sessions across five roles in React and Angular. 10 completed with a successful login and refresh and no script error. The source development build also issued failed refresh requests. See live-login.json for status codes and destinations.

In the authenticated capture run, 306 of 345 pairs matched exactly. 0 cases recorded browser exceptions or capture errors. 90 cases included at least one HTTP error or access denial. 0 pairs ended at different paths. See VISUAL_PARITY_REPORT.md. Equal screenshots with shared fallback content should not be counted as successful service tests.

Quality and review tests exercise template selection, scoring, revision links, review creation, failed approval before a measurement, measurement limits, decisions, corrective evidence, closure, escalation, assignment release, role denials and audit chain verification. The agreement test creates a version and verifies the milestone block. The payment test adds two evidence categories using the same supplied screenshot in the QA database. It tests completeness logic, invoice validation, clarification, approval, repeat authorization, simulated settlement and repeat settlement rejection. These are local transport and rule tests. No engineering or financial outcome was assessed.

## Final checks

The original 11 Vitest files and their migrated counterparts each passed 123 tests. The translated duplicate auth.test.js was excluded from the second count. Some original unit tests stub service calls and use the supplied local fixtures. No test stubs are used by the running ASP.NET service. The original 24 Java test sources were inventoried. They were not executed or individually ported. The browser and HTTP suites cover selected overlapping scenarios.

All 263 route and verb combinations have at least one 2xx result. The QA coverage script changes status and role for a newly created QA account. It exercises both project and vendor aliases, assignments, dependencies, PIN-code zones, cancellation, activity and withdrawal of its own new upload. Four concurrent requests with a shared idempotency key returned one authorization ID and a single payment for the milestone. Only simulated settlement was exercised. Deadlock, rollback, failover and concurrent edit testing remain incomplete.

The 70 analytics calls exercise report generation and downloads. The 78 WorkerTrust calls include registration, consent, verification, certifications, QR use, site access, incidents and headcount. The 38 intelligence checks include a live FastAPI extraction with six requirements, a similarity result of 0.85 and a MEDIUM risk result. The migrated server retains the Java fallback paths on failed intelligence calls. A successful fallback alone is insufficient to prove inference.

740 of 850 authenticated route comparisons matched exactly. 0 had a browser exception or capture failure. 55 involved an HTTP error, including access denials. 0 ended at different destinations. The supplemental production builds matched in 23 of 40 pairs. See visual/matrix.json and VISUAL_PARITY_REPORT.md for method and limitations.

A separate production retest revisited all 110 differing routes. 68 pairs matched exactly, 25 differed by 1 to 100 pixels and 17 had larger differences. There were 0 capture or browser errors and 0 different final paths. These results are separate because the retest used full page loads and longer waits in both production builds. The historical route matrix remains unchanged.

The longer-wait text comparison covered five cases. Three matched exactly. A WorkerTrust difference led to a correction for empty query strings. Both WorkerTrust aliases now have tests for omitted filters, empty project ID, empty work-zone ID and a selected project. Four repeated tablet comparisons after the correction matched exactly. The concurrency script also checked the categories of five newly recorded event types.
