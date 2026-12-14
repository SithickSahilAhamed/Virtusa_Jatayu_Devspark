# Sprint 03 implementation report

Current baseline includes ScopedDelegations, LegalParties and TransactionalAssurance. The sections below record interim implementation checkpoints followed by the final integration results.

## BR-03 server checkpoint
Added PackagesController and CapitalModel. /api/v1/packages exposes grant discovery, scoped detail and history, sanction, approve, split, commit, review, transfer and archive. INR only. Approved funding less net POSTED entries determines programme availability. The lesser of that and the package headroom governs each posting. Unlinked billing amounts remain unavailable. Sponsor review requires an increase and sufficient headroom. Scoped signatures use the existing decision proof, not external PKI.

## BR-04 server checkpoint
Added a whitelist-only unauthenticated GET /api/v1/notices, exact revision PIN links, register, actor alerts, publish, amend, verify, outage, cancel, withdraw, watch, unwatch, bid reference, award-source, confirm-award, revoke-award and eligibility. Signed manual evidence requires a manager decision and independent tender officer. No external feed or signature provider. Legacy assignment creation, reassignment and start require future order integration. No payment or occupancy side effect.

## BR-07 server checkpoint
ExtentsController adds map, revise, policy, submit, approve-map, affected and compare. Uses 4326 geography, local counterclockwise polygons with one ring, point features with metre buffers and SQL segment difference checks. Unknown decisions remain closed. Existing zone changes and starts are guarded, evidence uses an approved polygon where present. Future permissions, handovers and reservations have an UNAVAILABLE contract. A zone revision conservatively affects every open assignment in that zone. GIS compilation corrected by checking the LinearRing shell.

## Integrated implementation
The migrated service remains one ASP.NET Core API with EF Core and SQL Server. The Angular PageView routes reuse the existing renderer, API client, role-aware shell, proof dialog and Leaflet library. No AI code changed. All route names in TRACEABILITY.csv use the /api/v1 prefix for API contracts. PASS there measures the cited synthetic acceptance case, not every possible command variant.

### BR-03
- /projects, /projects/:id and /milestones link to /operations/packages. Access lists return scoped project, issuer party and manager context. A missing link requires review. Funding accepts draft, submit, sponsor approval, return or rejection, manager activation and sponsor increase. The project mirrors approved funding at the existing two-decimal precision. Journal and schedule amounts use decimal(19,4). Legacy controlled budget visibility is restricted in Portfolio, Analytics and Reports.
- The programme manager owns each package. Versioned milestone arrays represent measured activities, measure, value and due date. A schedule total must equal its limit. Only earlier packages in the same project are predecessors. Shared corridor partners see common dates and approved geometry. Their private records remain in separate projects.
- Negative corrections link to a posted positive source and cannot exceed its outstanding amount. Held commitments show the exact excess to the sponsor. Only POSTED net amounts consume programme and package headroom. Signed, current-version transfer to a live corridor partner or closure is required before archive. Cancellation records its reason separately.
- DTOs in Packages.cs include Funding, Decision, SplitInput, Stage, Movement, ReviewInput and TransferInput. Procurement and billing are separate. No certification, payment or retention value was guessed from a legacy milestone.

### BR-04
- /tenders publicly exposes only publication data, source URL, approximate discovery location, revision links, PINs, validity and deadlines. /operations/notices combines search with individual watches and alerts. A project vendor may record a bid reference during the open window. Only MANAGER and TENDER grants see the restricted register and draft eligibility check.
- Publication, Change, Interest and SourceInput in Notices.cs use a manually attested source. Scheduled re-verification uses server UTC. Outages keep the previous public facts visible. Amendment and status changes link new rows to the root and prior revision. Unique alert keys prevent multiple deliveries per revision.
- A named manager signs a source record and a different officer confirms every stored field after closing. Matching includes the exact package version, scope measure, currency, amount, current source, active vendor relationship, qualifying PINs, work type and current grants. Revocation closes eligibility. Draft eligibility never issues work.

