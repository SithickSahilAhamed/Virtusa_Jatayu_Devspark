# Feature completion matrix

**InfraPulse · 14 December 2026 · main @ 0a2aa5a**  
[Status](PROJECT_STATUS_REPORT.md) · [Stack and schema](TECH_STACK_REPORT.md) · [Feature matrix](FEATURE_COMPLETION_MATRIX.md) · [Tests](TESTING_REPORT.md) · [Work queue](REMAINING_TASKS.md)

✅ Completed and verified · 🟡 Partially implemented · 🔵 Implemented but not tested · 🟠 Mock data or placeholder implementation · ❌ Not implemented · 🔴 Broken or non-functional

## Scope and scoring

**86/130 points · 66.2%**. A green mark covers the narrow function named in that row. A route can return records while the workflow remains incomplete. The lists below distinguish page integration, individual API calls, test fixtures and release gaps. The six columns requested for progress tracking appear in the [status report](PROJECT_STATUS_REPORT.md).

### How to read the score

Each of 26 equally weighted capabilities earns one point per demonstrated condition. The five positions in the matrix are **I** for implemented core logic, **C** for a connected user or operator path covering the named task, **D** for durable state or verified data retrieval, **T** for a specific successful task test and **E** for an integrated acceptance flow including an important failure case or a verified persistence check. A 1 means earned. A 0 means missing, unverified or contradicted. A partially connected API can earn I and D while lacking C. Navigation gets no D credit because mobile continuity failed. Read screens need an observed data binding for T, or another successful functional check. A single HTTP 200 never earns E.

Local historical tests count where their assertions and results can be traced. The E gate is deliberately narrow. In the configured environment, role sign-in and denial, evidence upload through reload and integrity, and SQL schema through restart meet that gate. Delivery from a new checkout has its own score. Simulated settlement earns credit only for the simulation. No points are added for a future treasury integration. All weights are equal because no agreed effort-weighted backlog or sign-off criteria were supplied. This is an audit estimate of demonstrated capability. It cannot measure hours spent or production safety.

| Area and purpose | I C D T E | Score | Implementation and integration | Test evidence | Remaining work | File anchors |
| --- | --- | --- | --- | --- | --- | --- |
| ✅ M01 Identity and session · Sign in, renew and sign out | 1 1 1 1 1 | 100% | SQL users, BCrypt, expiring bearer and rotating refresh sessions. Five role buttons authenticated. | 6 fresh logins, api and persistence suites | Standalone login boot failure is scored under delivery. Revalidate session expiry and revocation across devices. | Identity.cs:105-167, Program.cs:34-81, auth/AuthProvider.js |
| 🟡 M02 Navigation and responsiveness · Reach authorized destinations on desktop and phone | 1 1 0 1 0 | 60% | Router, shared shell, role-filtered menus and access-denied views. Desktop route gates agreed with issued claims. | 204 route visits, 25 permission redirects | 33 phone routes overflow. Check keyboard navigation and alias refresh. | routes.ts, page.ts:39-55, components/layout |
| 🟡 M03 Profiles and administration · Maintain operators without privilege escalation | 1 1 1 1 0 | 80% | Self edit, personal activity, admin create, change role or status. Server chooses the role on public registration. | SQL name match and prior profile reload, coverage and persistence | No public registration page found. Exercise provisioning and stale sessions in the browser. | Identity.cs:187-230, pages/ProfilePage.js, pages/UserManagementPage.js |
| 🟡 M04 Dashboard and search · Monitor progress and find records | 1 1 1 1 0 | 80% | Summary, filters, distribution, dependency monitoring, workload, timeline and project lookup have HTTP data sources. | Live dashboard GETs, dashboard suite | Null-on-error handlers can mask failed widgets. Reconcile totals and test filter changes and search navigation. | Dashboard.cs:64-396, pages/OverviewPage.js:65-104, components/layout/TopNavbar.js |
| 🟡 M05 Project portfolio · Create and manage projects, managers and associations | 1 1 1 1 0 | 80% | Project detail, status transitions, manager assignment, linking and removing contractors and activity views exist. | 8 visible project codes, portfolio and coverage | Repeat create through edit and removal using UI. Check required fields, invalid transitions and project scope. | Portfolio.cs, pages/ProjectsPage.js, pages/ProjectDetailPage.js |
| 🟡 M06 Contractors · Maintain vendor records and associations | 1 1 1 1 0 | 80% | Directory, create, details, edits, statuses and vendor history call SQL-backed endpoints. | 8 vendor codes matched, coverage | Prove contact validation, duplicate errors and inactive vendor behavior end to end. | Vendors.cs, Portfolio.cs, pages/VendorDetailPage.js |
| 🟡 M07 Zones and maps · Define and locate work areas | 1 0 1 1 0 | 60% | Zone list, map, project filters, location validation and create path. SQL stores coordinates and boundary data. | 20 zone codes matched, portfolio | Update and status methods lack a page call. Tile access depends on network. Test boundary editing and accessibility. | Zones.cs, pages/WorkZonesPage.js:54-267, components/maps/WorkZoneMap.js:214 |
| 🟡 M08 Work allocation · Assign, accept, start, cancel and release work | 1 1 1 1 0 | 80% | Server validates allocation and locks zone during creation. Vendor and staff lists, transitions and prerequisite release are connected. | 10 codes matched, dashboard, coverage and payments | No general edit call found for updateAssignment. Verify a full role handoff in browsers. | Assignments.cs:144-355, pages/WorkAllocationPage.js, pages/VendorWorkPage.js |
| 🟡 M09 Dependency rules · Enforce ordering of work types | 1 0 1 1 0 | 60% | List, create, enable or disable and assignment validation exist. | GET and prior api/coverage checks | Rule edit and applicable-rules methods have no active callers. Mobile width exceeded by 181 px. | Dependencies.cs, pages/WorkDependenciesPage.js:42-115 |
| ✅ M10 Photographic evidence · Upload, retrieve, check integrity and review photos | 1 1 1 1 1 | 100% | Bytes and previews in SQL. Authenticated file, geofence, exact and perceptual duplicate handling and audit records are implemented. | 7 codes and previews, 10 stored hashes, evidence suite and prior SQL browser flow | Withdrawal API lacks a confirmed UI action. Field camera, adverse GPS and preview claims need separate acceptance. | Evidence.cs:163-370, components/EvidenceImage.js, pages/EvidencePage.js |
| 🟡 M11 Vision processing · Assess image quality and identify candidate defects | 1 1 1 1 0 | 80% | OpenCV CPU analysis, quality measures, detections and persistence. Model registry and stored-analysis endpoints exist. | 22 Python suite passes overall, evidence suite, SQL detections | No representative labeled field validation. Depth and confidence are heuristics. Require human review. | Vision.cs, ai-service/app/services/inference_pipeline.py, components/evidence/EvidencePreviewModal.js |
| 🟡 M12 QA assessment and inspection · Evaluate templates and record inspector decisions | 1 0 1 1 0 | 60% | Template-based rule engine, human queue, assignment, checklist, notes, measurements and decisions exist. | 13 queue codes and 1 selected review, prior checklist reload, quality/reviews | No active initial assessment creation or measurement-verification caller found. Prove the complete visual flow and replace illustrative heatmap. | Quality.cs:96-182, Reviews.cs:171-305, Measurements.cs, pages/InspectionWorkspacePage.js |
| 🟡 M13 Disputes and remediation · Escalate disagreements and verify rework | 1 0 1 1 0 | 60% | Review escalation, corrective actions, vendor evidence submission and recheck use SQL. | 3 action codes and 3 escalations, reviews suite | No dedicated escalation resolution endpoint identified. Test partial failures between decision and follow-up. | Reviews.cs:297-305, CorrectiveActions.cs, pages/VendorCorrectiveActionsPage.js |
| 🟡 M14 Commercial setup and claims · Set terms, associate work with milestones and submit claims | 1 0 1 0 0 | 40% | Agreement versions, milestone CRUD, eligibility, claim submission and clarification exist in the API. | 8 milestones matched, finance and payments suites | No connected browser path found for creating these records, submitting an invoice or answering clarification. Cover disputes and scope. | Agreements.cs, Milestones.cs, PaymentRequests.cs:157-196 |
| 🟡 M15 Finance review and simulation · Review invoices and authorize eligible simulated settlement | 1 0 1 1 0 | 60% | Finance rules, invoice verification, decisions, transaction locks, idempotency and simulated ledger postings. Final action wired to Angular. | 12 simulated transactions, payments/concurrency and prior finance browser run | The review queue, invoice and decisions were prepared by API. No real funds integration. Validate approval separation. | Finance.cs:12-190, pages/MilestonesPage.js:20-72 |
| 🟡 M16 Worker lifecycle · Register, approve, certify and assign personnel | 1 0 1 1 0 | 60% | SQL worker directory, consent, sponsor, approval, suspension, certification entry and assignment paths. | 13 worker codes matched, worker suite | Document upload and review, verification and certification verification lack active page calls. Prove lifecycle in browser. | Workers.cs:226-358, pages/workertrust/WorkerTrustDashboardPage.js, pages/workertrust/WorkerDetailModal.js |
| 🟡 M17 Site attendance and safety · Control entry, track exits and report incidents | 1 0 1 1 0 | 60% | Typed worker code or token, check-in/out, headcount, attendance history and incidents use APIs. | 42 site-access rows and 9 incidents, worker suite | Displayed QR is an icon. No camera decoding path found. Incident resolution service lacks a caller. Validate real gate operation. | Workers.cs:370-470, pages/workertrust/WorkerDetailModal.js:280, pages/workertrust/WorkerTrustDashboardPage.js:813-838 |
| 🟡 M18 Contracts and requirements · Extract, review and relate specifications to evidence | 1 0 1 0 0 | 40% | Project documents, rule extraction, approval/rejection, measurement and waiver are coded. Text extraction and document bytes work locally. | 4 contract codes matched, 3 document hashes, neutral-input failure | Unrelated text creates defaults. Binary document parsing is inadequate. Evidence linking helper has no call site. Test new project without preset links. | Contracts.cs:96-240, IntelligenceOrchestration.cs, ai-service/app/api/intelligence.py |
| 🟡 M19 Defects and recurrence · Track defects and review similarity candidates | 1 0 1 0 0 | 40% | Read, status, similarity and confirmation services implemented. OpenCV outputs can inform manual review. | Historical intelligence suite and Python comparison tests | Automatic creation helper is not called. Algorithm can populate HumanConfirmed. Separate suggestions from explicit decisions. | DefectService.cs:46-62, Defects.cs, IntelligenceOrchestration.cs, pages/intelligence/components/DefectDetailModal.js |
| 🟡 M20 Risk alerts · Prioritize project risks and resolve alerts | 1 1 1 0 0 | 60% | Formula-driven evaluation with alert state APIs and project-scoped UI tabs. | Fresh summary/alert GETs and historical intelligence suite | Fixed/default inputs and no validated forecast. Prove on-demand evaluation and resolution from UI using real outcomes. | Risk.cs:26-131, pages/intelligence/IntelligenceSuitePage.js |
| 🟡 M21 Performance analytics · Compare project and contractor performance | 1 1 1 1 0 | 80% | SQL aggregates, scoring configurations, ranking API and project/vendor comparison views. | 14 project and 9 vendor codes matched, analytics suite | Validate weighting, data sufficiency, portfolio visibility and chart accuracy. Check unused rankings client. | Analytics.cs:48-125, VendorAnalytics.cs:61-100, pages/AnalyticsPage.js |
| 🟡 M22 Report exports · Generate, list and download CSV reports | 1 1 1 1 0 | 80% | Synchronous exports write CSV jobs to SQL. Owner/admin download checks and UI actions present. | 20 job codes matched and historical CSV download assertions | Validate spreadsheet safety, large exports, truncation and download contents through UI. | Reports.cs:12-94, pages/ReportsPage.js |
| 🟡 M23 Audit and activity · Inspect ledger, entity history and integrity | 1 1 1 1 0 | 80% | SQL chain head, event hashes, per-event and chain verification and activity pages. Ambiguous codes return conflict. | 15 distinct codes matched, API and earlier restart checks | Legacy code reuse, separate transactions and missing evidence for independent tamper resistance. Test recovery under failure. | Audit.cs:29-82 and 208-249, Portfolio.cs:30-31, pages/AuditTrailPage.js |
| ✅ M24 SQL schema and durability · Apply schema, retain and return data | 1 1 1 1 1 | 100% | EF SQL provider, migration history, relational checks and restart fingerprints for both migrated databases. | Both catalog checks passed, earlier 128 table digests agree | Verify backup restoration, capacity and failover separately before deployment. | InfraDb.cs, Migrations/, SSMS-Verify.sql, restart-check.py |
| 🟡 M25 Historical transfer · Carry source data to SQL Server | 1 0 0 0 0 | 20% | Import code, export checks and SQL-only rehearsal exist. | Earlier DDL rehearsal only | Missing approved snapshot, source execution, identity and sequence reconciliation, binary reconciliation and cutover test. | transfer.py:52-161, schema.json, schema.sql |
| 🔴 M26 Checkout, deployment and operations · Run independently and release reliably | 1 0 0 0 0 | 20% | Windows scripts, loopback health checks and local development proxy exist. | Build passed, clean login failed, local services responded | Tracked login breaks. Untracked inputs, deployment configuration, release pipeline, monitoring and recovery prerequisites remain open. | start-api.ps1:8-14, start-local.ps1, frontend/index.html, pages/LoginPage.js:9-55 |

