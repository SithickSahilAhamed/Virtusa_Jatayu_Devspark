# Technology, architecture and database report

**InfraPulse · 14 December 2026 · main @ 0a2aa5a**  
[Status](PROJECT_STATUS_REPORT.md) · [Stack and schema](TECH_STACK_REPORT.md) · [Feature matrix](FEATURE_COMPLETION_MATRIX.md) · [Tests](TESTING_REPORT.md) · [Work queue](REMAINING_TASKS.md)

## Runtime boundary

The rebuilt application is a single Angular browser client, one ASP.NET Core process with feature controllers and one Python service. SQL Server is the only primary application store identified. No active PostgreSQL, SQLite, EF in-memory or browser mock persistence provider was identified in the reachable application. The historical transfer utility explicitly contains a PostgreSQL reader. Example content, demo seeding, browser-only calculations and test mocks still exist.

```text
Browser on port 3000
  Angular router → PageView → ApplicationView / AngularTree → service adapters
    /api → ASP.NET Core on loopback 8080 → InfraDb / EF Core → SQL Express
                |                           ↑                Windows auth
                +→ named Vision client → FastAPI 8014 → CPU OpenCV / text rules
    /ai-api → FastAPI through the development proxy, including health checks
    Leaflet → external OpenStreetMap tiles
    Some evidence error paths → external sample images
```

The read audit redirected the browser's API requests to a separate Release process on 8084 serving the existing migrated QA database. No listener change is needed in source for this test. The direct Python path and the .NET path have different access controls.

## Installed and declared versions

| Layer | Technology and version | Where to check |
|---|---|---|
| Browser build | Node 22.16.0, npm 10.9.2, Angular CLI and build 20.3.43, compiler and runtime 20.3.36 | package.json, package-lock.json, angular.json |
| Rendering | Angular standalone router, HttpClient and signals, TypeScript 5.9.3, JavaScript ES2022, RxJS 7.8.2 | frontend/src/main.ts, frontend/tsconfig.json |
| Styles and maps | Tailwind CSS 3.4.19, PostCSS 8.5.35, Autoprefixer 10.7.1, Leaflet 1.9.4, Lucide 0.460.0 | tailwind.config.cjs, frontend/src/styles, components/maps/WorkZoneMap.js |
| Browser tooling | Playwright 1.66.0, pixelmatch 8.0.0 and pngjs 7.0.0 installed. Vitest 4.1.12 from local reference dependencies | package.json, sql-browser.mjs, ignored reference/node_modules |
| API | .NET SDK 10.0.405, ASP.NET Core Web SDK target net10.0, C# controllers | backend/InfraPulse.csproj, backend/Program.cs |
| Data | EF Core SQL Server, Design, SQL Server NetTopologySuite and local EF CLI 10.0.16 | backend/InfraPulse.csproj, dotnet-tools.json, backend/InfraDb.cs |
| Auth and media | JwtBearer 10.0.16, BCrypt.Net-Next 4.0.3, MetadataExtractor 2.9.0, System.Drawing.Common and Microsoft.Bcl.Cryptography 10.0.16 | backend/InfraPulse.csproj, Identity.cs, Evidence.cs |
| Database and access | SQL Server 2022 Express 16.0.1220.3, compatibility 160, Windows authentication, ODBC Driver 17, pyodbc 5.5.0, sqlcmd | SSMS-Verify.sql, transfer.py:1-39, live catalogs |
| AI HTTP | Python 3.14.3, FastAPI 0.168.0, Pydantic 2.14.4, Uvicorn 0.56.0, python-multipart 0.0.34 | ai-service/requirements.txt and installed environment |
| Vision and tests | opencv-python-headless 5.1.0.95, Pillow 13.0.0, pytest 9.2.0, httpx 0.29.0 | ai-service/app/services, ai-service/tests |
| Hosting | Windows PowerShell launchers, Angular development server, local Kestrel and Uvicorn. No verified cloud environment | start-local.ps1, start-api.ps1, proxy.json, LOCAL_SETUP.md |

