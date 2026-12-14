# InfraPulse architecture and technology stack

**14 December 2026 · InfraPulse-Migrated · Sprint 02 working tree**

InfraPulse coordinates infrastructure projects, contractor eligibility, work allocation and field inspections. Project managers allocate work by zone, vendors provide evidence, field engineers review it, and authorised officers oversee milestones, finance and records.

## System architecture

The business backend is a **modular monolith**. One ASP.NET Core application hosts the business modules and applies shared identity, scope and audit rules. Angular runs in the browser. A separate Python service performs image analysis and contract extraction. SQL Server is the only primary application database.

```mermaid
flowchart TB
  U["Administrator · Project manager · Vendor · Field engineer · Finance officer"] --> UI
  UI["Angular single-page application"] -->|"/api · REST and multipart"| API
  UI -->|"/ai-api · health and contract extraction"| AI
  UI -->|"Map tiles"| OSM["OpenStreetMap"]
  subgraph NET["ASP.NET Core Web API"]
    API["Authentication, controllers and authorization"] --> B["Business modules and decision checks"]
    B --> A["Transactional audit"]
    A --> DBX["InfraDb · EF Core"]
    B --> DBX
    R["Background reconciliation"] --> DBX
  end
  B -->|"Evidence bytes over HTTP"| AI["FastAPI · OpenCV"]
  AI -->|"Analysis results"| B
  DBX --> SQL[("Microsoft SQL Server 2022")]
```

The addresses below come from the local launch scripts. They describe configuration, not currently running listeners.

| Process | Local port | QA port | Entry point |
| --- | ---: | ---: | --- |
| Angular development server | 3000 | 3101 | [main.ts](../frontend/src/main.ts) |
| ASP.NET Core API | 8080 | 8181 | [Program.cs](../backend/Program.cs) |
| Python service via Uvicorn | 8014 | 8114 | [main.py](../ai-service/app/main.py) |

See [start-local.ps1](../start-local.ps1), [proxy.json](../proxy.json) and [proxy.qa.json](../proxy.qa.json). The local launcher supports starting without the optional analysis service. The direct contract extraction proxy is a separate route from the authenticated .NET evidence workflow. It needs its own access controls in any hosted deployment.

## Technology inventory

| Area | Technologies and versions | Evidence |
| --- | --- | --- |
| Browser application | Angular 20.3.36, CLI and build 20.3.43, TypeScript 5.9.3, JavaScript, RxJS 7.8.2 | [package.json](../package.json), [routes.ts](../frontend/src/routes.ts) |
| UI and state | Angular Router, HttpClient, signals, zoneless change detection, custom JavaScript view renderer, Tailwind CSS 3.4.19, Lucide 0.460.0 | [page.ts](../frontend/src/page.ts), [view.js](../frontend/src/view.js) |
| Maps and spatial data | Leaflet 1.9.4, OpenStreetMap tiles, browser geolocation, SQL Server provider with NetTopologySuite | [WorkZoneMap.js](../frontend/src/components/maps/WorkZoneMap.js), [Program.cs](../backend/Program.cs) |
| Business API | C#, ASP.NET Core on .NET 10, controller APIs, dependency injection, hosted reconciliation, HTTP clients | [InfraPulse.csproj](../backend/InfraPulse.csproj), [Delegations.cs](../backend/Delegations.cs) |
| Persistence | Entity Framework Core SQL Server 10.0.16, versioned migrations, SQL Server 2022 | [InfraDb.cs](../backend/InfraDb.cs), [migrations](../backend/Migrations) |
| Identity | JWT Bearer 10.0.16, BCrypt.Net-Next 4.0.3, HttpOnly refresh cookie, SQL-backed session rotation, role and grant policies | [Identity.cs](../backend/Identity.cs), [ScopePolicy.cs](../backend/ScopePolicy.cs), [DecisionGuard.cs](../backend/DecisionGuard.cs) |
| Analysis environment | Python 3.14.3, FastAPI 0.168.0, Uvicorn 0.56.0, Pydantic 2.14.4, OpenCV headless 5.1.0.95, NumPy 2.5.5, Pillow 13.0.0 | [QA environment pins](../ai-service/requirements-test.txt), [runtime minimums](../ai-service/requirements.txt) |
| QA | Vitest 3.2.7, Playwright 1.66.0, pytest 9.2.0, Node.js API probes, C# policy checks, PowerShell | [Verify.ps1](../scripts/Verify.ps1), [VerifyMobile.ps1](../scripts/VerifyMobile.ps1) |

## Business and data flow

1. **Identity and scope.** The API validates the access token and checks the account and live SQL session. Roles provide broad permissions. Active grants and [record filters](../backend/RecordFilters.cs) restrict project and vendor records. Privileged commands also require a fresh verification proof, operation ID and expected revision.
2. **Organisation and allocation.** [Parties.cs](../backend/Parties.cs) records legal identities, project qualifications, invitations, representatives and continuity decisions. [Assignments.cs](../backend/Assignments.cs) rechecks vendor association, work category, PIN and qualification before allocation. Specialist activation awaits the BR-06 authoritative order.
3. **Evidence.** [Evidence.cs](../backend/Evidence.cs) stores photographic bytes and metadata in SQL Server with a checksum. The browser requests analysis through `POST /api/v1/evidence/{evidenceId}/analyze`. [Vision.cs](../backend/Vision.cs) retrieves the authorised image, calls `POST /api/v1/inference/analyze` and stores analysis records. The UI reads those results through the API.
4. **Review and governance.** Human inspection, corrective action, milestones and financial review remain in the .NET backend. [Audit.cs](../backend/Audit.cs) maintains a sequenced hash chain. [Assurance.cs](../backend/Assurance.cs) manages holds. [Reports.cs](../backend/Reports.cs) checks the requester and current scope at retrieval.

## What the analysis service does

The [pipeline](../ai-service/app/services/inference_pipeline.py) checks image quality and uses OpenCV processing for candidate defect detection, segmentation and depth estimates. The [contract extractor](../ai-service/app/services/contract_document_extractor.py) matches domain-specific text patterns. These outputs support human decisions. The inspected implementation does not establish trained-model accuracy or calibrated physical measurements.

## Verified environment and limits

The [Sprint 02 verification report](sprints/S02/VERIFICATION.md) records SQL Server Express 16.0.1220.3, seven applied migrations, 74 application tables and 200 foreign keys in the isolated sandbox. This describes QA. Production hosting, real verification factors, live financial integration and physical-device acceptance remain unverified. No historical transfer was performed.