File anchors in this table use backend/ for C# and frontend/src/ for pages, auth and components. Full paths and source line locations follow. The status of a missing browser path concerns the inspected client, even where the corresponding API is functional.

## Distinctions that affect a demonstration

| Status | Feature | Evidence and consequence |
|---|---|---|
| 🔴 | Standalone login | A tracked production build loaded without local.js throws in frontend/src/pages/LoginPage.js:15. No email input mounted. The configured development site works. |
| 🔴 | Narrow viewport layout | 33 of 34 admin destinations had document overflow at 390 px. Work dependencies reached 571 px. Inspect the shared layout before individual pages. |
| 🟠 | Depth heatmap | frontend/src/pages/QualityInspectionPage.js:296 uses a fixed gradient. The visual is not a spatial depth output from Python. |
| 🟠 | Authenticity preview | frontend/src/utils/imageAuthenticity.js:130-158 and 216-270 use filename hints and a fallback hash. Do not use the preview as proof of authenticity. |
| 🟠 | Photo fallback | frontend/src/pages/EvidencePage.js:19-33 and 352 include external example images and an image error replacement. Use a clear unavailable state. |
| 🟠 | Worker badge display | frontend/src/pages/workertrust/WorkerDetailModal.js:280 draws a QR icon. The gate takes typed input in WorkerTrustDashboardPage.js:838. Credential records exist. A scannable encoding was not found. |
| 🟠 | Generic construction specifications | ai-service/app/services/contract_document_extractor.py:167 supplies defaults even when the submitted text contains no requirements. |
| 🟠 | Settlement | backend/Finance.cs:172 and frontend/src/pages/MilestonesPage.js:52-53 record a simulation. No bank authorization or fund movement. |
| 🔴 | Unused client contract | frontend/src/services/intelligenceService.js:35-36 defines a single-requirement GET with no matching controller action. No active caller found. This is a static mismatch. |
| 🔵 | Contract handoff and exception recovery | frontend/src/pages/intelligence/components/ContractUploadModal.js:122-127 creates a contract and then uploads the document. Retry after interruption was not demonstrated. |
| ❌ | Automatic mapping and defect creation | backend/IntelligenceOrchestration.cs defines two helpers and Program.cs:20 registers the class. No caller for either method was found. Connecting uploads to evidence mappings or decisions to new defects remains open. |
| ❌ | Full invoice preparation in Angular | The supplied finance browser harness imports a preparation sequence from payments-test.mjs. No agreement editor, claim submission, invoice verification, clarification or approval queue page was identified. |
| ❌ | Escalation closure interface | Reviews.cs:297-305 creates open escalations. No matching resolve operation or dedicated dispute case screen was identified. |
| ❌ | Live treasury and deployment automation | No tracked treasury adapter, CI release workflow, complete hosting manifest or automatic recovery process was found. These are scope decisions, not established original requirements. |

## All Angular routes

The root redirects to overview. Each row maps to frontend/src/routes.ts. The intended workflow is described by the M number. Access is the count of desktop roles reaching a page out of five. GET counts are observations during navigation across those roles. Aliases can reuse a mounted view with no new request. The phone column is measured horizontal excess in pixels for the admin at 390 × 844. SQL matches are distinct values in visible main content also present in the API response and database. A dash means that this separate check was not run. The login row is the only standalone production failure tested here.


