# Module completion report

InfraPulse-Migrated · 14 December 2026 · 0a2aa5a · SRS v1.0 review

[Gap analysis](SRS_IMPLEMENTATION_GAP_ANALYSIS.md) · [Trace data](SRS_REQUIREMENTS_TRACEABILITY.json) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Status](UPDATED_PROJECT_STATUS.md)

**SRS acceptance coverage is 0/112 (0.0%).** SRS pp. 45–48 require current evidence for the complete behaviour and observable result of a unique F rule. No rule has a complete passing evidence packet in this review. This measures acceptance proof, not the amount of working software. The current evidence register has two failed rule probes, two blocked rules and 108 untested full outcomes. Of six broken classifications, four are source contradictions without a new dynamic test. Do not count these as four executed failures.

**Earlier technical audit** — 86 of 130 criteria, 66.2%, across 26 capabilities. **Prior BRD estimate** — 27.75 weighted points out of 112, 24.8%, across 28 modules. The SRS uses its own acceptance criteria and counting method. The SRS numerator counts current passes once each. Unit passes, nearby routes and historical write results contribute zero without a complete current rule check. Seven service targets, 28 module scenarios and 14 integrated scripts are reported separately.

| Code | Classification | Count | Evidence threshold |
| --- | --- | --- | --- |
| V | Fully implemented and verified | 0 | Current positive and negative evidence covers the entire outcome. |
| U | Implemented but unverified | 1 | The core capability appears present but current proof is incomplete. |
| P | Partially implemented | 46 | Real controls cover only part of the required behaviour. |
| B | Backend only | 4 | Relevant API operations exist. The required UI workflow is absent or disconnected, and server checks may still be incomplete. |
| F | Frontend only | 0 | A presentation path lacks server enforcement. |
| S | Simulated | 2 | A sandbox effect substitutes for a more extensive required behaviour. |
| M | Missing | 51 | No matching business operation was found after checking equivalent code. |
| X | Broken | 6 | A fresh failed probe or direct control-flow conflict contradicts the SRS. |
| K | Blocked | 2 | External approval or evidence needed for the requested capability is missing. |

## Module decisions

Rows list the four F classifications in requirement order. An accepted count of zero is a test and review gap. Do not infer that a zero row requires replacing its implementation. The source context column references existing capabilities, including adjacent components that do not meet this rule. Follow a rule link for current routes, controllers, validations and missing work.

