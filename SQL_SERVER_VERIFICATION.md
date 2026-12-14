# InfraPulse SQL Server verification

**14 December 2026 | Windows local development**

[Open Angular](http://127.0.0.1:3000/) and sign in. The API on port 8080 uses SQL Server 2022 Express with Windows authentication. The FastAPI service on port 8014 reported the OpenCV model infrapulse-cv-v1 ready on CPU. The Angular page, direct health endpoints and both proxied health endpoints returned HTTP 200. The ASP.NET health action opens a SQL connection and queries system_metadata.

## Connect using SSMS

Use Database Engine, server `sabeermohamed\SQLEXPRESS` (local alias `.\SQLEXPRESS`) and Windows Authentication. For the local development certificate, enable Trust server certificate if required. Expand Databases, select `InfraPulse_Migrated_20261214`, open [SSMS-Verify.sql](SSMS-Verify.sql) and execute. The read-only script rejects other databases except the named QA database. The instance was verified through sqlcmd, EF Core and ODBC. I could not locate an installed SSMS executable, so the desktop client remains untested.

The already existing database named `InfraPulse` is separate. I left it untouched. The rebuilt app uses only the migrated primary. QA writes went to `InfraPulse_Migrated_QA_20261214` on the same instance. The QA API on 8084 was stopped after the checks. [Local setup](LOCAL_SETUP.md) gives the launch and test commands.

| Verified property | Result |
|---|---|
| Engine | SQL Server Express Edition (64-bit) 16.0.1220.3 |
| Database state | Both ONLINE, compatibility 160, AUTO_CLOSE off |
| Local authentication | Windows integrated, NTLM reported by SQL Server |
| Provider | Microsoft.EntityFrameworkCore.SqlServer 10.0.16 |
| Catalog | 64 application tables, 837 columns, 64 primary keys, 169 foreign keys |
| Indexes | 315 secondary indexes, including 33 unique. 221 source nonunique indexes checked by name and column order |
| Other constraints | 3 check constraints, 21 sequences, no disabled or untrusted foreign keys or checks |
| Integrity | DBCC CHECKDB and DBCC CHECKCONSTRAINTS completed without errors on both databases |
| EF Core | Four applied migrations and no pending model changes |

[Primary catalog](InfraPulse_Migrated_20261214-catalog.txt) and [QA catalog](InfraPulse_Migrated_QA_20261214-catalog.txt) list all tables, PK columns, foreign key and index counts, checks and row counts. The EF history table is counted separately. [Primary integrity](InfraPulse_Migrated_20261214-integrity.txt) and [QA integrity](InfraPulse_Migrated_QA_20261214-integrity.txt) include the duplicate audit code check.

## Persisted records

These are local records and QA fixtures. No historical source data was loaded. The primary database has no financial workflow or evidence records yet. The following counts were collected after testing. Login, audit and test activity can change totals.

| Business record | SQL table | Primary | QA |
|---|---|---:|---:|
| Users | users | 5 | 11 |
| Projects | projects | 8 | 14 |
| Zones | work_zones | 17 | 20 |
| Contractors | vendors | 3 | 9 |
| Assignments | work_assignments | 14 | 17 |
| Workers | workers | 5 | 13 |
| Attendance and site access | worker_site_access | 2 | 42 |
| Milestones | project_milestones | 0 | 8 |
| Evidence | work_evidence | 0 | 10 |
| Contract documents | contract_documents | 0 | 3 |
| Reviews | human_inspection_reviews | 0 | 13 |
| Disputes and other escalations | inspection_escalations | 0 | 3 |
| Audit ledger | audit_events | 13 | 641 |
| Payment requests | vendor_payment_requests | 0 | 6 |
| Authorizations | payment_authorizations | 0 | 6 |
| Simulated payment transactions | financial_transactions | 0 | 12 |

The supplied application models disputes as inspection escalations and attendance as worker site access. The counts include all escalations and access events. They are not counts of distinct disputes or unique days worked. Worker document references and invoice support references keep the supplied metadata contract. Evidence originals, previews and uploaded contract documents now use SQL varbinary(max). All 10 QA originals and 3 contract documents matched their SHA-256 hashes, with 10 previews present. Six earlier QA image files and two QA contract inputs were recovered only from matching local test fixtures.

## Restart evidence

I stopped the primary and QA APIs, fingerprinted every table in primary-key order, set each migrated database OFFLINE and then ONLINE, reconnected and compared counts and SHA-256 hashes. [Restart results](sql-restart.json) contain only counts and digests. All 64 tables matched in each database, covering 4,068 primary and 2,373 QA rows at the time. SQL Server's shared Windows service remained running. A first attempt encountered an idle ODBC connection held by the verifier itself. The corrected [verification script](restart-check.py) disables pooling and refuses active database sessions.

After restarting the APIs, 10 checks read the same profile, checklist, evidence bytes, payment and valid audit chain. The before and after tests are in [persistence-test.mjs](persistence-test.mjs). A separate audit test across a further API restart returned AUD-1640 and AUD-1641. Audit codes now use the SQL transaction's locked chain head. Two primary and 103 QA legacy display codes each refer to multiple older rows. Those signed records were preserved. Ambiguous code lookup returns 409 and callers can use the unique event ID.

## Tests and coverage

* Both .NET builds succeeded with zero warnings and errors. Angular production build passed with a Leaflet CommonJS warning. The 123 Angular-side unit tests passed after aligning the approval method and waiver path with the live API. FastAPI passed 22 tests with one test-client deprecation warning.
* [Endpoint coverage](sql-endpoint-coverage.csv) records a successful response for each of 263 original route and verb pairs and four additions for profile updates, personal activity, scoped evidence listing and checklist persistence. The coverage script matches request paths against templates, preferring literal paths.
* 628 HTTP checks returned the expected statuses across the migration runs. They include 333 GET, 237 POST, 35 PATCH, 17 PUT and 6 DELETE calls. There were 548 successes and 80 expected errors, including 6 unauthenticated and 30 forbidden responses. [Recompute totals](sql-results.py) from the per-suite JSON logs. The tests cover creation, reads, updates, withdrawal, soft deletion, relationships, role checks, validation and concurrency. An endpoint success does not prove every possible role, field or error path.
* [Angular route results](sql-browser.json) cover 34 paths per role after login, with 170 visits and 379 observed API responses. There were 30 access-denied screens, zero captured browser errors and zero failed API responses. The route pass used the actual QA API. It is a smoke test, including redirects and aliases. The [interactive flow](sql-workflow.json) additionally saved a profile, saved a checklist, reloaded both, uploaded a photo, completed analysis and displayed authenticated evidence in two views.
* [Finance browser test](finance-browser-test.mjs) prepared a QA workflow through 33 API calls, authorized and simulated settlement of MLS-1008 through Angular and confirmed PAID after refresh. The concurrency suite tested idempotency. No real funds moved. A vendor could read its own analytics and was denied another vendor's data. Vendor role and status injection through the profile API had no effect.
* Runtime persistence uses SQL Server. The Angular build starts at frontend/src/main.ts. Legacy unit fixtures are under frontend/src/tests/data and excluded from the application. Local browser storage is used for the color scheme. Login shortcuts use the supplied local demo credentials and still require a successful API login. Automatic demo seeding is off. Startup files and tests use the isolated supplied reference copy for the original demo inputs. Do not expose this demo launcher outside loopback.

## Historical transfer remains pending

[transfer.py](transfer.py) imports the PostgreSQL driver only in the explicitly approved transfer path. The dry run ` .\.venv\Scripts\python.exe transfer.py --verify-plan` built the seed-free DDL in InfraPulse_Migrated_Rehearsal_20261214, verified the 64 source table projections against the expanded SQL schema and rolled the transaction back. The retained rehearsal database has zero application tables. This exercised SQL DDL and catalog checks only. It did not open a PostgreSQL connection or import historical records.

An actual transfer requires approval, the matching source snapshot, a private INFRAPULSE_PG_DSN, exported evidence and contract content and a fresh target beginning with InfraPulse_Import_. The source schema contains text JSON boundaries and coordinate columns. No native geometry field was declared in the supplied Flyway scripts. The transfer checks source columns, copies identities, verifies media hashes and row counts, restores sequence positions and rechecks trusted constraints. Source-side execution, timestamp and collation equivalence, sequence fidelity, historical media recovery and row-by-row reconciliation remain unverified.

## Scope and remaining limits

The migrations are versioned in local Git commits 4a2bedf and 6e55d06. The changed screens now require real records and credentials. Earlier visual comparisons predate these changes. Exact visual parity, every interaction on every role and screen size, production workload performance, failover, hardware capture and real treasury integration remain unverified. The supplied sample image and location controls remain preview-only. The browser workflow used a repository test image, not a field device. See [database mapping](DATABASE_MAPPING.md) for the source cascade and type differences.