| Path | Area | Required UI claim | Access | GETs | SQL matches | Phone px | Source | Direct operations or function |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 🔴 /login | M01 | public | 5 local | auth POST | — | — | frontend/src/pages/LoginPage.js | authState → login |
| ✅ /unauthorized | M02 | public | 5 | 0 | — | 0 | frontend/src/pages/UnauthorizedPage.js | access feedback |
| 🟡 /overview | M04 | VIEW_OVERVIEW | 4 | 50 | — | 65 | frontend/src/pages/OverviewPage.js | getAssignmentDistribution, getDependencyMonitoring, getProjectProgress, getProjects, getRecentActivity, getSummary, getVendorWorkload, getVendors, getWorkZones |
| 🟡 /projects | M05 | VIEW_PROJECTS | 5 | 7 | 8 | 65 | frontend/src/pages/ProjectsPage.js | createProject, getProjects, getUsers |
| 🟡 /projects/:id | M05 | VIEW_PROJECTS | 5 | 10 | — | 65 | frontend/src/pages/ProjectDetailPage.js | assignManager, associateVendor, getProjectById, getUsers, getVendors, getWorkZones, removeVendorAssociation, updateProject, updateProjectStatus |
| 🟡 /projects/:id/activity | M23 | VIEW_PROJECTS | 5 | 5 | — | 65 | frontend/src/pages/ProjectActivityPage.js | getProjectActivity, verifySingleEvent |
| 🟡 /work-zones | M07 | VIEW_WORK_ZONES | 4 | 12 | 20 | 65 | frontend/src/pages/WorkZonesPage.js | createWorkZone, getAssignments, getProjects, getWorkZones |
| 🟡 /work-allocation | M08 | VIEW_ASSIGNED_WORK | 4 | 18 | 10 | 65 | frontend/src/pages/WorkAllocationPage.js | cancelAssignment, createAssignment, getAssignments, getProjectById, getProjects, getWorkZones, validateAssignment |
| 🟡 /work-allocation/:id | M08 | VIEW_ASSIGNED_WORK | 4 | 10 | — | 65 | frontend/src/pages/WorkAssignmentDetailPage.js | cancelAssignment, getAssignmentById, releasePrerequisite, updateAssignmentStatus |
| 🟡 /work-assignments/:id | M08 | VIEW_ASSIGNED_WORK | 4 | 2 | — | 65 | frontend/src/pages/WorkAssignmentDetailPage.js | cancelAssignment, getAssignmentById, releasePrerequisite, updateAssignmentStatus |
| 🟡 /work-dependencies | M09 | DEPENDENCY_VIEW | 5 | 12 | — | 181 | frontend/src/pages/WorkDependenciesPage.js | createRule, getAllRules, getProjects, toggleStatus |
| 🟡 /my-work | M08 | VIEW_ASSIGNED_WORK | 4 | 4 | — | 65 | frontend/src/pages/VendorWorkPage.js | getAssignments, getVendorMyAssignments, updateAssignmentStatus |
| 🟡 /vendors | M06 | VENDOR_VIEW | 5 | 7 | 8 | 65 | frontend/src/pages/VendorsPage.js | createVendor, getVendors |
| 🟡 /vendors/:id | M06 | VENDOR_VIEW | 5 | 5 | — | 65 | frontend/src/pages/VendorDetailPage.js | getVendorById, updateVendor, updateVendorStatus |
| 🟡 /vendors/:id/activity | M23 | VIEW_ASSIGNED_WORK | 4 | 4 | — | 65 | frontend/src/pages/VendorActivityPage.js | getVendorActivity, verifySingleEvent |
| 🟡 /workertrust | M16 | WORKER_VIEW | 5 | 29 | 13 | 65 | frontend/src/pages/workertrust/WorkerTrustDashboardPage.js | addCertification, assignWorker, checkIn, checkOut, getAnalytics, getAttendanceHistory, getEmergencyHeadcount, getProjects, getVendors, getWorkZones, getWorkerDetail, listIncidents, listWorkers, registerWorker, reportIncident |
| 🟡 /intelligence | M18 | VIEW_PROJECTS | 5 | 47 | 4 | 65 | frontend/src/pages/intelligence/IntelligenceSuitePage.js | approveRequirement, evaluateProjectRisk, getContractComplianceSummary, getLatestRiskAssessment, getOverview, getProjects, getRiskDashboardSummary, getVendorDefectScorecard, listContracts, listRequirementEvidence, listRequirements, rejectRequirement, searchDefects, searchRiskAlerts |
| 🟡 /quality-inspection | M12 | REVIEW_EVIDENCE | 3 | 9 | 1 | 65 | frontend/src/pages/QualityInspectionPage.js | review details, checklist, decisions, escalation |
| 🟡 /human-review | M12 | REVIEW_EVIDENCE | 3 | 7 | 13 | 65 | frontend/src/pages/HumanReviewQueuePage.js | assignReviewer, getReviewQueue |
| 🟡 /human-review/:reviewId | M12 | REVIEW_EVIDENCE | 3 | 7 | — | 65 | frontend/src/pages/InspectionWorkspacePage.js | createCorrectiveAction, escalateReview, getReviewDetail, reassessAssessment, recordDecision, recordMeasurement, verifyCorrectiveAction |
| 🟡 /corrective-actions | M13 | REVIEW_EVIDENCE | 3 | 7 | 3 | 65 | frontend/src/pages/CorrectiveActionsPage.js | getCorrectiveActions, verifyCorrectiveAction |
| 🟡 /my-corrective-actions | M13 | VIEW_ASSIGNED_WORK | 4 | 8 | — | 65 | frontend/src/pages/VendorCorrectiveActionsPage.js | getCorrectiveActions, getMyVendorCorrectiveActions, submitReworkEvidence |
| 🟡 /evidence | M10 | SUBMIT_EVIDENCE | 3 | 29 | 7 | 65 | frontend/src/pages/EvidencePage.js | analyzeEvidence, uploadEvidence |
| 🟡 /milestones | M15 | VIEW_MILESTONES | 5 | 14 | 8 | 65 | frontend/src/pages/MilestonesPage.js | milestones, requests, authorize, simulate |
| 🟡 /analytics | M21 | VIEW_ANALYTICS | 5 | 15 | — | 65 | frontend/src/pages/AnalyticsPage.js | activateScoringConfiguration, createScoringConfiguration, getActiveScoringConfiguration, getOperationalDashboard, getScoringConfigurations |
| 🟡 /analytics/vendors | M21 | VIEW_ANALYTICS | 5 | 5 | 9 | 65 | frontend/src/pages/VendorAnalyticsDirectoryPage.js | downloadReportContent, exportReport, getAllVendorsPerformance |
| 🟡 /analytics/vendors/:id | M21 | VIEW_ANALYTICS | 5 | 10 | — | 65 | frontend/src/pages/VendorPerformanceDetailPage.js | downloadReportContent, exportReport, getActiveScoringConfiguration, getVendorPerformance |
| 🟡 /analytics/vendor-comparison | M21 | VIEW_ANALYTICS | 5 | 13 | — | 65 | frontend/src/pages/VendorComparisonPage.js | compareVendors, getAllVendorsPerformance |
| 🟡 /analytics/projects | M21 | VIEW_ANALYTICS | 5 | 5 | 14 | 65 | frontend/src/pages/ProjectAnalyticsPage.js | downloadReportContent, exportReport, getAllProjectsPerformance |
| 🟡 /audit-trail | M23 | VIEW_AUDIT_TRAIL | 4 | 4 | 15 | 65 | frontend/src/pages/AuditTrailPage.js | getAuditEvents, verifyChainIntegrity, verifySingleEvent |
| 🟡 /audit-logs | M23 | VIEW_AUDIT_TRAIL | 4 | 2 | — | 65 | frontend/src/pages/AuditTrailPage.js | getAuditEvents, verifyChainIntegrity, verifySingleEvent |
| 🟡 /reports | M22 | EXPORT_REPORTS | 4 | 6 | 20 | 65 | frontend/src/pages/ReportsPage.js | downloadReportContent, exportReport, getReportJobs |
| 🟡 /users | M03 | MANAGE_USERS | 1 | 3 | 5 | 65 | frontend/src/pages/UserManagementPage.js | createUser, getUsers, updateUserRole, updateUserStatus |
| 🟡 /profile | M03 | session | 5 | 13 | — | 65 | frontend/src/pages/ProfilePage.js | PATCH me, GET activity |
| ✅ /** | M02 | session | 5 | 0 | — | 65 | frontend/src/pages/NotFoundPage.js | unmatched URL handling |

The WorkerTrust route covers M16 and M17. Intelligence covers M18–20. The milestone route presents existing commercial data from M14 and actions from M15. Login, access-denied and fallback pages are distinct from the redirect at /. 🔵 frontend/src/pages/LandingPage.js defines a health display for the backend and AI service. Its wrapper is imported in the router file but has no matched route configuration. Direct health requests passed. Confirm whether the display should be exposed.

## Reusable views and internal UI modules

The dependency graph starts at frontend/src/main.ts. Import reachability does not prove execution. Direct consumers include other components. The testing statement explicitly limits each claim. A blue row needs an isolated test of the behavior identified by its filename. A partial row also inherits the corresponding workflow limitations above.


| Status | Module or component | Direct consumers | Verification boundary and next step |
| --- | --- | --- | --- |
| 🟡 | frontend/src/auth/AuthProvider.js | page | Five local role logins. Retest unavailable refresh service. |
| 🟡 | frontend/src/auth/PermissionGuard.js | page | Permission redirects observed. No exhaustive server-role proof. |
| 🟡 | frontend/src/auth/ProtectedRoute.js | page | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🔵 | frontend/src/auth/RoleGuard.js | none | Outside entry import graph. Confirm intent before reuse. |
| 🟠 | frontend/src/auth/authTypes.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟡 | frontend/src/charts.js | AssignmentStatusChart, AnalyticsPage, VendorComparisonPage | Custom chart renderer. Validate scales, values and accessible alternatives. |
| 🟡 | frontend/src/components/EvidenceImage.js | EvidenceGallery, EvidencePreviewModal, InspectionWorkspacePage | Authenticated previews loaded. Retest missing files. |
| 🔵 | frontend/src/components/common/BrandLogo.js | AppSidebar, TopNavbar, LoginPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/common/EmptyState.js | ProjectsPage, VendorsPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/common/FilterBar.js | ProjectsPage, VendorsPage | No isolated test found. Check behavior and edge cases. |
| 🟡 | frontend/src/components/common/Modal.js | EvidencePage, MilestonesPage, ProjectDetailPage, ProjectsPage and 8 more | Blank vendor and project forms displayed validation. Verify focus and cancellation. |
| 🔵 | frontend/src/components/common/PageHeader.js | AnalyticsPage, AuditTrailPage, EvidencePage, MilestonesPage and 17 more | No isolated test found. Check behavior and edge cases. |
| ✅ | frontend/src/components/common/SearchInput.js | EvidencePage, MilestonesPage, ProjectsPage, UserManagementPage and 1 more | Project search returned one SQL-backed card and matching detail. Check other consumers separately. |
| 🔵 | frontend/src/components/common/StatusBadge.js | EvidencePage, MilestonesPage, ProfilePage, ProjectDetailPage and 9 more | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/common/ThemeSwitcher.js | TopNavbar, LoginPage, ProfilePage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/dashboard/ActivityTimeline.js | none | Outside entry import graph. Confirm intent before reuse. |
| 🔵 | frontend/src/components/dashboard/AssignmentStatusChart.js | OverviewPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/dashboard/DashboardFilters.js | OverviewPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/dashboard/DashboardSkeleton.js | OverviewPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/dashboard/DependencyMonitor.js | OverviewPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/dashboard/InfrastructureOverview.js | none | Outside entry import graph. Confirm intent before reuse. |
| 🔵 | frontend/src/components/dashboard/MetricCard.js | MilestonesPage, OverviewPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/dashboard/ProjectProgressList.js | OverviewPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/dashboard/RecentActivityTimeline.js | OverviewPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/dashboard/VendorPerformancePreview.js | none | Outside entry import graph. Confirm intent before reuse. |
| 🔵 | frontend/src/components/dashboard/VendorWorkloadTable.js | OverviewPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/dashboard/WorkZoneTable.js | OverviewPage | No isolated test found. Check behavior and edge cases. |
| 🟡 | frontend/src/components/evidence/EvidenceGallery.js | WorkAssignmentDetailPage | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🔵 | frontend/src/components/evidence/EvidenceIntegrityIndicator.js | EvidencePreviewModal | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/evidence/EvidencePreviewModal.js | EvidenceGallery | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/evidence/EvidenceUploadPanel.js | WorkAssignmentDetailPage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/components/index.js | none | Outside entry import graph. Confirm intent before reuse. |
| 🟡 | frontend/src/components/layout/AppSidebar.js | DashboardLayout | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🟡 | frontend/src/components/layout/MobileBottomNav.js | DashboardLayout | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🟡 | frontend/src/components/layout/PageContainer.js | AnalyticsPage, AuditTrailPage, CorrectiveActionsPage, EvidencePage and 26 more | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🟡 | frontend/src/components/layout/TopNavbar.js | DashboardLayout | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🟡 | frontend/src/components/maps/WorkZoneMap.js | OverviewPage, WorkZonesPage | Zone codes rendered. External tile loading and map controls not verified. |
| 🔵 | frontend/src/context/ThemeContext.js | page | No isolated test found. Check behavior and edge cases. |
| 🟠 | frontend/src/hooks/index.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🔵 | frontend/src/icons.js | ProtectedRoute, EmptyState, Modal, SearchInput and 58 more | No isolated test found. Check behavior and edge cases. |
| 🟡 | frontend/src/layouts/DashboardLayout.js | page | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🟠 | frontend/src/layouts/index.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟡 | frontend/src/main.ts | none | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🟡 | frontend/src/navigation.js | AuthProvider, PermissionGuard, ProtectedRoute, DependencyMonitor and 30 more | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🟡 | frontend/src/page.ts | main, routes | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🟡 | frontend/src/pages/intelligence/components/ContractUploadModal.js | IntelligenceSuitePage | Two-step write and extraction. Retest failed upload. |
| 🔵 | frontend/src/pages/intelligence/components/DefectDetailModal.js | IntelligenceSuitePage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/pages/intelligence/components/RecordMeasurementModal.js | IntelligenceSuitePage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/pages/intelligence/components/RiskAlertDetailModal.js | IntelligenceSuitePage | No isolated test found. Check behavior and edge cases. |
| 🔵 | frontend/src/pages/intelligence/components/WaiverModal.js | IntelligenceSuitePage | No isolated test found. Check behavior and edge cases. |
| 🟡 | frontend/src/pages/workertrust/WorkerDetailModal.js | WorkerTrustDashboardPage | Review actions present. Badge image is illustrative. |
| 🟡 | frontend/src/routes.ts | main | Used within routed flows. Isolated interactions and mobile behavior remain open. |
| 🟠 | frontend/src/types/ai.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/analytics.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/dashboard.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/evidence.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/humanReview.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/index.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/intelligence.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/project.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/vendor.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/workAssignment.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/workZone.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/types/workertrust.js | none | Empty output module. No behavior to verify. Check for missing type contracts. |
| 🟠 | frontend/src/utils/imageAuthenticity.js | EvidencePage | Browser-only score and fallback. Validate against labeled photos. |
| 🔵 | frontend/src/utils/index.js | none | Outside entry import graph. Confirm intent before reuse. |
| 🟡 | frontend/src/view.js | AuthProvider, PermissionGuard, ProtectedRoute, charts and 72 more | Used within routed flows. Isolated interactions and mobile behavior remain open. |

## Source coverage and routing limits

Of 118 non-test frontend JS and TS files, 97 were reachable by tracing static relative imports from main.ts. The 21 others include the empty modules above and alternative dashboard or guard implementations. An imported file can be dormant. The 14 frontend/src/tests/data files are test inputs. The 12 overlapping test files are covered separately in the testing report. frontend/src/styles/index.css, frontend/index.html, frontend/public/vite.svg and frontend/tsconfig.json are supporting assets or configuration. The 35 component paths reuse some views and include a catch-all. No direct test of the root redirect was counted. A successful SQL match covers only the displayed value, not every field or user action on that route.

## Service adapters and browser integration

The checks show partial adapter coverage because CRUD and error paths were not replayed. A method in the last column was declared but no direct method invocation was found in a different reachable frontend file. Dynamic calls can evade this check. These are candidates for a wiring test, not automatic proof of a defect. Runtime requests in the next section take precedence.

| Review | Frontend adapter | Direct importers | Check for missing callers |
| --- | --- | --- | --- |
| 🟡 | frontend/src/services/aiVisionService.js | EvidencePreviewModal, EvidencePage | getAvailableModels, getInferenceById |
| 🟡 | frontend/src/services/analyticsService.js | AnalyticsPage, ProjectAnalyticsPage, ReportsPage, VendorAnalyticsDirectoryPage, VendorComparisonPage, VendorPerformanceDetailPage | getProjectPerformance, getReportJobStatus, getVendorRankings |
| 🟡 | frontend/src/services/api.js | AuthProvider, EvidenceImage, page, LandingPage, MilestonesPage, OverviewPage, ProfilePage, ContractUploadModal, aiVisionService, analyticsService, auditService, authService, dashboardService, evidenceService, humanReviewService, intelligenceService, projectService, records, userService, vendorService, workAssignmentService, workDependencyService, workZoneService, workertrustService | No additional candidates by this pattern |
| 🟡 | frontend/src/services/auditService.js | AuditTrailPage, ProjectActivityPage, VendorActivityPage | getAuditEventById, getEntityActivity, getUserActivity |
| 🟡 | frontend/src/services/authService.js | AuthProvider | getCurrentUser, register |
| 🟡 | frontend/src/services/dashboardService.js | TopNavbar, OverviewPage | No additional candidates by this pattern |
| 🟡 | frontend/src/services/evidenceService.js | EvidenceGallery, EvidenceIntegrityIndicator, EvidencePreviewModal, EvidenceUploadPanel, EvidencePage | deleteEvidence, getEvidenceDetails, getFileUrl, getPreviewUrl |
| 🟡 | frontend/src/services/humanReviewService.js | CorrectiveActionsPage, HumanReviewQueuePage, InspectionWorkspacePage, QualityInspectionPage, VendorCorrectiveActionsPage | getActionById, getActionsForAssessment, getAssessmentRevisions, getMeasurements, getReviewForAssessment, verifyMeasurement |
| 🟡 | frontend/src/services/intelligenceService.js | IntelligenceSuitePage, ContractUploadModal, DefectDetailModal, RecordMeasurementModal, RiskAlertDetailModal, WaiverModal | createDefect, getContract, getDefect, getDefectDashboardSummary, getRequirement, getRiskAlert |
| 🟡 | frontend/src/services/projectService.js | TopNavbar, OverviewPage, ProjectDetailPage, ProjectsPage, WorkAllocationPage, WorkDependenciesPage, WorkZonesPage, IntelligenceSuitePage, WorkerTrustDashboardPage | No additional candidates by this pattern |
| 🟡 | frontend/src/services/records.js | EvidencePage, MilestonesPage, QualityInspectionPage | No additional candidates by this pattern |
| 🟡 | frontend/src/services/userService.js | ProjectDetailPage, ProjectsPage, UserManagementPage | getUserById |
| 🟡 | frontend/src/services/vendorService.js | OverviewPage, ProjectDetailPage, VendorDetailPage, VendorsPage, WorkerTrustDashboardPage | No additional candidates by this pattern |
| 🟡 | frontend/src/services/workAssignmentService.js | VendorWorkPage, WorkAllocationPage, WorkAssignmentDetailPage, WorkZonesPage | updateAssignment |
| 🟡 | frontend/src/services/workDependencyService.js | WorkDependenciesPage | getApplicableRules, updateRule |
| 🟡 | frontend/src/services/workZoneService.js | ProjectDetailPage, WorkAllocationPage, WorkZonesPage, WorkerTrustDashboardPage | getWorkZoneById, updateWorkZone, updateWorkZoneStatus |
| 🟡 | frontend/src/services/workertrustService.js | WorkerDetailModal, WorkerTrustDashboardPage | getQrBadge, resolveIncident, reviewDocument, reviewVerification, uploadDocument, verifyCertification |

## ASP.NET Core endpoint ledger

All 267 distinct method and path pairs extracted from HTTP attributes were reconciled with sql-endpoint-coverage.csv, including absolute routes and aliases. endpoints.json describes 263 original pairs. The additions are the profile PATCH, personal activity GET, global evidence GET and checklist PUT. The counts by method are 138 GET, 78 POST, 30 PATCH, 15 PUT and 6 DELETE. Removing a relationship or withdrawing a record is different from generic hard deletion.

**How to use each row.** The method, URL and action describe the operation. The controller heading links it to the M rows covering purpose, pending work and issues. The number after the action is the HTTP attribute line in the controller source. The policy column names the declared policy, role list or basic session requirement. Also inspect resource checks inside the action and base classes. “Public” means no bearer requirement at that action. Refresh still requires a valid refresh token.

The browser column names a static client candidate with a source line. It can be a service method with no page caller. A dash means no corresponding URL pattern was identified in the reachable source. The 2xx column is earlier local evidence, with suite names identifying the scripts. The GET column counts current successful route-pass observations across both viewports. A zero does not undo prior evidence. Browser login is accounted for separately. ✅ is an observed operation with a matching caller and prior test, scoped to the successful request. 🟡 means earlier HTTP evidence but a missing client candidate, partial workflow or no browser proof. It does not imply failure of a deliberately API-only alias. For each partial row the next check is to exercise that action under its intended role and verify the SQL effect or response, including denial and validation. Endpoint-level evidence is not an exhaustive security or parity sign-off.

### VendorAgreementController · backend/Agreements.cs · M14

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 POST | `/api/v1/vendor-agreements` | Create:46 | MANAGE_AGREEMENTS | — | 3 | 0 | concurrency, finance, payments |
| 🟡 PUT | `/api/v1/vendor-agreements/{agreementId}` | Update:61 | MANAGE_AGREEMENTS | — | 1 | 0 | finance |
| 🟡 GET | `/api/v1/vendor-agreements/{agreementId}` | Get:87 | VIEW_AGREEMENTS | — | 2 | 0 | finance |
| 🟡 GET | `/api/v1/vendor-agreements` | List:89 | VIEW_AGREEMENTS | — | 1 | 0 | finance |
| 🟡 GET | `/api/v1/vendor-agreements/{agreementId}/versions` | Versions:91 | VIEW_AGREEMENTS | — | 1 | 0 | finance |

### OperationalAnalyticsController · backend/Analytics.cs · M21

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 GET | `/api/v1/analytics/dashboard/work-status` | Statuses:49 | VIEW_ANALYTICS | — | 1 | 0 | analytics |
| 🟡 GET | `/api/v1/analytics/dashboard/quality` | Quality:51 | VIEW_ANALYTICS | — | 1 | 0 | analytics |
| 🟡 GET | `/api/v1/analytics/dashboard/corrective-actions` | Corrective:53 | VIEW_ANALYTICS | — | 1 | 0 | analytics |
| 🟡 GET | `/api/v1/analytics/dashboard/financial` | Financial:55 | VIEW_ANALYTICS | — | 1 | 0 | analytics |
| ✅ GET | `/api/v1/analytics/dashboard/summary` | Summary:57 | VIEW_ANALYTICS | analyticsService:7 | 1 | 6 | analytics |

### ProjectAnalyticsController · backend/Analytics.cs · M21

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/analytics/projects` | All:116 | VIEW_ANALYTICS | analyticsService:47 | 1 | 6 | analytics |
| 🟡 GET | `/api/v1/analytics/projects/{projectId}` | One:124 | VIEW_ANALYTICS | analyticsService:43 | 1 | 0 | analytics |
| 🟡 GET | `/api/v1/analytics/projects/{projectId}/performance` | One:124 | VIEW_ANALYTICS | — | 1 | 0 | analytics |

### ScoringConfigurationController · backend/Analytics.cs · M21

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 GET | `/api/v1/analytics/scoring-configurations` | All:137 | VIEW_ANALYTICS | — | 1 | 0 | analytics |
| ✅ GET | `/api/v1/analytics/scoring-configs` | All:137 | VIEW_ANALYTICS | analyticsService:51 | 1 | 6 | analytics |
| 🟡 GET | `/api/v1/analytics/scoring-configurations/active` | Active:145 | VIEW_ANALYTICS | — | 1 | 0 | analytics |
| ✅ GET | `/api/v1/analytics/scoring-configs/active` | Active:145 | VIEW_ANALYTICS | analyticsService:55 | 2 | 12 | analytics |
| 🟡 POST | `/api/v1/analytics/scoring-configurations` | Create:147 | MANAGE_SCORING_CONFIG | — | 1 | 0 | analytics |
| 🟡 POST | `/api/v1/analytics/scoring-configs` | Create:147 | MANAGE_SCORING_CONFIG | analyticsService:59 | 1 | 0 | analytics |
| 🟡 PATCH | `/api/v1/analytics/scoring-configurations/{configurationId}/activate` | Activate:169 | MANAGE_SCORING_CONFIG | — | 1 | 0 | analytics |
| 🟡 PATCH | `/api/v1/analytics/scoring-configs/{configurationId}/activate` | Activate:169 | MANAGE_SCORING_CONFIG | analyticsService:63 | 1 | 0 | analytics |
| 🟡 POST | `/api/v1/analytics/scoring-configurations/{configurationId}/activate` | Activate:169 | MANAGE_SCORING_CONFIG | — | 1 | 0 | analytics |
| 🟡 POST | `/api/v1/analytics/scoring-configs/{configurationId}/activate` | Activate:169 | MANAGE_SCORING_CONFIG | — | 1 | 0 | analytics |

### WorkAssignmentController · backend/Assignments.cs · M08

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/work-assignments` | List:94 | AssignmentRead | EvidencePage:69, workAssignmentService:28 | 6 | 17 | dashboard, evidence |
| ✅ GET | `/api/v1/vendors/me/work-assignments` | Mine:123 | VENDOR | EvidencePage:69, workAssignmentService:59 | 1 | 2 | dashboard |
| ✅ GET | `/api/v1/work-assignments/{id}` | Detail:133 | AssignmentRead | workAssignmentService:34 | 12 | 5 | concurrency, coverage, dashboard, finance, intelligence, payments, reviews, worker |
| 🟡 POST | `/api/v1/work-assignments` | Create:144 | AssignmentCreate | workAssignmentService:38 | 1 | 0 | coverage |
| 🟡 PUT | `/api/v1/work-assignments/{id}` | Update:232 | WORK_ASSIGNMENT_UPDATE | workAssignmentService:42 | 1 | 0 | coverage |
| 🟡 PATCH | `/api/v1/work-assignments/{id}/status` | Status:253 | AssignmentStatus | workAssignmentService:46 | 1 | 0 | coverage |
| 🟡 POST | `/api/v1/work-assignments/{id}/cancel` | Cancel:334 | WORK_ASSIGNMENT_CANCEL | workAssignmentService:50 | 1 | 0 | coverage |
| 🟡 POST | `/api/v1/work-assignments/{id}/release` | Release:351 | WORK_ASSIGNMENT_RELEASE | workAssignmentService:70 | 2 | 0 | concurrency, payments |

### AuditController · backend/Audit.cs · M23

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/audit-events` | Search:174 | VIEW_AUDIT_TRAIL | auditService:27 | 6 | 5 | api, concurrency |
| 🟡 GET | `/api/v1/audit-events/{eventId}` | Detail:219 | VIEW_AUDIT_TRAIL | auditService:32 | 1 | 0 | api |
| 🟡 GET | `/api/v1/audit-events/entity/{entityType}/{entityId}` | Entity:221 | VIEW_AUDIT_TRAIL | auditService:33 | 1 | 0 | coverage |
| 🟡 GET | `/api/v1/audit-events/users/{userId}` | UserLog:223 | VIEW_AUDIT_TRAIL | auditService:34 | 1 | 0 | coverage |
| ✅ GET | `/api/v1/projects/{projectId}/activity` | Project:225 | session + in-action checks | auditService:35 | 1 | 6 | coverage |
| ✅ GET | `/api/v1/vendors/{vendorId}/activity` | Vendor:232 | session + in-action checks | auditService:36 | 1 | 5 | coverage |
| 🟡 GET | `/api/v1/audit-events/integrity` | Integrity:239 | VIEW_AUDIT_TRAIL | auditService:38 | 8 | 0 | api, concurrency, coverage, evidence, payments, persistence-after, persistence-before, reviews |
| 🟡 GET | `/api/v1/audit-events/integrity/{eventId}` | Check:241 | VIEW_AUDIT_TRAIL | auditService:38 | 1 | 0 | api |
| 🟡 POST | `/api/v1/audit-events/integrity/verify` | Verify:247 | VERIFY_AUDIT_INTEGRITY + PLATFORM_ADMIN | auditService:37 | 1 | 0 | api |

### ContractIntelligenceController · backend/Contracts.cs · M18

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 POST | `/api/v1/intelligence/contracts` | Create:96 | CONTRACT_MANAGE | intelligenceService:18 | 1 | 0 | intelligence |
| 🟡 GET | `/api/v1/intelligence/contracts/{id}` | Get:105 | CONTRACT_VIEW | intelligenceService:14 | 1 | 0 | intelligence |
| ✅ GET | `/api/v1/intelligence/contracts` | List:107 | CONTRACT_VIEW | intelligenceService:10 | 1 | 6 | intelligence |
| 🟡 POST | `/api/v1/intelligence/contracts/{id}/documents` | Upload:123 | CONTRACT_MANAGE | intelligenceService:26 | 1 | 0 | intelligence |
| 🟡 POST | `/api/v1/intelligence/contracts/{id}/requirements` | CreateRequirement:175 | CONTRACT_MANAGE | — | 1 | 0 | intelligence |
| 🟡 GET | `/api/v1/intelligence/contracts/{id}/requirements` | ForContract:182 | CONTRACT_VIEW | — | 2 | 0 | intelligence |
| 🟡 GET | `/api/v1/intelligence/projects/{projectId}/requirements` | Requirements:190 | CONTRACT_VIEW | — | 1 | 0 | intelligence |
| ✅ GET | `/api/v1/intelligence/requirements` | Requirements:190 | CONTRACT_VIEW | intelligenceService:32 | 1 | 6 | intelligence |
| 🟡 PATCH | `/api/v1/intelligence/requirements/{id}/approve` | Review:196 | CONTRACT_MANAGE | intelligenceService:40 | 1 | 0 | intelligence |
| 🟡 PATCH | `/api/v1/intelligence/requirements/{id}/reject` | Review:196 | CONTRACT_MANAGE | intelligenceService:46 | 1 | 0 | intelligence |
| ✅ GET | `/api/v1/intelligence/requirements/{requirementId}/evidence` | EvidenceList:208 | CONTRACT_VIEW | intelligenceService:52 | 1 | 1 | intelligence |
| 🟡 POST | `/api/v1/intelligence/requirements/evidence/{id}/measurement` | Measure:216 | REVIEW_EVIDENCE | intelligenceService:56 | 1 | 0 | intelligence |
| 🟡 POST | `/api/v1/intelligence/requirements/evidence/{id}/waive` | Waive:231 | CONTRACT_MANAGE | intelligenceService:60 | 1 | 0 | intelligence |
| 🟡 GET | `/api/v1/intelligence/projects/{projectId}/compliance` | Summary:242 | CONTRACT_VIEW | — | 1 | 0 | intelligence |
| ✅ GET | `/api/v1/intelligence/contracts/summary` | Summary:242 | CONTRACT_VIEW | intelligenceService:64 | 1 | 6 | intelligence |

### CorrectiveActionController · backend/CorrectiveActions.cs · M13

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/corrective-actions` | Queue:17 | Inspect | humanReviewService:52 | 1 | 8 | reviews |
| 🟡 GET | `/api/v1/corrective-actions/{actionId}` | Detail:26 | Rework | humanReviewService:56 | 1 | 0 | reviews |
| 🟡 GET | `/api/v1/quality/assessments/{assessmentId}/corrective-actions` | List:33 | Inspect | humanReviewService:48 | 1 | 0 | reviews |
| 🟡 GET | `/api/v1/vendors/me/corrective-actions` | Mine:35 | SUBMIT_EVIDENCE | — | 1 | 0 | reviews |
| ✅ GET | `/api/v1/corrective-actions/my-actions` | Mine:35 | SUBMIT_EVIDENCE | humanReviewService:68 | 1 | 1 | reviews |
| 🟡 POST | `/api/v1/quality/assessments/{assessmentId}/corrective-actions` | Create:41 | Inspect | humanReviewService:44 | 1 | 0 | reviews |
| 🟡 POST | `/api/v1/corrective-actions/{actionId}/assign` | Assign:51 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |
| 🟡 PATCH | `/api/v1/corrective-actions/{actionId}/assign` | Assign:51 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |
| 🟡 POST | `/api/v1/corrective-actions/{actionId}/status` | Change:61 | Rework | — | 1 | 0 | reviews |
| 🟡 PATCH | `/api/v1/corrective-actions/{actionId}/status` | Change:61 | Rework | — | 1 | 0 | reviews |
| 🟡 POST | `/api/v1/corrective-actions/{actionId}/submit` | Submit:78 | SUBMIT_EVIDENCE | humanReviewService:60 | 1 | 0 | reviews |
| 🟡 POST | `/api/v1/corrective-actions/{actionId}/verify` | Verify:96 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |
| 🟡 PUT | `/api/v1/corrective-actions/{actionId}/verify` | Verify:96 | APPROVE_QUALITY_REVIEW | humanReviewService:64 | 1 | 0 | reviews |
| 🟡 PATCH | `/api/v1/corrective-actions/{actionId}/verify` | Verify:96 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |

### DashboardController · backend/Dashboard.cs · M04

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/dashboard/summary` | Summary:64 | sign-in | dashboardService:21 | 5 | 5 | dashboard |
| ✅ GET | `/api/v1/dashboard/assignment-distribution` | Distribution:89 | sign-in | dashboardService:42 | 5 | 5 | dashboard |
| ✅ GET | `/api/v1/dashboard/project-progress` | Progress:101 | sign-in | dashboardService:49 | 5 | 5 | dashboard |
| ✅ GET | `/api/v1/dashboard/work-zones` | Zones:129 | VIEW_OVERVIEW | dashboardService:70 | 4 | 5 | dashboard |
| ✅ GET | `/api/v1/dashboard/dependency-monitoring` | Dependencies:186 | sign-in | dashboardService:81 | 5 | 5 | dashboard |
| ✅ GET | `/api/v1/dashboard/vendor-workload` | Workload:256 | sign-in | dashboardService:88 | 5 | 5 | dashboard |
| ✅ GET | `/api/v1/dashboard/recent-activity` | Activity:314 | sign-in | dashboardService:95 | 5 | 36 | dashboard |
| 🟡 GET | `/api/v1/dashboard/search` | Search:372 | sign-in | dashboardService:99 | 5 | 0 | dashboard |

### DefectIntelligenceController · backend/Defects.cs · M19

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 POST | `/api/v1/intelligence/defects` | Create:47 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + DEFECT_MANAGE | intelligenceService:77 | 2 | 0 | intelligence |
| ✅ GET | `/api/v1/intelligence/defects` | List:53 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:69 | 1 | 6 | intelligence |
| 🟡 GET | `/api/v1/intelligence/defects/{id}` | Get:55 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:73 | 1 | 0 | intelligence |
| 🟡 GET | `/api/v1/intelligence/defects/{id}/recurrence-candidates` | Candidates:57 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:85 | 1 | 0 | intelligence |
| 🟡 PATCH | `/api/v1/intelligence/defects/{id}/status` | Update:59 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + PLATFORM_ADMIN,PROJECT_MANAGER,FIELD_ENGINEER,VENDOR | intelligenceService:81 | 1 | 0 | intelligence |
| 🟡 POST | `/api/v1/intelligence/defects/recurrence/{candidateId}/confirm` | Confirm:74 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + DEFECT_MANAGE | intelligenceService:89 | 1 | 0 | intelligence |
| 🟡 GET | `/api/v1/intelligence/defects/summary` | Summary:91 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:94 | 1 | 0 | intelligence |
| ✅ GET | `/api/v1/intelligence/defects/vendor-scorecard/{vendorId}` | Scorecard:115 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:98 | 1 | 1 | intelligence |

### WorkDependencyController · backend/Dependencies.cs · M09

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/work-dependencies` | List:107 | DEPENDENCY_VIEW | workDependencyService:12 | 1 | 6 | api |
| 🟡 GET | `/api/v1/work-dependencies/work-type/{workType}` | Applicable:117 | DEPENDENCY_VIEW | workDependencyService:19 | 1 | 0 | api |
| 🟡 GET | `/api/v1/work-dependencies/{id}` | Get:123 | DEPENDENCY_VIEW | — | 1 | 0 | api |
| 🟡 POST | `/api/v1/work-dependencies` | Create:147 | DEPENDENCY_MANAGE | workDependencyService:23 | 1 | 0 | coverage |
| 🟡 PUT | `/api/v1/work-dependencies/{id}` | Update:172 | DEPENDENCY_MANAGE | workDependencyService:27 | 1 | 0 | coverage |
| 🟡 PATCH | `/api/v1/work-dependencies/{id}/status` | Toggle:183 | DEPENDENCY_MANAGE | workDependencyService:31 | 1 | 0 | coverage |
| 🟡 POST | `/api/v1/work-assignments/validate` | Validate:190 | ValidateAssignment | workAssignmentService:66 | 2 | 0 | portfolio |

### EvidenceController · backend/Evidence.cs · M10

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 POST | `/api/v1/work-assignments/{assignmentId}/evidence` | Upload:290 | SUBMIT_EVIDENCE | evidenceService:17 | 3 | 0 | coverage, evidence |
| ✅ GET | `/api/v1/work-assignments/{assignmentId}/evidence` | List:358 | VisionRead | evidenceService:29 | 4 | 5 | concurrency, evidence, payments, quality |
| ✅ GET | `/api/v1/evidence` | List:358 | VisionRead | EvidencePage:71 | 4 | 4 | persistence-after, persistence-before |
| 🟡 GET | `/api/v1/evidence/{evidenceId}` | Detail:380 | VisionRead | evidenceService:33 | 1 | 0 | evidence |
| 🟡 GET | `/api/v1/evidence/{evidenceId}/file` | Download:387 | VisionRead | EvidenceImage:5 | 3 | 0 | evidence, persistence-after, persistence-before |
| ✅ GET | `/api/v1/evidence/{evidenceId}/preview` | Preview:395 | VisionRead | EvidenceImage:5 | 1 | 32 | evidence |
| 🟡 GET | `/api/v1/evidence/{evidenceId}/integrity` | Integrity:402 | REVIEW_EVIDENCE | evidenceService:37 | 1 | 0 | evidence |
| 🟡 POST | `/api/v1/evidence/{evidenceId}/review` | Review:420 | REVIEW_EVIDENCE | evidenceService:41 | 1 | 0 | evidence |
| 🟡 DELETE | `/api/v1/evidence/{evidenceId}` | Withdraw:435 | SUBMIT_EVIDENCE | evidenceService:45 | 1 | 0 | coverage |

### FinanceReviewController · backend/Finance.cs · M15

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 GET | `/api/v1/finance/review-queue` | Queue:8 | REVIEW_PAYMENT_REQUEST | — | 2 | 0 | concurrency, payments |
| 🟡 GET | `/api/v1/finance/payment-requests/{requestId}` | Get:10 | REVIEW_PAYMENT_REQUEST | — | 2 | 0 | concurrency, payments |
| 🟡 POST | `/api/v1/finance/payment-requests/{requestId}/verify-invoice` | Verify:12 | REVIEW_PAYMENT_REQUEST | — | 2 | 0 | concurrency, payments |
| 🟡 GET | `/api/v1/finance/payment-requests/{requestId}/decision-history` | Decisions:24 | REVIEW_PAYMENT_REQUEST | — | 2 | 0 | concurrency, payments |
| 🟡 POST | `/api/v1/finance/payment-requests/{requestId}/decisions` | Decide:26 | REVIEW_PAYMENT_REQUEST | — | 4 | 0 | concurrency, payments |
| 🟡 POST | `/api/v1/finance/payment-requests/{requestId}/authorize` | Issue:64 | AUTHORIZE_PAYMENTS | MilestonesPage:52 | 7 | 0 | concurrency, payments |
| 🟡 GET | `/api/v1/finance/dashboard/summary` | Dashboard:96 | VIEW_MILESTONES | — | 2 | 0 | concurrency, payments |

### PaymentAuthorizationController · backend/Finance.cs · M15

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/payments` | List:160 | PLATFORM_ADMIN,PROJECT_MANAGER,FINANCE_OFFICER | MilestonesPage:26 | 2 | 3 | concurrency, payments |
| 🟡 GET | `/api/v1/payments/{paymentId}` | Get:162 | PLATFORM_ADMIN,PROJECT_MANAGER,FINANCE_OFFICER,VENDOR | — | 2 | 0 | concurrency, payments |
| 🟡 GET | `/api/v1/payments/milestone/{milestoneId}` | ForMilestone:164 | VIEW_MILESTONES | — | 2 | 0 | concurrency, payments |
| 🟠 POST | `/api/v1/payments/{paymentId}/simulate-settlement` | Settle:172 | AUTHORIZE_PAYMENTS | MilestonesPage:53 | 2 | 0 | concurrency, payments |

### HealthController · backend/Identity.cs · M01/03/26

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/health` | Health:94 | public | api:31 | 1 | 0 | api |

### AuthController · backend/Identity.cs · M01/03/26

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 POST | `/api/auth/register` | Register:105 | public | authService:73 | 1 | 0 | coverage |
| ✅ POST | `/api/auth/login` | Login:107 | public | authService:46 | 49 | 0 | analytics, api, concurrency, coverage, evidence, finance, intelligence, payments, persistence-after, persistence-before, portfolio, quality, reviews, worker |
| 🟡 POST | `/api/auth/refresh` | Refresh:121 | public | authService:52 | 5 | 0 | api |
| 🟡 POST | `/api/auth/logout` | Logout:151 | public | authService:59 | 10 | 0 | api, portfolio |
| 🟡 GET | `/api/auth/me` | Me:169 | sign-in | authService:69 | 8 | 0 | api, persistence-after, persistence-before |
| 🟡 PATCH | `/api/auth/me` | Edit:187 | sign-in | ProfilePage:239 | 1 | 0 | persistence-before |
| ✅ GET | `/api/auth/me/activity` | Activity:207 | sign-in | ProfilePage:289 | 2 | 6 | persistence-after, persistence-before |

### UserController · backend/Identity.cs · M01/03/26

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/users` | List:219 | MANAGE_USERS | userService:4 | 1 | 2 | api |
| 🟡 GET | `/api/users/{id}` | Get:220 | MANAGE_USERS | userService:8 | 1 | 0 | api |
| 🟡 POST | `/api/users` | Create:221 | MANAGE_USERS | userService:12 | 1 | 0 | coverage |
| 🟡 PATCH | `/api/users/{id}/status` | Status:222 | MANAGE_USERS | userService:16 | 1 | 0 | coverage |
| 🟡 PATCH | `/api/users/{id}/role` | Role:223 | MANAGE_USERS | userService:20 | 1 | 0 | coverage |

### PhysicalMeasurementController · backend/Measurements.cs · M12

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 GET | `/api/v1/quality/assessments/{assessmentId}/measurements` | List:75 | Inspect | humanReviewService:35 | 1 | 0 | reviews |
| 🟡 POST | `/api/v1/quality/assessments/{assessmentId}/measurements` | Create:77 | Inspect | humanReviewService:31 | 4 | 0 | concurrency, payments, reviews |
| 🟡 POST | `/api/v1/quality/measurements/{measurementId}/verify` | Verify:92 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |
| 🟡 POST | `/api/v1/measurements/{measurementId}/verify` | Verify:92 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |
| 🟡 PUT | `/api/v1/quality/measurements/{measurementId}/verify` | Verify:93 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |
| 🟡 PUT | `/api/v1/measurements/{measurementId}/verify` | Verify:93 | APPROVE_QUALITY_REVIEW | humanReviewService:39 | 1 | 0 | reviews |
| 🟡 PATCH | `/api/v1/quality/measurements/{measurementId}/verify` | Verify:94 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |
| 🟡 PATCH | `/api/v1/measurements/{measurementId}/verify` | Verify:94 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |

### ProjectMilestoneController · backend/Milestones.cs · M14

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 POST | `/api/v1/milestones` | Create:174 | MANAGE_MILESTONES | — | 3 | 0 | concurrency, finance, payments |
| 🟡 PUT | `/api/v1/milestones/{milestoneId}` | Update:193 | MANAGE_MILESTONES | — | 1 | 0 | finance |
| 🟡 GET | `/api/v1/milestones/{milestoneId}` | Get:214 | VIEW_MILESTONES | — | 3 | 0 | concurrency, finance, payments |
| ✅ GET | `/api/v1/milestones` | List:216 | VIEW_MILESTONES | MilestonesPage:24, OverviewPage:83 | 1 | 10 | finance |
| 🟡 GET | `/api/v1/milestones/project/{projectId}` | ByProject:218 | VIEW_MILESTONES | — | 1 | 0 | finance |
| ✅ GET | `/api/v1/milestones/vendor/me` | Mine:220 | VENDOR,PLATFORM_ADMIN | MilestonesPage:24 | 1 | 1 | finance |
| 🟡 POST | `/api/v1/milestones/{milestoneId}/assignments` | Associate:222 | MANAGE_MILESTONES | — | 1 | 0 | finance |
| 🟡 DELETE | `/api/v1/milestones/{milestoneId}/assignments/{assignmentId}` | Remove:230 | MANAGE_MILESTONES | — | 1 | 0 | finance |
| 🟡 GET | `/api/v1/milestones/{milestoneId}/eligibility` | Check:238 | VIEW_MILESTONES | — | 3 | 0 | concurrency, finance, payments |
| 🟡 POST | `/api/v1/milestones/{milestoneId}/evaluate-eligibility` | Check:238 | VIEW_MILESTONES | — | 1 | 0 | finance |

### VendorPaymentRequestController · backend/PaymentRequests.cs · M14

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 POST | `/api/v1/payment-requests/milestone/{milestoneId}` | Submit:157 | SUBMIT_PAYMENT_REQUEST | — | 2 | 0 | concurrency, payments |
| 🟡 GET | `/api/v1/payment-requests/{requestId}` | Get:180 | VENDOR,FINANCE_OFFICER,PROJECT_MANAGER,PLATFORM_ADMIN | — | 2 | 0 | concurrency, payments |
| ✅ GET | `/api/v1/payment-requests` | List:188 | REVIEW_PAYMENT_REQUEST | MilestonesPage:25 | 5 | 4 | concurrency, payments, persistence-after, persistence-before |
| 🟡 GET | `/api/v1/payment-requests/vendor/me` | Mine:190 | PLATFORM_ADMIN,VENDOR | — | 2 | 0 | concurrency, payments |
| 🟡 POST | `/api/v1/payment-requests/{requestId}/clarification` | Clarify:196 | SUBMIT_PAYMENT_REQUEST | — | 2 | 0 | concurrency, payments |

### ProjectController · backend/Portfolio.cs · M05

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/projects` | List:99 | VIEW_PROJECTS | projectService:16 | 5 | 70 | portfolio |
| 🟡 GET | `/api/projects` | List:99 | VIEW_PROJECTS | — | 1 | 0 | coverage |
| ✅ GET | `/api/v1/projects/{id}` | Detail:126 | VIEW_PROJECTS | projectService:22 | 1 | 11 | coverage |
| 🟡 GET | `/api/projects/{id}` | Detail:126 | VIEW_PROJECTS | — | 6 | 0 | coverage, portfolio |
| 🟡 POST | `/api/v1/projects` | Create:173 | PLATFORM_ADMIN | projectService:26 | 1 | 0 | coverage |
| 🟡 POST | `/api/projects` | Create:173 | PLATFORM_ADMIN | — | 1 | 0 | coverage |
| 🟡 PUT | `/api/v1/projects/{id}` | Update:191 | PLATFORM_ADMIN,PROJECT_MANAGER | projectService:30 | 1 | 0 | coverage |
| 🟡 PUT | `/api/projects/{id}` | Update:191 | PLATFORM_ADMIN,PROJECT_MANAGER | — | 1 | 0 | coverage |
| 🟡 PATCH | `/api/v1/projects/{id}/status` | Status:201 | PLATFORM_ADMIN,PROJECT_MANAGER | projectService:34 | 1 | 0 | coverage |
| 🟡 PATCH | `/api/projects/{id}/status` | Status:201 | PLATFORM_ADMIN,PROJECT_MANAGER | — | 1 | 0 | coverage |
| 🟡 PUT | `/api/v1/projects/{id}/manager` | Reassign:222 | PLATFORM_ADMIN | projectService:38 | 1 | 0 | coverage |
| 🟡 PUT | `/api/projects/{id}/manager` | Reassign:222 | PLATFORM_ADMIN | — | 1 | 0 | coverage |
| 🟡 POST | `/api/v1/projects/{projectId}/vendors` | Associate:234 | PLATFORM_ADMIN,PROJECT_MANAGER | projectService:42 | 1 | 0 | coverage |
| 🟡 POST | `/api/projects/{projectId}/vendors` | Associate:234 | PLATFORM_ADMIN,PROJECT_MANAGER | — | 1 | 0 | coverage |
| 🟡 DELETE | `/api/v1/projects/{projectId}/vendors/{vendorId}` | Remove:251 | PLATFORM_ADMIN,PROJECT_MANAGER | projectService:46 | 1 | 0 | coverage |
| 🟡 DELETE | `/api/projects/{projectId}/vendors/{vendorId}` | Remove:251 | PLATFORM_ADMIN,PROJECT_MANAGER | — | 1 | 0 | coverage |

### QualityInspectionController · backend/Quality.cs · M12

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 GET | `/api/v1/quality/templates` | Templates:96 | QualityRead | — | 1 | 0 | quality |
| 🟡 GET | `/api/v1/quality/assessments/{assessmentId}` | Get:98 | QualityRead | — | 5 | 0 | quality, reviews |
| 🟡 GET | `/api/v1/work-assignments/{assignmentId}/quality-assessments` | History:107 | QualityRead | — | 1 | 0 | quality |
| 🟡 GET | `/api/v1/quality/assessments/{assessmentId}/revisions` | Revisions:109 | QualityRead | humanReviewService:77 | 1 | 0 | quality |
| 🟡 POST | `/api/v1/quality/assessments/{assessmentId}/reassess` | Repeat:111 | Inspect | humanReviewService:73 | 1 | 0 | quality |
| 🟡 POST | `/api/v1/work-assignments/{assignmentId}/quality-assessments` | Check:113 | Inspect | — | 4 | 0 | concurrency, payments, quality, reviews |

### ReportExportController · backend/Reports.cs · M22

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 GET | `/api/v1/reports` | List:82 | VIEW_ANALYTICS | — | 1 | 0 | analytics |
| ✅ GET | `/api/v1/reports/jobs` | List:82 | VIEW_ANALYTICS | analyticsService:75 | 1 | 5 | analytics |
| 🟡 GET | `/api/v1/reports/{reportId}` | Get:84 | VIEW_ANALYTICS | — | 7 | 0 | analytics |
| 🟡 GET | `/api/v1/reports/jobs/{reportId}` | Get:84 | VIEW_ANALYTICS | analyticsService:71 | 7 | 0 | analytics |
| 🟡 GET | `/api/v1/reports/{reportId}/download` | Download:86 | VIEW_ANALYTICS | — | 7 | 0 | analytics |
| 🟡 GET | `/api/v1/reports/jobs/{reportId}/download` | Download:86 | VIEW_ANALYTICS | analyticsService:79 | 7 | 0 | analytics |
| 🟡 POST | `/api/v1/reports/export` | Export:88 | EXPORT_REPORTS | analyticsService:67 | 7 | 0 | analytics |

### HumanReviewController · backend/Reviews.cs · M12/13

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/human-reviews` | Queue:73 | Inspect | QualityInspectionPage:40, humanReviewService:6 | 2 | 8 | persistence-before, reviews |
| 🟡 PUT | `/api/v1/human-reviews/{reviewId}/checklist` | Checklist:170 | APPROVE_QUALITY_REVIEW | humanReviewService:3 | 1 | 0 | persistence-before |
| ✅ GET | `/api/v1/human-reviews/{reviewId}` | Get:183 | Inspect | humanReviewService:10 | 5 | 8 | persistence-after, persistence-before, reviews |
| 🟡 GET | `/api/v1/quality/assessments/{assessmentId}/review` | ByAssessment:185 | Inspect | — | 3 | 0 | concurrency, payments, reviews |
| 🟡 GET | `/api/v1/quality/assessments/{assessmentId}/human-review` | ByAssessment:185 | Inspect | — | 1 | 0 | reviews |
| 🟡 GET | `/api/v1/human-reviews/assessment/{assessmentId}` | ByAssessment:185 | Inspect | humanReviewService:14 | 1 | 0 | reviews |
| 🟡 POST | `/api/v1/quality/assessments/{assessmentId}/human-review` | ByAssessment:185 | Inspect | — | 1 | 0 | reviews |
| 🟡 POST | `/api/v1/human-reviews/{reviewId}/assign` | Assign:192 | APPROVE_QUALITY_REVIEW | humanReviewService:18 | 1 | 0 | reviews |
| 🟡 PATCH | `/api/v1/human-reviews/{reviewId}/assign` | Assign:192 | APPROVE_QUALITY_REVIEW | — | 1 | 0 | reviews |
| 🟡 GET | `/api/v1/human-reviews/{reviewId}/decisions` | History:209 | Inspect | — | 1 | 0 | reviews |
| 🟡 GET | `/api/v1/human-reviews/{reviewId}/decision-history` | History:209 | Inspect | — | 1 | 0 | reviews |
| 🟡 GET | `/api/v1/quality/assessments/{assessmentId}/decisions` | Previous:211 | Inspect | — | 1 | 0 | reviews |
| 🟡 GET | `/api/v1/quality/assessments/{assessmentId}/decision-history` | Previous:211 | Inspect | — | 1 | 0 | reviews |
| 🟡 POST | `/api/v1/human-reviews/{reviewId}/decisions` | Decide:229 | APPROVE_QUALITY_REVIEW | humanReviewService:22 | 4 | 0 | concurrency, payments, reviews |
| 🟡 POST | `/api/v1/human-reviews/{reviewId}/escalate` | Escalate:296 | Inspect | humanReviewService:26 | 1 | 0 | reviews |

### PredictiveRiskController · backend/Risk.cs · M20

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 POST | `/api/v1/intelligence/risk/evaluate` | Evaluate:11 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + RISK_MANAGE | intelligenceService:103 | 1 | 0 | intelligence |
| ✅ GET | `/api/v1/intelligence/risk/assessments/latest` | Latest:49 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:107 | 1 | 6 | intelligence |
| ✅ GET | `/api/v1/intelligence/risk/alerts` | Alerts:55 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:111 | 1 | 6 | intelligence |
| 🟡 GET | `/api/v1/intelligence/risk/alerts/{id}` | Get:57 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:115 | 1 | 0 | intelligence |
| 🟡 PATCH | `/api/v1/intelligence/risk/alerts/{id}/status` | Update:59 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER + RISK_MANAGE | intelligenceService:119 | 1 | 0 | intelligence |
| ✅ GET | `/api/v1/intelligence/risk/dashboard` | Dashboard:71 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR,FIELD_ENGINEER,FINANCE_OFFICER | intelligenceService:123 | 1 | 6 | intelligence |

### IntelligenceSuiteController · backend/Risk.cs · M20

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/intelligence/overview` | Get:101 | INTELLIGENCE_VIEW | intelligenceService:5 | 1 | 6 | intelligence |

### VendorAnalyticsController · backend/VendorAnalytics.cs · M21

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/analytics/vendors` | Vendors:72 | VIEW_ANALYTICS | analyticsService:25 | 4 | 12 | analytics, persistence-after, persistence-before |
| ✅ GET | `/api/v1/analytics/vendors/{vendorId}` | One:74 | VIEW_ANALYTICS | analyticsService:18 | 2 | 6 | analytics |
| 🟡 GET | `/api/v1/analytics/vendors/{vendorId}/performance` | One:74 | VIEW_ANALYTICS | — | 1 | 0 | analytics |
| ✅ GET | `/api/v1/analytics/vendors/comparison` | Compare:76 | VIEW_ANALYTICS | analyticsService:39 | 1 | 10 | analytics |
| 🟡 GET | `/api/v1/analytics/vendors/rankings` | Rankings:99 | VIEW_ANALYTICS | analyticsService:32 | 1 | 0 | analytics |

### VendorController · backend/Vendors.cs · M06

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/vendors` | List:22 | VENDOR_VIEW | vendorService:18 | 5 | 17 | portfolio |
| 🟡 GET | `/api/vendors` | List:22 | VENDOR_VIEW | — | 1 | 0 | coverage |
| ✅ GET | `/api/v1/vendors/{id}` | Detail:46 | VENDOR_VIEW | vendorService:24 | 1 | 6 | coverage |
| 🟡 GET | `/api/vendors/{id}` | Detail:46 | VENDOR_VIEW | — | 6 | 0 | coverage, portfolio |
| 🟡 POST | `/api/v1/vendors` | Create:92 | VENDOR_CREATE | vendorService:28 | 1 | 0 | coverage |
| 🟡 POST | `/api/vendors` | Create:92 | VENDOR_CREATE | — | 1 | 0 | coverage |
| 🟡 PUT | `/api/v1/vendors/{id}` | Update:109 | PLATFORM_ADMIN,VENDOR | vendorService:32 | 1 | 0 | coverage |
| 🟡 PUT | `/api/vendors/{id}` | Update:109 | PLATFORM_ADMIN,VENDOR | — | 1 | 0 | coverage |
| 🟡 PATCH | `/api/v1/vendors/{id}/status` | Status:119 | VENDOR_STATUS_MANAGE | vendorService:36 | 1 | 0 | coverage |
| 🟡 PATCH | `/api/vendors/{id}/status` | Status:119 | VENDOR_STATUS_MANAGE | — | 1 | 0 | coverage |

### AiProcessingController · backend/Vision.cs · M11

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 GET | `/api/v1/ai/models` | Models:12 | VisionRead | aiVisionService:16 | 1 | 0 | api |
| 🟡 GET | `/api/v1/evidence/{evidenceId}/analysis` | List:40 | VisionRead | aiVisionService:8 | 1 | 0 | evidence |
| 🟡 GET | `/api/v1/ai/inferences/{inferenceId}` | Get:49 | VisionRead | aiVisionService:12 | 1 | 0 | evidence |
| 🟡 POST | `/api/v1/evidence/{evidenceId}/analyze` | Analyze:94 | VisionRead + VisionWrite | aiVisionService:4 | 1 | 0 | evidence |

### WorkerTrustController · backend/Workers.cs · M16/17

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 🟡 POST | `/api/v1/workertrust/workers` | Register:226 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | workertrustService:23 | 1 | 0 | worker |
| 🟡 POST | `/api/workertrust/workers` | Register:226 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | — | 1 | 0 | worker |
| ✅ GET | `/api/v1/workertrust/workers` | Workers:242 | WORKER_VIEW | workertrustService:13 | 1 | 2 | worker |
| 🟡 GET | `/api/workertrust/workers` | Workers:242 | WORKER_VIEW | — | 1 | 0 | worker |
| 🟡 GET | `/api/v1/workertrust/workers/{id}` | Detail:259 | WORKER_VIEW | workertrustService:19 | 2 | 0 | worker |
| 🟡 GET | `/api/workertrust/workers/{id}` | Detail:259 | WORKER_VIEW | — | 2 | 0 | worker |
| 🟡 POST | `/api/v1/workertrust/workers/{id}/documents` | Upload:266 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | workertrustService:34 | 1 | 0 | worker |
| 🟡 POST | `/api/workertrust/workers/{id}/documents` | Upload:266 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | — | 1 | 0 | worker |
| 🟡 PATCH | `/api/v1/workertrust/documents/{documentId}/review` | ReviewDocument:281 | WORKER_VERIFY | workertrustService:40 | 1 | 0 | worker |
| 🟡 PATCH | `/api/workertrust/documents/{documentId}/review` | ReviewDocument:281 | WORKER_VERIFY | — | 1 | 0 | worker |
| 🟡 PATCH | `/api/v1/workertrust/verifications/{verificationId}/review` | Verify:290 | WORKER_VERIFY | workertrustService:47 | 1 | 0 | worker |
| 🟡 PATCH | `/api/workertrust/verifications/{verificationId}/review` | Verify:290 | WORKER_VERIFY | — | 1 | 0 | worker |
| 🟡 POST | `/api/v1/workertrust/workers/{id}/certifications` | AddCertification:301 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | workertrustService:54 | 1 | 0 | worker |
| 🟡 POST | `/api/workertrust/workers/{id}/certifications` | AddCertification:301 | PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR | — | 1 | 0 | worker |
| 🟡 PATCH | `/api/v1/workertrust/certifications/{certId}/verify` | VerifyCert:311 | WORKER_VERIFY | workertrustService:58 | 1 | 0 | worker |
| 🟡 PATCH | `/api/workertrust/certifications/{certId}/verify` | VerifyCert:311 | WORKER_VERIFY | — | 1 | 0 | worker |
| 🟡 POST | `/api/v1/workertrust/workers/{id}/approval` | Approve:322 | WORKER_APPROVE | workertrustService:64 | 1 | 0 | worker |
| 🟡 POST | `/api/workertrust/workers/{id}/approval` | Approve:322 | WORKER_APPROVE | — | 1 | 0 | worker |
| 🟡 POST | `/api/v1/workertrust/workers/{id}/suspend` | Suspend:336 | WORKER_SAFETY | workertrustService:68 | 1 | 0 | worker |
| 🟡 POST | `/api/workertrust/workers/{id}/suspend` | Suspend:336 | WORKER_SAFETY | — | 1 | 0 | worker |
| 🟡 POST | `/api/v1/workertrust/workers/{id}/reactivate` | Reactivate:353 | WORKER_SAFETY | workertrustService:72 | 1 | 0 | worker |
| 🟡 POST | `/api/workertrust/workers/{id}/reactivate` | Reactivate:353 | WORKER_SAFETY | — | 1 | 0 | worker |
| 🟡 GET | `/api/v1/workertrust/workers/{id}/qr-badge` | Qr:370 | WORKER_VIEW | workertrustService:76 | 1 | 0 | worker |
| 🟡 GET | `/api/workertrust/workers/{id}/qr-badge` | Qr:370 | WORKER_VIEW | — | 1 | 0 | worker |
| 🟡 POST | `/api/v1/workertrust/workers/{id}/assignments` | Assign:383 | WORKER_ASSIGN | workertrustService:80 | 1 | 0 | worker |
| 🟡 POST | `/api/workertrust/workers/{id}/assignments` | Assign:383 | WORKER_ASSIGN | — | 1 | 0 | worker |
| 🟡 DELETE | `/api/v1/workertrust/assignments/{assignmentId}` | Cancel:417 | WORKER_ASSIGN | workertrustService:84 | 1 | 0 | worker |
| 🟡 DELETE | `/api/workertrust/assignments/{assignmentId}` | Cancel:417 | WORKER_ASSIGN | — | 1 | 0 | worker |
| 🟡 POST | `/api/v1/workertrust/site-access/check-in` | CheckIn:470 | WORKER_SITE_ACCESS | workertrustService:88 | 6 | 0 | worker |
| 🟡 POST | `/api/workertrust/site-access/check-in` | CheckIn:470 | WORKER_SITE_ACCESS | — | 6 | 0 | worker |
| 🟡 POST | `/api/v1/workertrust/site-access/check-out` | CheckOut:510 | WORKER_SITE_ACCESS | workertrustService:92 | 1 | 0 | worker |
| 🟡 POST | `/api/workertrust/site-access/check-out` | CheckOut:510 | WORKER_SITE_ACCESS | — | 1 | 0 | worker |
| ✅ GET | `/api/v1/workertrust/site-access/emergency-headcount` | Headcount:530 | WORKER_HEADCOUNT | workertrustService:96 | 4 | 2 | worker |
| 🟡 GET | `/api/workertrust/site-access/emergency-headcount` | Headcount:530 | WORKER_HEADCOUNT | — | 4 | 0 | worker |
| 🟡 GET | `/api/v1/workertrust/site-access/attendance` | Attendance:558 | WORKER_VIEW | workertrustService:102 | 1 | 0 | worker |
| 🟡 GET | `/api/workertrust/site-access/attendance` | Attendance:558 | WORKER_VIEW | — | 1 | 0 | worker |
| 🟡 POST | `/api/v1/workertrust/incidents` | Report:568 | WORKER_SAFETY | workertrustService:108 | 1 | 0 | worker |
| 🟡 POST | `/api/workertrust/incidents` | Report:568 | WORKER_SAFETY | — | 1 | 0 | worker |
| 🟡 GET | `/api/v1/workertrust/incidents` | Incidents:582 | WORKER_SAFETY | workertrustService:121 | 1 | 0 | worker |
| 🟡 GET | `/api/workertrust/incidents` | Incidents:582 | WORKER_SAFETY | — | 1 | 0 | worker |
| 🟡 PATCH | `/api/v1/workertrust/incidents/{id}/resolve` | Resolve:584 | WORKER_SAFETY | workertrustService:127 | 1 | 0 | worker |
| 🟡 PATCH | `/api/workertrust/incidents/{id}/resolve` | Resolve:584 | WORKER_SAFETY | — | 1 | 0 | worker |
| ✅ GET | `/api/v1/workertrust/analytics` | Analytics:596 | WORKER_VIEW | workertrustService:131 | 1 | 10 | worker |
| 🟡 GET | `/api/workertrust/analytics` | Analytics:596 | WORKER_VIEW | — | 1 | 0 | worker |

### WorkZoneController · backend/Zones.cs · M07

| State | Route | Action | Declared access | Client | 2xx | GET | Earlier suite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ GET | `/api/v1/work-zones` | List:23 | ReadZone | workZoneService:18 | 7 | 22 | coverage, portfolio |
| 🟡 GET | `/api/v1/work-zones/{id}` | Detail:42 | ReadZone | workZoneService:24 | 8 | 0 | concurrency, evidence, payments, portfolio |
| 🟡 POST | `/api/v1/work-zones` | Create:84 | PLATFORM_ADMIN,PROJECT_MANAGER | workZoneService:28 | 1 | 0 | coverage |
| 🟡 PUT | `/api/v1/work-zones/{id}` | Update:105 | PLATFORM_ADMIN,PROJECT_MANAGER | workZoneService:32 | 1 | 0 | coverage |
| 🟡 PATCH | `/api/v1/work-zones/{id}/status` | Status:114 | PLATFORM_ADMIN,PROJECT_MANAGER | workZoneService:36 | 1 | 0 | coverage |

## Python HTTP operations

These 10 FastAPI operations are separate from the 267 ASP.NET Core pairs. Counts exclude generated documentation and OpenAPI endpoints. The AI service does not own a database. Python tests exercise application handlers using TestClient. A passing response contract does not establish model accuracy.

| Status | Path | Handler | Behavior and work left | Test evidence |
| --- | --- | --- | --- | --- |
| ✅ | GET /health | ai-service/app/main.py:37 | Readiness, direct and proxy 200 | test_health.py, test_resilience_and_security.py, test_vision.py |
| ✅ | GET / | ai-service/app/main.py:51 | Service discovery | test_health.py, test_resilience_and_security.py |
| ✅ | POST /api/v1/inference/image-quality | ai-service/app/api/inference.py:26 | Quality thresholds. Validate with field photos | test_vision.py |
| ✅ | POST /api/v1/inference/detect | ai-service/app/api/inference.py:43 | OpenCV regions. Fresh clear/dark results 5/0. Validate classifications | Fresh live probe using test_vision.py inputs. No dedicated pytest call. |
| ✅ | POST /api/v1/inference/analyze | ai-service/app/api/inference.py:60 | Full inference. Benchmark calibrated data | test_resilience_and_security.py, test_vision.py |
| 🟡 | POST /api/v1/intelligence/extract-contract-requirements | ai-service/app/api/intelligence.py:16 | Text rules. Neutral input produced fabricated candidates | test_intelligence.py |
| ✅ | POST /api/v1/intelligence/compare-defects | ai-service/app/api/intelligence.py:57 | Similarity. Validate recurrence decisions | test_intelligence.py |
| ✅ | GET /api/v1/intelligence/health | ai-service/app/api/intelligence.py:69 | Intelligence readiness | test_intelligence.py |
| ✅ | GET /api/v1/models | ai-service/app/api/models.py:8 | Model metadata | test_vision.py |
| ✅ | GET /api/v1/models/{model_id} | ai-service/app/api/models.py:15 | Registry lookup and unknown ID case passed | test_resilience_and_security.py, test_vision.py |
