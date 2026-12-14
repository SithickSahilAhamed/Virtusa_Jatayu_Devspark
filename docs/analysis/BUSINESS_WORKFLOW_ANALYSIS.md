# Business workflow analysis

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Gaps](BRD_GAP_ANALYSIS.md) · [Traceability](REQUIREMENTS_TRACEABILITY_MATRIX.md) · [SRS](SOFTWARE_REQUIREMENTS_SPECIFICATION.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Permissions](ROLE_PERMISSION_MATRIX.md) · [Database](DATABASE_GAP_ANALYSIS.md) · [API](API_GAP_ANALYSIS.md) · [AI](AI_FEASIBILITY_AND_GAP_ANALYSIS.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

## Workflow review

This review compares source transitions and earlier test evidence with BRD pp. 21–28 and 33. It is a design and gap review, with no new end-to-end business writes. W numbers follow the requested journey list and differ from M module numbers. Each target sequence is a proposed acceptance path. A resource entering a later stage requires a current, scoped, independently authorised decision wherever specified.

### W01 · Organisation and user onboarding

**Current break.** Clean startup fails without demo data. Account provisioning is separate from scoped membership.

**Required path.** Configure → verify party → invite → accept → grant scope → challenge privileged approval → revoke and reassign.

**Trace.** M01, M02 · U01. Target workspaces include `/operations/delegations`, `/operations/parties`.

**Validation.** Sign in from a clean checkout. Revoke an inspector while a review is open. The next signature must fail and the original decisions must remain.

### W02 · Government department management

**Current break.** User department text and project manager links do not model a public authority with funding and map rights.

**Required path.** Create two authorities → confirm funding mandates → agree one corridor → share dates but isolate terms.

**Trace.** M02, M03, M07 · U01, U02, U03. Target workspaces include `/operations/parties`, `/operations/packages`, `/operations/extents`.

**Validation.** A prime assigns part of a package to a specialist. An unauthorised subcontract stays pending and the specialist cannot open unrelated orders.

### W03 · Contractor and vendor registration

**Current break.** Vendor profile and active assignment checks stop short of qualification expiry and approved specialists.

**Required path.** Verify identity → qualify → confirm buyer and representative → limit subcontract → refer suspensions.

**Trace.** M02, M06 · U01, U02. Target workspaces include `/operations/parties`, `/operations/orders`.

**Validation.** A prime assigns part of a package to a specialist. An unauthorised subcontract stays pending and the specialist cannot open unrelated orders.

### W04 · Tender creation and PIN discovery

**Current break.** Project PIN search cannot establish official notice currency or award.

**Required path.** Publish source → search by PIN → watch revision → amend → validate signed award.

**Trace.** M04 · U02. Target workspaces include `/operations/notices`.

**Validation.** An amended deadline replaces the visible date. The prior notice remains traceable and a cancelled version cannot be converted to an order.

### W05 · Contract and BOQ management

**Current break.** Contract upload can produce invented candidates. Agreement and criteria do not form an approved BOQ.

**Required path.** Classify → verify passages → sign current terms → price BOQ → confirm quality plan.

**Trace.** M05, M06 · U02. Target workspaces include `/operations/terms`, `/operations/orders`.

**Validation.** Process the unrelated agenda and an authentic agreement. The first produces no active clauses. The second supplies reviewable source references.

### W06 · Project and milestone creation

**Current break.** Project UI works locally. Milestone creation and package budgeting are incomplete in Angular.

**Required path.** Sanction → package → set milestones → assign measures → check available funding.

**Trace.** M03, M06 · U02. Target workspaces include `/operations/packages`, `/operations/orders`.

**Validation.** Create two packages under different authorities on one corridor. Each party sees the shared dates and only its own commercial terms.

### W07 · GIS and geofenced work allocation

**Current break.** Zone centre and radius cannot establish a signed route segment or junction boundary.

**Required path.** Approve geometry → version exclusions → select segment → test uncertainty at boundary.

**Trace.** M07, M12 · U03, U04. Target workspaces include `/operations/extents`, `/operations/captures`.

**Validation.** Two packages in different PINs share a junction. The planner sees the conflict. Two independent streets in one PIN can proceed in segment mode.

### W08 · Spatial locking and overlap prevention

**Current break.** Creation locks one zone. Date updates lack matching conflict checks. Different IDs can represent shared space.

**Required path.** Intersect and lock affected scope → evaluate compatibility → reserve once → revalidate edits → retain overrun.

**Trace.** M07, M08 · U03. Target workspaces include `/operations/extents`, `/operations/reservations`.

**Validation.** Two packages in different PINs share a junction. The planner sees the conflict. Two independent streets in one PIN can proceed in segment mode.

### W09 · Multi-vendor dependency scheduling

**Current break.** Current traversal prevents repeated recursion. It does not demonstrate cycle rejection or permit checks at dispatch.

**Required path.** Construct segment graph → reject cycle → check every predecessor and current permit → dispatch atomically.

**Trace.** M08, M09, M10 · U03. Target workspaces include `/operations/reservations`, `/operations/permits`, `/operations/dispatch`.

**Validation.** Two planners request the same zone simultaneously. Only one booking succeeds. A retry cannot create a duplicate or displace the winner.

### W10 · Work order assignment

**Current break.** Status patch can start accepted work without the full set of authorisations.

**Required path.** Issue revision → resolve clarification → vendor accepts → verify actual right to start.

**Trace.** M06, M09, M10 · U02, U03. Target workspaces include `/operations/orders`, `/operations/permits`, `/operations/dispatch`.

**Validation.** An order lacking the required density test definition cannot start. Publishing an approved plan creates a traceable milestone and resubmission path.

### W11 · Site execution and daily progress

**Current break.** Personal work and attendance are available. No verified daily production or interruption journal.

**Required path.** Brief crew → record quantities and resources → pause → resume → supervisor confirms or returns.

**Trace.** M11, M18 · U04, U09. Target workspaces include `/operations/shifts`, `/operations/costs`.

**Validation.** Complete one daily report on a phone with an interruption, idle hire and a revised quantity. All actions remain reachable without page overflow.

### W12 · GPS-based photographic evidence

**Current break.** Image storage and radius checks exist. No proven offline synchronisation, challenge or complete per-photo sensor record.

**Required path.** Capture required views → assess location → seal draft → sync once → verify receipt and retrieve originals.

**Trace.** M12, M13 · U04. Target workspaces include `/operations/captures`, `/operations/submissions`.

**Validation.** Record a genuine on-site capture and an uncertain fix near the boundary. Show the reason for each outcome. Metadata alone cannot certify location.

### W13 · AI-based quality inspection

**Current break.** A per-file analysis action and count-based completeness cannot prove the visual threshold for the whole revision.

**Required path.** Validate packet → queue model → compare approved rubric → check confidence, tests and critical findings.

**Trace.** M13, M14 · U04, U05. Target workspaces include `/operations/submissions`, `/operations/screenings`.

**Validation.** Reconnect after a phone restart, submit twice and replace a photo. Retrieve the original and revision separately with only one active submission.

### W14 · Human inspection and approval

**Current break.** Human decisions exist. Approval currently changes assignment release immediately.

**Required path.** Assign independent reviewer → check lab, revision and conflicts → sign technical finding only.

**Trace.** M14, M15 · U05. Target workspaces include `/operations/screenings`, `/operations/inspections`.

**Validation.** Exercise 84.99, 85.00, a model outage and a high score with a failed test. Only a complete and independently accepted packet may verify.

### W15 · Rejection, rework and resubmission

**Current break.** Rework and reassessment paths exist. Automatic defect opening, independent appeal and retest linkage remain incomplete.

**Required path.** Fail stage → assign defect → correct → supersede evidence → sign retest → preserve first result.

**Trace.** M15 · U05. Target workspaces include `/operations/inspections`.

**Validation.** A2 scores 92 but fails the density test. Reject it, record the repair, accept the new passing result and retain both assessments.

### W16 · Vendor-to-vendor handover

**Current break.** No receiver packet or objection boundary. Assignment release conflates distinct decisions.

**Required path.** Verify once → offer exact extent → accept or object → end old occupancy → recheck incoming order and access.

**Trace.** M16, M10 · U03, U06. Target workspaces include `/operations/handovers`, `/operations/dispatch`.

**Validation.** Vendor 2 accepts A1 and objects to A2. Only A1 opens under segment mode. In whole-zone mode both wait until the entire zone is released.

### W17 · Material, labour and machinery management

**Current break.** Worker records cover only part of attendance. No goods, hire or agency cost match.

**Required path.** Order → receive and quarantine → assign or issue → approve actual usage → match invoice and hold exceptions.

**Trace.** M17, M18 · U09. Target workspaces include `/operations/stores`, `/operations/costs`.

**Validation.** Order 100 units, receive 96 and reject four. Only 92 qualify for payment. Track eight outstanding until replacement, credit or cancellation.

### W18 · Measurement Book management

**Current break.** Quality readings lack signed BOQ intervals and separate measurement checks.

**Required path.** Record dimensions → contractor acknowledges → independently check → dispute excess → certify accepted units.

**Trace.** M19 · U07. Target workspaces include `/operations/measurement-books`.

**Validation.** A contractor claims 420 m². Check measurement supports 400 m². Certify only the allowed quantity and leave 20 m² in dispute.

### W19 · Invoice generation and approval

**Current break.** API requests and clarification exist. Earlier browser test prepares upstream states in code.

**Required path.** Draft → submit → return line → correct → deduct prior certificates → certify immutable bill.

**Trace.** M19, M20 · U07. Target workspaces include `/operations/measurement-books`, `/operations/bills`.

**Validation.** A contractor claims 420 m². Check measurement supports 400 m². Certify only the allowed quantity and leave 20 m² in dispute.

### W20 · Conditional payment authorisation

**Current break.** Positive amount, creator check and a lock exist. Beneficiary changes and finance mandates lack full enforcement.

**Required path.** Recalculate → check funds and due date → reserve → separate sign-off → invalidate if terms change.

**Trace.** M21 · U07. Target workspaces include `/operations/eligibility`.

**Validation.** A verified but unfunded bill stays certified and unpaid. After funding, two approval attempts produce one authorisation and one audit trail.

### W21 · Simulated settlement and reconciliation

**Current break.** Simulated final state exists. Unknown partner outcome, receipt allocation and reversal are not demonstrated.

**Required path.** Dispatch sandbox → retain unknown reservation → verify same reference → allocate receipt → reverse by link.

**Trace.** M22, M23 · U08. Target workspaces include `/operations/instructions`, `/operations/balances`.

**Validation.** Lose the response after dispatch. Reconcile the original reference and replay confirmation. Show one financial effect and no second debit.

### W22 · Disputes and variation management

**Current break.** Inspection escalation is not a signed contract change or independent time and cost resolution.

**Required path.** Quote → block excess → recheck permits → decide time and cost separately → settle or appeal.

**Trace.** M15, M24 · U05, U10. Target workspaces include `/operations/inspections`, `/operations/variations`.

**Validation.** A2 scores 92 but fails the density test. Reject it, record the repair, accept the new passing result and retain both assessments.

### W23 · Notifications and escalation

**Current break.** Worker notifications and risk alerts exist. No general timed escalation processor identified.

**Required path.** Create one task → send → retry → notify alternate → notify owner → record disposition.

**Trace.** M27 · U12. Target workspaces include `/operations/queues`.

**Validation.** Reconcile counts to a named set of test records. A repeated alert must not create another task. A vendor export must omit other firms’ financial data.

### W24 · Analytics and reporting

**Current break.** Aggregate dashboards and CSV jobs exist. Row-level reconciliation and exports for all requested registers remain open.

**Required path.** Filter scope → compute and label freshness → drill down → compare redacted export to visible records.

**Trace.** M27 · U12. Target workspaces include `/operations/queues`.

**Validation.** Reconcile counts to a named set of test records. A repeated alert must not create another task. A vendor export must omit other firms’ financial data.

### W25 · Audit history

**Current break.** Hash chain exists. Separate commits and repeated legacy display codes weaken reconstruction.

**Required path.** Record event with business change → seal digest → verify by immutable ID → apply retention or hold.

**Trace.** M28 · U12. Target workspaces include `/operations/assurance`.

**Validation.** Restore an authorised test snapshot. Retrieve both photo versions, reconstruct the decision log and reconcile the outstanding balance without issuing another release.

### W26 · Project completion and maintenance

**Current break.** Project completion status lacks formal transfer, liability calendar and final account decision.

**Required path.** Final inspection → gather as-built and permit closure → transfer duties → handle later defect → settle retained lots.

**Trace.** M25, M23 · U08, U11. Target workspaces include `/operations/assets`, `/operations/balances`.

**Validation.** A defect is reported after payment. Preserve the prior receipt, record the repair decision and release applicable retention only when its conditions pass.

### W27 · Citizen grievances

**Current break.** No isolated public case intake, ownership review or reopening workflow identified.

**Required path.** Approve summary → file privately → route by segment → investigate later work → resolve or reopen.

**Trace.** M26, M25 · U11. Target workspaces include `/public/concerns`, `/operations/assets`.

**Validation.** A resident reports subsidence along the trench. Route it to the road owner and check later work before assigning a defect to either vendor.

### W28 · Data migration and recovery

**Current break.** Schema scripts and prior database transitions do not prove reconciled import or coordinated recovery.

**Required path.** Inventory → obtain authority → rehearse isolated reconciliation → verify rollback → restore consistent state → reopen after clearance.

**Trace.** M28 · U12. Target workspaces include `/operations/assurance`.

**Validation.** Restore an authorised test snapshot. Retrieve both photo versions, reconstruct the decision log and reconcile the outstanding balance without issuing another release.

## Integrated acceptance case A · PIN 400001

Use two legal buyers, two separately signed-in vendors, an authorised engineer independent of both, a finance preparer and a separate approver. Record a controlled dataset and the exact revision IDs. WO-01 covers utility work and base reinstatement. WO-02 covers resurfacing. Both authorities agree on Zone A. A1 covers 0–80 m and A2 covers 80–120 m. Resolve shared endpoints and traffic separation through the approved map, not the postal code.

| Stage | Required result | Counterexample to test |
|---|---|---|
| Before field work | Current award, agreement, BOQ, signed maps, approved permit and reservation per order | Cancel award, expire A2 access or submit competing reservations under another PIN |
| Days 1–3 | Vendor 1 controls the trench. Record prescribed open-stage proof before concealment | Vendor 2 direct start fails and identifies the missing clearance |
| Day 4 | A1 scores 91 with passing test. A2 scores 92 but fails density. Sign A1 only | A2 cannot pass on its visual score. Keep it assigned for repair |
| Days 5–6, segment mode | Receiver accepts A1. Recheck separation, incoming slot and permit before resurfacing. A2 stays with Vendor 1 | Object to A2 and verify that neither elapsed time nor A1 acceptance releases it |
| Day 7 | A2 scores 89 after repair. Keep the failure and linked passing lab retest. Sign, accept and recheck occupancy before start | Duplicate release yields one effective transfer |
| Whole-zone rerun | Both extents wait for full clearance before Vendor 2 mobilises | If terms allow, A1 may still receive a partial financial certificate without early physical access |

## Case B · Technical result

A server receipt confirms storage only. Review the ordered failure states in the AI report. Bind every signature to current evidence, rubric, sample and test revisions. A corrected lab result freezes affected unissued releases and routes active teams to the responsible authority. Technical verification starts two separate evaluations for transfer and payable eligibility. Neither one grants the other.

## Case C · Bill, simulated instruction and receipt

Illustrative INR values only. Enter 120 m cumulatively through the vendor UI. Return an invoice missing the order number. Correct it in the same family and certify with an independent engineer. No API-only fixture may advance the workflow during U07.

| Metric | Bill 1 | Bill 2 | Combined |
|---|---:|---:|---:|
| Newly certified metres | 80 | 40 | 120 |
| Gross at INR 2,000/m | 160,000 | 80,000 | 240,000 |
| Retention at 5% | 8,000 | 4,000 | 12,000 |
| Certified net | 152,000 | 76,000 | 228,000 |
| Confirmed at first review | 100,000 | 0 | 100,000 |
| Open before further reservations | 52,000 | 76,000 | 128,000 |
| Open after both verified sandbox confirmations | 0 | 0 | 0 |

Bill 2 deducts the entire previously certified 80 m even though Bill 1 is only partly paid. Review effective payee and mandate at approval and immediately before dispatch. An unknown response retains the reservation. Reconcile the same reference. Post exactly one allocation per confirmed receipt. INR 12,000 remains withheld for separate disposition. A specialist owed 120 × INR 700 has a separate INR 84,000 invoice. Its own INR 50,000 receipt leaves INR 34,000 open irrespective of owner payments. The example excludes taxes and other recoveries.

## Case D · Exceptions and exit authority

| Trigger | Immediate control | Exit evidence |
|---|---|---|
| Concealed stage | Keep missing open-stage evidence visible | Signed engineering recovery assessment, no substituted finished photo |
| Emergency utility access | Notify both crews and record limited authority without delaying external response | Revised permits and map assessment before return |
| Abandonment | Freeze starts, measure work to date, inventory materials and defects | Replacement order for remaining scope with a separate ledger |
| 12 m detour | Keep illustrative INR 24,000 outside payable scope | Authorised new extent, rate and permit or recorded rejection |
| Receiver objection | Record exact location and reason. Distinguish technical defect from resource delay | Joint finding, correction or revised mobilisation |
| Corrected lab result | Suspend affected pending releases, notify engineer and successor | New disposition and any explicit contractual adjustment |
| Unknown financial outcome | Reserve, query original reference and prohibit a second send | One confirmed effect and linked reversal if applicable |
| Resident complaint | Restrict reporter data and investigate later excavation | Attributed repair, reinspection and redacted response |

Each hold carries scope, owner, reason, next action, due time and escalation. Alert the alternate after one approved window and owner after two. Use the immediate approved channel for urgent incidents. Delay never changes the outcome to approval.
