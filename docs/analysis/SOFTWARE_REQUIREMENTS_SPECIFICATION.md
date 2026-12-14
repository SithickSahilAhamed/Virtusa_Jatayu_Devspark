# Software requirements specification

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Gaps](BRD_GAP_ANALYSIS.md) · [Traceability](REQUIREMENTS_TRACEABILITY_MATRIX.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Permissions](ROLE_PERMISSION_MATRIX.md) · [Workflows](BUSINESS_WORKFLOW_ANALYSIS.md) · [Database](DATABASE_GAP_ANALYSIS.md) · [API](API_GAP_ANALYSIS.md) · [AI](AI_FEASIBILITY_AND_GAP_ANALYSIS.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

## 1. Scope and decision model

The product coordinates work on shared infrastructure from public notice through aftercare. The pilot must prove which extent a second vendor may occupy, which proof cleared a hidden stage and which certified amount remains payable. The signed notice, legal agreement, site authority, independent engineer and finance mandate have different owners. The platform records their decisions. The BRD baseline is proposed and unsigned.

Retain Angular, ASP.NET Core Web API, EF Core, SQL Server 2022 and Python FastAPI/OpenCV. Extend working controllers, claims, media storage, audit history and views with additive migrations and versioned contracts. Preserve the existing API aliases until a compatibility suite and deprecation decision exist. No requirement below constitutes release, data transfer or live financial authority.

## 2. Shared contracts

- Each command checks authenticated actor, active organisation, applicable contract, assignment, record, effective delegation, allowed transition and expected version at commit. Public summaries and complaint intake have explicit narrow exceptions. Grant administration confers no operational approval. Never approve one’s own submission, including across multiple roles.
- A successful decision saves an immutable record, revision, actor, server time, reason, correlation ID and event in the same SQL transaction or a transactional outbox. Retry with the same scoped operation ID and identical content returns the original result. Reject altered content. Keep all earlier signatures and dispositions readable.
- Required fields apply at the action using them. Drafts can be incomplete. Read models, public responses and command inputs are separate projections. Server-controlled timestamps, prior values, actor IDs, status, balances and hashes cannot be supplied as authoritative by the client. IDs are opaque existing keys or new GUIDs with matching FK types. New records also have scope, revision, createdAt, createdBy and rowversion. Retain existing key formats.
- Text lengths, endpoint shapes and decimal precisions here are proposed technical defaults. Trim identifiers, allowlist status and category codes, enforce unique business keys within scope and return field-level messages. PIN is a six-digit Indian postal code beginning 1–9. Store instants with UTC offset and retain site timezone for permitted hours. Use half-open time windows and defined chainage ownership at shared endpoints. Spatial overlap remains a safety decision even at a touching boundary.
- Decimal money and quantities use explicit units and currencies. Never use binary floating point for certification. Store calculation inputs and policy versions, apply approved rounding at defined stages and disclose adjustments. Monetary components are non-negative magnitudes with signed posting direction. Age, accuracy, meters, idle duration and cumulative quantities are non-negative. Coordinates and signed sensor axes can be negative. Optional sensor values are unknown when absent. Do not substitute examples.
- Conditional fields become mandatory when relevant, including reasons for denial, owner and due date on holds, proof on award or publication, signed tests when prescribed, parent order for subcontract, receiver on transfer and beneficiary version on financial approval. Lists are ordered with stable line IDs. Minima and maxima must be consistent. A hold exposes only permitted details, a named owner, due time, action and escalation route. Expiry never grants approval.
- Angular must show empty, loading, stale, denied, offline, conflict and retry states. Preserve entered data across recoverable errors. Verify mobile action reach, keyboard focus and translated messages. Do not place private credentials or real identities in client fixtures.
- The proposed command paths below augment existing APIs. The API analysis defines transport rules. Screens, lifecycle and schema are target designs. For actual behaviour consult the traceability entry linked from each rule. Each module’s normal path is the sequence of applicable actions. Alternative branches and read-only actions are conditional, not mandatory sequential mutations.

### Action-specific inputs and defaults

- The field lists describe an aggregate across its lifetime, including read-only outputs. Collect each field only at its owning step. Do not require final outputs to create a draft. For example, a resident supplies location, description and optional image. The server assigns a case reference and stores only a tracking proof hash. Publication fields belong to the authorised officer. A booking may have zero conflicts. A concluded no-change record reports zero rather than an invented cost.
- Sign-in uses the existing identity contract. Never persist, display back or log password input. Grant approval and step-up proof are separate inputs. The first party and administrator require controlled bootstrap outside self-registration. Attach scope through a verified grant before organisation operations.
- Use approved reference lists for party type, units, scope mode, stage, activity, outcome, channel, responsibility and hold reason. Empty BOQ, witness, required-view or prescribed-test definitions block activation. A signed policy can explicitly mark a non-applicable test category. Treat missing or stale values differently from approved non-applicability.
- M12 challenges are bound to a previously issued task. Offline work must use an unexpired authorised capture challenge or enter manual review. Persist a non-secret reference to protected key material. Server-only receipt and job outputs are absent until received. Do not log credentials, raw evidence, precise worker location or payment details in telemetry.
- Receipt, asset, dispute, laboratory and appeal subrecords are required only when that branch applies. A final inspection with no open items records an empty list. Every final case containing a decision includes time, actor, effective scope and version, even where not repeated in the table. For money, an adjustment may be signed only when the rounding policy permits it.

## 3. Service acceptance

| Control | Area | Proposed acceptance | Evidence limit |
| --- | --- | --- | --- |
| N01 | Clean setup | Run documented setup on an empty authorised environment with external secrets. Remove optional demo data and one required setting separately. Ordinary login, refresh and sign-out must work or show a safe, precise setup diagnostic. | Historical clean login failed. No new install. |
| N02 | Mobile | Retest every previous destination and new screen at 320, 360, 390 and 768 CSS px. No page-level overflow. Keep grid scroll contained. Check camera, keyboard, orientation and reach on physical devices. | Earlier 33/34 admin routes overflowed at 390 px. |
| N03 | Accessibility | Keyboard-only and assistive navigation, visible focus, text status, accessible field errors and externalised English and selected crew language. Observe unaided capture, correction and tracking. | Crew language and hardware pending. |
| N04 | Responsiveness | At 50 concurrent pilot users require p95 server start-check time ≤2 s and p95 receipt to AI result or explicit queued acknowledgement ≤60 s. Measure upload separately. Report queue age, failures and unfinished jobs. | No workload run. |
| N05 | Offline | After 24 hours disconnected and a device reboot recover encrypted task drafts in order. Sync once, recheck current permissions and permits. Never approve, release a start or pay offline. | No complete client queue found. |
| N06 | Recovery | Proposed RTO ≤4 h and RPO ≤15 min. Compare restored SQL, originals, pending references and control totals before finance reopens dispatch. Measure loss from last durable event. | Earlier database cycling does not prove restore. |
| N07 | Monitoring | Observe failed sign-ins, blocked starts, failed processing, stale feeds and unsent alerts. Inject an outage in test, verify owner notification, replay and recovery history without sensitive log values. | No complete telemetry and alert path demonstrated. |

## 4. Mandatory invariants across modules

1. A notice or award never books space. A funded package needs a confirmed current agreement, accepted order, approved extent, compatible reservation, authority permission and completed applicable predecessors before starting. Recheck inside a transaction even on direct status changes.
2. Keep stage acceptance, evidence receipt, quality verification, handover, occupancy, certification, authorisation, dispatch and confirmed receipt on independent records. Do not derive a successor right from an inspection result or cash credit from an instruction. Invalidating upstream decisions freezes affected pending rights and routes active work to an authorised site decision.
3. A complete and usable capture packet needs an eligible model result at unrounded score ≥85, applicable tests passed, critical failures cleared, approved physical verification and current independent signatures. No timeout, confidence value, photograph or external override can substitute for these. See the AI decision table.
4. New billable quantity equals accepted cumulative quantity less all prior certified quantity for the same line and extent. Negative results require a correction. Available release equals current certified net less net confirmed allocations, unresolved reservations and disjoint authorised holds. Do not subtract the same allocation twice. Reject non-positive release. Keep retention separate. A reversal restores only its allocated balance.
5. Each public operation returns an approved projection. A tender bidder sees current public material only. A private complaint receipt does not grant anonymous access to originals or the reporter. Partner communications, import and restoration remain isolated and gated.

## 5. Module specifications

### M01 · Sign-in and delegated access

**Purpose.** Enforce access and vendor accountability. Support setup diagnostics, sign-in and grant history with the controls below.

**Actors.** Admin provisions accounts. Organisation officer grants scope. Independent alternate signs after revocation.

**Preconditions.** Bootstrap and identity model. Require current authorised inputs for the selected action. Existing surfaces include /login · LoginPage, /users · UserManagementPage, /profile · ProfilePage. Provide `/operations/delegations` or integrate its equivalent into the current workspace.

**Main lifecycle.** Invited → active → suspended or revoked. Expiry ends scope.

**Alternative.** Replace an absent signer with a dated alternate. Restore access only through a new grant.

**Exception.** Grant start precedes end. Check current UTC time and actor at decision. Display “Your delegation is no longer valid. Ask the organisation officer to reassign this task.” Block the affected transition and retain the last valid revision.

**Persistence.** access_grants → users + parties, grant_events → access_grants. No two active copies of a grant. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| userId | ID | Yes |
| partyId | ID | Yes |
| scope | ID | Yes |
| role | Text(200) | Yes |
| validFrom | DateTimeOffset | Yes |
| validTo | DateTimeOffset | Yes |
| alternateId | ID | Conditional |
| challengeRef | Text(200) | Conditional |
| revocationReason | Text(2000) | Conditional |
| email | Email string(254) | Yes |
| passwordInput | Secret input, transport only | Yes |
| roleApproval | ID | Conditional |
| authenticationMethod | Text(200) | Yes |
| challengeExpires | DateTimeOffset | Conditional |
| revokedAt | DateTimeOffset | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M01.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m01-1) · P0 | Provide repeatable setup and visible login. If required configuration is absent, state the missing setup step without exposing credentials. | `GET /api/health/setup` | Remove local.js. Login still renders. Missing required server configuration identifies the setup step without values. |
| [M01.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m01-2) · P0 | Authenticate, refresh sessions and sign out. Block disabled accounts and require stronger verification for privileged approvals. | `POST /api/v1/delegations/step-up` | Disable the user between refresh and signing. Deny the signature. Expired challenges cannot be reused. |
| [M01.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m01-3) · P0 | Check role, organisation, contract, record and delegation dates on every read, download, edit, export and decision. | `Internal only · check-scope` | A vendor cannot list, fetch, count or export another party’s record even with its identifier. |
| [M01.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m01-4) · P0 | Record grant, expiry and revocation. End revoked access, redirect pending decisions to an authorised alternate and preserve earlier signatures. | `POST /api/v1/delegations/revoke` | Revoke a reviewer during assignment. The alternate sees one task and previous signatures remain unchanged. |

**T01 · U01.** Sign in from a clean checkout. Revoke an inspector while a review is open. The next signature must fail and the original decisions must remain.

### M02 · Organisation and vendor register

**Purpose.** Enforce access and vendor accountability. Support department directory, party qualifications, invitations and subcontract approval with the controls below.

**Actors.** Department officer verifies the party. Prime proposes a specialist. Contract manager approves scope independently.

**Preconditions.** M01. Require current authorised inputs for the selected action. Existing surfaces include /vendors · VendorsPage, /vendors/:id · VendorDetailPage, /users · UserManagementPage. Provide `/operations/parties` or integrate its equivalent into the current workspace.

**Main lifecycle.** Candidate → checked → eligible → suspended → requalified

**Alternative.** Refer open assignments for continuity review. Permit approved replacement without changing prior obligations.

**Exception.** Issuer and legal reference are unique. Child dates and amounts fit the parent. Display “This specialist exceeds the approved order. Review scope and dates.” Block the affected transition and retain the last valid revision.