JavaScript versions were compared with installed packages and the lockfile. Python requirements are lower bounds, including python-dotenv. The Windows .NET and Python environments are outside Git. The optional psycopg import is inside the transfer function. Its live source connection was not tested.

## Folder map and boundaries

| Tracked scope | Files | Responsibility |
|---|---:|---|
| frontend/ | 148 | index.html, public asset, tsconfig, src with pages, layouts, components, hooks, services, auth, routing, rendering, tests, fixtures and type remnants |
| backend/ | 45 | Program, identity, permissions, domain controllers and services, request DTOs, InfraDb, seed routines, project definition and nine migration/snapshot files |
| ai-service/ | 25 | app/main.py, API routers, request/response schemas, model metadata, processing services, tests and Python requirements |
| Root | 46 | Eight original Markdown documents, Angular and tool manifests, proxy, launch scripts, schema snapshots, transfer and restart checks, route inventories and 19 JavaScript harnesses |

The existing parity, mapping and test documents describe earlier work. The controller ledger in [the matrix](FEATURE_COMPLETION_MATRIX.md) is based on code and matched results. Local-only files such as reference sources, local.js, JSON test runs, logs, visual comparisons, installed packages and the untracked AI Dockerfile do not ship with this commit. The adjacent legacy Java/React project's workflows and Compose files are outside the release tree.

## Frontend execution

1. `frontend/src/main.ts` bootstraps a standalone zoneless component. `routes.ts` defines a root redirect and 35 component paths including login, access denial, aliases and a wildcard. The LandingPage wrapper is declared but lacks a matching route.
2. `frontend/src/page.ts:14-54` maintains auth and theme as computed signals and maps the active route into the shared shell. ProtectedRoute checks the session. PermissionGuard handles route claims. Initial destinations vary by role. Sidebar and navigation filtering are presentation controls.
3. `frontend/src/view.js` builds a custom component tree on Angular Renderer2 with scoped state, local signals and disposal. Many converted pages are JavaScript element expressions. This is Angular with a custom view layer. No React runtime is required by the rebuilt package. `allowJs` is enabled and `strict` is false. Type safety and conventional Angular template checking are limited.
4. `frontend/src/services/api.js:6-33` handles JSON, multipart bodies, blob responses, cookies, an in-memory bearer, a shared refresh attempt on 401, one retry and a default 60 second timeout. Memory here holds session state. Persistent entities are fetched through HTTP. `records.js` retrieves pages of 50 and creates preview object URLs.
5. `pages/ProjectsPage.js:149` checks name, client, location, PIN, dates and a positive budget. `pages/VendorsPage.js:108` checks contacts, email, PIN and selected categories. `backend/Requests.cs` uses required, length, enum pattern and range annotations. Validation exists on both sides. Consistency across all forms and invalid input paths was not exercised.
6. `pages/OverviewPage.js:65-104` allows partial widget loading and converts some errors to null, making unavailable metrics hard to distinguish from empty ones. `components/maps/WorkZoneMap.js:214` requests external tiles. `pages/EvidencePage.js:19-33,352` can substitute an external image on failure. Test fixtures in `frontend/src/tests/data` were outside the application import graph. A real API path does not make a replaced photograph authentic.

## API, identity and consistency

