# Sprint 01 operator setup

Run from the InfraPulse-Migrated root in a new Windows PowerShell process. Use the same Windows operator for provisioning and starting the QA service. Do not mix this run with an operational environment.

## Prerequisites

* Node 22.16.0, npm 10.9.2, Python 3.14 with the Windows launcher, .NET 10 SDK (tested 10.0.405), Windows PowerShell, local SQL Server 2022 SQLEXPRESS, Windows integrated authentication and SSMS or sqlcmd. Allow several GB of free disk space. The installed SDK can be on PATH or in the repository's ignored .dotnet directory. Machine-wide .NET 9 alone is insufficient.
* The Windows principal must be authorized to create and administer **only the designated disposable database**. Get explicit approval before first use. The migration and tests write synthetic data, audit rows, sessions and reports. Never use operational credentials. Tests append scenarios and preserve earlier history.
* Package restore needs npm, NuGet, Python wheel and Playwright browser sources or their package caches. No application output, reference checkout, demo password or local.js is required. Use a new virtual environment.

```powershell
npm.cmd ci
npx.cmd playwright install chromium
py -3.14 -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r ai-service/requirements-test.txt
. .\scripts\Tools.ps1
dotnet tool restore
powershell -NoProfile -File scripts\ProvisionQa.ps1 -Environment QA -Fixture S01-v1
```

The last command is a dry run. The operator must see the intended local instance, database and fixture. Any other selection stops before connection. The live check compares SQL server machine, instance, major version and current catalog. For an existing target the database-level InfraPulseFixture marker must match. Never add this marker to a pre-existing database. Check the operator selection and the QA label before using the service.

## Provision and start

```powershell
powershell -NoProfile -File scripts\ProvisionQa.ps1 -Environment QA -Fixture S01-v1 -Apply
powershell -NoProfile -File start-local.ps1 -Qa
```

Open [QA login](http://127.0.0.1:3101/login). QA uses web 3101, API 8181 and optional AI 8114. Normal configured local startup without the QA switch uses 3000, 8080 and 8014. Append `-NoAi` when explicitly exercising an advisory outage. Use `-Smoke` for bounded startup and shutdown. Ctrl+C stops the foreground launcher and releases its child processes. A standalone `start-api.ps1 -Qa -Port 8181` expects the S01 Release output already built and returns its owned process ID. Stop only that specific process if started separately.

For the **first provisioning of an empty disposable sandbox only**, append `-Rehearse` to the apply command. It applies migrations, rolls the new change back to PersistReviewChecklist and reapplies before seed. It refuses an existing migration history. For the sandbox verified in this sprint, use the normal apply command without that switch. An interrupted fresh setup needs operator investigation. Do not drop a populated database or force a rollback. For operational rollback, stop the new service, preserve the database, restore the former application package and seek a reviewed recovery plan before any schema reversal. The down migration removes new access history.

## Configuration and sign-in

`scripts/settings.example.txt` lists server settings. The approved external secret source supplies ConnectionStrings__InfraPulse and INFRAPULSE_JWT_SECRET. Use a high-entropy signing key with at least 48 characters. DOTNET_ENVIRONMENT sets the environment. Keep ASPNETCORE_ENVIRONMENT consistent. Server configuration uses ASP.NET Core precedence. Do not put secrets on a command line, in templates, browser assets or logs. QA scripts set the process-local database and signing material explicitly. SERVER_PORT and AI_SERVICE_URL are set by launch. CORS_ALLOWED_ORIGINS accepts exact origins. JWT_ACCESS_TOKEN_EXPIRATION_MS and JWT_REFRESH_TOKEN_EXPIRATION_MS set lifetimes. The same-origin browser receives only readiness, the QA flag and safe diagnostic fields.

The QA operator vault is `%LOCALAPPDATA%\InfraPulse-S01-v1.clixml`, encrypted by Windows DPAPI. The user and machine that created it must retain it. The administrator and parties are created only by explicit operator provisioning. A rerun does not reset passwords. Retrieve credentials only through the local operator's secure credential tooling. A synthetic account's email uses its lower-case manifest alias at example.invalid. Never share the vault. No password is printed or sent to the browser by the launcher.

The QA-only test provider uses the operator factor key and a 30-second time step. The automation in `tests/qa.mjs` supplies the verification code. For manual evaluation use the isolated operator helper below only on a trusted private desktop. Keep clipboard history and cloud synchronization off. Paste the selected value directly into the intended field, then clear the clipboard. Do not place these values in chat or shell history.

```powershell
powershell -NoProfile -File scripts\QaInput.ps1 -Member officer -Field Password
powershell -NoProfile -File scripts\QaInput.ps1 -Member officer -Field Verification
```

Production has no approved factor adapter in this checkout. Privileged actions return 503 at the stronger verification boundary. No live authorization is implied by the QA test factor.

## Verify

Stop the normal QA launcher first. Use a separate process so temporary test settings cannot affect a later launch.

```powershell
powershell -NoProfile -File scripts\Verify.ps1 -Full
```

The suite takes several minutes including a real two-minute proof expiry. The shorter `-Browser -Transitions` variant expects built Angular and API artifacts. It exercises synthetic changes and restart verification. Test sessions are independent and new transition fixtures have unique references. No real AI inference or funds transfer is required. In SSMS select the authorized sandbox on local SQLEXPRESS using Windows authentication. Check migrations, access_grants, grant_events and delegated_tasks. Avoid selecting password, proof, token and media contents.

## Troubleshooting

* SETUP_INVALID means a required environment setting, key, origin or service address failed validation. Check the operator template and restart. QA_SETUP_FAILED means target identity, fixture or migration checks failed. Never point a failing QA launch at another database.
* SETUP_REQUIRED means the API answered but the DB or schema was unavailable. Check migration history and SQL permissions before retrying. If the API is stopped the login form remains visible with submission disabled. Start the API and select Retry.
* PORT_BUSY means the launcher refused to reuse another process. Confirm the owning operator and stop only your own run. An AI warning alone should leave login usable. Test `/api/health`, `/api/health/setup` and `/health` on the corresponding ports independently.
* If access was revoked, return to Profile and ask the organisation officer for a new grant. A role or status change invalidates existing sessions. Reinstatement does not revive ended grants.

## Recovery check, 14 December 2026

Recovered from the untracked docs/sprints/S01 directory of InfraPulse-Migrated, main at 0a2aa5a. History contained no committed S01 handoff. The working tree included 35 modified tracked files and additional implementation and local files. The hash of all 49 recorded application and build inputs matched the earlier verification exactly. No prior report or unrelated changes were discarded.

Tested again on the same Windows host with the isolated fixture. A wrong selection returned QA_TARGET_DENIED with exit 1 before connection. The isolated validator with its signing setting omitted returned SETUP_INVALID with exit 2. A live QA dry run returned 0. Two CLI provisioning passes returned 0 and reported the existing fixture and history preserved. A destructive rollback of the populated fixture was not attempted. The production secret provider and a separate human operator remain unverified.