**Persistence.** parties → optional parent party, qualifications and memberships → parties, subcontract_limits → parent order. Unique issuer plus legal reference. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| legalRef | Text(200) | Yes |
| kind | Text(200) | Yes |
| parentParty | ID | Conditional |
| contacts | Text(200) | One or more |
| workTypes | Text(200) | One or more |
| servicePins | PIN string(6) | One or more |
| evidence | ID | One or more |
| validTo | DateTimeOffset | Yes |
| representative | ID | Yes |
| parentOrder | ID | Conditional |
| limitAmount | Decimal(19,4) amount | Conditional |
| legalName | Text(200) | Yes |
| status | Text(200) | Yes |
| inviteExpires | DateTimeOffset | Conditional |
| invitationHash | Text(200) | Conditional |
| verifiedBy | ID | Conditional |
| acceptedAt | DateTimeOffset | Conditional |
| buyer | ID | Conditional |
| continuityOwner | ID | Conditional |
| continuityDecision | Text(2000) | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M02.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m02-1) · P0 | Keep a unique party record with organisation status, contacts, work types, covered areas, qualification documents and expiry dates. | `POST /api/v1/parties/qualify` | A duplicate legal reference fails. Expired qualification removes the party from eligible assignments. |
| [M02.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m02-2) · P0 | Invite users into a scoped membership. Verify the legal party and the accepting representative before activating a work order. | `POST /api/v1/parties/invite` | An expired invitation fails. An accepted invite without proof cannot activate the order. |
| [M02.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m02-3) · P0 | Link each specialist to an approved parent order, buyer and limits. Reject a delegation beyond the parent scope or permitted dates. | `POST /api/v1/parties/delegate` | An otherwise valid subcontract extending one day past its parent remains pending and grants no access. |
| [M02.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m02-4) · P0 | Suspend new allocations to an ineligible party. Refer existing work to the contract officer for a documented continuity decision. | `POST /api/v1/parties/suspend` | Suspension blocks new work immediately and opens one case for each active order without cancelling it. |

**T02 · U01.** A prime assigns part of a package to a specialist. An unauthorised subcontract stays pending and the specialist cannot open unrelated orders.

### M03 · Project, budget and package register

**Purpose.** Projects and a central PIN tender register. Support sanctions, corridor packages and budget ledger with the controls below.

**Actors.** Sponsor approves funds. Manager maintains package dates. Other authorities see shared dates only.

**Preconditions.** M02. Require current authorised inputs for the selected action. Existing surfaces include /projects · ProjectsPage, /projects/:id · ProjectDetailPage, /milestones · MilestonesPage. Provide `/operations/packages` or integrate its equivalent into the current workspace.

**Main lifecycle.** Draft → sanctioned → active → closed → archived

**Alternative.** Refer overrun or document a transfer before cancellation. Keep old budgets readable.

**Exception.** End cannot precede start. Currency must match funding and commitments cannot exceed the authorised budget. Display “This commitment exceeds the available sanction. Send it to the budget owner.” Block the affected transition and retain the last valid revision.

**Persistence.** corridors → parties, project_packages → projects + corridors, budget_entries → project_packages. Unique project plus package reference. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| projectId | ID | Yes |
| issuer | ID | Yes |
| manager | ID | Yes |
| corridor | ID | Yes |
| sanction | Text(200) | Yes |
| objective | Text(2000) | Yes |
| funding | Text(200) | Yes |
| currency | ISO currency(3) | Yes |
| budget | Decimal(19,4) amount | Yes |
| start | DateOnly | Yes |
| end | DateOnly | Yes |
| packageRef | Text(200) | Yes |
| owner | ID | Yes |
| measure | Text(200) | Yes |
| milestoneValue | Decimal(19,4) amount | Yes |
| projectName | Text(200) | Yes |
| projectType | Text(200) | Yes |
| primaryPin | PIN string(6) | Yes |
| packageStart | DateOnly | Yes |
| packageEnd | DateOnly | Yes |
| approved | Decimal(19,4) amount | Yes |
| committed | Decimal(19,4) amount | Yes |
| certified | Decimal(19,4) amount | Yes |
| paid | Decimal(19,4) amount | Yes |
| retained | Decimal(19,4) amount | Yes |
| cancellationReason | Text(2000) | Conditional |
| transfer | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M03.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m03-1) · P0 | Record issuer, responsible manager, sanction reference, funding status, dates, currency, shared corridor and project objective. | `POST /api/v1/packages/sanction` | Submission without sanction fails. Two owners see common corridor dates but only their own budget. |
| [M03.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m03-2) · P0 | Split the project into packages and milestones with owners, measures, planned dates, dependencies and approved values. | `POST /api/v1/packages/split` | Two packages share a corridor and retain independent dates, owners, values and activity links. |
| [M03.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m03-3) · P0 | Keep approved, committed, certified, paid and retained amounts distinct. Route a proposed overrun to the budget owner before commitment. | `POST /api/v1/packages/commit` | Propose one unit over available funds. No commitment posts until approved and the five balances stay separate. |
| [M03.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m03-4) · P0 | Require closure of active orders or an approved transfer before archiving. Preserve the reason for cancellation and prior revisions. | `POST /api/v1/packages/archive` | An open order blocks archive until its transfer is signed. Earlier cancellation reason remains retrievable. |

**T03 · U02.** Create two packages under different authorities on one corridor. Each party sees the shared dates and only its own commercial terms.

### M04 · PIN-based tender discovery and award

**Purpose.** Projects and a central PIN tender register. Support pIN search, notice revisions, watchlist and award register with the controls below.

**Actors.** Tender officer verifies notices. Bidders see public fields. Delegated officer confirms award.

**Preconditions.** M02, M03. Require current authorised inputs for the selected action. Existing surfaces include No matching Angular destination. Provide `/operations/notices` or integrate its equivalent into the current workspace.

**Main lifecycle.** Draft → published → amended → awarded or withdrawn → superseded

**Alternative.** Flag stale imports. Re-tender with a predecessor link. Keep sealed bids in the official system.

**Exception.** Normalise PIN strings without numeric conversion. Preserve authoritative revisions. Require closing after opening. Display “Select a current, signed award before issuing an order.” Block the affected transition and retain the last valid revision.

**Persistence.** tender_revisions → parties, tender_pins and award_records → tender_revisions, awards → packages. Unique issuer, reference and revision. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| issuer | ID | Yes |
| sourceUrl | Text(200) | Yes |
| reference | Text(200) | Yes |
| revision | Int32 ≥ 1 | Yes |
| category | Text(200) | Yes |
| pins | PIN string(6) | One or more |
| opens | DateTimeOffset | Yes |
| deadline | DateTimeOffset | Yes |
| eligibility | Text(2000) | Yes |
| checkedAt | DateTimeOffset | Yes |
| signedAward | ID | Conditional |
| contractor | ID | Conditional |
| scope | Text(2000) | Conditional |
| value | Decimal(19,4) amount | Conditional |
| noticeStatus | Text(200) | Yes |
| previousRevision | ID | Conditional |
| bidRef | Text(200) | Conditional |
| watchParty | ID | Conditional |
| awardedAt | DateTimeOffset | Conditional |
| verificationDue | DateTimeOffset | Yes |
| currency | ISO currency(3) | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M04.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m04-1) · P0 | Register issuer, source, tender reference, revision, work category, one or more six-digit postal PINs, dates, eligibility and last verified time. | `POST /api/v1/notices/publish` | A notice for two six-digit PINs is retrievable by both. Reject a malformed PIN and duplicate issuer revision. |
| [M04.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m04-2) · P0 | Allow search by PIN, map, issuer, category, status and deadline. Show a source link, change alerts and an explicit warning for stale information. | `GET /api/v1/notices?view=search` | Search 400001 with issuer, category and deadline. An overdue verification shows a warning, source and change alert. |
| [M04.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m04-3) · P0 | Preserve amendments, bid references, withdrawal, cancellation and re-tender history. Keep sealed bids within the designated official process. | `POST /api/v1/notices/amend` | Amend the deadline and withdraw the old notice. Only the current version is actionable and no sealed contents are stored. |
| [M04.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m04-4) · P0 | Confirm the signed award, selected contractor, amount and scope before enabling order creation. A watchlist or bid has no allocation effect. | `POST /api/v1/notices/confirm-award` | A watchlist, bid or cancelled revision cannot issue an order. Matching signed award and scope allow drafting. |

**T04 · U02.** An amended deadline replaces the visible date. The prior notice remains traceable and a cancelled version cannot be converted to an order.

### M05 · Agreements and document extraction

**Purpose.** Contract terms and measurable milestones. Support agreement versions, source viewer and impacted decisions with the controls below.

**Actors.** Officer uploads. Qualified reviewer confirms sources. Author cannot publish their own proposal.

**Preconditions.** M04. Require current authorised inputs for the selected action. Existing surfaces include /intelligence · IntelligenceSuitePage, /milestones · MilestonesPage. Provide `/operations/terms` or integrate its equivalent into the current workspace.

**Main lifecycle.** Received → classified → draft clauses → approved → superseded

**Alternative.** Route unreadable files to manual review. Leave unsubstantiated terms empty. Reapprove impacted outputs.

**Exception.** Bind every active clause to a source revision and confirmed passage. No automatic defaults. Display “No supported clause was found. Supply the source page or send for manual review.” Block the affected transition and retain the last valid revision.

**Persistence.** term_sources → contract_documents + vendor_agreement_versions, clause_reviews → term_sources, impact_holds → clause_reviews. Freeze approved revisions. **AI dependency.** Extraction and document relevance · FastAPI intelligence.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| agreement | ID | Yes |
| file | ID | Yes |
| drawing | ID | Conditional |
| version | Int32 ≥ 1 | Yes |
| issuer | ID | Yes |
| effectiveFrom | DateOnly | Yes |
| effectiveTo | DateOnly | Conditional |
| page | Int32 ≥ 1 | Conditional |
| passage | Text(2000) | Conditional |
| proposedValue | Text(200) | Conditional |
| unit | Text(200) | Conditional |
| uncertainty | Text(200) | Conditional |
| reviewer | ID | Conditional |
| digest | Text(200) | Yes |
| documentType | Text(200) | Yes |
| classification | Text(200) | Yes |
| predecessor | ID | Conditional |
| confidence | Decimal(19,6) | Conditional |
| reviewerAt | DateTimeOffset | Conditional |
| affectedRecords | ID | Zero or more |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M05.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m05-1) · P0 | Store agreement, drawing, revision, source page, issuer and effective dates. Make an approved version immutable and link later revisions. | `POST /api/v1/terms/version` | New drawing creates a successor. Attempting to edit the old effective agreement fails and its page stays readable. |
| [M05.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m05-2) · P0 | Classify input before extraction. An irrelevant, blank or unsupported file must yield no active requirement and a clear reason for review. | `POST /api/v1/terms/classify` | Agenda, blank and unsupported input yield zero usable clauses and a review reason. A relevant document produces candidates only. |
| [M05.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m05-3) · P0 | Show each proposed value with its source passage, page, unit and uncertainty. Missing terms stay unknown until an authorised reviewer resolves them. | `POST /api/v1/terms/annotate` | Reviewer can open each source passage. Missing tolerance remains unknown and blocks publication until resolved. |
| [M05.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m05-4) · P0 | Require named confirmation before publishing terms. A change must identify affected checklists, work orders, approvals and unissued payments. | `POST /api/v1/terms/confirm` | Change a published limit. Show affected checklists, orders, signatures and unsent instructions before activation. |

**T05 · U02.** Process the unrelated agenda and an authentic agreement. The first produces no active clauses. The second supplies reviewable source references.

### M06 · Work orders, BOQ and quality plan

**Purpose.** Contract terms and measurable milestones. Support order editor, BOQ lines, quality stages and vendor response with the controls below.

**Actors.** Contract officer issues. Engineer approves the plan. Assigned vendor accepts or seeks clarification.

**Preconditions.** M03, M05, M07. Require current authorised inputs for the selected action. Existing surfaces include /work-allocation · WorkAllocationPage, /work-allocation/:id · WorkAssignmentDetailPage, /my-work · VendorWorkPage, /milestones · MilestonesPage. Provide `/operations/orders` or integrate its equivalent into the current workspace.

**Main lifecycle.** Draft → approved plan → issued → accepted → active → closed

**Alternative.** Return an incomplete plan. Issue a linked revision after clarification and obtain acceptance again.

**Exception.** Require a positive BOQ, witness role and rule for each mandatory test before issue. Display “The quality plan is incomplete. Define the missing test before mobilisation.” Block the affected transition and retain the last valid revision.