- `backend/Program.cs:11-32` registers a scoped SQL Server context with NetTopologySuite, scoped services, a named 30 second Vision HTTP client and controller JSON options. Attribute routes include both legacy and versioned forms. Some controllers share an authorization, query and save base in `Portfolio.cs`. A significant amount of domain logic lives directly in action methods.
- `Identity.cs:94-167` checks the live database on health, implements registration with a server-assigned default role, sign-in and refresh rotation. BCrypt uses cost 12. Default access and refresh lifetimes are 15 minutes and seven days. Refresh tokens have SQL state and rotation uses locking. The browser cookie is HttpOnly with SameSite Lax and a restricted path. The local cookie code does not explicitly set Secure.
- `Program.cs:34-81` validates signing key and lifetime, looks up the active user in SQL per token and rebuilds role and permission claims. `Permissions.cs` maps platform admin, manager, finance, field engineer and vendor to 63, 47, 19, 25 and 21 grants respectively. Composite policies allow alternative permissions. Scope checks also occur in action code. Explicit issuer and audience validation are off. The fallback signing key is generated on process startup, so existing access tokens may stop working after restart.
- `Program.cs:26-33,83-95` formats model errors and ApiFailure responses, handles 401/403 and logs unexpected failures behind a generic 500. Downloads, health and Python errors have different response formats. `ai-service/app/api/intelligence.py` can include exception details in an HTTP error.
- `Assignments.cs` and `Finance.cs` use transactions and locks in key transitions. `Portfolio.cs:26-41` saves in a business transaction, calls audit and then commits. `Audit.cs:29-55` opens a different scope, context and transaction for the audit chain. The independent event can commit before the business transaction finishes. A rollback after that point could leave an event describing an uncommitted change. No failure was injected. The global chain head also serializes writers.

## Workflow data paths

| Path | Stored state and response | Integration gap |
|---|---|---|
| Project → contractor → zone → assignment | Portfolio.cs, Vendors.cs, Zones.cs, Dependencies.cs and Assignments.cs join projects, associations, boundaries and work states. Angular retrieves codes and activities. | Some update methods have no visible caller. Confirm role and ownership at each handoff. |
| Evidence → analysis → inspection | Evidence.cs receives photos and metadata, SQL holds originals and previews. Vision.cs sends bytes to Python and persists inference, quality and detections. Reviews.cs stores inspector checklists and outcomes. | No confirmed UI trigger for the initial assessment or measurement verification. Review can start from previously prepared records. |
| Rework → verification | Reviews.cs, CorrectiveActions.cs and Measurements.cs link reviews, issues, rework evidence and measurements. | Open escalations have no verified closure flow. |
| Agreement → milestone → invoice → settlement | Agreements.cs, Milestones.cs, PaymentRequests.cs and Finance.cs store terms, validation, requests, decisions and simulated postings. | Angular exposes late stages on existing requests. No live money movement or complete browser origination was found. |
| Worker → assignment → attendance | Workers.cs records consents, reviews, credentials, project assignments, site access and safety incidents. | Evidence of a stored document reference is insufficient to prove retrievable worker file bytes. The displayed QR is illustrative. |
| Contract → defects → risk | Contracts.cs, Defects.cs and Risk.cs store requirements, links, similarity candidates, alerts and scores. | Existing seeded links cannot establish automated propagation. The helpers in IntelligenceOrchestration.cs have no identified callers. |
| Oversight → export | Dashboard.cs, Analytics.cs, VendorAnalytics.cs and Reports.cs aggregate SQL rows. Export jobs include CSV output. Audit.cs exposes event and chain checks. | Some operations materialize full lists. Export generation is synchronous. No scale benchmark or independent immutable log was observed. |

## AI and third parties

The live registry reported `infrapulse-cv-v1` on CPU. `ai-service/app/services/inference_pipeline.py` orchestrates processing. `image_quality_service.py` uses image metrics such as Laplacian sharpness and a perceptual hash. `detection_service.py:31,74,110,140` uses thresholds, contours, Canny and Sobel operations. `depth_segmentation_service.py` estimates regions from image signals. These are working computer vision heuristics. No trained weights, calibrated depth sensor, labeled validation results or error bounds were found in the tracked service. The model name alone does not establish accuracy.

`api/intelligence.py:16-54` reads uploaded content before enforcing a 25 MiB check and decodes it as UTF-8 with errors ignored. There is no demonstrated PDF layout, DOCX or OCR extraction. `services/contract_document_extractor.py:167` can invent defaults for unrelated text. `services/defect_intelligence_service.py` computes similarity. `backend/DefectService.cs:55-58` maps a probable match to HumanConfirmed even though `Defects.cs` has a separate manual action. `backend/Risk.cs:26,87,131` applies weights and defaults. The browser depth gradient and authenticity hints are separate from the Python computation.

