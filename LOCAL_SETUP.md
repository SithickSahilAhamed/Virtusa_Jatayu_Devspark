# InfraPulse on Windows

Open PowerShell in InfraPulse-Migrated. The local .NET SDK, npm packages, Python environment and migrated SQL Express databases are already present. Start the local services after a reboot with the command below.

```powershell
.\start-local.ps1
```

Open [Angular](http://127.0.0.1:3000/). A fresh visit requires authentication. Profile switching returns to sign-in. Select an account and submit the login form. The visible demo credentials come from the supplied reference copy. They are public development fixtures. Never use this configuration for real users or expose it beyond loopback.

| Component | Address or location |
|---|---|
| Angular development server | http://127.0.0.1:3000/ |
| ASP.NET Core 10 | http://127.0.0.1:8080/api/health |
| FastAPI and OpenCV | http://127.0.0.1:8014/health |
| SQL Express with Windows Authentication | .\SQLEXPRESS |
| Application database | InfraPulse_Migrated_20261214 |
| Separate QA database | InfraPulse_Migrated_QA_20261214 |
| Evidence storage | SQL Server work_evidence.file_content and preview_content |

The original AI port 8000 was occupied. The Angular proxy and API use 8014. The launcher checks existing listeners and starts missing services. It does not restart stale builds. Check process ownership before stopping any local service. The launcher writes output and error logs in the migration directory. Use SSMS with Windows Authentication for local SQL inspection. There is no external deployment.

## Tools and verification

Node 22, npm, SQL Server Express, ODBC Driver 17 and Python 3.14 are used with the isolated .dotnet and .venv directories. The commands below work from this directory. Stop this project's API before rebuilding the same configuration.

```powershell
$env:DOTNET_ROOT = "$PWD\.dotnet"
$env:Path = "$env:DOTNET_ROOT;$env:Path"
npm.cmd run build
dotnet build backend -c Release --no-restore
.\.venv\Scripts\python.exe transfer.py
Push-Location ai-service
..\.venv\Scripts\python.exe -m pytest -q
Pop-Location
Push-Location backend
dotnet tool run dotnet-ef migrations has-pending-model-changes --no-build
Pop-Location
```

If dependencies need restoring, use npm ci at the workspace root and separately in reference, dotnet restore backend, dotnet tool restore, and the virtual environment's pip with ai-service/requirements.txt plus pyodbc for SQL verification. Only the optional historical import needs psycopg. The original frontend is isolated in reference for comparison. start-api.ps1 extracts the supplied demo values on initial setup into an ignored local.js file. Prepare that file before building the UI. The signing key is ephemeral by default. INFRAPULSE_JWT_SECRET can provide a persistent local key. Never commit it. The SQL-only runtime no longer uses a filesystem evidence directory.

Four EF migrations have been applied. The API skips demo seeding by default. Only for first-time provisioning of a fresh isolated demo database, set SEED_DEMO_DATA=true for one launch. Return it to false afterwards. Check both catalog structures with transfer.py and EF model drift with the CLI command above. For a new empty local database set ConnectionStrings__InfraPulse explicitly and run .\migrate.ps1 once, then return to the migration root. Do not point migration scripts at existing source databases. The QA tests that write evidence, assessments and reviews use port 8084. Start them only with the dedicated QA connection.

```powershell
.\rebuild.ps1 -Port 8084
$fixture = (Resolve-Path "..\InfraPulse-Vendor-Work-Allocation-main\docs\screenshots\01_login_page_desktop.png").Path
node evidence-test.mjs $fixture
node quality-test.mjs
node reviews-test.mjs
node finance-test.mjs
node payments-test.mjs $fixture
node analytics-test.mjs
node worker-test.mjs
node intelligence-test.mjs
node coverage-test.mjs $fixture
node concurrency-test.mjs $fixture
```

Run the QA commands only in a separate shell. On port 8084 rebuild.ps1 selects the dedicated QA database. The scripts append test records, including accounts, payment simulations, uploads and audit entries. They are stateful and individual assertions depend on the preceding records. The intelligence bootstrap looks for existing evidence when first seeding the contract. The QA database already contains that relationship. Test logs are replaced on a rerun. No reset is performed.

The checks below use the original application fixtures and the release API. They login, rotate sessions and record audit events. Running them during a browser capture can invalidate that session.

```powershell
node api-test.mjs 8080
node portfolio-test.mjs 8080
node dashboard-test.mjs 8080
node reference/node_modules/vitest/vitest.mjs run frontend/src --exclude "**/auth.test.js" --maxWorkers=2
Push-Location reference
npm.cmd test -- --maxWorkers=2
Pop-Location
```

## Local visual comparison

The isolated Vite copy in reference is for comparison. The original development configuration points its direct AI proxy to port 8000. Angular and the API use the preserved AI service on 8014. The capture scripts require locally installed Playwright Chromium. To restart the two reference servers, run the following from the migration root when their ports are free.

```powershell
Push-Location reference
node node_modules/vite/bin/vite.js build
Start-Process node -ArgumentList 'node_modules/vite/bin/vite.js --host 127.0.0.1 --port 5174 --strictPort' -WindowStyle Hidden
Start-Process node -ArgumentList 'node_modules/vite/bin/vite.js preview --host 127.0.0.1 --port 5175 --strictPort' -WindowStyle Hidden
Pop-Location
```

live-login.mjs uses 5174. The other authenticated captures use 5175. Run live-current.mjs for full page loads, states.mjs for the original interaction pass, qa-states.mjs for the corrected theme and menu controls plus QA inspection details, role-routes.mjs for additional QA routes, then layout-routes.mjs for a desktop retest. The QA browser checks forward requests to the real API on 8084. production-states.mjs starts a temporary loopback preview on 5187 and uses the Angular production output. production-recheck.mjs uses visual/matrix.json and tests the earlier differing cases at 5187. textcheck.mjs and headcount-final.mjs are follow-up checks. Run each preview separately. Run viewer-test.mjs after regenerating the documentation to check all eight image sets and the comparison controls. Open [the screenshot viewer](visual/compare.html) directly in a local browser. The offline visual.mjs comparisons require the API to be unavailable. Keep the existing capture files if preserving the migration record. The following historical report generator overwrites current documentation. Only run it on a disposable copy.

```powershell
py -X utf8 reports.py "..\InfraPulse-Vendor-Work-Allocation-main"
```

The one-time source conversion scripts including port.mjs, schema.py and prepare-db.py are historical build aids. Running them again would overwrite subsequent edits. Use the application and test commands above instead.

## Historical data remains pending

No source records have been imported. With no arguments transfer.py checks the migrated schema only. Its import mode requires a local source DSN supplied privately in INFRAPULSE_PG_DSN and a unique target name beginning with InfraPulse_Import_. The following dry run uses only the empty SQL rehearsal database. It creates the target schema and rolls back. It does not access PostgreSQL. Actual import additionally requires --approved-transfer, matching INFRAPULSE_EVIDENCE_EXPORT and INFRAPULSE_DOCUMENT_EXPORT directories for the referenced binaries, and prior user approval.

```powershell
.\.venv\Scripts\python.exe transfer.py --verify-plan
```

The script reads the public schema through a read-only snapshot, creates a separate empty database, copies rows, verifies counts and rechecks constraints. Import mode has not been exercised against PostgreSQL. A failed import can leave an empty target database. Use a new name on retry. Validate the imported rows, timestamps, sequence state and external evidence files separately. Before starting against any imported database set SEED_DEMO_DATA to false and use its explicit local connection string. The demo launcher is for the isolated sample environment only.