**Persistence.** work_orders → project_packages + term_sources, boq_lines and stage_plans → work_orders, order_links → work_assignments. Unique revision plus line reference. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| package | ID | Yes |
| vendor | ID | Yes |
| segment | ID | Yes |
| terms | ID | Yes |
| scope | Text(2000) | Yes |
| start | DateOnly | Yes |
| end | DateOnly | Yes |
| pricing | Text(200) | Yes |
| officer | ID | Yes |
| lineRef | Text(200) | Yes |
| unit | Text(200) | Yes |
| quantity | Decimal(19,6) > 0 | Yes |
| rate | Decimal(19,4) amount | Yes |
| method | Text(200) | Yes |
| tolerance | Decimal(19,6) | Yes |
| views | Text(200) | One or more |
| tests | Text(200) | One or more |
| signer | ID | Yes |
| milestone | ID | Yes |
| orderRef | Text(200) | Yes |
| award | ID | Yes |
| stage | Text(200) | Yes |
| criticalChecks | Text(200) | One or more |
| concealedPoint | Text(200) | Yes |
| predecessors | ID | Zero or more |
| response | Text(200) | Conditional |
| clarification | Text(2000) | Conditional |
| acceptedAt | DateTimeOffset | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M06.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m06-1) · P0 | Issue orders with responsible vendor, package, segment, agreed scope, dates, pricing basis, accepting officer and current agreement reference. | `POST /api/v1/orders/issue` | A replaced agreement or mismatched winning vendor blocks issue. Correct issue identifies the exact segment and revision. |
| [M06.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m06-2) · P0 | Define each Bill of Quantities (BOQ) line by unit, permitted quantity, rate, measurement method and authorised tolerances. | `POST /api/v1/orders/boq` | Reject missing unit or negative tolerance. A valid rate and authorised quantity remain fixed on the signed revision. |
| [M06.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m06-3) · P0 | Define stages, mandatory photos, critical checks, tests, evidence before concealment, signers, release dependencies and payment milestones. | `POST /api/v1/orders/plan` | A density-dependent plan without test definition cannot activate. Missing open-trench view prevents concealment. |
| [M06.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m06-4) · P0 | Block mobilisation if a required rule is missing. Record vendor acceptance or a reasoned request for clarification against the issued revision. | `POST /api/v1/orders/respond` | Clarification pauses mobilisation. A newer order invalidates previous acceptance and requires an explicit reply. |

**T06 · U02.** An order lacking the required density test definition cannot start. Publishing an approved plan creates a traceable milestone and resubmission path.

### M07 · GIS work areas and geofences

**Purpose.** Work boundaries and exclusive reservations. Support map editor, segment chainage and approval comparison with the controls below.

**Actors.** Planner proposes. Named road and utility authorities approve their boundaries.

**Preconditions.** M03. Require current authorised inputs for the selected action. Existing surfaces include /work-zones · WorkZonesPage, /work-allocation · WorkAllocationPage. Provide `/operations/extents` or integrate its equivalent into the current workspace.

**Main lifecycle.** Sketch → submitted → approved → replaced

**Alternative.** Reject invalid shape. Split a corridor only with explicit shared-boundary approval. Invalidate affected future slots.

**Exception.** Use valid nonempty approved geometry. End chainage must exceed start. Never infer boundaries from PIN. Display “This boundary is unapproved or invalid. Request map approval.” Block the affected transition and retain the last valid revision.

**Persistence.** extent_revisions → work_zones, segments and conflict_features → extent_revisions. Spatial index on shape, unique zone plus revision. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| zone | ID | Yes |
| authority | ID | Yes |
| pins | PIN string(6) | One or more |
| shape | Geography 4326 | Yes |
| side | Text(200) | Yes |
| fromM | Decimal(19,6) | Yes |
| toM | Decimal(19,6) > 0 | Yes |
| revision | Int32 ≥ 1 | Yes |
| mode | Text(200) | Yes |
| exclusions | Geography 4326 | Conditional |
| junctions | Text(200) | Zero or more |
| approvedBy | ID | Conditional |
| approvedAt | DateTimeOffset | Conditional |
| bufferM | Decimal(19,6) | Conditional |
| accessRoutes | Geography 4326 | Conditional |
| previousMap | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M07.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m07-1) · P0 | Maintain the authoritative polygon or buffered route, road side, start and end distances, boundary version, PINs and authority responsible. | `POST /api/v1/extents/map` | Reject inverted chainage or invalid shape. An approved 0–80 m segment records side, PIN and map version. |
| [M07.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m07-2) · P0 | Distinguish draft geometry from approved limits. Record any exclusion area, shared junction or access route that makes parallel work incompatible. | `POST /api/v1/extents/approve-map` | Pending geometry grants no occupancy. A shared junction links two differently numbered PIN zones. |
| [M07.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m07-3) · P0 | Support whole-zone exclusivity or separately approved segment mode. A whole-PIN lock requires an explicit approved geographic boundary. | `POST /api/v1/extents/policy` | Two independent segments may proceed under approved segment mode. A bare PIN never locks the area. |
| [M07.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m07-4) · P0 | On any change, recalculate overlaps, affected permissions and planned handovers. Keep each past decision tied to its own map version. | `POST /api/v1/extents/revise` | Move the boundary across a slot. New starts wait for revalidation and earlier decisions show the old polygon. |

**T07 · U03.** Two packages in different PINs share a junction. The planner sees the conflict. Two independent streets in one PIN can proceed in segment mode.

### M08 · Spatial locks and conflict resolution

**Purpose.** Work boundaries and exclusive reservations. Support booking timeline, conflict map, split and overrun holds with the controls below.

**Actors.** Planner requests a slot. Manager authorises resolution. Loser sees minimum conflict data.

**Preconditions.** M06, M07. Require current authorised inputs for the selected action. Existing surfaces include /work-zones · WorkZonesPage, /work-allocation · WorkAllocationPage, /work-allocation/:id · WorkAssignmentDetailPage. Provide `/operations/reservations` or integrate its equivalent into the current workspace.

**Main lifecycle.** Requested → reserved → occupied → released or overrun hold

**Alternative.** Offer a safe slot or approved split. Keep the old booking if any recheck fails.

**Exception.** Re-evaluate under one transaction across all intersecting slots. Reject empty or reversed windows. Display “This extent is occupied. Review the conflict map or select another slot.” Block the affected transition and retain the last valid revision.

**Persistence.** reservations → segments + work_orders, reservation_cells and occupancy_events → reservations. Serialize by sorted intersecting spatial keys, unique command ID. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| segment | ID | Yes |
| mapRevision | ID | Yes |
| order | ID | Yes |
| vendor | ID | Yes |
| activity | Text(200) | Yes |
| starts | DateTimeOffset | Yes |
| ends | DateTimeOffset | Yes |
| exclusivity | Text(200) | Yes |
| resolution | Text(2000) | Conditional |
| replaces | ID | Conditional |
| requestedBy | ID | Yes |
| conflictFeatures | ID | Zero or more |
| proposedStart | DateTimeOffset | Conditional |
| clearanceAt | DateTimeOffset | Conditional |
| holdOwner | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M08.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m08-1) · P0 | Check intersecting space, active time and incompatible activity rules. One accountable vendor holds each exclusive area and window. | `POST /api/v1/reservations/check` | Two orders sharing a junction across PINs conflict for overlapping time. Independent streets do not. |
| [M08.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m08-2) · P0 | Process competing requests atomically. A losing request must receive the conflicting area, reason, permitted details and next feasible option. | `POST /api/v1/reservations/reserve` | Submit simultaneous conflicting requests. Exactly one wins. Retry returns the same ID and the loser gets a redacted conflict and next option. |
| [M08.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m08-3) · P0 | Resolve a conflict through rescheduling, approved splitting or documented reassignment. Recheck every affected reservation before committing. | `POST /api/v1/reservations/reschedule` | Move a booking into another active slot. Reject the whole change and preserve both original times. |
| [M08.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m08-4) · P0 | Maintain a hold when a reservation overruns with unfinished work. Calendar expiry alone cannot release occupancy or approve a successor. | `POST /api/v1/reservations/overrun` | After planned expiry an unfinished crew retains the hold. Only recorded clearance permits release. |

**T08 · U03.** Two planners request the same zone simultaneously. Only one booking succeeds. A retry cannot create a duplicate or displace the winner.

### M09 · Permissions and site access

**Purpose.** Permissions and the right to start. Support permit register, renewal comparison and emergency log with the controls below.

**Actors.** Permit coordinator records. Issuer or delegated verifier confirms. Site lead records response.

**Preconditions.** M06, M07. Require current authorised inputs for the selected action. Existing surfaces include No matching Angular destination. Provide `/operations/permits` or integrate its equivalent into the current workspace.

**Main lifecycle.** Pending → valid → expired, suspended or withdrawn → renewed

**Alternative.** Escalate a withdrawal on active work. Emergency authority acts outside the product first and records the event afterwards.

**Exception.** Match issuer, scope, local working hours and activity. End must exceed start. Display “The permit does not cover this activity here and now. Contact the permit coordinator.” Block the affected transition and retain the last valid revision.

**Persistence.** site_permits → segments + parties, permit_scopes → work_orders, emergency_events → site_permits. Index expiry and scope. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| issuer | ID | Yes |
| kind | Text(200) | Yes |
| reference | Text(200) | Yes |
| segment | ID | Yes |
| vendor | ID | Yes |
| task | Text(200) | Yes |
| validFrom | DateTimeOffset | Yes |
| validTo | DateTimeOffset | Yes |
| workingWindows | Text(200) | One or more |
| conditions | Text(2000) | Yes |
| document | ID | Yes |
| reason | Text(2000) | Conditional |
| temporaryEnd | DateTimeOffset | Conditional |
| verifiedBy | ID | Conditional |
| withdrawalAt | DateTimeOffset | Conditional |
| emergencyAuthority | ID | Conditional |
| response | Text(2000) | Conditional |
| renewedFrom | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M09.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m09-1) · P0 | Record each required authorisation by issuer, type, reference, map extent, validity, working hours, conditions and supporting document. | `POST /api/v1/permits/record` | A permit without an issuer or scope cannot activate. Attach the signed source to the current extent. |
| [M09.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m09-2) · P0 | Check that the permission covers the correct vendor or delegated scope, place, time and activity before allowing a start. | `POST /api/v1/permits/validate` | Renew A1 only. Reject A2 and any start outside working hours even with the same contractor. |
| [M09.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m09-3) · P0 | When permission expires or is withdrawn, deny new starts, alert the site lead about ongoing work and record the authorised response. | `POST /api/v1/permits/withdraw` | Withdraw a permit mid-shift. Next start fails and the current team sees one response task. |
| [M09.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m09-4) · P0 | Route emergency access to the designated authority. Log reason, temporary scope and end time. Emergency response must not wait for the app. | `POST /api/v1/permits/emergency` | Log urgent access after external response. Preserve previous booking and require reassessment before normal work resumes. |

**T09 · U03.** A renewed permit covers A1 only. A2 remains blocked and the site lead sees which permission must be extended.

### M10 · Sequencing and work dispatch

**Purpose.** Permissions and the right to start. Support dependency graph, dispatch check and blocked work with the controls below.

**Actors.** Planning lead approves edges. Assigned supervisor requests a start. All start paths use one server decision.

**Preconditions.** M08, M09. Require current authorised inputs for the selected action. Existing surfaces include /work-allocation · WorkAllocationPage, /work-allocation/:id · WorkAssignmentDetailPage, /work-dependencies · WorkDependenciesPage, /my-work · VendorWorkPage. Provide `/operations/dispatch` or integrate its equivalent into the current workspace.

**Main lifecycle.** Planned → blocked or ready → started → paused → finished

**Alternative.** On revoked release, freeze pending successors and request a site decision for active work. First activities require no receiver.

**Exception.** Reject duplicate edges, cycles and invalid chronology. Recheck all gates at actual dispatch. Display “Start blocked. Review the listed predecessor, access and release conditions.” Block the affected transition and retain the last valid revision.