External dependencies include browser access to map tiles and some stock images. Those requests were blocked during browser tests. No external object store, hosted inference provider or bank connector was verified. FastAPI defaults to broad CORS in `app/main.py` and no equivalent .NET role enforcement was found on those routers. Keep its trust boundary explicit when deploying.

## Database connectivity and model

Both `InfraPulse_Migrated_20261214` (primary) and `InfraPulse_Migrated_QA_20261214` (QA) were ONLINE at `.\SQLEXPRESS` with compatibility 160 and AUTO_CLOSE disabled. Integrated connections worked through sqlcmd and pyodbc. For SSMS use Database Engine, that instance, Windows Authentication, select the intended migrated database and open `SSMS-Verify.sql`. Its guard restricts it to those two databases. The SSMS GUI itself was not operated. These are dated database names. An additional database named simply InfraPulse is not required by the current default.

**Catalog verification per database.** 64 application tables, 837 columns, 64 primary keys, 169 foreign keys, 315 secondary indexes including 33 unique indexes, 3 check constraints and 21 named sequences. No disabled or untrusted FK or check was returned. The transfer checker compares 221 named ordinary indexes and 33 unique definitions including ordered key columns. The 315 total includes additional indexes. This check does not prove complete equivalence of data types, collations, filter predicates, every default or domain rules.

`backend/InfraDb.cs` maps EF entities. Both databases have the following `dbo.__EFMigrationsHistory` entries with product version 10.0.16. This tracking table is excluded from the counts.

| Migration under backend/Migrations | Purpose |
|---|---|
| 20261214080757_InitialInfraPulse | Baseline relational model |
| 20261214084918_CorrectEvidenceStatusIndex | Removes an inappropriate unique index on duplicate_status |
| 20261214094927_SqlPersistence | Department and duty station on users, original and preview bytes on work evidence, document bytes on contract documents |
| 20261214095840_PersistReviewChecklist | checklist_json on human inspection reviews |

The EF snapshot had no pending model changes. `schema.json` supplies 831 original columns. The six added columns account for the difference to 837. The application stores photographs and contracts in SQL, which increases backup size and query cost. SQL media hashes matched all 10 originals and 3 documents in QA. There were 10 previews. Primary had no uploaded media to verify.

### Complete table catalog

Snapshot from `SSMS-Verify.sql`. PK lists the key columns. FK, IX and CK count outgoing foreign keys, secondary indexes and check constraints. P and Q are partition row estimates at the inspection time for primary and QA. Session and audit counts can change during sign-in. Relationships list source column → target table and column from `schema.json`, reconciled by `transfer.check`. No row contents or personal records are reproduced.

