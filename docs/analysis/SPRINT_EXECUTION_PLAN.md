# Sprint execution plan

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Gaps](BRD_GAP_ANALYSIS.md) · [Traceability](REQUIREMENTS_TRACEABILITY_MATRIX.md) · [SRS](SOFTWARE_REQUIREMENTS_SPECIFICATION.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Permissions](ROLE_PERMISSION_MATRIX.md) · [Workflows](BUSINESS_WORKFLOW_ANALYSIS.md) · [Database](DATABASE_GAP_ANALYSIS.md) · [API](API_GAP_ANALYSIS.md) · [AI](AI_FEASIBILITY_AND_GAP_ANALYSIS.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

## Sequencing assumptions

Use the following order as a gated plan, not a calendar commitment. The planning assumption is two-week sprints with roughly 40 usable team person-days per sprint across engineering, QA and operations. Actual staffing is unknown. Within each row deliver prerequisites first. Work above capacity or unresolved reviewer decisions moves to another iteration before dependent work begins. The estimates are planning ranges, not measured velocity. Deliver changes behind controlled release flags in the existing project. No financial or historical operation is authorised.

A dependency on a later task explicitly labelled as an integration retest means the earlier scope implements the policy and fails closed until the counterpart arrives. Build the minimal party identity in the first grant model, then complete qualification in BR-02. Use test doubles only inside isolated tests. Never seed operational truth from unreviewed QA rows.

| Sprint | Outcome and sequence | Tasks in order | Range in person-days | Exit evidence |
| --- | --- | --- | --- | --- |
| S01 | Clean startup and QA baseline | EN-01 → BR-01 | 12–20 | U01 setup. Independently launch without reference assets. Show configuration diagnostics and two named test parties. |
| S02 | Party scope, audit foundation and mobile shell | BR-02 → BR-28a → EN-02 | 19–33 | U01 with revocation, independent signer, protected originals and first mobile suite. |
| S03 | Funding, tender and geography | BR-03 → BR-04 → BR-07 | 24–41 | Two authorities share corridor geometry. Correct the PIN deadline and reject withdrawn award. |
| S04 | Terms and order controls | BR-05 → BR-06 | 19–31 | U02 with tested extraction abstention, BOQ, accepting vendor and density plan. |
| S05 | Concurrent reservation and permit checks | BR-08 → BR-09 | 15–27 | Two requests race across zones. Test expired, emergency and renewed A1-only permissions. |
| S06 | Dispatch, scope holds and shift execution | BR-10 → BR-24a → BR-11 | 17–29 | U03. Check all start paths and rejected detour. Capture a daily correction. |
| S07 | Device capture and offline evidence | BR-12 → BR-13 | 19–33 | U04 on a supported phone. Recover after 24 hours and show both immutable versions. |
| S08 | Screening and quality decisions | BR-14 → BR-15 | 19–33 | U05 with exact thresholds, failure, blocked concealment, correction and signed retest. |
| S09 | Receiving party and linked queues | BR-16 → BR-27a | 13–22 | U06 in both policies. Alert replay creates no second task. Recheck blocked direct start. |
| S10 | Measurement Book and billing | BR-19 → BR-20 | 19–33 | First part of U07 entirely through Angular. Confirm 40 m and INR 76,000. |
| S11 | Independent finance and simulator | BR-21 → BR-22a | 16–28 | Complete U07. Invalidate changed beneficiary. Start U08 with lost outcome and replay. |
| S12 | Reconciliation and restore | BR-23 → BR-28b | 14–23 | U08 and U12. Reconcile partial receipts and linked reversal. Restore both photo versions with dispatch frozen. |
| S13 | Supervised pilot gate | EN-03 | 9–16 | U01–U08, U12 and U13 on one tagged build. Release only a supervised sandbox trial after approval. |
| S14 | Stores, labour and plant | BR-17 → BR-18 | 20–33 | U09. Reconcile short delivery, standby and specialist balance with separate buyers. |
| S15 | Variations and management reporting | BR-24b → BR-27b | 7–13 | U10 and U12. Reconcile approved change limits and all four redacted report types. |
| S16 | Aftercare and public service | BR-25 → BR-26 | 15–27 | U11 and rerun U13. Test later utility cut, privacy, reopening and retention duties. |
| S17 | Optional authorised historical rehearsal | BR-28c | 5–10 | U14 synthetic rollback and independent approval gate. Historical execution requires a separate written decision. |
| S18 | Optional live pathway assessment | BR-22b | 5–10 | Only after separate authority. U14 contract tests in a non-live environment. No payout authorised by this plan. |

The P0 estimate is **215–369 person-days**. P0 and P1 together are **257–442 person-days** before conditional work. If staffing or access delays the programme, preserve gate order. The final two rows are independent approval tracks after their prerequisites. Historical authorisation does not confer live treasury authority.

## Handoffs and ownership

- Engineering and QA own startup and a named, repeatable environment. Preserve the current 128 frontend executions, note five overlapping cases, and retain the 22 Python tests as regression baselines. Add .NET domain and SQL integration suites and browser tests using independent users. Record a versioned deployment and rollback plan.
- The sponsor and contracting authorities approve the corridor, participating parties, notice source, currency, whole-zone or segment rules, working windows and any permissible overlap before the field scenario.
- The quality authority approves devices, evidence templates, acceptable uncertainty, witness stages, reviewer independence, model validation, mandatory tests and appeal path. Rehearse one lost connection and one failed hidden stage before field trial.
- Finance approves sandbox balances, rate and rounding examples, retention and receipt treatment, authority limits, payee versioning and simulated partner responses. Data and finance owners witness a cold restore before the pilot.
- At every sprint boundary save build and configuration identity, environment, test actor roles, input fixtures, request and audit references, redacted UI captures, database observations, failures and reviewer. A partial script does not clear all its rules. A critical access, quality or money defect blocks its release.

## Release decisions

**After S06** demonstrate only controlled assignment and refusal. A receiver-dependent activity remains blocked until S09. **After S09** demonstrate a two-vendor technical handover under both policies. **After S13** consider a supervised real-device trial alongside existing records if all P0 tests, service objectives and owner reviews pass. **After S16** reassess operational readiness. U14 remains separate for each affected approval. No sprint itself authorises production, live automation or historical cutover.