**Persistence.** activity_edges → two order activities, dispatch_checks → reservations + site_permits, start_events → work_assignments. Unique edge and effective start. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| order | ID | Yes |
| segment | ID | Yes |
| activity | Text(200) | Yes |
| predecessors | ID | Zero or more |
| plannedStart | DateTimeOffset | Yes |
| plannedEnd | DateTimeOffset | Yes |
| actualStart | DateTimeOffset | Conditional |
| pauseReason | Text(2000) | Conditional |
| permit | ID | Yes |
| reservation | ID | Yes |
| handover | ID | Conditional |
| actualEnd | DateTimeOffset | Conditional |
| pauseAt | DateTimeOffset | Conditional |
| resumeAt | DateTimeOffset | Conditional |
| holdOwner | ID | Conditional |
| nextAction | Text(2000) | Conditional |
| releaseRefs | ID | Zero or more |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M10.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m10-1) · P0 | Build an activity sequence per segment. Reject cycles, missing predecessors and incompatible dates. Support multiple mandatory predecessors. | `POST /api/v1/dispatch/link` | Reject A→B→C→A, a missing predecessor and reversed dates. Two mandatory predecessors must both clear. |
| [M10.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m10-2) · P0 | Check the current order, vendor, permission, occupancy, prior sign-offs and receiver acknowledgement again when start is requested. | `POST /api/v1/dispatch/start` | A direct start during rework or after permit expiry fails. A signed, accepted and permitted segment alone starts. |
| [M10.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m10-3) · P0 | When blocked, return the reason, responsible party and next action. Preserve planned dates separately from actual starts and pauses. | `POST /api/v1/dispatch/explain` | A denied start shows a responsible party and remedy. A later pause changes no original plan date. |
| [M10.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m10-4) · P0 | Replan delays by affected segment. If a prior decision is revoked, freeze unstarted successors and alert active teams for an authorised site decision. | `POST /api/v1/dispatch/freeze` | Withdraw a prior signature. Unstarted A2 blocks immediately while active A1 receives a recorded site review if impacted. |

**T10 · U03.** Try to start resurfacing before inspection, during rework and after release. Only the eligible segment opens, even through a direct start request.

### M11 · Shift planning and daily progress

**Purpose.** Daily site work and photo capture. Support crew shift, daily report, interruptions and corrections with the controls below.

**Actors.** Foreperson logs work. Supervisor confirms. Discrepancy owner corrects a new version.

**Preconditions.** M10. Require current authorised inputs for the selected action. Existing surfaces include /my-work · VendorWorkPage, /work-allocation/:id · WorkAssignmentDetailPage, /my-corrective-actions · VendorCorrectiveActionsPage. Provide `/operations/shifts` or integrate its equivalent into the current workspace.

**Main lifecycle.** Open → paused → resumed → submitted → confirmed or returned

**Alternative.** Carry work into the next shift with unresolved obstructions. Keep quantities provisional during correction.

**Exception.** Pause and resume must alternate. No negative idle time. Preserve daily revision ancestry. Display “A shift discrepancy needs supervisor review before confirmation.” Block the affected transition and retain the last valid revision.

**Persistence.** daily_reports → work_assignments, shift_events and daily_lines → daily_reports. Unique activity, shift and revision. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| activity | ID | Yes |
| shiftStart | DateTimeOffset | Yes |
| previousShift | ID | Conditional |
| crew | ID | One or more |
| plant | ID | Zero or more |
| batch | ID | Zero or more |
| quantity | Decimal(19,6) | Yes |
| unit | Text(200) | Yes |
| weather | Text(200) | Yes |
| obstruction | Text(2000) | Conditional |
| idleMinutes | Decimal(19,6) | Yes |
| reason | Text(2000) | Conditional |
| supervisor | ID | Yes |
| day | DateOnly | Yes |
| shiftEnd | DateTimeOffset | Conditional |
| actualActivity | Text(200) | Yes |
| reportedBy | ID | Yes |
| confirmedAt | DateTimeOffset | Conditional |
| discrepancy | Text(2000) | Conditional |
| correctionOf | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M11.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m11-1) · P0 | Present the assigned site, open work, dependencies, current drawings, due inspections and pending corrections on the crew’s shift screen. | `POST /api/v1/shifts/brief` | An assigned crew sees the latest drawing and due checks on a phone. Unrelated orders remain hidden. |
| [M11.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m11-2) · P0 | Log completed quantities, unit, crew, plant, batches, weather, obstructions, downtime and prior shift handover against the exact activity. | `POST /api/v1/shifts/report` | Save an interrupted report with batch, plant, idle time and prior shift. Show the same values after reload. |
| [M11.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m11-3) · P0 | Allow pause and resume with dated reasons. Keep reported quantities distinct from measured and certified values. | `POST /api/v1/shifts/pause` | Pause and resume once. Reported quantity changes neither the Measurement Book nor the certified quantity. |
| [M11.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m11-4) · P0 | Require a supervisor to confirm daily progress. Route discrepancies to the responsible party and preserve subsequent corrections. | `POST /api/v1/shifts/confirm` | Supervisor returns a quantity mismatch. Author corrects it and the original remains visible before confirmation. |

**T11 · U04.** Complete one daily report on a phone with an interruption, idle hire and a revised quantity. All actions remain reachable without page overflow.

### M12 · Geofenced photographic proof

**Purpose.** Daily site work and photo capture. Support guided camera, required views and location review with the controls below.

**Actors.** Assigned crew captures. Site lead reviews uncertain fixes. Only scoped reviewers may retrieve originals.

**Preconditions.** M10, M11. Require current authorised inputs for the selected action. Existing surfaces include /work-allocation/:id · WorkAssignmentDetailPage, /evidence · EvidencePage. Provide `/operations/captures` or integrate its equivalent into the current workspace.

**Main lifecycle.** Requested → captured → received → admissible or held

**Alternative.** Offer recapture or reviewed exception when sensors fail. Label imports as supplementary.

**Exception.** Latitude must be within ±90 and longitude within ±180. Accuracy and age must meet the approved site policy. Display “Location is uncertain. Recapture on site or request review.” Block the affected transition and retain the last valid revision.

**Persistence.** capture_manifests → work_evidence + segments, capture_challenges → work_assignments. Single use nonce, index digest within scope. **AI dependency.** Capture admissibility before optional image screening.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| task | ID | Yes |
| view | Text(200) | Yes |
| source | Text(200) | Yes |
| image | ID | Yes |
| capturedAt | DateTimeOffset | Yes |
| latitude | Decimal(19,6) | Conditional |
| longitude | Decimal(19,6) | Conditional |
| accuracyM | Decimal(19,6) | Conditional |
| fixAgeMs | Decimal(19,6) | Conditional |
| orientation | Text(200) | Conditional |
| gyro | Text(200) | Conditional |
| challenge | Text(200) | Yes |
| digest | Text(200) | Yes |
| attestation | Text(200) | Conditional |
| receivedAt | DateTimeOffset | Yes |
| deviceRef | Text(200) | Conditional |
| challengeExpires | DateTimeOffset | Conditional |
| sensorSupport | Text(200) | Yes |
| originalMime | Text(200) | Yes |
| headingDeg | Decimal(19,6) | Conditional |
| decision | Text(200) | Yes |
| reviewReason | Text(2000) | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M12.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m12-1) · P0 | Guide live capture of prescribed overview, detail and reference views. Label imported images as supplementary unless separately accepted. | `POST /api/v1/captures/guide` | A gallery photo cannot clear a mandatory live view without a recorded exception. Show the next missing view. |
| [M12.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m12-2) · P0 | Request high-accuracy GPS. Store coordinates, fix age, uncertainty, camera orientation and available gyroscope readings for each image. | `POST /api/v1/captures/locate` | Disable motion access. Preserve unavailable status rather than sample numbers. Store fix age and uncertainty per photo. |
| [M12.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m12-3) · P0 | Bind task, actor, device time, server challenge, available device attestation and original image digest. Record server receipt separately. | `POST /api/v1/captures/bind` | Replay a challenge on different bytes. Reject the mismatch. Preserve capture time separately from server receipt. |
| [M12.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m12-4) · P0 | Withhold automatic acceptance for stale, outside, boundary-uncertain or unsupported capture. Request recapture or a documented site review. | `POST /api/v1/captures/admit` | An uncertainty circle crossing the edge cannot auto-pass. Show a recapture or documented review path. |

**T12 · U04.** Record a genuine on-site capture and an uncertain fix near the boundary. Show the reason for each outcome. Metadata alone cannot certify location.

### M13 · Offline queue and evidence register

**Purpose.** Evidence history and automated inspection. Support encrypted draft queue, sync receipts and revision viewer with the controls below.

**Actors.** Crew owns draft. Evidence custodian resolves duplicates. Scoped reviewer reads versions.

**Preconditions.** M12. Require current authorised inputs for the selected action. Existing surfaces include /work-allocation/:id · WorkAssignmentDetailPage, /evidence · EvidencePage. Provide `/operations/submissions` or integrate its equivalent into the current workspace.

**Main lifecycle.** Local → queued → received → reviewed → superseded

**Alternative.** Reconnect and return an existing receipt on identical replay. Quarantine tampered bytes. Preserve expired-task drafts for review.

**Exception.** Require a unique client ID, trusted digest and increasing sequence. Enforce one current revision. Display “This upload differs from the saved submission. Review both versions.” Block the affected transition and retain the last valid revision.

**Persistence.** submissions → work_assignments, evidence_revisions → submissions + work_evidence, sync_receipts → submissions. One active revision and unique client ID per party. **AI dependency.** Digest and similarity indicators only.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| submissionId | ID | Yes |
| task | ID | Yes |
| sequence | Int32 ≥ 1 | Yes |
| manifest | ID | Yes |
| digest | Text(200) | Yes |
| state | Text(200) | Yes |
| previousId | ID | Conditional |
| reason | Text(2000) | Conditional |
| serverReceipt | DateTimeOffset | Conditional |
| localSavedAt | DateTimeOffset | Yes |
| encryptedKeyRef | Text(200) | Yes |
| syncAttempts | Int32 ≥ 0 | Yes |
| lastError | Text(200) | Conditional |
| receiptId | ID | Conditional |
| supersedes | ID | Conditional |
| duplicateOf | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M13.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m13-1) · P0 | Store encrypted offline drafts against a previously issued task. Preserve capture sequence and upload state through loss of connectivity. | `POST /api/v1/submissions/queue` | Restart offline for 24 hours. Draft order survives and final start, approval and payout remain disabled. |
| [M13.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m13-2) · P0 | Assign a stable submission ID. On sync, recheck permissions, clock consistency and task status. Repeated uploads must have a single effect. | `POST /api/v1/submissions/sync` | Replay one upload twice. Return one receipt. Revoked or changed task produces a review hold and no new acceptance. |
| [M13.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m13-3) · P0 | Preserve original bytes, digest, evidence manifest, review history and all replacements. Limit original downloads to authorised users. | `POST /api/v1/submissions/replace` | Download authorised old and new originals. Each digest matches. A different vendor cannot retrieve either. |
| [M13.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m13-4) · P0 | Flag duplicate or similar images for review. A superseding revision invalidates pending approvals on earlier evidence. Never delete the previous decision. | `POST /api/v1/submissions/supersede` | Replace an image after review begins. Flag similarity and reject approval of the prior packet without deleting its history. |

**T13 · U04.** Reconnect after a phone restart, submit twice and replace a photo. Retrieve the original and revision separately with only one active submission.

### M14 · Computer vision quality audit

**Purpose.** Evidence history and automated inspection. Support screening queue, score breakdown and blocked criteria with the controls below.

**Actors.** Machine identity scores only. Inspector reviews flags. Independent engineer signs technical decisions.

**Preconditions.** M05, M06, M13. Require current authorised inputs for the selected action. Existing surfaces include /quality-inspection · QualityInspectionPage, /human-review/:reviewId · InspectionWorkspacePage, /evidence · EvidencePage. Provide `/operations/screenings` or integrate its equivalent into the current workspace.

**Main lifecycle.** Queued → running → indeterminate, review required or awaiting tests → awaiting signature

**Alternative.** Retry a transient outage. Send unsupported work to a qualified reviewer. External decision stays separate.

**Exception.** Raw score is decimal 0–100 and confidence is separate. Null means indeterminate. No premature rounding. Display “This packet cannot be verified. Open the failed or missing criteria.” Block the affected transition and retain the last valid revision.