| Table | Columns | PK | FK | IX | CK | P | Q | Outgoing relationships |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ai_detections | 8 | id | 1 | 2 | 0 | 0 | 45 | inference_id → ai_inferences.id |
| ai_image_quality | 9 | id | 1 | 1 | 0 | 0 | 3 | inference_id → ai_inferences.id |
| ai_inferences | 16 | id | 4 | 6 | 0 | 0 | 3 | evidence_id → work_evidence.id, project_id → projects.id, assignment_id → work_assignments.id, created_by → users.id |
| analytics_report_jobs | 13 | id | 1 | 4 | 0 | 0 | 21 | requested_by → users.id |
| audit_chain_heads | 5 | id | 0 | 1 | 0 | 1 | 1 | — |
| audit_events | 26 | id | 1 | 11 | 0 | 13 | 641 | actor_id → users.id |
| authentication_audit | 9 | id | 0 | 3 | 0 | 2015 | 562 | — |
| contract_documents | 14 | id | 2 | 3 | 0 | 0 | 3 | contract_id → project_contracts.id, uploaded_by → users.id |
| contract_requirement_evidence | 16 | id | 5 | 6 | 0 | 0 | 3 | requirement_id → contract_requirements.id, evidence_id → work_evidence.id, assignment_id → work_assignments.id, measured_by → users.id, waived_by → users.id |
| contract_requirements | 23 | id | 4 | 7 | 0 | 4 | 25 | contract_id → project_contracts.id, project_id → projects.id, work_zone_id → work_zones.id, approved_by → users.id |
| corrective_action_evidence | 7 | id | 3 | 3 | 0 | 0 | 3 | corrective_action_id → corrective_actions.id, evidence_id → work_evidence.id, submitted_by → users.id |
| corrective_actions | 21 | id | 6 | 8 | 0 | 0 | 3 | assessment_id → quality_assessments.id, assignment_id → work_assignments.id, finding_id → quality_assessment_findings.id, vendor_id → vendors.id, assigned_inspector_id → users.id, created_by → users.id |
| defect_history_events | 9 | id | 2 | 2 | 0 | 2 | 20 | defect_id → infrastructure_defects.id, actor_id → users.id |
| defect_similarity_candidates | 9 | id | 2 | 2 | 0 | 1 | 22 | defect_id → infrastructure_defects.id, candidate_defect_id → infrastructure_defects.id |
| financial_approval_decisions | 10 | id | 3 | 4 | 0 | 0 | 12 | payment_request_id → vendor_payment_requests.id, reviewer_id → users.id, previous_decision_id → financial_approval_decisions.id |
| financial_transactions | 10 | id | 1 | 3 | 0 | 0 | 12 | payment_authorization_id → payment_authorizations.id |
| human_inspection_decisions | 11 | id | 5 | 6 | 0 | 0 | 12 | review_id → human_inspection_reviews.id, assessment_id → quality_assessments.id, assignment_id → work_assignments.id, reviewer_id → users.id, previous_decision_id → human_inspection_decisions.id |
| human_inspection_reviews | 13 | id | 3 | 6 | 0 | 0 | 13 | assessment_id → quality_assessments.id, assignment_id → work_assignments.id, reviewer_id → users.id |
| infrastructure_defects | 24 | id | 6 | 10 | 0 | 4 | 10 | evidence_id → work_evidence.id, assignment_id → work_assignments.id, project_id → projects.id, work_zone_id → work_zones.id, vendor_id → vendors.id, reviewed_by → users.id |
| inspection_escalations | 12 | id | 4 | 5 | 0 | 0 | 3 | assessment_id → quality_assessments.id, review_id → human_inspection_reviews.id, escalated_by → users.id, assigned_reviewer_id → users.id |
| invoice_verifications | 6 | id | 2 | 2 | 0 | 0 | 6 | payment_request_id → vendor_payment_requests.id, verified_by → users.id |
| milestone_verifications | 8 | id | 2 | 3 | 0 | 0 | 28 | milestone_id → project_milestones.id, verified_by → users.id |
| milestone_work_assignments | 4 | id | 2 | 3 | 0 | 0 | 8 | milestone_id → project_milestones.id, assignment_id → work_assignments.id |
| payment_authorizations | 17 | id | 5 | 10 | 0 | 0 | 6 | payment_request_id → vendor_payment_requests.id, project_id → projects.id, milestone_id → project_milestones.id, vendor_id → vendors.id, authorized_by → users.id |
| payment_request_documents | 7 | id | 2 | 2 | 0 | 0 | 6 | payment_request_id → vendor_payment_requests.id, uploaded_by → users.id |
| physical_measurements | 19 | id | 3 | 5 | 0 | 0 | 12 | assessment_id → quality_assessments.id, finding_id → quality_assessment_findings.id, inspector_id → users.id |
| project_contracts | 15 | id | 3 | 5 | 0 | 1 | 4 | project_id → projects.id, contractor_id → vendors.id, uploaded_by → users.id |
| project_manager_assignments | 6 | id | 3 | 3 | 0 | 8 | 14 | project_id → projects.id, manager_id → users.id, assigned_by → users.id |
| project_milestones | 21 | id | 5 | 8 | 0 | 0 | 8 | project_id → projects.id, agreement_id → vendor_agreements.id, vendor_id → vendors.id, created_by → users.id, approved_by → users.id |
| project_risk_alerts | 20 | id | 6 | 9 | 0 | 2 | 5 | assessment_id → project_risk_assessments.id, project_id → projects.id, work_zone_id → work_zones.id, vendor_id → vendors.id, work_assignment_id → work_assignments.id, resolved_by → users.id |
| project_risk_assessments | 14 | id | 2 | 4 | 0 | 1 | 4 | project_id → projects.id, work_zone_id → work_zones.id |
| project_vendors | 8 | id | 3 | 4 | 0 | 8 | 14 | project_id → projects.id, vendor_id → vendors.id, associated_by → users.id |
| projects | 19 | id | 2 | 7 | 2 | 8 | 14 | project_manager_id → users.id, created_by → users.id |
| quality_assessment_findings | 14 | id | 3 | 4 | 0 | 0 | 65 | assessment_id → quality_assessments.id, criterion_id → quality_inspection_criteria.id, evidence_id → work_evidence.id |
| quality_assessments | 18 | id | 4 | 6 | 0 | 0 | 13 | assignment_id → work_assignments.id, template_id → quality_inspection_templates.id, predecessor_assessment_id → quality_assessments.id, created_by → users.id |
| quality_inspection_criteria | 12 | id | 1 | 3 | 0 | 9 | 9 | template_id → quality_inspection_templates.id |
| quality_inspection_templates | 13 | id | 0 | 2 | 0 | 5 | 5 | — |
| refresh_tokens | 7 | id | 1 | 3 | 0 | 1952 | 552 | user_id → users.id |
| system_metadata | 5 | id | 0 | 1 | 0 | 2 | 2 | — |
| users | 13 | id | 0 | 4 | 0 | 5 | 11 | — |
| vendor_agreement_versions | 13 | id | 3 | 4 | 0 | 0 | 10 | agreement_id → vendor_agreements.id, changed_by → users.id, approved_by → users.id |
| vendor_agreements | 18 | id | 3 | 6 | 0 | 0 | 8 | project_id → projects.id, vendor_id → vendors.id, created_by → users.id |
| vendor_payment_requests | 19 | id | 6 | 10 | 0 | 0 | 6 | project_id → projects.id, agreement_id → vendor_agreements.id, milestone_id → project_milestones.id, vendor_id → vendors.id, finance_reviewer_id → users.id, created_by → users.id |
| vendor_performance_snapshots | 18 | id | 3 | 4 | 0 | 0 | 0 | vendor_id → vendors.id, project_id → projects.id, scoring_configuration_id → vendor_scoring_configurations.id |
| vendor_scoring_configurations | 11 | id | 1 | 2 | 0 | 1 | 7 | created_by → users.id |
| vendor_service_categories | 2 | vendor_id,service_category | 1 | 1 | 0 | 6 | 18 | vendor_id → vendors.id |
| vendors | 19 | id | 2 | 7 | 0 | 3 | 9 | user_id → users.id, created_by → users.id |
| work_assignments | 24 | id | 5 | 15 | 1 | 14 | 17 | project_id → projects.id, work_zone_id → work_zones.id, vendor_id → vendors.id, created_by → users.id, released_by → users.id |
| work_evidence | 42 | id | 7 | 19 | 0 | 0 | 10 | project_id → projects.id, work_zone_id → work_zones.id, assignment_id → work_assignments.id, vendor_id → vendors.id, uploaded_by → users.id, reviewed_by → users.id, duplicate_of_evidence_id → work_evidence.id |
| work_type_dependencies | 11 | id | 1 | 4 | 0 | 4 | 7 | project_id → projects.id |
| work_zones | 18 | id | 2 | 8 | 0 | 17 | 20 | project_id → projects.id, created_by → users.id |
| worker_access_suspensions | 9 | id | 2 | 3 | 0 | 1 | 9 | worker_id → workers.id, imposed_by → users.id |
| worker_approvals | 6 | id | 2 | 2 | 0 | 3 | 11 | worker_id → workers.id, reviewer_id → users.id |
| worker_certifications | 12 | id | 2 | 5 | 0 | 4 | 12 | worker_id → workers.id, verified_by → users.id |
| worker_consents | 8 | id | 2 | 2 | 0 | 3 | 11 | worker_id → workers.id, recorded_by → users.id |
| worker_documents | 11 | id | 2 | 3 | 0 | 2 | 10 | worker_id → workers.id, uploaded_by → users.id |
| worker_identity_verifications | 9 | id | 2 | 3 | 0 | 4 | 12 | worker_id → workers.id, verified_by → users.id |
| worker_incidents | 15 | id | 5 | 8 | 0 | 1 | 9 | project_id → projects.id, work_zone_id → work_zones.id, worker_id → workers.id, reported_by → users.id, assigned_investigator_id → users.id |
| worker_notifications | 8 | id | 1 | 2 | 0 | 0 | 8 | recipient_user_id → users.id |
| worker_project_assignments | 11 | id | 5 | 6 | 0 | 2 | 10 | worker_id → workers.id, project_id → projects.id, work_zone_id → work_zones.id, vendor_id → vendors.id, assigned_by → users.id |
| worker_qr_credentials | 9 | id | 2 | 5 | 0 | 2 | 18 | worker_id → workers.id, issued_by → users.id |
| worker_site_access | 11 | id | 4 | 7 | 0 | 2 | 42 | worker_id → workers.id, project_id → projects.id, work_zone_id → work_zones.id, recording_officer_id → users.id |
| worker_vendor_associations | 7 | id | 2 | 3 | 0 | 5 | 13 | worker_id → workers.id, vendor_id → vendors.id |
| workers | 15 | id | 1 | 5 | 0 | 5 | 13 | created_by → users.id |