| Module | F.1 | F.2 | F.3 | F.4 | Accepted / 4 | Delivery | What can be retained or inspected |
| --- | --- | --- | --- | --- | --- | --- | --- |
| M01 · Sign-in and delegated access | [F01.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f01-1) X | [F01.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f01-2) P | [F01.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f01-3) P | [F01.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f01-4) P | 0/4 | S01, S02 | backend/Identity.cs · IdentityService and AuthController, Program.cs token validation, frontend/src/services/authService.js |
| M02 · Organisation and vendor register | [F02.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f02-1) P | [F02.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f02-2) M | [F02.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f02-3) M | [F02.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f02-4) P | 0/4 | S02 | backend/Vendors.cs · Apply and status, backend/Assignments.cs · create guard |
| M03 · Project, budget and package register | [F03.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-1) P | [F03.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-2) B | [F03.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-3) M | [F03.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-4) M | 0/4 | S04 | backend/Portfolio.cs · Operations.Manages, project status and manager assignment, Milestones.cs |
| M04 · PIN-based tender discovery and award | [F04.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f04-1) M | [F04.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f04-2) M | [F04.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f04-3) M | [F04.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f04-4) M | 0/4 | S04 | No tender service. Project postal codes are adjacent data only. |
| M05 · Agreements and document extraction | [F05.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f05-1) P | [F05.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f05-2) X | [F05.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f05-3) P | [F05.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f05-4) P | 0/4 | S03 | backend/Agreements.cs · Version, backend/Contracts.cs · Upload, ai-service/app/services/contract_document_extractor.py |
| M06 · Work orders, BOQ and quality plan | [F06.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f06-1) P | [F06.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f06-2) M | [F06.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f06-3) P | [F06.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f06-4) P | 0/4 | S05 | backend/Assignments.cs · vendor and linkage checks, Milestones.cs, Quality.cs |
| M07 · GIS work areas and geofences | [F07.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f07-1) P | [F07.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f07-2) M | [F07.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f07-3) P | [F07.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f07-4) M | 0/4 | S04 | backend/Zones.cs · Apply, backend/Evidence.cs · EvidenceImages.Coordinates, WorkZoneMap.js |
| M08 · Spatial locks and conflict resolution | [F08.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f08-1) P | [F08.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f08-2) P | [F08.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f08-3) B | [F08.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f08-4) P | 0/4 | S05 | backend/Dependencies.cs · SchedulingService.Evaluate, backend/Assignments.cs · creation transaction |
| M09 · Permissions and site access | [F09.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f09-1) M | [F09.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f09-2) M | [F09.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f09-3) M | [F09.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f09-4) M | 0/4 | S05 | No permit service. Worker access checks apply to people. |
| M10 · Sequencing and work dispatch | [F10.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f10-1) P | [F10.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f10-2) X | [F10.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f10-3) P | [F10.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f10-4) M | 0/4 | S06 | backend/Dependencies.cs · SchedulingService, backend/Assignments.cs · status and release |
| M11 · Shift planning and daily progress | [F11.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f11-1) P | [F11.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f11-2) M | [F11.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f11-3) M | [F11.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f11-4) M | 0/4 | S06 | backend/Assignments.cs and CorrectiveActions.cs supply lists only |
| M12 · Geofenced photographic proof | [F12.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f12-1) M | [F12.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f12-2) P | [F12.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f12-3) P | [F12.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f12-4) P | 0/4 | S07 | backend/Evidence.cs · EvidenceImages.Coordinates and Detect, frontend/src/components/evidence/EvidenceUploadPanel.js |
| M13 · Offline queue and evidence register | [F13.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f13-1) M | [F13.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f13-2) P | [F13.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f13-3) P | [F13.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f13-4) P | 0/4 | S07 | backend/Evidence.cs · downloads and integrity, Quality.cs assessment revisions |
| M14 · Computer vision quality audit | [F14.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f14-1) P | [F14.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f14-2) P | [F14.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f14-3) P | [F14.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f14-4) X | 0/4 | S08 | backend/Vision.cs · named HTTP client, backend/Quality.cs · assessment rules, ai-service/app/services/inference_pipeline.py |
| M15 · Inspection, laboratory results and defects | [F15.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f15-1) P | [F15.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f15-2) P | [F15.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f15-3) P | [F15.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f15-4) P | 0/4 | S08 | backend/Reviews.cs, Measurements.cs · ReviewOps, CorrectiveActions.cs. IntelligenceOrchestration.cs is registered but callers were not found. |
| M16 · Segment verification and handover | [F16.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f16-1) X | [F16.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f16-2) M | [F16.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f16-3) M | [F16.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f16-4) X | 0/4 | S09 | backend/Reviews.cs and Assignments.cs implement current release behaviour, Milestones.cs · Evaluate |
| M17 · Procurement, stores and materials | [F17.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f17-1) M | [F17.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f17-2) M | [F17.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f17-3) M | [F17.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f17-4) M | 0/4 | S13 | No matched purchase and receipt process |
| M18 · Workforce, plant and subcontract costs | [F18.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f18-1) P | [F18.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f18-2) M | [F18.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f18-3) M | [F18.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f18-4) M | 0/4 | S13 | backend/Workers.cs · assignment, site access and attendance |
| M19 · Measurement Book and certification | [F19.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f19-1) M | [F19.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f19-2) M | [F19.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f19-3) M | [F19.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f19-4) M | 0/4 | S10 | backend/Measurements.cs and Milestones.cs are adjacent QA and commercial functions only |
| M20 · Running bills and vendor invoices | [F20.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f20-1) B | [F20.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f20-2) M | [F20.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f20-3) M | [F20.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f20-4) B | 0/4 | S10 | backend/PaymentRequests.cs · FinanceOps and request processing, Finance.cs · review decisions |
| M21 · Approval and payment eligibility | [F21.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f21-1) P | [F21.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f21-2) P | [F21.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f21-3) P | [F21.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f21-4) P | 0/4 | S11 | backend/Milestones.cs · Evaluate, backend/Finance.cs · Decide and Issue |
| M22 · Settlement and escrow integration | [F22.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f22-1) U | [F22.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f22-2) K | [F22.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f22-3) S | [F22.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f22-4) M | 0/4 | S11, S18 | backend/Finance.cs · transaction and simulate-settlement, frontend/src/pages/MilestonesPage.js |
| M23 · Reconciliation, retention and ledgers | [F23.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f23-1) M | [F23.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f23-2) S | [F23.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f23-3) M | [F23.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f23-4) M | 0/4 | S12 | backend/Finance.cs · simulated transactions and dashboard, Agreements.cs · Settled |
| M24 · Changes, delays and claim decisions | [F24.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f24-1) M | [F24.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f24-2) M | [F24.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f24-3) M | [F24.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f24-4) M | 0/4 | S06, S14 | No commercial variation service. Inspection escalation in Reviews.cs is separate. |
| M25 · Completion and defect liability | [F25.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f25-1) M | [F25.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f25-2) M | [F25.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f25-3) P | [F25.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f25-4) M | 0/4 | S15 | backend/Defects.cs and DefectService.cs handle project defects, Portfolio.cs handles status |
| M26 · Public progress and complaints | [F26.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f26-1) M | [F26.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f26-2) M | [F26.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f26-3) M | [F26.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f26-4) M | 0/4 | S15 | No matched public case service |
| M27 · Notifications, analytics and reporting | [F27.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f27-1) P | [F27.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f27-2) P | [F27.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f27-3) P | [F27.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f27-4) P | 0/4 | S09, S14 | backend/Dashboard.cs, Analytics.cs, Reports.cs, Risk.cs and worker notification records |
| M28 · Audit, data migration and recovery | [F28.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f28-1) P | [F28.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f28-2) P | [F28.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f28-3) K | [F28.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f28-4) P | 0/4 | S02, S12, S17 | backend/Audit.cs · AuditService.Record, Portfolio.cs · Save, transfer.py, restart-check.py |