**Persistence.** screening_jobs → evidence_revisions, criterion_scores → ai_inferences + stage_plans. One effective run per revision, model and rubric. **AI dependency.** OpenCV inference and rule comparison.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| revision | ID | Yes |
| model | Text(200) | Yes |
| rubric | ID | Yes |
| criterion | Text(200) | Yes |
| weight | Decimal(19,6) > 0 | Yes |
| rawScore | Decimal(19,6) | Conditional |
| confidence | Decimal(19,6) | Conditional |
| uncertainty | Text(200) | Yes |
| mandatoryPass | Text(200) | Yes |
| findings | Text(2000) | Conditional |
| runAt | DateTimeOffset | Yes |
| packet | ID | Yes |
| job | ID | Yes |
| inputDigest | Text(200) | Yes |
| supported | Text(200) | Yes |
| uncertaintyReason | Text(2000) | Conditional |
| modelVersion | Text(200) | Yes |
| location | Geography 4326 | Conditional |
| abstentionReason | Text(2000) | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M14.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m14-1) · P0 | Run AI screening on every completion packet. Store input revision, model version, criterion results, uncertainty, score and actionable findings. | `POST /api/v1/screenings/enqueue` | One job exists for each effective revision with model, rubric, findings and uncertainty. Retry creates no duplicate pass. |
| [M14.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m14-2) · P0 | Assess image usability, segment relevant work, detect visible items and compare observable features with the approved checklist. | `POST /api/v1/screenings/assess` | A missing barrier appears as a specific finding. Unsupported classes and unusable images never score as present. |
| [M14.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m14-3) · P0 | Use dimensional estimates only for validated capture methods. Missing mandatory views, unsupported tasks or model failures prevent automatic OK. | `POST /api/v1/screenings/qualify` | An unscaled image gives no certified dimension. Missing views and unavailable model withhold OK and show different reasons. |
| [M14.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m14-4) · P0 | Apply the unrounded 85% threshold. A qualifying score advances only if the independent evidence, tests, critical checks and sign-offs also pass. | `POST /api/v1/screenings/decide` | 84.99 goes to review. 85.00 advances only with other gates met. 92 plus failed density test causes rework, never OK. |

**T14 · U05.** Exercise 84.99, 85.00, a model outage and a high score with a failed test. Only a complete and independently accepted packet may verify.

### M15 · Inspection, laboratory results and defects

**Purpose.** Inspection, rework and vendor handover. Support lab register, decision panel, rework and appeal queue with the controls below.

**Actors.** Lab signs its own tests. Inspector records findings. Independent engineer decides. Alternate hears appeal.

**Preconditions.** M14. Require current authorised inputs for the selected action. Existing surfaces include /quality-inspection · QualityInspectionPage, /human-review · HumanReviewQueuePage, /human-review/:reviewId · InspectionWorkspacePage, /corrective-actions · CorrectiveActionsPage, /my-corrective-actions · VendorCorrectiveActionsPage. Provide `/operations/inspections` or integrate its equivalent into the current workspace.

**Main lifecycle.** Awaiting test → under review → returned or rework → retested → signed

**Alternative.** Incorrect lab report supersedes the result and freezes affected unsent releases. Require recovery review if a hidden stage was missed.

**Exception.** Require a matching sample and laboratory signature for each prescribed test. A return needs owner, reason and due time. Display “This test is missing, failed or superseded. Submit a valid retest.” Block the affected transition and retain the last valid revision.

**Persistence.** lab_results → stage_plans + evidence_revisions, inspection_signatures → human_inspection_decisions, appeal_cases → inspection_escalations. Unique sample revision. **AI dependency.** Read-only model results for appeal and reinspection.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| stage | ID | Yes |
| revision | ID | Yes |
| sample | Text(200) | Yes |
| batch | Text(200) | Yes |
| location | ID | Yes |
| layer | Text(200) | Yes |
| method | Text(200) | Yes |
| unit | Text(200) | Yes |
| result | Decimal(19,6) | Yes |
| lower | Decimal(19,6) | Conditional |
| upper | Decimal(19,6) | Conditional |
| lab | ID | Yes |
| signature | Text(200) | Yes |
| reason | Text(2000) | Conditional |
| due | DateTimeOffset | Conditional |
| owner | ID | Conditional |
| signedAt | DateTimeOffset | Yes |
| finding | ID | Yes |
| disposition | Text(200) | Yes |
| correction | ID | Conditional |
| evidenceRevision | ID | Conditional |
| retestOf | ID | Conditional |
| decisionAt | DateTimeOffset | Conditional |
| appealReason | Text(2000) | Conditional |
| appealReviewer | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M15.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m15-1) · P0 | Bind sample, batch, location, layer, measurement, test method, allowable range, signed result and issuing laboratory to the inspected stage. | `POST /api/v1/inspections/sample` | A passing result from another batch cannot clear this stage. Corrected signed report retains its predecessor. |
| [M15.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m15-2) · P0 | Require a dated inspection decision on the current evidence. Return incomplete records with a precise reason, action, owner and due date. | `POST /api/v1/inspections/return` | A missing view returns to its author with due date. A signature against a superseded packet fails. |
| [M15.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m15-3) · P0 | Open a defect for noncompliance. Require correction, a new evidence revision and any specified retest. Preserve the original failure. | `POST /api/v1/inspections/retest` | Fail A2 density, submit revised evidence and pass the retest. Preserve both results and the initial defect. |
| [M15.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m15-4) · P0 | Provide an independent appeal path. A dispute may trigger reassessment but must never silently edit the AI score or alter a signed result. | `POST /api/v1/inspections/appeal` | The original signer cannot decide the appeal. New assessment links to the immutable earlier score and lab report. |

**T15 · U05.** A2 scores 92 but fails the density test. Reject it, record the repair, accept the new passing result and retain both assessments.

### M16 · Segment verification and handover

**Purpose.** Inspection, rework and vendor handover. Support verification events, receiver inbox and joint objections with the controls below.

**Actors.** Independent engineer verifies. Receiving contractor accepts extent or objects. Planner dispatches separately.

**Preconditions.** M15. Require current authorised inputs for the selected action. Existing surfaces include /work-allocation/:id · WorkAssignmentDetailPage, /my-work · VendorWorkPage, /human-review/:reviewId · InspectionWorkspacePage, /milestones · MilestonesPage. Provide `/operations/handovers` or integrate its equivalent into the current workspace.

**Main lifecycle.** Verified → offered → accepted or objected → released → revoked

**Alternative.** Open joint review for a precise objection. Unavailable crews can agree a new date without disputing quality.

**Exception.** Check matching current verification, receiver, actual clearance and policy. Objecting requires location and reason. Display “The receiver has not accepted this extent. Open the handover review.” Block the affected transition and retain the last valid revision.

**Persistence.** verification_events → project_milestones, handover_offers → verification_events + receiver order, responses → offers. One effective transfer per extent and revision. **AI dependency.** Only consume validated revision and signed outcome.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| milestone | ID | Yes |
| revision | ID | Yes |
| segment | ID | Yes |
| senderOrder | ID | Yes |
| receiverOrder | ID | Yes |
| conditions | Text(2000) | Yes |
| risks | Text(2000) | Yes |
| inspection | ID | Yes |
| response | Text(200) | Yes |
| reason | Text(2000) | Conditional |
| decisionAt | DateTimeOffset | Conditional |
| verifiedAt | DateTimeOffset | Yes |
| receiver | ID | Yes |
| objectionLocation | Geography 4326 | Conditional |
| jointReview | ID | Conditional |
| priorOccupancyEnd | DateTimeOffset | Conditional |
| reversedBy | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M16.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m16-1) · P0 | Create one VERIFIED event for the current milestone when every required condition passes. Run handover and eligibility checks independently. | `POST /api/v1/handovers/verify` | Retry approval. One verification event exists, with no successor start or credit posted by the decision. |
| [M16.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m16-2) · P0 | Share only the approved extent, stage, conditions, inspection reference and outstanding risks with the receiving party. | `POST /api/v1/handovers/offer` | Receiver sees approved extent, stage, risk, conditions and inspection reference without other contract prices or raw files. |
| [M16.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m16-3) · P0 | Require acceptance or a location-specific objection. An objection creates a joint review. Silence or elapsed time cannot grant access. | `POST /api/v1/handovers/acknowledge` | A2 objection creates one joint case. Silence leaves A1 waiting indefinitely until an authorised response. |
| [M16.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m16-4) · P0 | Release only the authorised segment when predecessor occupancy ends and the new order and permissions are valid. Notify both teams of any reversal. | `POST /api/v1/handovers/release` | Segment mode opens accepted A1 alone. Whole-zone mode holds both. A reversal notifies both teams. |

**T16 · U06.** Vendor 2 accepts A1 and objects to A2. Only A1 opens under segment mode. In whole-zone mode both wait until the entire zone is released.

### M17 · Procurement, stores and materials

**Purpose.** Materials, labour and hired equipment. Support requisitions, supplier selection, goods receipts and stock movements with the controls below.

**Actors.** Buyer approves order. Storekeeper receives. Independent quality officer releases quarantine. Accounts match invoice.

**Preconditions.** M02, M06. Require current authorised inputs for the selected action. Existing surfaces include No matching Angular destination. Provide `/operations/stores` or integrate its equivalent into the current workspace.

**Main lifecycle.** Requested → ordered → partially received → inspected → issued or returned

**Alternative.** Reject a defective batch and seek replacement or linked credit. Hold invoice excess.

**Exception.** Accepted plus rejected equals delivered. Quarantine blocks issue. No issue beyond stock. Display “Invoice quantity exceeds accepted goods. Match a replacement or credit.” Block the affected transition and retain the last valid revision.

**Persistence.** purchase_orders → parties, goods_receipts → purchase_lines, stock_events → goods_receipts + segments, invoice_matches → goods_receipts. Unique delivery line. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| buyer | ID | Yes |
| supplier | ID | Yes |
| requisition | Text(200) | Yes |
| quotes | ID | One or more |
| line | Text(200) | Yes |
| unit | Text(200) | Yes |
| quantity | Decimal(19,6) > 0 | Yes |
| unitPrice | Decimal(19,4) amount | Yes |
| promised | DateOnly | Yes |
| deliveryRef | Text(200) | Yes |
| accepted | Decimal(19,6) | Yes |
| rejected | Decimal(19,6) | Yes |
| batch | Text(200) | Yes |
| certificate | ID | Conditional |
| destination | ID | Conditional |
| invoice | ID | Conditional |
| delivered | Decimal(19,6) | Yes |
| returned | Decimal(19,6) | Yes |
| replaced | Decimal(19,6) | Yes |
| wasted | Decimal(19,6) | Yes |
| quarantined | Decimal(19,6) | Yes |
| movement | Text(200) | Yes |
| creditRef | Text(200) | Conditional |
| orderedOn | DateOnly | Yes |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M17.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m17-1) · P1 | Record requisition, supplier comparison, approved purchase order, units, agreed price, promised delivery and buyer. | `POST /api/v1/stores/order` | An unapproved quote cannot create a purchase commitment. Approved order preserves comparison, units, price and date. |
| [M17.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m17-2) · P1 | Capture delivery note, accepted and rejected quantities, batch, certificates, inspection status, returns and replacements. | `POST /api/v1/stores/receive` | Receive 96 of 100 and reject 4. Exactly 92 are accepted and 8 remain open. |
| [M17.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m17-3) · P1 | Track material received, issued to a segment, transferred, wasted or returned. Prevent use of a quarantined batch pending authorised release. | `POST /api/v1/stores/issue` | A quarantined batch cannot be issued. After release, transfers, waste and returns reconcile to accepted balance. |
| [M17.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m17-4) · P1 | Match the purchase order, accepted receipt and invoice. Hold excess or disputed quantities and link any credit note to the original invoice. | `POST /api/v1/stores/match` | Hold eight units on a 100-unit invoice against 92 accepted units. Link replacement or credit exactly once. |

**T17 · U09.** Order 100 units, receive 96 and reject four. Only 92 qualify for payment. Track eight outstanding until replacement, credit or cancellation.

### M18 · Workforce, plant and subcontract costs

**Purpose.** Materials, labour and hired equipment. Support agency shifts, plant hire, idle disputes and package costs with the controls below.

**Actors.** Agency sends time. Supervisor validates output. Buyer approves undisputed items. Crew cannot view pricing.

**Preconditions.** M02, M06, M11. Require current authorised inputs for the selected action. Existing surfaces include /workertrust · WorkerTrustDashboardPage. Provide `/operations/costs` or integrate its equivalent into the current workspace.

**Main lifecycle.** Booked → recorded → checked → disputed or approved → costed

**Alternative.** Separate standby charges for review. Link an invoice to its commitment instead of booking it twice.

**Exception.** End meter cannot precede start. Split approved, idle and contested hours. Require one worker or plant reference. Display “Standby hours are disputed. Attach the applicable hire term.” Block the affected transition and retain the last valid revision.

