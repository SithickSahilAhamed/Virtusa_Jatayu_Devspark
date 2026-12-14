# Sprint 02 implementation report

## 14 December 2026, opening review

InfraPulse-Migrated main 0a2aa5a with local S01 and S02 changes. This handoff covers the three work packages through QA. No release approval.

**QA result**. PASS for implemented scope. The full verifier returned 0. The final mobile suite passed 194 checks, including all 37 route destinations across five widths. Independent commercial activation is BLOCKED by BR-06. Device, language and human acceptance are BLOCKED. See [verification](VERIFICATION.md), [access and audit](ACCESS_AND_AUDIT.md), [mobile measurements](MOBILE_MATRIX.csv) and [handoff](HANDOFF.md).

## BR-02 implementation

M02.1–4 extend access_parties with an issuer/reference key. Separate project qualifications, memberships, immutable decisions and filtered open continuity cases. API v1/parties supports GET and POST qualify, invite, accept, verify, suspend, resolve, delegate and review. See backend/PartyModel.cs, Parties.cs, Eligibility.cs, Assignments.cs, Delegations.cs, DecisionGuard.cs, QaFixture.cs, AccessModel.cs and Program.cs. Angular routes.ts, AppSidebar.js, services/api.js and pages/Parties.js add /operations/parties. Existing vendor IDs and profile routes retained.

## BR-02 QA

First API and production Angular builds complete. Vendor access and old work remain independent of new-allocation eligibility. Expiry reconciliation runs every 15 seconds and direct eligibility checks use the current UTC instant.

## BR-28a QA

Scoped AuditService now uses the current InfraDb transaction, including Portfolio.Save, profile, parties and holds. Preserves the prior hash calculation, adding context to new payloads. The unique sequence index and audit immutability trigger are in 20261214161303_TransactionalAssurance. Added Assurance.cs, AssuranceModel.cs and pages/Assurance.js. GET v1/assurance and POST preserve and release are protected. The AuditTrailPage export now uses the protected reports job. Both audit route aliases remain.

## EN-02 design and first run

The old inventory lists 34 explicit destinations including login, access denial and both aliases, plus a wildcard. Root redirects to overview. Adding parties and assurance yields 36 explicit paths, a wildcard and a redirect, or 38 declarations. tests/mobile.mjs covers all 37 component routes, including the wildcard via /missing-qa-route. It uses registered officer, admin, alternate reviewer and vendor A accounts with real project, work, vendor and inspection IDs. The login uses a guest session. No protected destination can pass by landing on login.

WorkAllocationPage.js now intersects active vendor associations and service categories with project, verified prime status, proof, open cases, qualification dates, category and PIN. It refreshes on focus and every 30 seconds. The server remains authoritative.

The visible shell keeps mobile navigation out of keyboard focus while closed, adds Escape and Tab handling, dialog focus restoration, visible focus, flexible headers and local labelled table scrolling. Removed the global body overflow mask. Evidence now uses measured image pixels for advisory duplicate detection and server records for review. No simulated GPS or orientation defaults. English and provisional Tamil instructions, explicit pending, unsupported, failed and unavailable states. No offline capture or model change.

## Compatibility and operating boundaries

The API remains ASP.NET Core and EF Core with SQL Server. Angular uses the existing PageView renderer. FastAPI/OpenCV code and models were not changed. The local changes are additive to S01. The legacy vendor directory, account administration, grant events, assignments and audit aliases remain in place. No operational database, historical import, invitation network or payment service was used.

| Work package | Demonstrated | Remaining boundary |
| --- | --- | --- |
| BR-02 | Scoped registration and requalification, separate expiring invitation and representation proof, specialist submission, independent review, continuity and direct allocation guard | Authoritative S04 order, approved activation and concurrent real aggregate enforcement |
| BR-28a | Transactional internal writer, protected retry semantics for privileged commands, sequence integrity, project and evidence holds and scoped assurance | General retry coverage for every inherited command, a retention schedule and full recovery qualification |
| EN-02 | Shared responsive and keyboard changes, English and provisional Tamil capture guidance, measured status and accessible dialog | Physical hardware, human reading and language approval |

No migration rollback should be executed on populated projects. For a failed pre-seed rehearsal stop the test host, verify the ownership marker and use the previous matching application and disposable snapshot. Both guarded down paths were exercised only before the new features had written data. After use, retain the tables and make a forward migration for any correction. No restoration over an operational catalog was attempted.

## Source manifest

Compared with the S01 copy A built before the first S02 edit. Includes new and changed source, migration, runner and test files. Excludes installed tools, generated output, mutable logs and the nine reports. Git HEAD is the historical baseline and predates the uncommitted S01 implementation.

54 files. SHA-256 of the sorted UTF-8 lines of lowercase SHA-256, two spaces, relative file name and LF is `8f40d5c823ca313f1e897ecad885b77ef9c35979e60613d0159e61ff8f3e8af4`.

- Modified `backend/AccessModel.cs`
- Modified `backend/Assignments.cs`
- Added `backend/Assurance.cs`
- Added `backend/AssuranceModel.cs`
- Modified `backend/Audit.cs`
- Modified `backend/DecisionGuard.cs`
- Modified `backend/Delegations.cs`
- Added `backend/Eligibility.cs`
- Modified `backend/Evidence.cs`
- Modified `backend/Identity.cs`
- Modified `backend/InfraDb.cs`
- Added `backend/Migrations/20261214160528_LegalParties.Designer.cs`
- Added `backend/Migrations/20261214160528_LegalParties.cs`
- Added `backend/Migrations/20261214161303_TransactionalAssurance.Designer.cs`
- Added `backend/Migrations/20261214161303_TransactionalAssurance.cs`
- Modified `backend/Migrations/InfraDbModelSnapshot.cs`
- Added `backend/Parties.cs`
- Added `backend/PartyModel.cs`
- Modified `backend/Program.cs`
- Modified `backend/QaFixture.cs`
- Modified `backend/RecordFilters.cs`
- Modified `backend/Reports.cs`
- Modified `backend/ScopePolicy.cs`
- Modified `backend/Vision.cs`
- Modified `frontend/src/auth/AuthProvider.js`
- Modified `frontend/src/components/common/Modal.js`
- Modified `frontend/src/components/common/PageHeader.js`
- Modified `frontend/src/components/layout/AppSidebar.js`
- Modified `frontend/src/components/layout/PageContainer.js`
- Modified `frontend/src/layouts/DashboardLayout.js`
- Modified `frontend/src/page.ts`
- Added `frontend/src/pages/Assurance.js`
- Modified `frontend/src/pages/AuditTrailPage.js`
- Modified `frontend/src/pages/EvidencePage.js`
- Modified `frontend/src/pages/LoginPage.js`
- Added `frontend/src/pages/Parties.js`
- Modified `frontend/src/pages/WorkAllocationPage.js`
- Modified `frontend/src/pages/WorkDependenciesPage.js`
- Added `frontend/src/pages/crew.js`
- Modified `frontend/src/routes.ts`
- Modified `frontend/src/services/api.js`
- Modified `frontend/src/styles/index.css`
- Modified `frontend/src/tests/evidence.test.ts`
- Modified `frontend/src/utils/imageAuthenticity.js`
- Modified `frontend/src/view.js`
- Modified `scripts/Verify.ps1`
- Added `scripts/VerifyMobile.ps1`
- Modified `tests/PolicyChecks.cs`
- Added `tests/assurance.mjs`
- Added `tests/mobile.mjs`
- Added `tests/parties.mjs`
- Modified `tests/routes.mjs`
- Modified `tests/startup.mjs`
- Modified `tests/transitions.mjs`