## Scope decisions

| Priority | Unique rules | Class mix | Current accepted | Scope |
| --- | --- | --- | --- | --- |
| P0 | 90 | 4 B, 34 M, 43 P, 2 S, 1 U, 6 X | 0 | Pilot including sandbox and core holds |
| P1 | 20 | 17 M, 3 P | 0 | Operational extension and extended exports |
| P2 | 1 | 1 K | 0 | Historical mapping rehearsal |
| P3 | 1 | 1 K | 0 | Conditional live integration |

For mixed priorities F24.2 is the pilot gate for changed scope. F27.1–3 are core queues and traceable totals. F27.4 covers extended reports in P1, with security of existing downloads required in P0. F28.3 covers approved data expansion. F22.2 alone covers a separately authorised live mandate. These are planning splits within SRS module priorities.

## Changes from the earlier BRD interpretation

Five capabilities were treated as partial under the earlier broader interpretation. Their F rules require specific transitions that the neighbouring feature does not supply. Other classifications were reviewed against the narrowed observable result even where unchanged.

| SRS rule | Current adjacent evidence | Missing control |
| --- | --- | --- |
| [F02.2](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f02-2) | Self-registration and project association exist. No scoped invitation or accepting-representative verification found. | Issue scoped one-use invitations with representative proof. Gate vendor order acceptance on that proof. |
| [F03.3](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-3) | Project budgets and finance totals exist without transactionally enforced concurrent commitments. | Lock the sanctioned balance while recalculating commitments. Verify two simultaneous proposals cannot overcommit a budget. |
| [F03.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f03-4) | Portfolio.cs:201–221 handles completion and cancellation. No order-transfer-aware archival path identified. | Introduce an archive guard over open orders and transfer documents with responsible-party links. Preserve status history. |
| [F12.1](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f12-1) | Uploads and manual GPS are available. An enforceable live-view sequence or supplementary flag was not identified. | Create guided live views with import provenance. Ordinary gallery uploads remain supplementary. |
| [F23.4](SRS_IMPLEMENTATION_GAP_ANALYSIS.md#f23-4) | Finance.cs:96–159 aggregates status and amounts. No reconciled ageing or per-currency close control identified. | Age open items by counterparty and currency. Reconcile unmatched receipts and block closure on unexplained differences. |

## Module-level acceptance exercises

These are planned scenarios. A related unit test or route visit cannot clear them.

| Scenario | Accountable authority | Exercise | Integrated script |
| --- | --- | --- | --- |
| T01 | Platform owner | Sign in from a clean checkout. Revoke an inspector while a review is open. The next signature must fail and the original decisions must remain. | U01 |
| T02 | Contract manager | A prime assigns part of a package to a specialist. An unauthorised subcontract stays pending and the specialist cannot open unrelated orders. | U01 |
| T03 | Project sponsor | Create two packages under different authorities on one corridor. Each party sees the shared dates and only its own commercial terms. | U02 |
| T04 | Tender officer | An amended deadline replaces the visible date. The prior notice remains traceable and a cancelled version cannot be converted to an order. | U02 |
| T05 | Contract officer | Process the unrelated agenda and an authentic agreement. The first produces no active clauses. The second supplies reviewable source references. | U02 |
| T06 | Authorised engineer | An order lacking the required density test definition cannot start. Publishing an approved plan creates a traceable milestone and resubmission path. | U02 |
| T07 | Spatial planner | Two packages in different PINs share a junction. The planner sees the conflict. Two independent streets in one PIN can proceed in segment mode. | U03 |
| T08 | Project manager | Two planners request the same zone simultaneously. Only one booking succeeds. A retry cannot create a duplicate or displace the winner. | U03 |
| T09 | Permit coordinator | A renewed permit covers A1 only. A2 remains blocked and the site lead sees which permission must be extended. | U03 |
| T10 | Planning lead | Try to start resurfacing before inspection, during rework and after release. Only the eligible segment opens, even through a direct start request. | U03 |
| T11 | Site supervisor | Complete one daily report on a phone with an interruption, idle hire and a revised quantity. All actions remain reachable without page overflow. | U04 |
| T12 | Field lead | Record a genuine on-site capture and an uncertain fix near the boundary. Show the reason for each outcome. Metadata alone cannot certify location. | U04 |
| T13 | Evidence custodian | Reconnect after a phone restart, submit twice and replace a photo. Retrieve the original and revision separately with only one active submission. | U04 |
| T14 | Quality lead | Exercise 84.99, 85.00, a model outage and a high score with a failed test. Only a complete and independently accepted packet may verify. | U05 |
| T15 | Authorised engineer | A2 scores 92 but fails the density test. Reject it, record the repair, accept the new passing result and retain both assessments. | U05 |
| T16 | Receiving authority | Vendor 2 accepts A1 and objects to A2. Only A1 opens under segment mode. In whole-zone mode both wait until the entire zone is released. | U06 |
| T17 | Stores lead | Order 100 units, receive 96 and reject four. Only 92 qualify for payment. Track eight outstanding until replacement, credit or cancellation. | U09 |
| T18 | Contractor operations lead | A machine works six hours and waits two. Approve six hours, refer standby to the hire agreement and show the unresolved cost separately. | U09 |
| T19 | Measuring engineer | A contractor claims 420 m². Check measurement supports 400 m². Certify only the allowed quantity and leave 20 m² in dispute. | U07 |
| T20 | Commercial lead | Submit through Angular, return one line, correct it and certify. A previous 80 m certificate leaves 40 m billable when the accepted total reaches 120 m. | U07 |
| T21 | Finance approver | A verified but unfunded bill stays certified and unpaid. After funding, two approval attempts produce one authorisation and one audit trail. | U07 |
| T22 | Treasury lead | Lose the response after dispatch. Reconcile the original reference and replay confirmation. Show one financial effect and no second debit. | U08, U14 |
| T23 | Accounts lead | Match a partial receipt, reverse it and repay against the corrected balance. A government receipt must not clear the specialist’s separate invoice. | U08 |
| T24 | Contract manager | A detour adds 12 m. Hold the excess until a signed variation is linked. Reject a second claim for the same length under the previous revision. | U10 |
| T25 | Asset owner | A defect is reported after payment. Preserve the prior receipt, record the repair decision and release applicable retention only when its conditions pass. | U11 |
| T26 | Public service lead | A resident reports subsidence along the trench. Route it to the road owner and check later work before assigning a defect to either vendor. | U11 |
| T27 | Project controls lead | Reconcile counts to a named set of test records. A repeated alert must not create another task. A vendor export must omit other firms’ financial data. | U12 |
| T28 | Data owner | Restore an authorised test snapshot. Retrieve both photo versions, reconstruct the decision log and reconcile the outstanding balance without issuing another release. | U12, U14 |