**Persistence.** agency_orders → parties, shift_costs → worker_site_access, plant_hires → project_packages, cost_entries → source lines. One recognition per cost event. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| package | ID | Yes |
| agencyOrder | ID | Yes |
| worker | ID | Conditional |
| plant | ID | Conditional |
| operator | ID | Conditional |
| location | ID | Yes |
| basis | Text(200) | Yes |
| shift | DateTimeOffset | Yes |
| startMeter | Decimal(19,6) | Conditional |
| endMeter | Decimal(19,6) | Conditional |
| hours | Decimal(19,6) | Yes |
| idle | Decimal(19,6) | Yes |
| fuelParty | ID | Conditional |
| standbyTerm | Text(200) | Conditional |
| approvedOutput | Decimal(19,6) | Conditional |
| shiftEnd | DateTimeOffset | Yes |
| disputeHours | Decimal(19,6) | Yes |
| costState | Text(200) | Yes |
| currency | ISO currency(3) | Yes |
| commitment | Decimal(19,4) amount | Yes |
| incurred | Decimal(19,4) amount | Yes |
| invoiced | Decimal(19,4) amount | Yes |
| paid | Decimal(19,4) amount | Yes |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M18.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m18-1) · P1 | Record assigned crew, agency, shift, attendance, approved output and labour disputes while limiting individual details to authorised staff. | `POST /api/v1/costs/shift` | Check in a worker, dispute a shift and approve only eligible output. Unassigned staff cannot see individual details. |
| [M18.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m18-2) · P1 | Reserve equipment with hire basis, location, operator, meter readings, fuel responsibility, downtime and agreed standby terms. | `POST /api/v1/costs/hire` | Reject overlapping hire and decreasing meter readings. Capture operator, location, idle hours and fuel responsibility. |
| [M18.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m18-3) · P1 | Match approved hours or output to the correct agency order. Keep unapproved idle time and disputed shifts outside undisputed payables. | `POST /api/v1/costs/approve-hours` | Approve six worked hours and hold two idle hours. Agency payables include only the six approved hours. |
| [M18.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m18-4) · P1 | Maintain committed, incurred, invoiced and paid costs by package. Do not count the purchase commitment and its invoice as two costs. | `POST /api/v1/costs/recognise` | Convert an existing commitment to an equal invoice. Total incurred cost does not double and paid balance remains separate. |

**T18 · U09.** A machine works six hours and waits two. Approve six hours, refer standby to the hire agreement and show the unresolved cost separately.

### M19 · Measurement Book and certification

**Purpose.** Measurements, claims and invoices. Support measurement Book, contractor objections and certificates with the controls below.

**Actors.** Measuring engineer records. Contractor acknowledges. Separate checker verifies. Delegated engineer certifies.

**Preconditions.** M06, M16. Require current authorised inputs for the selected action. Existing surfaces include /quality-inspection · QualityInspectionPage, /human-review/:reviewId · InspectionWorkspacePage, /milestones · MilestonesPage. Provide `/operations/measurement-books` or integrate its equivalent into the current workspace.

**Main lifecycle.** Draft → acknowledged or disputed → checked → certified → corrected

**Alternative.** Refer unsupported quantity to dispute. Apply a signed variation before accepting extra scope.

**Exception.** Require matching units, a controlled formula and non-overlapping current scope. Independent check where specified. Display “Measured scope exceeds verified limits. Adjust or attach an approved change.” Block the affected transition and retain the last valid revision.

**Persistence.** measurement_lines → boq_lines + verification_events, check_measurements → measurement_lines, certificates → accepted lines. Prevent overlapping certified intervals per scope. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| order | ID | Yes |
| boqLine | ID | Yes |
| extent | ID | Yes |
| measuredOn | DateOnly | Yes |
| dimensions | Text(200) | Yes |
| formula | Text(200) | Yes |
| unit | Text(200) | Yes |
| drawing | ID | Yes |
| quantity | Decimal(19,6) > 0 | Yes |
| signer | ID | Yes |
| checkQty | Decimal(19,6) | Conditional |
| objection | Text(2000) | Conditional |
| variation | ID | Conditional |
| milestone | ID | Yes |
| stage | ID | Yes |
| acknowledgedAt | DateTimeOffset | Conditional |
| checker | ID | Conditional |
| measuredFrom | Decimal(19,6) | Conditional |
| measuredTo | Decimal(19,6) | Conditional |
| certified | Decimal(19,6) > 0 | Yes |
| certificateRevision | Int32 ≥ 1 | Yes |
| priorCertificate | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M19.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m19-1) · P0 | Capture order, BOQ line, measured limits, dated dimensions, formula, unit, drawing, measured quantity and signatory in the Measurement Book. | `POST /api/v1/measurement-books/measure` | Recompute area from recorded dimensions and unit. Missing drawing or signer prevents certification. |
| [M19.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m19-2) · P0 | Support contractor acknowledgement or objection and a separate check measurement when the inspection plan requires it. | `POST /api/v1/measurement-books/check` | Contractor claims 420 m², checker supports 400 m². Keep 20 m² contested and certify at most 400 m². |
| [M19.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m19-3) · P0 | Reference accepted milestones and prevent overlapping extents, invalid units or excess quantities without an approved variation. | `POST /api/v1/measurement-books/validate` | Reject overlapping lengths, incompatible units and one excess metre unless a valid variation covers it. |
| [M19.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m19-4) · P0 | Issue a versioned measurement certificate. Preserve signed history through linked corrections and export for the authority’s accepted process. | `POST /api/v1/measurement-books/certify` | Correct one line. Both signed versions remain accessible and only the current certificate can support a new bill. |

**T19 · U07.** A contractor claims 420 m². Check measurement supports 400 m². Certify only the allowed quantity and leave 20 m² in dispute.

### M20 · Running bills and vendor invoices

**Purpose.** Measurements, claims and invoices. Support running bill editor, attachments, return history and certification with the controls below.

**Actors.** Vendor accounts submits. Billing engineer returns a line. Independent certifier approves the revision.

**Preconditions.** M19. Require current authorised inputs for the selected action. Existing surfaces include /milestones · MilestonesPage. Provide `/operations/bills` or integrate its equivalent into the current workspace.

**Main lifecycle.** Draft → submitted → returned → revised → certified or rejected

**Alternative.** Dispute one line and continue only where partial certification is allowed. Retain the full first invoice.

**Exception.** Derive prior quantity server-side. Reject stale certificate, conflicting invoice family or unapproved rate. Display “This quantity was already certified or is unsupported. Review prior bills.” Block the affected transition and retain the last valid revision.

**Persistence.** bill_revisions → certificates, bill_lines → measurement_lines, invoice_returns → bill_revisions. Unique payer, supplier and invoice family plus revision. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| supplier | ID | Yes |
| payer | ID | Yes |
| invoiceRef | Text(200) | Yes |
| order | ID | Yes |
| certificate | ID | Yes |
| currency | ISO currency(3) | Yes |
| cumulative | Decimal(19,6) > 0 | Yes |
| prior | Decimal(19,6) | Yes |
| basis | Text(200) | Yes |
| rate | Decimal(19,4) amount | Yes |
| taxes | Decimal(19,4) amount | Yes |
| deductions | Decimal(19,4) amount | Yes |
| recovery | Decimal(19,4) amount | Yes |
| retention | Decimal(19,4) amount | Yes |
| net | Decimal(19,4) amount | Yes |
| document | ID | Yes |
| invoiceDate | DateOnly | Yes |
| family | ID | Yes |
| submittedAt | DateTimeOffset | Conditional |
| line | ID | Yes |
| gross | Decimal(19,4) amount | Yes |
| roundedAdjustment | Signed decimal(19,4) | Yes |
| roundingRule | Text(200) | Yes |
| returnReason | Text(2000) | Conditional |
| correctedFrom | ID | Conditional |
| disputed | Decimal(19,4) amount | Yes |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M20.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m20-1) · P0 | Create draft, submitted, returned, revised, certified and rejected records in the user interface. Preserve issuer, payer, evidence and invoice references. | `POST /api/v1/bills/submit` | Submit without an order reference, receive a return, correct it and certify on screen. Retain issuer, payer and both versions. |
| [M20.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m20-2) · P0 | Compute current quantities from accepted cumulative quantities less prior certificates. Use approved milestone or time pricing where applicable. | `POST /api/v1/bills/calculate` | After 80 m certified and only partly paid, 120 m cumulative gives 40 m new. Negative delta goes to correction. |
| [M20.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m20-3) · P0 | Apply contract-specific rates, deductions, taxes, advance recoveries and retention with traceable rounding and line-level explanations. | `POST /api/v1/bills/price` | At INR 2,000 per metre and 5% retention on 40 m, show 80,000 gross, 4,000 retained and 76,000 net. |
| [M20.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m20-4) · P0 | Route a returned claim to the submitter. Preserve the reason, corrected revision and outstanding dispute. Detect duplicate invoices per supplier and buyer. | `POST /api/v1/bills/revise` | Resubmission stays in the original family. A second active copy for the same supplier and buyer fails. |

**T20 · U07.** Submit through Angular, return one line, correct it and certify. A previous 80 m certificate leaves 40 m billable when the accepted total reaches 120 m.

### M21 · Approval and payment eligibility

**Purpose.** Authorisation and conditional payout. Support finance workbench, funding holds and independent approval with the controls below.

**Actors.** Preparer assembles instruction. Separate mandated approver checks delegated limit. Submitter cannot approve.

**Preconditions.** M20. Require current authorised inputs for the selected action. Existing surfaces include /milestones · MilestonesPage. Provide `/operations/eligibility` or integrate its equivalent into the current workspace.

**Main lifecycle.** Calculated → held or eligible → reserved → authorised → invalidated

**Alternative.** Invalidate on beneficiary or bill changes. Release expired reservations only after excluding uncertain outcomes.

**Exception.** Check positive unallocated funds, approved mandate, separation of duties and exact payee version. Display “Release is on hold. Resolve the listed funding or approval change.” Block the affected transition and retain the last valid revision.

**Persistence.** eligibility_snapshots → bill_revisions, funding_holds and instalments → snapshots, approval_signatures → instalments. One active authorisation per instalment. **AI dependency.** Read verification only. No AI money decision.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| bill | ID | Yes |
| revision | ID | Yes |
| verification | ID | Yes |
| funding | ID | Yes |
| beneficiaryVersion | ID | Yes |
| due | DateOnly | Yes |
| currency | ISO currency(3) | Yes |
| payable | Decimal(19,4) amount | Yes |
| outstanding | Decimal(19,4) amount | Yes |
| instalment | ID | Yes |
| mandate | ID | Yes |
| preparer | ID | Yes |
| approver | ID | Conditional |
| holdReason | Text(2000) | Conditional |
| payee | ID | Yes |
| approvedLimit | Decimal(19,4) amount | Yes |
| confirmed | Decimal(19,4) amount | Yes |
| reserved | Decimal(19,4) amount | Yes |
| held | Decimal(19,4) amount | Yes |
| proposed | Decimal(19,4) amount | Yes |
| approvedAt | DateTimeOffset | Conditional |
| holdOwner | ID | Conditional |
| nextAction | Text(2000) | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M21.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m21-1) · P0 | Build an eligibility record from the current verified milestone, certified bill, payable amount, balance, due date, fund source and beneficiary. | `POST /api/v1/eligibility/evaluate` | A verified but unfunded bill stays certified and unpaid. Funding and a current mandate enable only its open amount. |
| [M21.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m21-2) · P0 | Require separate preparation and authorisation within delegated limits. Invalidate an approval after any material payee, certificate or amount change. | `POST /api/v1/eligibility/approve` | Same person in two roles cannot approve. Payee change after approval requires a fresh decision before dispatch. |
| [M21.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m21-3) · P0 | Hold any disputed, unfunded, reversed, superseded or non-positive amount. Route each hold to a named owner with the reason and next action. | `POST /api/v1/eligibility/hold` | Disputed, unfunded, reversed, stale and zero amounts each produce a reason, owner and next action without dispatch. |
| [M21.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m21-4) · P0 | Generate a unique authorisation for each approved instalment. Repeated requests return the original record and must never increase the amount. | `POST /api/v1/eligibility/authorise` | Two concurrent approvals for one instalment yield one authorisation. Changed payload with reused key conflicts. |

**T21 · U07.** A verified but unfunded bill stays certified and unpaid. After funding, two approval attempts produce one authorisation and one audit trail.

### M22 · Settlement and escrow integration

**Purpose.** Authorisation and conditional payout. Support simulation console, instruction history and pending outcomes with the controls below.

**Actors.** Treasury operator runs sandbox. Only a separately approved partner identity could process a live mandate.

**Preconditions.** M21. Require current authorised inputs for the selected action. Existing surfaces include /milestones · MilestonesPage. Provide `/operations/instructions` or integrate its equivalent into the current workspace.

**Main lifecycle.** Prepared → authorised → sent → pending or confirmed or failed → reversed

**Alternative.** Keep unknown amount reserved and query the same reference. Suspend dispatch on inconsistency.