### BR-07
- /work-zones and /work-allocation link to /operations/extents. Sketch, Section, Feature, PolicyInput and ActionInput define the commands. The editor accepts a counterclockwise GeoJSON Polygon and structured arrays. A Leaflet overlay and accessible text list show revision, bounds, side, PINs, coordinates, policy and features. The zone centre checks coordinate plausibility only. SQL geography determines containment, intersections and metric distances.
- A planner submits the policy. ROAD and UTILITY approvals require distinct people independent of the planner. Final approval rechecks the first signer. A rejected or returned submission can be revised. The old footprint remains stored with signatures and feature links. Supersession and HOLD or NOTIFY records commit together. Assignment starts recheck the hold. Active assignments retain their state.
- ZONE, SEGMENT and PIN policies apply to approved shapes. A PIN string has no occupancy effect. Touching endpoints require SHARED and separate access, no intersecting feature or buffer and no positive overlap. Ambiguity yields REVIEW. A positive result is potential compatibility only.

### Shared controls
ControlledController and DecisionGuard use project grants, stronger verification, operation ID and canonical request digest, version headers and a serializable SQL transaction with the existing application lock. An authorized retry receives the stored result. A changed body conflicts. Audit, grant event and controlled history include actor, grant revision, operation, before and after versions, reason and UTC time. Responses carry X-Correlation-ID and no-store. No blanket administrative approval. Legacy roles do not automatically become signers. Explicit duties are required. Real verification outside QA remains an operator dependency.

## Changed application and test files
Compared with the isolated pre-S03 copy, excluding build outputs, logs and local settings. The seven reports under docs/sprints/S03 are additional. No earlier migration was edited.

| Change | Path |
|---|---|
| Modified | `backend/AccessModel.cs` |
| Modified | `backend/Analytics.cs` |
| Modified | `backend/Assignments.cs` |
| Added | `backend/CapitalModel.cs` |
| Added | `backend/ControlledController.cs` |
| Modified | `backend/DecisionGuard.cs` |
| Modified | `backend/Delegations.cs` |
| Modified | `backend/Evidence.cs` |
| Added | `backend/Extents.cs` |
| Added | `backend/Migrations/20261214170806_CapitalNoticeExtents.Designer.cs` |
| Added | `backend/Migrations/20261214170806_CapitalNoticeExtents.cs` |
| Modified | `backend/Migrations/InfraDbModelSnapshot.cs` |
| Added | `backend/NoticeSearch.cs` |
| Added | `backend/Notices.cs` |
| Added | `backend/Packages.cs` |
| Modified | `backend/Portfolio.cs` |
| Modified | `backend/Program.cs` |
| Modified | `backend/QaFixture.cs` |
| Modified | `backend/RecordFilters.cs` |
| Added | `backend/RegisterModel.cs` |
| Modified | `backend/Reports.cs` |
| Added | `backend/Scenario03.cs` |
| Modified | `backend/ScopePolicy.cs` |
| Modified | `backend/Zones.cs` |
| Modified | `frontend/src/components/layout/AppSidebar.js` |
| Modified | `frontend/src/page.ts` |
| Modified | `frontend/src/pages/MilestonesPage.js` |
| Modified | `frontend/src/pages/ProjectDetailPage.js` |
| Modified | `frontend/src/pages/ProjectsPage.js` |
| Added | `frontend/src/pages/Registers.js` |
| Modified | `frontend/src/pages/WorkAllocationPage.js` |
| Modified | `frontend/src/pages/WorkZonesPage.js` |
| Added | `frontend/src/pages/registerValidation.js` |
| Modified | `frontend/src/routes.ts` |
| Modified | `frontend/src/services/api.js` |
| Modified | `frontend/src/services/verification.js` |
| Modified | `frontend/src/styles/index.css` |
| Added | `frontend/src/tests/registers.test.js` |
| Added | `scripts/Qa03Input.ps1` |
| Added | `scripts/Sprint03.ps1` |
| Modified | `tests/mobile.mjs` |
| Modified | `tests/qa.mjs` |
| Modified | `tests/routes.mjs` |
| Added | `tests/s03-browser.mjs` |
| Added | `tests/s03.mjs` |
| Modified | `tests/startup.mjs` |
