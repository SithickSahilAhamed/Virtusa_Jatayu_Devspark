# BRD gap analysis

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Traceability](REQUIREMENTS_TRACEABILITY_MATRIX.md) · [SRS](SOFTWARE_REQUIREMENTS_SPECIFICATION.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Permissions](ROLE_PERMISSION_MATRIX.md) · [Workflows](BUSINESS_WORKFLOW_ANALYSIS.md) · [Database](DATABASE_GAP_ANALYSIS.md) · [API](API_GAP_ANALYSIS.md) · [AI](AI_FEASIBILITY_AND_GAP_ANALYSIS.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

**Hold production and live payouts.** The prepared desktop can show SQL-backed workflows. A clean deployment and the complete two-vendor corridor demonstration remain blocked. Engineering should retain the current stack and protect demonstrated behaviour while implementing the missing controls. The technical audit and the business baseline measure different things.

## Source and evidence boundary

The exact DOCX was absent from the supplied project and attachment folder. The corresponding local **InfraPulse_BRD_v1.0.pdf**, 33 pages, dated 14 December 2026, was used for this analysis. Its SHA-256 is `C00CF56CDF25871CECA1224C736B4C1C7B8737E50F72A4ADACC8AA15E4D8A64B`. The title covers photo-based infrastructure quality and multiple vendors. It states that this is a proposed baseline awaiting approval. DOCX revision history, tracked changes and equivalence to any unpublished Word draft cannot be established.

Pages 1–6 define scope and authority. All 112 table entries from pp. 7–20 were extracted with their original M01.1–M28.4 IDs. Pages 21–24 supply the worked journeys. Pages 25–26 specify service and data controls. Pages 27–29 define acceptance and discovery links. Pages 30–33 cover delivery, outcomes, ownership and decision boundaries. The PDF refers to earlier discovery materials. No independent claim is made about the contents of those earlier documents.

The five previous audit files were read in full and cross-checked against the migrated Git tree. The short hashes below identify the UTF-8 text after line ending normalisation. The prior audit files were local evidence. They were not part of the three-commit baseline.

| Audit input | Lines | Text SHA-256 prefix | Use in this review |
| --- | --- | --- | --- |
| PROJECT_STATUS_REPORT.md | 103 | a6bd326315 | Original scoring, Git scope and limits |
| TECH_STACK_REPORT.md | 187 | 70a260e295 | Stack, model and configuration |
| FEATURE_COMPLETION_MATRIX.md | 661 | 11aff7c878 | Per-route calls, permissions and prior HTTP results |
| TESTING_REPORT.md | 184 | 464ce997a7 | Command results and workflow boundaries |
| REMAINING_TASKS.md | 70 | d1870f5fa0 | Earlier risks and implementation dependencies |

### Independent checks in this phase

- Enumerated 264 tracked files in InfraPulse-Migrated. Compared all tracked text with the earlier isolated archive, with zero differences. Reviewed the Angular import graph, controller attributes, validation, services and EF schema, FastAPI handlers, tests, launchers and deployment inputs. Static reachability from main.ts identified 97 of 118 non-test JS/TS sources. Import reachability alone is insufficient proof of a user action.
- Reconstructed 267 ASP.NET verb/path pairs across 31 controllers and matched each to the historical register. The ten Python endpoints are separate. Inspected `backend/Program.cs`, `proxy.json`, `start-api.ps1`, `start-local.ps1` and `backend/Bootstrap.cs`. No complete deployed release manifest, continuous delivery pipeline or general-purpose hosted worker for sync, reminders and settlement recovery was established. Do not assume that loopback development launchers are production hosting.
- Repeated Vitest via the installed reference runner against archived tracked tests. All 128 executions across 12 files passed in 5.97 s, including five overlapping JavaScript and TypeScript auth cases. Python pytest passed 22 in 4.25 s with one TestClient deprecation warning. Tests include fixtures and synthetic images. No complete .NET unit suite was identified.
- Repeated Chromium loading of the earlier production bundle restricted to tracked build assets. It failed before rendering an email input with an undefined admin property. Repeated a stateless FastAPI extraction test. An unrelated agenda generated two construction candidates, while whitespace was rejected. No automatic publication of those candidates was demonstrated.
- Ran the read-only SSMS verification script via sqlcmd on both migrated databases. Each had 64 application tables, 837 columns, 169 FKs, 315 secondary indexes and four applied EF migrations. QA verified 10 original hashes and three contract hashes. Primary held eight projects, 17 zones, 14 assignments and no work evidence or project milestones. No DDL or application business writes were used.

### Earlier evidence only

The Angular production build and .NET Release build, model drift check, five-role sign-in, 204 browser visits, 457 successful browser GETs over 53 patterns, 16 visible SQL-to-HTTP comparisons, 628 recorded API checks, prior finance and evidence workflows and database OFFLINE/ONLINE fingerprints belong to the earlier audit. The browser finance harness uses API preparation. The new analysis did not recompile, reseed or repeat these write journeys. No actual backup restoration, external partner confirmation, field-device validation, business sign-off or historical transfer was performed.
## Two separate measures

The earlier audit demonstrated **86/130 = 66.2%** across 26 capabilities using implementation, connection, persistence, test and integrated evidence. That calculation remains unchanged. Its area numbers are unrelated to the BRD M numbers.

**BRD implementation coverage is 27.75/112 = 24.8%.** Each exact rule on BRD pp. 7–20 counts once. This engineering estimate gives diminishing credit to incomplete support. It is not a forecast of effort. **Current BRD acceptance is 0/112.** No complete new rule has both current end-to-end proof and authorised reviewer sign-off under p. 28. Lack of that proof does not mean all code failed. The seven service objectives and the 14 user scenarios are separate release checks. All percentages round once.

| Class | Count | Credit per rule | Points | Basis |
| --- | --- | --- | --- | --- |
| V · Fully implemented and verified | 0 | 1 | 0 | Entire rule demonstrated and signed off |
| U · Implemented but unverified | 1 | 0.75 | 0.75 | Core rule appears implemented but complete current proof is missing |
| P · Partially implemented | 51 | 0.5 | 25.5 | Some enforceable behaviour exists and material controls remain |
| B · Backend only | 4 | 0.25 | 1.0 | Server support without the required operator journey |
| F · Frontend only | 0 | 0.25 | 0.0 | Interface without the necessary server enforcement |
| S · Mock or simulated | 2 | 0.25 | 0.5 | Only an illustrative or simulated substitute exists |
| M · Missing | 46 | 0 | 0 | No implementation of this business capability found |
| X · Broken | 6 | 0 | 0 | Observed failure or a direct contradiction in the inspected control flow |
| K · Blocked | 2 | 0 | 0 | Required external authority or input absent |

Classify a contradictory path as broken even when a nearby control works. A dependency on an absent module alone does not earn blocked status. Blocked is reserved for explicit external approvals or data. M22.1 specifically requests sandbox behaviour. It receives U for an existing labelled simulation without a current isolation and reporting test. M22.3 and M23.2 receive S because simulated transactions cover only a fraction of those obligations. Technical building blocks without the business record earn zero.

| Priority | Rules | Points | Implementation coverage | Accepted |
| --- | --- | --- | --- | --- |
| P0 | 90 | 26.25 | 29.2% | 0 |
| P1 | 20 | 1.5 | 7.5% | 0 |
| P2 | 1 | 0 | 0.0% | 0 |
| P3 | 1 | 0 | 0.0% | 0 |

Mixed priorities follow BRD p. 33. M22.2 is separately authorised live work. M24.2 is the pilot excess hold, with the rest of change administration in P1. M27.1–3 cover core tasks and traceable measures. M27.4 is the extended export set. M28.3 is the authorised rehearsal in P2. Minimum pilot reconciliation reports and environment identity remain P0. This split is a planning interpretation for sponsor review.

## Module reconciliation

| Module | BRD page | Responsible role | Rule classes in .1–.4 order | Points / 4 | Dependency |
| --- | --- | --- | --- | --- | --- |
| M01 · Sign-in and delegated access | 7 | Platform owner | X · P · P · P | 1.5 | Bootstrap and identity model |
| M02 · Organisation and vendor register | 7 | Contract manager | P · P · M · P | 1.5 | M01 |
| M03 · Project, budget and package register | 8 | Project sponsor | P · B · P · P | 1.75 | M02 |
| M04 · PIN-based tender discovery and award | 8 | Tender officer | M · M · M · M | 0 | M02, M03 |
| M05 · Agreements and document extraction | 9 | Contract officer | P · X · P · P | 1.5 | M04 |
| M06 · Work orders, BOQ and quality plan | 9 | Authorised engineer | P · M · P · P | 1.5 | M03, M05, M07 |
| M07 · GIS work areas and geofences | 10 | Spatial planner | P · M · P · M | 1.0 | M03 |
| M08 · Spatial locks and conflict resolution | 10 | Project manager | P · P · B · P | 1.75 | M06, M07 |
| M09 · Permissions and site access | 11 | Permit coordinator | M · M · M · M | 0 | M06, M07 |
| M10 · Sequencing and work dispatch | 11 | Planning lead | P · X · P · M | 1.0 | M08, M09 |
| M11 · Shift planning and daily progress | 12 | Site supervisor | P · M · M · M | 0.5 | M10 |
| M12 · Geofenced photographic proof | 12 | Field lead | P · P · P · P | 2.0 | M10, M11 |
| M13 · Offline queue and evidence register | 13 | Evidence custodian | M · P · P · P | 1.5 | M12 |
| M14 · Computer vision quality audit | 13 | Quality lead | P · P · P · X | 1.5 | M05, M06, M13 |
| M15 · Inspection, laboratory results and defects | 14 | Authorised engineer | P · P · P · P | 2.0 | M14 |
| M16 · Segment verification and handover | 14 | Receiving authority | X · M · M · X | 0 | M15 |
| M17 · Procurement, stores and materials | 15 | Stores lead | M · M · M · M | 0 | M02, M06 |
| M18 · Workforce, plant and subcontract costs | 15 | Contractor operations lead | P · M · M · M | 0.5 | M02, M06, M11 |
| M19 · Measurement Book and certification | 16 | Measuring engineer | M · M · M · M | 0 | M06, M16 |
| M20 · Running bills and vendor invoices | 16 | Commercial lead | B · M · M · B | 0.5 | M19 |
| M21 · Approval and payment eligibility | 17 | Finance approver | P · P · P · P | 2.0 | M20 |
| M22 · Settlement and escrow integration | 17 | Treasury lead | U · K · S · M | 1.0 | M21 |
| M23 · Reconciliation, retention and ledgers | 18 | Accounts lead | M · S · M · P | 0.75 | M22 |
| M24 · Changes, delays and claim decisions | 18 | Contract manager | M · M · M · M | 0 | M06, M10 |
| M25 · Completion and defect liability | 19 | Asset owner | M · M · P · M | 0.5 | M16, M23, M24 |
| M26 · Public progress and complaints | 19 | Public service lead | M · M · M · M | 0 | M25 |
| M27 · Notifications, analytics and reporting | 20 | Project controls lead | P · P · P · P | 2.0 | M01, M03 |
| M28 · Audit, data migration and recovery | 20 | Data owner | P · P · K · P | 1.5 | M01 |

## Blocking contradictions

The six broken classifications represent six rules, not six unrelated code defects. Only the first two were repeated as failing execution probes in this phase. The remaining four describe explicit conflicts between control flow and BRD behaviour. They still need isolated negative integration tests.

| ID | Evidence | Required result |
| --- | --- | --- |
| M01.1 | LoginPage.js:15 reads an absent demo global. start-api.ps1:8-14 needs ignored input. Earlier clean bundle had zero email controls. | Remove local.js. Login still renders. Missing required server configuration identifies the setup step without values. |
| M05.2 | api/intelligence.py:31-45 decodes bytes. contract_document_extractor.py:167 returned two unrelated candidates historically. Active publication was not observed. | Agenda, blank and unsupported input yield zero usable clauses and a review reason. A relevant document produces candidates only. |
| M10.2 | Assignments.cs:291-320 permits start on accepted status or manager update. Creation checks are not repeated here. | A direct start during rework or after permit expiry fails. A signed, accepted and permitted segment alone starts. |
| M14.4 | Quality.cs:126 computes completeness from distinct evidence divided by three. Milestones.cs:55 and Reviews.cs:255-263 do not enforce the required unrounded visual gate. | 84.99 goes to review. 85.00 advances only with other gates met. 92 plus failed density test causes rework, never OK. |
| M16.1 | Reviews.cs:255-263 sets COMPLETED and RELEASED during approval. No separate once-only segment verification. | Retry approval. One verification event exists, with no successor start or credit posted by the decision. |
| M16.4 | Assignment-level release lacks a receiver and separate segment checks. Whole and partial cases are conflated. | Segment mode opens accepted A1 alone. Whole-zone mode holds both. A reversal notifies both teams. |

## Portfolio implications

- **Retain** SQL-backed users, profiles, projects, vendors, geographic zones, assignments, evidence originals, previews, review checklists, worker attendance, aggregate analytics, CSV jobs, audit chain and sandbox posting history. Preserve route aliases and regression coverage.
- **Extend** five global roles into current party, department, contract and time-bound authority. Build on existing scheduling but replace same-zone-only decision logic with approved spatial intersections. Keep a limited supervisor task queue before delivering advanced dashboards.
- **Add missing records** for tender revisions and awards, priced BOQ, permits, shift logs, offline submission history, incoming handover, supplier orders, machinery, signed Measurement Book, separate financial ledgers, variations, asset takeover, warranty and public complaints.
- **Separate misleading states**. The current evidence completeness ratio is not the required visual rubric. Approval updates assignment release. Finance.cs:91 can mark PARTIALLY_PAID at authorisation, before confirmation. A later simulation sets a milestone to PAID. These states must never be interpreted as actual bank receipts.
- **Require explicit decisions** on corridor policy, approving bodies, GPS and sensor capability, pilot languages, evidence templates, score validation, rounding and retention, permission matrices, backup targets, controlled imports and payment mandates.

## Discovery references retained from BRD p. 29

| Earlier ID | BRD scope | Planned proof |
| --- | --- | --- |
| AL-01 | M03–05 | U02 |
| AL-02 | M07–08 | U03 |
| AL-03 | M09–10, M16 | U03, U06 |
| EX-01 | M11–13 | U04 |
| QA-01 | M05, M14 | U02, U05 |
| QA-02 | M06, M15–16 | U05–06 |
| FI-01 | M19–21, M24 | U07, U10 |
| FI-02 | M21–23 | U07–08 |
| GO-01 | M01–02, M27–28 | U01, U12 |
| OP-01 | M17–18, M25–26 | U09, U11 |
| FI-03 | M22–23 | U08, U14 |
| Service | N01–07 | U13 |

## How to use this package

Start with the readiness decision. Use the matrix to look up exact rule text, existing anchors and acceptance. Use the SRS to find the proposed commands, types, fields and alternative paths. Check the API ledger for aliases, screen inventory for reachable pages and permission matrix for the actor boundary. The workflow report provides the shared acceptance data. The backlog and sprint plan sequence remaining changes. Proposed names, estimates and interfaces are implementation guidance subject to approval. No additional application functionality was introduced.