**Exception.** Reject mode crossover, altered instruction fingerprint and duplicate effects. Pilot allows sandbox only. Display “Outcome unresolved. Check the original instruction before any further action.” Block the affected transition and retain the last valid revision.

**Persistence.** settlement_instructions → instalments + payment_authorizations, partner_events → instructions. Unique mode, partner reference and event identity. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| authorisation | ID | Yes |
| payer | ID | Yes |
| beneficiaryVersion | ID | Yes |
| contract | ID | Yes |
| certificate | ID | Yes |
| currency | ISO currency(3) | Yes |
| amount | Decimal(19,4) amount | Yes |
| instalment | ID | Yes |
| mode | Text(200) | Yes |
| partnerRef | Text(200) | Conditional |
| responseDigest | Text(200) | Conditional |
| mandate | ID | Yes |
| instructionRef | Text(200) | Yes |
| payloadDigest | Text(200) | Yes |
| cap | Decimal(19,4) amount | Yes |
| status | Text(200) | Yes |
| sentAt | DateTimeOffset | Conditional |
| confirmedAt | DateTimeOffset | Conditional |
| queriedAt | DateTimeOffset | Conditional |
| responseVerified | Text(200) | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M22.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m22-1) · P0 | Separate simulated and live routes. The pilot must produce a labelled simulated outcome without access to a live payment instruction. | `POST /api/v1/instructions/simulate` | With no partner credentials, settle once in sandbox. Every view says simulated and no live instruction exists. |
| [M22.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m22-2) · P3 | Under an approved live mandate, use a signed rule or smart contract to request one capped release from the designated bank or escrow partner. | `P3 only · isolated mandate interface` | Without a mandate or above its cap, dispatch remains impossible. Only an authorised future conformance environment may test the adapter. |
| [M22.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m22-3) · P0 | Bind the instruction to payer, beneficiary, contract, certificate revision, currency, amount and instalment. Recheck holds before dispatch. | `POST /api/v1/instructions/dispatch` | Place a hold after authorisation. No simulated dispatch occurs. Changing the beneficiary invalidates the old instruction. |
| [M22.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m22-4) · P0 | Treat unknown outcomes as pending. Query the same reference, verify partner responses and suspend automated sends on unresolved inconsistencies. | `POST /api/v1/instructions/reconcile` | Drop the response. Keep the amount reserved, query the original reference, accept one confirmed result and quarantine inconsistent repeats. |

**T22 · U08.** Lose the response after dispatch. Reconcile the original reference and replay confirmation. Show one financial effect and no second debit.

### M23 · Reconciliation, retention and ledgers

**Purpose.** Balances, variations and disputed work. Support receipt matching, ageing, retention and reversals with the controls below.

**Actors.** Accounts allocates credits by payer. Second officer approves reversal or retention release.

**Preconditions.** M22. Require current authorised inputs for the selected action. Existing surfaces include /milestones · MilestonesPage, /reports · ReportsPage. Provide `/operations/balances` or integrate its equivalent into the current workspace.

**Main lifecycle.** Outstanding → part paid → paid → reopened on reversal

**Alternative.** Hold unmatched credits for reconciliation. Keep specialist balances open when the owner pays the prime.

**Exception.** Allocate in the same currency and payer account. Reversals cannot exceed the remaining original credit. Display “The account has unmatched credits. Reconcile before closing.” Block the affected transition and retain the last valid revision.

**Persistence.** ledger_accounts → party pair + contract, receipt_allocations → instructions + bill_lines, reversals → allocations, retention_lots → bill_lines. Unique posting reference. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| payer | ID | Yes |
| payee | ID | Yes |
| invoice | ID | Yes |
| currency | ISO currency(3) | Yes |
| due | DateOnly | Yes |
| receiptRef | Text(200) | Yes |
| amount | Decimal(19,4) amount | Yes |
| allocation | Decimal(19,4) amount | Yes |
| reversedEntry | ID | Conditional |
| retention | Decimal(19,4) amount | Yes |
| expiry | DateOnly | Conditional |
| releaseCondition | Text(2000) | Conditional |
| dispute | ID | Conditional |
| contract | ID | Yes |
| creditedAt | DateTimeOffset | Conditional |
| outcome | Text(200) | Yes |
| retentionLot | ID | Conditional |
| defectCondition | Text(2000) | Conditional |
| releaseEvent | ID | Conditional |
| unmatchedReason | Text(2000) | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M23.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m23-1) · P0 | Maintain distinct ledgers for owner-to-prime, prime-to-specialist and buyer-to-supplier obligations. Allocate receipts to named invoices. | `POST /api/v1/balances/allocate` | Pay the prime. The specialist account at INR 84,000 less 50,000 still shows INR 34,000 due. |
| [M23.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m23-2) · P0 | Record partial, full, failed and reversed payment outcomes. A reversal posts a linked correction, retaining the originally confirmed transaction. | `POST /api/v1/balances/reverse` | Reverse one confirmed partial credit. Reopen exactly that amount and keep the original credit and unrelated invoices intact. |
| [M23.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m23-3) · P0 | Track each retention amount, release event, defect condition and expiry separately from current receivables. Prevent a repeated release. | `POST /api/v1/balances/retain` | After two bills are paid, INR 12,000 retention remains. Before expiry or during defect hold refuse release. Retry cannot pay twice. |
| [M23.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m23-4) · P0 | Show due dates, ageing, unmatched references and disputes per payer and currency. Reconcile partner and internal totals before close. | `POST /api/v1/balances/close` | One unmatched reference prevents close. Separate currencies and disputes, then reconcile to zero unexplained difference. |

**T23 · U08.** Match a partial receipt, reverse it and repay against the corrected balance. A government receipt must not clear the specialist’s separate invoice.

### M24 · Changes, delays and claim decisions

**Purpose.** Balances, variations and disputed work. Support change quote, impact review, notices and dispute decisions with the controls below.

**Actors.** Contract officer binds approved scope. Engineer reviews quantities. Time and cost owners decide separately.

**Preconditions.** M06, M10. Require current authorised inputs for the selected action. Existing surfaces include /human-review/:reviewId · InspectionWorkspacePage, /corrective-actions · CorrectiveActionsPage, /milestones · MilestonesPage. Provide `/operations/variations` or integrate its equivalent into the current workspace.

**Main lifecycle.** Proposed → held → priced → approved or rejected → appealed → resolved

**Alternative.** Restrict the disputed portion. Allow a documented extension without a price change. Keep the rejected revision inaccessible for billing.

**Exception.** Require written authority for changed scope. Separate time from money. No duplicate variation quantity. Display “The changed quantity has no valid approval. It remains outside this bill.” Block the affected transition and retain the last valid revision.

**Persistence.** change_requests → work_orders, impact_reviews and dispute_notices → changes, claim_decisions → disputes. One authorised variation per revision. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| order | ID | Yes |
| revision | ID | Yes |
| extent | ID | Yes |
| instruction | ID | Yes |
| quote | Decimal(19,4) amount | Yes |
| reason | Text(2000) | Yes |
| days | Decimal(19,6) | Yes |
| mitigation | Text(2000) | Conditional |
| positions | Text(2000) | Conditional |
| reviewDue | DateTimeOffset | Yes |
| decisionRef | Text(200) | Conditional |
| disputed | Decimal(19,4) amount | Yes |
| settlementRef | Text(200) | Conditional |
| requester | ID | Yes |
| revisionReason | Text(2000) | Yes |
| revisedQty | Decimal(19,6) | Conditional |
| revisedRate | Decimal(19,4) amount | Conditional |
| timeDecision | Text(200) | Conditional |
| costDecision | Text(200) | Conditional |
| appeal | ID | Conditional |
| noticeAt | DateTimeOffset | Conditional |
| decisionAt | DateTimeOffset | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M24.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m24-1) · P1 | Record a change request with affected area, scope, quotation, dates, reason, supporting instruction and estimated programme impact. | `POST /api/v1/variations/quote` | A proposed 12 m detour shows INR 24,000 estimated impact at the sample rate and no payable increase. |
| [M24.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m24-2) · P0 | Require written approval before altered pricing or scope becomes billable. Recheck permits, drawings, allocation and dependency impacts. | `POST /api/v1/variations/authorise` | Reject the old quote, approve a different revision and permit only its new quantity after all dependency checks. |
| [M24.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m24-3) · P1 | Document lost access, weather, standby, mitigation and party positions. Route time extension and cost entitlement as separate decisions. | `POST /api/v1/variations/adjudicate` | Approve a weather extension and deny cost. Dates change only after replanning and billable value stays fixed. |
| [M24.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m24-4) · P1 | Track notices, review dates, appeals, credits and settlement references. Isolate contested amounts where the agreement permits partial certification. | `POST /api/v1/variations/resolve` | Under permitted partial certification isolate the contested line. Otherwise hold the entire claim and retain appeal history. |

**T24 · U10.** A detour adds 12 m. Hold the excess until a signed variation is linked. Reject a second claim for the same length under the previous revision.

### M25 · Completion and defect liability

**Purpose.** Asset handover and citizen service. Support closeout checklist, taking-over certificate and warranty service with the controls below.

**Actors.** Engineer signs final inspection. Asset owner accepts custody. Maintenance officer investigates later defects.

**Preconditions.** M16, M23, M24. Require current authorised inputs for the selected action. Existing surfaces include /projects/:id · ProjectDetailPage, /intelligence · IntelligenceSuitePage, /milestones · MilestonesPage. Provide `/operations/assets` or integrate its equivalent into the current workspace.

**Main lifecycle.** Active → inspection → taken over → liability period → closed

**Alternative.** Route a post-payment failure to maintenance. Record subsequent excavation before assigning responsibility.

**Exception.** Require named owner, permit closure and duties. Liability cannot end before takeover. Display “Completion is blocked. Review the open obligations and custody record.” Block the affected transition and retain the last valid revision.

**Persistence.** assets → segments, taking_over_records → assets, warranty_cases → assets + infrastructure_defects, closing_statements → ledger_accounts. Persist owner periods. **AI dependency.** Optional similarity hints. Owner decides.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| project | ID | Yes |
| segment | ID | Yes |
| asBuilt | ID | Yes |
| inspection | ID | Yes |
| punchItems | Text(200) | Zero or more |
| tests | ID | One or more |
| permitClosure | ID | Yes |
| owner | ID | Yes |
| effective | DateOnly | Yes |
| warranties | Text(200) | One or more |
| liabilityEnd | DateOnly | Yes |
| retentionTerms | Text(2000) | Yes |
| disposition | Text(200) | Yes |
| asset | ID | Yes |
| laterWorks | ID | Zero or more |
| maintenancePeriod | Text(200) | Yes |
| duties | Text(2000) | Yes |
| warrantyCase | ID | Conditional |
| repairDue | DateTimeOffset | Conditional |
| reinspection | ID | Conditional |
| accountClosedAt | DateTimeOffset | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M25.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m25-1) · P1 | Require final inspection, approved as-built map, outstanding item list, test records, permit closure and the named maintenance owner. | `POST /api/v1/assets/inspect` | Omit permit closure or a maintenance owner. No taking-over record may issue until corrected. |
| [M25.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m25-2) · P1 | Issue a completion and taking-over record with effective date, remaining duties, warranties, retention conditions and defect liability period. | `POST /api/v1/assets/transfer` | Retrieve owner, duties, warranty and defect liability dates after completion. No retention releases solely on transfer. |
| [M25.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m25-3) · P1 | Register later defects against the asset and segment. Assign an investigation, correction deadline, new evidence and approved reinspection. | `POST /api/v1/assets/repair` | A later excavation triggers investigation before assignment. Require new evidence and reinspection while prior receipt remains intact. |
| [M25.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m25-4) · P1 | Close the final account only when balances and unresolved claims have an approved disposition. Preserve warranties and record retention duties. | `POST /api/v1/assets/finalise` | One unresolved claim blocks close unless formally disposed. Warranties and legal holds remain queryable afterwards. |

**T25 · U11.** A defect is reported after payment. Preserve the prior receipt, record the repair decision and release applicable retention only when its conditions pass.

### M26 · Public progress and complaints

**Purpose.** Asset handover and citizen service. Support redacted public map, private complaint tracker and resolution desk with the controls below.

**Actors.** Publication officer approves summaries. Resident tracks own reference. Help desk and asset owner investigate.

**Preconditions.** M25. Require current authorised inputs for the selected action. Existing surfaces include No matching Angular destination. Provide `/public/concerns` or integrate its equivalent into the current workspace.

**Main lifecycle.** Filed → acknowledged → assigned → resolved → reopened or closed

**Alternative.** Route uncertain ownership for investigation. Redact media before any public publication.