### Historical transfer boundary

`transfer.py:1-39` validates the SQL layout. Its rehearsal mode can create a disposable database and roll back DDL. That mode was not invoked for this audit. The separate import branch requires approval, a source DSN and a new restricted target name. It requests a read-only repeatable PostgreSQL snapshot, compares source column names, loads rows and media, checks file paths and hashes, attempts to preserve IDs and sequence positions, checks counts, re-enables constraints with validation and commits or rolls back the destination data transaction. Database creation occurs outside that transaction. A failed run can leave an empty target.

There was no approved PostgreSQL/PostGIS snapshot or associated media export. No historical row was transferred. Date and geometry conversions, actual sequence behavior, unsupported media, cross-system totals, rollback and the initialized application against imported data are unverified. The utility is one-time tooling. Neither EF nor FastAPI requires a PostgreSQL service during normal application operation.

## Launch configuration and deployment

`start-local.ps1` starts missing local processes. `start-api.ps1:8-14` attempts to read an ignored reference when local.js is missing or demo seeding is requested. `Bootstrap.cs` opts into ProjectSeed, WorkerSeed and IntelligenceSeed through SEED_DEMO_DATA. Existing listeners can mask stale binaries. Use the version and the selected database to identify a test environment.

Configuration keys include `ConnectionStrings__InfraPulse`, `SERVER_PORT`, `AI_SERVICE_URL`, `INFRAPULSE_JWT_SECRET`, `JWT_ACCESS_TOKEN_EXPIRATION_MS`, `JWT_REFRESH_TOKEN_EXPIRATION_MS` and `CORS_ALLOWED_ORIGINS`. No secrets are reproduced. Local defaults include integrated SQL authentication, trusting the server certificate, HTTP loopback and development CORS origins. There is no demonstrated release configuration for trusted TLS, service identities, secrets, persistent key rotation, hosted reverse proxy, health monitoring, capacity, backups or automated rollbacks. See the [test evidence and risk review](TESTING_REPORT.md).
