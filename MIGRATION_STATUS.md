> **14 December 2026 update** | [SQL Server verification](SQL_SERVER_VERIFICATION.md) supersedes the earlier database, persistence, fallback and test status below. Earlier screenshots and parity counts are baseline evidence only. The current Angular build requires a real login. Historical data remains pending approval.

# Migration status

## Local result

Open [the migrated application](http://127.0.0.1:3000/) or follow [the startup instructions](LOCAL_SETUP.md). **Exact parity remains unverified.**

740 of 850 authenticated route comparisons matched exactly. 0 had a browser exception or capture failure. 55 involved an HTTP error, including access denials. 0 ended at different destinations. The two UIs shared the migrated backend. This is a frontend comparison. Historical data remains pending as requested.

The source defines five roles. No permissions or dashboards were invented for the four additional role names in the brief. [Visual results](VISUAL_PARITY_REPORT.md), [server contracts](API_MAPPING.md), [database mapping](DATABASE_MAPPING.md), [feature inventory](FEATURE_PARITY_REPORT.md), [analysis](MIGRATION_ANALYSIS.md) and [tests](TEST_REPORT.md) describe the checks and gaps.

**Incomplete.** The original repository and pre-existing databases are unchanged. Work is local only.

* Angular 20 builds. Source page functions have been converted to a signal-driven Angular renderer. Child functions and chart parity require additional work.
* The .NET 10 application declares 263 of 263 Spring method and path combinations. 0 remain pending. Matching routes are not certified business equivalents. Consult API_MAPPING.md for each path.
* SQL Server Express schema migration succeeded. Seed data came from the original SQL and bootstrap runners. Historical import is pending by agreement. WorkerTrust and intelligence seeds run from the supplied runner data. Their links depend on existing project and evidence rows.
* The supplied AI service passed its tests and live evidence, extraction and similarity calls. Exact Java image decoding and perceptual hash parity are unverified.
* 158 of 240 latest offline visual comparisons were exact. There are remaining differences and untested states.

## Verified locally

All 263 method and path combinations received a request. The saved logs contain 593 matching status checks, including intentional denials. Both clients passed 123 supplied Vitest cases. Python passed 22 tests. Both database catalogs passed the transfer preflight. EF detected no pending changes to the model.

## Remaining work

The original Spring service was unavailable for live comparison. Validation, authorization, audit payloads, concurrency, transaction boundaries, chart animation, map tiles, image hashes and external file transfer need further checks. The original UI can use local fallback records after failed API calls. Screenshots alone cannot confirm server behavior. See LOCAL_SETUP.md for local execution, MIGRATION_ANALYSIS.md for compatibility exceptions and TEST_REPORT.md for limitations.

A separate production retest revisited all 110 differing routes. 68 pairs matched exactly, 25 differed by 1 to 100 pixels and 17 had larger differences. There were 0 capture or browser errors and 0 different final paths. These results are separate because the retest used full page loads and longer waits in both production builds. The historical route matrix remains unchanged.