**Exception.** Allowlist public fields. Require location and description for intake. Verify private tracking proof. Display “This tracking reference cannot be verified. Check your private receipt.” Block the affected transition and retain the last valid revision.

**Persistence.** public_notices → assets, complaints → segments, complaint_history → complaints. Separate private reporter data and public projection. Unique opaque tracking reference. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| segment | ID | Yes |
| location | Geography 4326 | Yes |
| category | Text(200) | Yes |
| plannedStart | DateOnly | Yes |
| plannedEnd | DateOnly | Yes |
| progress | Decimal(19,6) | Yes |
| disruption | Text(2000) | Yes |
| contact | Text(200) | Yes |
| description | Text(2000) | Yes |
| photo | ID | Conditional |
| privateTokenHash | Text(200) | Yes |
| outcome | Text(2000) | Conditional |
| publicContact | Text(200) | Yes |
| approvedAt | DateTimeOffset | Conditional |
| caseRef | Text(200) | Conditional |
| acknowledgedAt | DateTimeOffset | Conditional |
| assignedOwner | ID | Conditional |
| laterWorkRefs | ID | Zero or more |
| resolution | Text(2000) | Conditional |
| reopenedAt | DateTimeOffset | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M26.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m26-1) · P1 | Publish only approved summaries of location, work category, planned dates, progress, disruption and accountable public contact. | `POST /api/v1/concerns/publish` | An anonymous visitor sees approved location, dates, contact and disruption only. Draft edits remain private. |
| [M26.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m26-2) · P1 | Issue a complaint reference for a mapped location, description and optional photo. Allow tracking without exposing the reporter to other users. | `POST /api/v1/public/concerns/file` | A mapped complaint works without a photo. A different reader with only the public reference cannot see the reporter. |
| [M26.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m26-3) · P1 | Route by affected segment and owner. Check later excavation and maintenance records before attributing responsibility. | `POST /api/v1/concerns/route` | A trench concern shows a later utility cut to the case officer before any vendor attribution. |
| [M26.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m26-4) · P1 | Record acknowledgement, action, resolution and reopening. Keep raw photographs, financial details and personal identifiers out of public summaries. | `POST /api/v1/concerns/reopen` | Resolve and reopen once. The public response excludes raw media, personal identifiers and financial details. |

**T26 · U11.** A resident reports subsidence along the trench. Route it to the road owner and check later work before assigning a defect to either vendor.

### M27 · Notifications, analytics and reporting

**Purpose.** Management information and operational records. Support role inbox, delivery attempts, KPI dictionary and export catalogue with the controls below.

**Actors.** Responsible officer acts. Alternate receives overdue work. Analyst reads permitted metrics. Auditor exports scoped summaries.

**Preconditions.** M01, M03. Require current authorised inputs for the selected action. Existing surfaces include /overview · OverviewPage, /human-review · HumanReviewQueuePage, /corrective-actions · CorrectiveActionsPage, /analytics · AnalyticsPage, /analytics/projects · ProjectAnalyticsPage, /reports · ReportsPage. Provide `/operations/queues` or integrate its equivalent into the current workspace.

**Main lifecycle.** Raised → queued → delivered → acknowledged or overdue → escalated → closed

**Alternative.** Retry an unavailable channel under the same event. Urgent incidents follow the approved immediate channel.

**Exception.** Deduplicate by source event, recipient and level. Scope calculations before aggregation. Display “This figure is unavailable or stale. Check the last successful refresh.” Block the affected transition and retain the last valid revision.

**Persistence.** operational_tasks → controlled events, delivery_attempts → operational_tasks, report_scopes → analytics_report_jobs. Unique event, recipient and escalation level. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| event | ID | Yes |
| recipient | ID | Yes |
| role | Text(200) | Yes |
| reason | Text(2000) | Yes |
| due | DateTimeOffset | Yes |
| action | Text(2000) | Yes |
| window | Int32 ≥ 1 | Yes |
| channel | Text(200) | Yes |
| metric | Text(200) | Yes |
| asOf | DateTimeOffset | Yes |
| pin | PIN string(6) | Conditional |
| period | Text(200) | Conditional |
| vendor | ID | Conditional |
| currency | ISO currency(3) | Conditional |
| stage | Text(200) | Conditional |
| owner | ID | Conditional |
| definition | Text(2000) | Conditional |
| queryRef | Text(200) | Conditional |
| freshnessAt | DateTimeOffset | Conditional |
| notifiedAt | DateTimeOffset | Conditional |
| escalationLevel | Int32 ≥ 0 | Yes |
| alternate | ID | Conditional |
| reportType | Text(200) | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M27.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m27-1) · P0 | Provide role-specific queues for blocked work, review requests, expiring permits, rework, disputed bills and unreconciled payments. | `GET /api/v1/queues?view=inbox` | Each overdue permit, disputed bill and unmatched receipt appears exactly once for its owner, never to another party. |
| [M27.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m27-2) · P0 | Send deduplicated alerts with reference, reason, owner, due time and next action. Escalate missed reviews under agreed service windows. | `POST /api/v1/queues/escalate` | Replay the event. At one window notify alternate and at two notify owner. No duplicate task or automatic approval. |
| [M27.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m27-3) · P0 | Filter by PIN, owner, vendor, stage, period and currency. Show data freshness, metric definition and permitted drill-down to the source. | `GET /api/v1/queues?view=metrics` | Combine PIN, period, vendor, stage and currency. Displayed sum equals permitted detail and shows last refresh. |
| [M27.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m27-4) · P1 | Export a redacted handover log, quality history, outstanding bill register and project summary. Apply the same access rules as the live view. | `POST /api/v1/queues/export` | Compare each report to the filtered UI. Vendor export excludes unrelated firms, restricted amounts and originals. |

**T27 · U12.** Reconcile counts to a named set of test records. A repeated alert must not create another task. A vendor export must omit other firms’ financial data.

### M28 · Audit, data migration and recovery

**Purpose.** Management information and operational records. Support audit explorer, retention holds, environment banner and recovery console with the controls below.

**Actors.** Records officer manages holds. Auditor reads only. Data owner approves rehearsal. Operations restores into isolation.

**Preconditions.** M01. Require current authorised inputs for the selected action. Existing surfaces include /audit-trail · AuditTrailPage, /audit-logs · AuditTrailPage, /reports · ReportsPage. Provide `/operations/assurance` or integrate its equivalent into the current workspace.

**Main lifecycle.** Recorded → sealed → held or retained → disposal authorised. Recovery goes isolated → reconciled → reopened

**Alternative.** Quarantine unresolved mappings. Leave money dispatch disabled until finance attests reconciliation. Roll back failed rehearsals.

**Exception.** Require immutable event identity and approved scope. Block disposal on hold and sends during recovery. Display “Recovery is incomplete. Reconcile pending instructions before reopening.” Block the affected transition and retain the last valid revision.

**Persistence.** transition_outbox → command ID, event_context → audit_events, record_holds → retained objects, recovery_runs → environment checkpoint. Unique event sequence per chain. **AI dependency.** None required.

**Field contract**

| Field | Type | Required at relevant action |
| --- | --- | --- |
| environment | Text(200) | Yes |
| actor | ID | Yes |
| party | ID | Yes |
| grant | ID | Yes |
| object | ID | Yes |
| priorVersion | Int32 ≥ 1 | Conditional |
| nextVersion | Int32 ≥ 1 | Yes |
| reason | Text(2000) | Yes |
| serverAt | DateTimeOffset | Yes |
| correlation | ID | Yes |
| retentionClass | Text(200) | Yes |
| holdRef | Text(200) | Conditional |
| snapshot | ID | Conditional |
| eventRef | Text(200) | Yes |
| digest | Text(200) | Yes |
| previousDigest | Text(200) | Conditional |
| sourceRef | Text(200) | Conditional |
| mappingVersion | Text(200) | Conditional |
| exceptionCount | Int32 ≥ 0 | Conditional |
| reconciliationRef | Text(200) | Conditional |
| rollbackRef | Text(200) | Conditional |
| financeClearance | ID | Conditional |

**Business rules, commands and acceptance**

| Rule | Required behaviour | Proposed operation | Acceptance test |
| --- | --- | --- | --- |
| [M28.1](REQUIREMENTS_TRACEABILITY_MATRIX.md#m28-1) · P0 | Log actor, organisation, delegation, object, prior and new version, reason, server time and correlation reference for every controlled transition. | `Internal only · record` | Abort a business transaction. No committed-success event survives. Successful retries yield one fully attributed event. |
| [M28.2](REQUIREMENTS_TRACEABILITY_MATRIX.md#m28-2) · P0 | Protect audit history against silent alteration. Restrict export, apply approved retention and preserve records under a dispute hold. | `POST /api/v1/assurance/preserve` | Detect altered test history, reject a held disposal and deny auditor edits while allowing scoped read. |
| [M28.3](REQUIREMENTS_TRACEABILITY_MATRIX.md#m28-3) · P2 | Keep environment identity explicit. Rehearse authorised historical imports with mapping, exception handling, reconciliation and rollback. | `Gated operator procedure` | Without approval no historical run starts. An authorised rehearsal must reconcile counts, keys, files, exceptions and currency totals before sign-off. |
| [M28.4](REQUIREMENTS_TRACEABILITY_MATRIX.md#m28-4) · P0 | Restore files, SQL records and open instructions together. Stop new dispatch until uncertain payment outcomes have been reconciled. | `POST /api/v1/assurance/restore` | In an authorised restore drill recover both photo revisions, audit and outstanding instructions. Dispatch stays disabled until reconciliation. |

**T28 · U12.** Restore an authorised test snapshot. Retrieve both photo versions, reconstruct the decision log and reconcile the outstanding balance without issuing another release.

## 6. Planned user acceptance

| Script | Scope | Exercise | Observable pass condition |
| --- | --- | --- | --- |
| U01 | M01–02 | Clean sign-in with two vendors and inspector. Revoke mid-review. | Cross-party reads and revoked signatures fail. Session actors and prior signatures remain. |
| U02 | M03–06 | Amend a PIN deadline, award two packages and try a meeting agenda, unapproved specialist and incomplete BOQ. | Only current signed terms, approved scope and complete quality plan activate. |
| U03 | M07–10 | Race for a junction across PINs. Try a cycle, early dispatch and permit expiry. | One winner, no prohibited start. Each hold identifies a resolver. |
| U04 | M11–13 | Real phone capture, offline restart, poor GPS, changed order, replacement and duplicate synchronisation. | One active receipt, both original digests retrievable after restart. |
| U05 | M14–15 | Use 84.99, 85.00, missing evidence, outage and 92 with failed density. Repair and retest. | Only the current complete signed packet verifies. Earlier approval fails on changed evidence. |
| U06 | M16 | Repeat the corridor case in both modes. Replay release. | Only permitted extent opens once with correct receiver. |
| U07 | M19–21 | Use screens to return, revise, certify and approve two bills. Change payee before dispatch. | 40 m and INR 76,000 net in Bill 2. Changed payee invalidates approval. |
| U08 | M22–23 | Hold, duplicate approval, drop sandbox response, replay result and reverse a credit. | One effect per instalment and correct outstanding amount after reversal. |
| U09 | M17–18 | Short shipment, two idle hours and partial specialist payment. | Accepted quantities and approved hours only. Supplier balances stay separate. |
| U10 | M24 | Reject detour then approve different revision. Claim both. | Only current authorised extra scope payable. Independent time and cost decisions. |
| U11 | M25–26 | Close, complain after payment and inspect later excavation and warranty. | Original receipt retained. Ownership investigated. Public response redacted. |
| U12 | M27–28 | Reconcile queues and export totals. Restart and restore an approved test copy. | Both evidence versions intact. No duplicate financial instruction. |
| U13 | N01–07 | Measure setup, all widths, crew tasks, load, disconnection, outages and restore. | Attach observations for every service target and identify unsupported devices. |
| U14 | M22, M28 | Rehearse mandate suspension, payee substitution, duplicate confirmation and rollback using synthetic records. | Finance and data owners sign separately. No historical imports or live transfers in acceptance tests. |

Log each rule independently as passed, failed, blocked or untested. Capture build, configuration identifier, named environment, separate roles, inputs, redacted screenshots, request references, resulting records, audit events, actual outcome, defect link and independent reviewer. Reviewers sign the exact revision. Only pass with all rule-specific observations. Any open access, technical acceptance or money control blocks the affected release. Record proposed scope changes with owner, affected IDs, rationale, evidence, risk, effective version and retests.
