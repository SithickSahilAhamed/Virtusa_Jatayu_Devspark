# Requirements traceability matrix

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Gaps](BRD_GAP_ANALYSIS.md) · [SRS](SOFTWARE_REQUIREMENTS_SPECIFICATION.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Permissions](ROLE_PERMISSION_MATRIX.md) · [Workflows](BUSINESS_WORKFLOW_ANALYSIS.md) · [Database](DATABASE_GAP_ANALYSIS.md) · [API](API_GAP_ANALYSIS.md) · [AI](AI_FEASIBILITY_AND_GAP_ANALYSIS.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

## Reading a requirement

The rule text comes from the 112 table rows in the supplied v1.0 PDF. The context above each set of four rows is inherited by each row. Adjacent implementations are listed to show reuse boundaries. They confer no credit on their own. An endpoint line identifies the relevant action and controller. A dash or absent domain route indicates no matching business path. Common policies, fields, target commands, failure responses and test scenarios are expanded in the linked specifications. The test column refers to earlier suites with a successful call to a related endpoint. It never asserts all checks in that rule ran.

Current rechecks covered static source, the two SQL catalogs, 128 frontend test executions and 22 Python cases. No signed BRD end-to-end scenario was rerun. T and U references below are planned acceptance exercises. Keys BR-01 through BR-28 in the backlog are delivery groups, not discovery IDs.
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

## M01 · Sign-in and delegated access

BRD p. 7 · Platform owner · T01 / U01 · BR-01

- **Actors and boundary** — Admin provisions accounts. Organisation officer grants scope. Independent alternate signs after revocation.
- **Existing Angular context** — /login · LoginPage, /users · UserManagementPage, /profile · ProfilePage.
- **Current models and outgoing links** — users (root) · refresh_tokens → users · authentication_audit (root).
- **Business implementation** — `backend/Identity.cs` · `backend/Permissions.cs` · `backend/Program.cs` · `backend/Reports.cs` · `frontend/index.html` · `frontend/src/page.ts` · `frontend/src/pages/LoginPage.js` · `frontend/src/pages/ProfilePage.js` · `frontend/src/pages/UserManagementPage.js` · `start-api.ps1`
- **Target dependency** — Bootstrap and identity model. **AI** — None required.
- **Required control** — Grant start precedes end. Check current UTC time and actor at decision.

<a id="m01-1"></a>

#### M01.1

**Broken · P0** — Provide repeatable setup and visible login. If required configuration is absent, state the missing setup step without exposing credentials.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/auth/login` · backend/Identity.cs:107 · AuthController |
| Current rule, evidence and gap | LoginPage.js:15 reads an absent demo global. start-api.ps1:8-14 needs ignored input. Fresh replay of the earlier clean bundle had zero email controls. |
| Test evidence | Current Chromium probe failed before form render. Earlier HTTP · analytics, api, concurrency, coverage, evidence, finance, intelligence, payments, persistence-after, persistence-before, portfolio, quality, reviews, worker. No complete rule acceptance. |
| Required change | Decouple demo settings and report safe readiness. |
| Acceptance | Remove local.js. Login still renders. Missing required server configuration identifies the setup step without values. |

<a id="m01-2"></a>

#### M01.2

**Partially implemented · P0** — Authenticate, refresh sessions and sign out. Block disabled accounts and require stronger verification for privileged approvals.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/auth/login` · backend/Identity.cs:107 · AuthController<br>`POST /api/auth/refresh` · backend/Identity.cs:121 · AuthController<br>`POST /api/auth/logout` · backend/Identity.cs:151 · AuthController |
| Current rule, evidence and gap | BCrypt, rotating sessions and active-user checks exist in Program.cs:46-68. No approval challenge. |
| Test evidence | Earlier HTTP · analytics, api, concurrency, coverage, evidence, finance, intelligence, payments, persistence-after, persistence-before, portfolio, quality, reviews, worker. No complete rule acceptance. |
| Required change | Bind a stronger challenge to each privileged decision. |
| Acceptance | Disable the user between refresh and signing. Deny the signature. Expired challenges cannot be reused. |

<a id="m01-3"></a>

#### M01.3

**Partially implemented · P0** — Check role, organisation, contract, record and delegation dates on every read, download, edit, export and decision.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/users` · backend/Identity.cs:219 · UserController<br>`GET /api/v1/reports/jobs/{reportId}/download` · backend/Reports.cs:86 · ReportExportController |
| Current rule, evidence and gap | Permission claims and some ownership checks exist. Analytics.cs:120 reads all projects. No temporal party policy. |
| Test evidence | Earlier HTTP · analytics, api. No complete rule acceptance. |
| Required change | Enforce scoped resource policies in every query and download. |
| Acceptance | A vendor cannot list, fetch, count or export another party’s record even with its identifier. |

<a id="m01-4"></a>

#### M01.4

**Partially implemented · P0** — Record grant, expiry and revocation. End revoked access, redirect pending decisions to an authorised alternate and preserve earlier signatures.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `PATCH /api/users/{id}/status` · backend/Identity.cs:222 · UserController<br>`PATCH /api/users/{id}/role` · backend/Identity.cs:223 · UserController |
| Current rule, evidence and gap | Global role and status changes lack mandate history or pending-task diversion. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Version delegations and reroute pending work on revocation. |
| Acceptance | Revoke a reviewer during assignment. The alternate sees one task and previous signatures remain unchanged. |

## M02 · Organisation and vendor register

BRD p. 7 · Contract manager · T02 / U01 · BR-02

- **Actors and boundary** — Department officer verifies the party. Prime proposes a specialist. Contract manager approves scope independently.
- **Existing Angular context** — /vendors · VendorsPage, /vendors/:id · VendorDetailPage, /users · UserManagementPage.
- **Current models and outgoing links** — vendors → users · vendor_service_categories → vendors · project_vendors → projects,users,vendors · users (root).
- **Business implementation** — `backend/Assignments.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `backend/Vendors.cs` · `frontend/src/pages/UserManagementPage.js` · `frontend/src/pages/VendorDetailPage.js` · `frontend/src/pages/VendorsPage.js`
- **Target dependency** — M01. **AI** — None required.
- **Required control** — Issuer and legal reference are unique. Child dates and amounts fit the parent.

<a id="m02-1"></a>

#### M02.1

**Partially implemented · P0** — Keep a unique party record with organisation status, contacts, work types, covered areas, qualification documents and expiry dates.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/vendors` · backend/Vendors.cs:92 · VendorController<br>`PUT /api/v1/vendors/{id}` · backend/Vendors.cs:109 · VendorController |
| Current rule, evidence and gap | Vendor directory validates contacts, service categories and PIN. Qualification evidence, territory set and expiry are absent. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Add legal party identity, coverage and expiring qualifications. |
| Acceptance | A duplicate legal reference fails. Expired qualification removes the party from eligible assignments. |

<a id="m02-2"></a>

#### M02.2

**Partially implemented · P0** — Invite users into a scoped membership. Verify the legal party and the accepting representative before activating a work order.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/auth/register` · backend/Identity.cs:105 · AuthController<br>`POST /api/v1/projects/{projectId}/vendors` · backend/Portfolio.cs:234 · ProjectController |
| Current rule, evidence and gap | Public signup assigns VENDOR. A project link does not verify representative authority. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Issue expiring invitations and check legal representation. |
| Acceptance | An expired invitation fails. An accepted invite without proof cannot activate the order. |

<a id="m02-3"></a>

#### M02.3

**Missing · P0** — Link each specialist to an approved parent order, buyer and limits. Reject a delegation beyond the parent scope or permitted dates.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Assignment vendor reference cannot represent a bounded subcontract. No parent-order approval found. |
| Test evidence | No matching end-to-end test identified |
| Required change | Validate delegated chain and buyer against parent limits. |
| Acceptance | An otherwise valid subcontract extending one day past its parent remains pending and grants no access. |

<a id="m02-4"></a>

#### M02.4

**Partially implemented · P0** — Suspend new allocations to an ineligible party. Refer existing work to the contract officer for a documented continuity decision.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `PATCH /api/v1/vendors/{id}/status` · backend/Vendors.cs:119 · VendorController<br>`POST /api/v1/work-assignments` · backend/Assignments.cs:144 · WorkAssignmentController |
| Current rule, evidence and gap | Assignments.cs:167 checks ACTIVE and membership. Existing work lacks a continuity decision. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Route ineligible parties to continuity review. |
| Acceptance | Suspension blocks new work immediately and opens one case for each active order without cancelling it. |

## M03 · Project, budget and package register

BRD p. 8 · Project sponsor · T03 / U02 · BR-03

- **Actors and boundary** — Sponsor approves funds. Manager maintains package dates. Other authorities see shared dates only.
- **Existing Angular context** — /projects · ProjectsPage, /projects/:id · ProjectDetailPage, /milestones · MilestonesPage.
- **Current models and outgoing links** — projects → users · project_manager_assignments → projects,users · project_vendors → projects,users,vendors · project_milestones → projects,users,vendor_agreements,vendors.
- **Business implementation** — `backend/Finance.cs` · `backend/Milestones.cs` · `backend/Portfolio.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/ProjectDetailPage.js` · `frontend/src/pages/ProjectsPage.js`
- **Target dependency** — M02. **AI** — None required.
- **Required control** — End cannot precede start. Currency must match funding and commitments cannot exceed the authorised budget.

<a id="m03-1"></a>

#### M03.1

**Partially implemented · P0** — Record issuer, responsible manager, sanction reference, funding status, dates, currency, shared corridor and project objective.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/projects` · backend/Portfolio.cs:173 · ProjectController<br>`PUT /api/v1/projects/{id}/manager` · backend/Portfolio.cs:222 · ProjectController |
| Current rule, evidence and gap | Requests.cs checks location, dates and budget. No sanction, funding authority or shared corridor identity. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Add issuer and sanctioned funding metadata. |
| Acceptance | Submission without sanction fails. Two owners see common corridor dates but only their own budget. |

<a id="m03-2"></a>

#### M03.2

**Backend only · P0** — Split the project into packages and milestones with owners, measures, planned dates, dependencies and approved values.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/milestones` · backend/Milestones.cs:174 · ProjectMilestoneController<br>`POST /api/v1/milestones/{milestoneId}/assignments` · backend/Milestones.cs:222 · ProjectMilestoneController |
| Current rule, evidence and gap | Milestones can link assignments. No commercial package editor or approved measures by package. |
| Test evidence | Earlier HTTP · concurrency, finance, payments. No complete rule acceptance. |
| Required change | Create owned packages and measured milestones. |
| Acceptance | Two packages share a corridor and retain independent dates, owners, values and activity links. |

<a id="m03-3"></a>

#### M03.3

**Partially implemented · P0** — Keep approved, committed, certified, paid and retained amounts distinct. Route a proposed overrun to the budget owner before commitment.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/finance/dashboard/summary` · backend/Finance.cs:96 · FinanceReviewController<br>`POST /api/v1/projects` · backend/Portfolio.cs:173 · ProjectController |
| Current rule, evidence and gap | Project budget and payment totals exist separately. No commitment journal or overrun gate. |
| Test evidence | Earlier HTTP · concurrency, coverage, payments. No complete rule acceptance. |
| Required change | Post distinct budget movements with prior overrun approval. |
| Acceptance | Propose one unit over available funds. No commitment posts until approved and the five balances stay separate. |

<a id="m03-4"></a>

#### M03.4

**Partially implemented · P0** — Require closure of active orders or an approved transfer before archiving. Preserve the reason for cancellation and prior revisions.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `PATCH /api/v1/projects/{id}/status` · backend/Portfolio.cs:201 · ProjectController |
| Current rule, evidence and gap | Project status updates exist. No complete archive decision bound to order transfers found. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Require closure or signed transfer and immutable reason history. |
| Acceptance | An open order blocks archive until its transfer is signed. Earlier cancellation reason remains retrievable. |

## M04 · PIN-based tender discovery and award

BRD p. 8 · Tender officer · T04 / U02 · BR-04

- **Actors and boundary** — Tender officer verifies notices. Bidders see public fields. Delegated officer confirms award.
- **Existing Angular context** — No matching Angular destination.
- **Current models and outgoing links** — No supporting domain relationship found.
- **Business implementation** — No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs.
- **Target dependency** — M02, M03. **AI** — None required.
- **Required control** — Normalise PIN strings without numeric conversion. Preserve authoritative revisions. Require closing after opening.

<a id="m04-1"></a>

#### M04.1

**Missing · P0** — Register issuer, source, tender reference, revision, work category, one or more six-digit postal PINs, dates, eligibility and last verified time.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Project PIN has no official notice, issuer revision or verified timestamp. |
| Test evidence | No matching end-to-end test identified |
| Required change | Create a versioned official notice registry. |
| Acceptance | A notice for two six-digit PINs is retrievable by both. Reject a malformed PIN and duplicate issuer revision. |

<a id="m04-2"></a>

#### M04.2

**Missing · P0** — Allow search by PIN, map, issuer, category, status and deadline. Show a source link, change alerts and an explicit warning for stale information.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Project filtering and the zone map do not search tenders. |
| Test evidence | No matching end-to-end test identified |
| Required change | Expose public search facets and freshness warnings. |
| Acceptance | Search 400001 with issuer, category and deadline. An overdue verification shows a warning, source and change alert. |

<a id="m04-3"></a>

#### M04.3

**Missing · P0** — Preserve amendments, bid references, withdrawal, cancellation and re-tender history. Keep sealed bids within the designated official process.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No tender amendment, withdrawal or re-tender lineage. |
| Test evidence | No matching end-to-end test identified |
| Required change | Retain bid references and immutable notice revisions. |
| Acceptance | Amend the deadline and withdraw the old notice. Only the current version is actionable and no sealed contents are stored. |

<a id="m04-4"></a>

#### M04.4

**Missing · P0** — Confirm the signed award, selected contractor, amount and scope before enabling order creation. A watchlist or bid has no allocation effect.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No signed award precondition on ordinary assignments. |
| Test evidence | No matching end-to-end test identified |
| Required change | Gate issuance on an official signed award. |
| Acceptance | A watchlist, bid or cancelled revision cannot issue an order. Matching signed award and scope allow drafting. |

## M05 · Agreements and document extraction

BRD p. 9 · Contract officer · T05 / U02 · BR-05

- **Actors and boundary** — Officer uploads. Qualified reviewer confirms sources. Author cannot publish their own proposal.
- **Existing Angular context** — /intelligence · IntelligenceSuitePage, /milestones · MilestonesPage.
- **Current models and outgoing links** — vendor_agreements → projects,users,vendors · vendor_agreement_versions → users,vendor_agreements · project_contracts → projects,users,vendors · contract_documents → project_contracts,users · contract_requirements → project_contracts,projects,users,work_zones.
- **Business implementation** — `ai-service/app/api/intelligence.py` · `ai-service/app/services/contract_document_extractor.py` · `backend/Agreements.cs` · `backend/Contracts.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/intelligence/IntelligenceSuitePage.js`
- **Target dependency** — M04. **AI** — Extraction and document relevance · FastAPI intelligence.
- **Required control** — Bind every active clause to a source revision and confirmed passage. No automatic defaults.

<a id="m05-1"></a>

#### M05.1

**Partially implemented · P0** — Store agreement, drawing, revision, source page, issuer and effective dates. Make an approved version immutable and link later revisions.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/vendor-agreements` · backend/Agreements.cs:46 · VendorAgreementController<br>`GET /api/v1/vendor-agreements/{agreementId}/versions` · backend/Agreements.cs:91 · VendorAgreementController<br>`POST /api/v1/intelligence/contracts/{id}/documents` · backend/Contracts.cs:123 · ContractIntelligenceController |
| Current rule, evidence and gap | Agreement versions and contract bytes exist in distinct models. No proven drawing-to-clause publication lock. |
| Test evidence | Earlier HTTP · concurrency, finance, intelligence, payments. No complete rule acceptance. |
| Required change | Link immutable approved terms, drawings and source revisions. |
| Acceptance | New drawing creates a successor. Attempting to edit the old effective agreement fails and its page stays readable. |

<a id="m05-2"></a>

#### M05.2

**Broken · P0** — Classify input before extraction. An irrelevant, blank or unsupported file must yield no active requirement and a clear reason for review.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/intelligence/contracts/{id}/documents` · backend/Contracts.cs:123 · ContractIntelligenceController |
| Current rule, evidence and gap | api/intelligence.py:31-45 decodes bytes. contract_document_extractor.py:167 returned two unrelated candidates in the earlier audit and this phase. Active publication was not observed. |
| Test evidence | Fresh FastAPI agenda probe returned 200 and two false candidates. Whitespace gave 400. ai-service/tests/test_intelligence.py:25-28 covers a positive document. Earlier HTTP · intelligence. No complete rule acceptance. |
| Required change | Classify before extraction and abstain on unrelated content. |
| Acceptance | Agenda, blank and unsupported input yield zero usable clauses and a review reason. A relevant document produces candidates only. |

<a id="m05-3"></a>

#### M05.3

**Partially implemented · P0** — Show each proposed value with its source passage, page, unit and uncertainty. Missing terms stay unknown until an authorised reviewer resolves them.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/intelligence/contracts/{id}/documents` · backend/Contracts.cs:123 · ContractIntelligenceController<br>`GET /api/v1/intelligence/contracts/{id}/requirements` · backend/Contracts.cs:182 · ContractIntelligenceController |
| Current rule, evidence and gap | Contracts.cs:151-160 reads a preview and maps proposed values with defaults. Page-level provenance is incomplete. |
| Test evidence | Earlier HTTP · intelligence. No complete rule acceptance. |
| Required change | Attach page, passage, unit and uncertainty to proposed values. |
| Acceptance | Reviewer can open each source passage. Missing tolerance remains unknown and blocks publication until resolved. |

<a id="m05-4"></a>

#### M05.4

**Partially implemented · P0** — Require named confirmation before publishing terms. A change must identify affected checklists, work orders, approvals and unissued payments.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `PATCH /api/v1/intelligence/requirements/{id}/approve` · backend/Contracts.cs:196 · ContractIntelligenceController<br>`PATCH /api/v1/intelligence/requirements/{id}/reject` · backend/Contracts.cs:196 · ContractIntelligenceController |
| Current rule, evidence and gap | Named approval and rejection exist without dependent impact traversal. |
| Test evidence | Earlier HTTP · intelligence. No complete rule acceptance. |
| Required change | Freeze impacted decisions and require named reconfirmation. |
| Acceptance | Change a published limit. Show affected checklists, orders, signatures and unsent instructions before activation. |

## M06 · Work orders, BOQ and quality plan

BRD p. 9 · Authorised engineer · T06 / U02 · BR-06

- **Actors and boundary** — Contract officer issues. Engineer approves the plan. Assigned vendor accepts or seeks clarification.
- **Existing Angular context** — /work-allocation · WorkAllocationPage, /work-allocation/:id · WorkAssignmentDetailPage, /my-work · VendorWorkPage, /milestones · MilestonesPage.
- **Current models and outgoing links** — work_assignments → projects,users,vendors,work_zones · milestone_work_assignments → project_milestones,work_assignments · project_milestones → projects,users,vendor_agreements,vendors · quality_inspection_templates (root) · quality_inspection_criteria → quality_inspection_templates.
- **Business implementation** — `backend/Agreements.cs` · `backend/Assignments.cs` · `backend/Milestones.cs` · `backend/Quality.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js`
- **Target dependency** — M03, M05, M07. **AI** — None required.
- **Required control** — Require a positive BOQ, witness role and rule for each mandatory test before issue.

<a id="m06-1"></a>

#### M06.1

**Partially implemented · P0** — Issue orders with responsible vendor, package, segment, agreed scope, dates, pricing basis, accepting officer and current agreement reference.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments` · backend/Assignments.cs:144 · WorkAssignmentController<br>`POST /api/v1/vendor-agreements` · backend/Agreements.cs:46 · VendorAgreementController |
| Current rule, evidence and gap | Assignment verifies active vendor, zone, dates and linkage. No issued legal order with pricing and acceptance mandate. |
| Test evidence | Earlier HTTP · concurrency, coverage, finance, payments. No complete rule acceptance. |
| Required change | Bind order to award, agreement, officer and segment. |
| Acceptance | A replaced agreement or mismatched winning vendor blocks issue. Correct issue identifies the exact segment and revision. |

<a id="m06-2"></a>

#### M06.2

**Missing · P0** — Define each Bill of Quantities (BOQ) line by unit, permitted quantity, rate, measurement method and authorised tolerances.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Milestone value is a lump amount. No priced BOQ line model found. |
| Test evidence | No matching end-to-end test identified |
| Required change | Define controlled units, measurement method and tolerance. |
| Acceptance | Reject missing unit or negative tolerance. A valid rate and authorised quantity remain fixed on the signed revision. |

<a id="m06-3"></a>

#### M06.3

**Partially implemented · P0** — Define stages, mandatory photos, critical checks, tests, evidence before concealment, signers, release dependencies and payment milestones.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/quality/templates` · backend/Quality.cs:96 · QualityInspectionController<br>`POST /api/v1/milestones` · backend/Milestones.cs:174 · ProjectMilestoneController<br>`POST /api/v1/milestones/{milestoneId}/assignments` · backend/Milestones.cs:222 · ProjectMilestoneController |
| Current rule, evidence and gap | Templates, criteria and milestone links coexist without stage-specific witness and concealment gates. |
| Test evidence | Earlier HTTP · concurrency, finance, payments, quality. No complete rule acceptance. |
| Required change | Publish a stage plan with named witnesses and mandatory tests. |
| Acceptance | A density-dependent plan without test definition cannot activate. Missing open-trench view prevents concealment. |

<a id="m06-4"></a>

#### M06.4

**Partially implemented · P0** — Block mobilisation if a required rule is missing. Record vendor acceptance or a reasoned request for clarification against the issued revision.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `PATCH /api/v1/work-assignments/{id}/status` · backend/Assignments.cs:253 · WorkAssignmentController |
| Current rule, evidence and gap | Assignment accepts or rejects work. The vendor start branch checks ACCEPTED without validating a complete issued plan. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Require revision-specific acceptance or clarification. |
| Acceptance | Clarification pauses mobilisation. A newer order invalidates previous acceptance and requires an explicit reply. |

## M07 · GIS work areas and geofences

BRD p. 10 · Spatial planner · T07 / U03 · BR-07

- **Actors and boundary** — Planner proposes. Named road and utility authorities approve their boundaries.
- **Existing Angular context** — /work-zones · WorkZonesPage, /work-allocation · WorkAllocationPage.
- **Current models and outgoing links** — work_zones → projects,users · projects → users.
- **Business implementation** — `backend/Assignments.cs` · `backend/Zones.cs` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkZonesPage.js`
- **Target dependency** — M03. **AI** — None required.
- **Required control** — Use valid nonempty approved geometry. End chainage must exceed start. Never infer boundaries from PIN.

<a id="m07-1"></a>

#### M07.1

**Partially implemented · P0** — Maintain the authoritative polygon or buffered route, road side, start and end distances, boundary version, PINs and authority responsible.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-zones` · backend/Zones.cs:84 · WorkZoneController<br>`PUT /api/v1/work-zones/{id}` · backend/Zones.cs:105 · WorkZoneController |
| Current rule, evidence and gap | Zone geometry and coordinates exist. Evidence.cs:35-45 uses centre distance. No authoritative chainage version. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Model mapped limits and responsible authority. |
| Acceptance | Reject inverted chainage or invalid shape. An approved 0–80 m segment records side, PIN and map version. |

<a id="m07-2"></a>

#### M07.2

**Missing · P0** — Distinguish draft geometry from approved limits. Record any exclusion area, shared junction or access route that makes parallel work incompatible.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Zone status is not joint map approval. No exclusions or shared junction registry found. |
| Test evidence | No matching end-to-end test identified |
| Required change | Approve conflict features separately from map drafts. |
| Acceptance | Pending geometry grants no occupancy. A shared junction links two differently numbered PIN zones. |

<a id="m07-3"></a>

#### M07.3

**Partially implemented · P0** — Support whole-zone exclusivity or separately approved segment mode. A whole-PIN lock requires an explicit approved geographic boundary.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-zones` · backend/Zones.cs:84 · WorkZoneController<br>`POST /api/v1/work-assignments` · backend/Assignments.cs:144 · WorkAssignmentController |
| Current rule, evidence and gap | IsExclusiveLockEnabled controls one zone. No approved segment policy or explicit postal area geometry. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Separate zone, segment and geographic postal policies. |
| Acceptance | Two independent segments may proceed under approved segment mode. A bare PIN never locks the area. |

<a id="m07-4"></a>

#### M07.4

**Missing · P0** — On any change, recalculate overlaps, affected permissions and planned handovers. Keep each past decision tied to its own map version.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `PUT /api/v1/work-zones/{id}` · backend/Zones.cs:105 · WorkZoneController |
| Current rule, evidence and gap | Zone updates have no identified impact graph or previous-map binding. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Re-evaluate dependent reservations and handovers on revision. |
| Acceptance | Move the boundary across a slot. New starts wait for revalidation and earlier decisions show the old polygon. |

## M08 · Spatial locks and conflict resolution

BRD p. 10 · Project manager · T08 / U03 · BR-08

- **Actors and boundary** — Planner requests a slot. Manager authorises resolution. Loser sees minimum conflict data.
- **Existing Angular context** — /work-zones · WorkZonesPage, /work-allocation · WorkAllocationPage, /work-allocation/:id · WorkAssignmentDetailPage.
- **Current models and outgoing links** — work_zones → projects,users · work_assignments → projects,users,vendors,work_zones.
- **Business implementation** — `backend/Assignments.cs` · `backend/Dependencies.cs` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` · `frontend/src/pages/WorkZonesPage.js`
- **Target dependency** — M06, M07. **AI** — None required.
- **Required control** — Re-evaluate under one transaction across all intersecting slots. Reject empty or reversed windows.

<a id="m08-1"></a>

#### M08.1

**Partially implemented · P0** — Check intersecting space, active time and incompatible activity rules. One accountable vendor holds each exclusive area and window.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/validate` · backend/Dependencies.cs:190 · WorkDependencyController<br>`POST /api/v1/work-assignments` · backend/Assignments.cs:144 · WorkAssignmentController |
| Current rule, evidence and gap | Dependencies.cs:42-79 checks same project and zone with dates or exclusivity. Intersections across IDs are missed. |
| Test evidence | portfolio-test.mjs:38 checks duplicate activity in one zone, not cross-PIN intersections. Earlier HTTP · coverage, portfolio. No complete rule acceptance. |
| Required change | Evaluate intersecting shapes, times and incompatible activities. |
| Acceptance | Two orders sharing a junction across PINs conflict for overlapping time. Independent streets do not. |

<a id="m08-2"></a>

#### M08.2

**Partially implemented · P0** — Process competing requests atomically. A losing request must receive the conflicting area, reason, permitted details and next feasible option.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments` · backend/Assignments.cs:144 · WorkAssignmentController |
| Current rule, evidence and gap | Assignments.cs:149 takes an update lock on one zone. No spatial contention key, safe retry or next-slot guarantee. |
| Test evidence | The four concurrent requests in concurrency-test.mjs:56 concern payment authorisation, not a spatial booking race. Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Serialize competing spatial bookings and return safe alternatives. |
| Acceptance | Submit simultaneous conflicting requests. Exactly one wins. Retry returns the same ID and the loser gets a redacted conflict and next option. |

<a id="m08-3"></a>

#### M08.3

**Backend only · P0** — Resolve a conflict through rescheduling, approved splitting or documented reassignment. Recheck every affected reservation before committing.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `PUT /api/v1/work-assignments/{id}` · backend/Assignments.cs:232 · WorkAssignmentController<br>`POST /api/v1/work-assignments/{id}/cancel` · backend/Assignments.cs:334 · WorkAssignmentController |
| Current rule, evidence and gap | Update checks terminal state and dates at Assignments.cs:237-250. No re-evaluation there or active edit caller. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Revalidate reschedules, approved splits and transfers atomically. |
| Acceptance | Move a booking into another active slot. Reject the whole change and preserve both original times. |

<a id="m08-4"></a>

#### M08.4

**Partially implemented · P0** — Maintain a hold when a reservation overruns with unfinished work. Calendar expiry alone cannot release occupancy or approve a successor.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments` · backend/Assignments.cs:144 · WorkAssignmentController<br>`POST /api/v1/work-assignments/{id}/release` · backend/Assignments.cs:351 · WorkAssignmentController |
| Current rule, evidence and gap | Active exclusive assignments block others. Other checks depend on planned dates. No overrun decision workflow. |
| Test evidence | Earlier HTTP · concurrency, coverage, payments. No complete rule acceptance. |
| Required change | Hold unfinished occupancy beyond the planned end. |
| Acceptance | After planned expiry an unfinished crew retains the hold. Only recorded clearance permits release. |

## M09 · Permissions and site access

BRD p. 11 · Permit coordinator · T09 / U03 · BR-09

- **Actors and boundary** — Permit coordinator records. Issuer or delegated verifier confirms. Site lead records response.
- **Existing Angular context** — No matching Angular destination.
- **Current models and outgoing links** — No supporting domain relationship found.
- **Business implementation** — No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs.
- **Target dependency** — M06, M07. **AI** — None required.
- **Required control** — Match issuer, scope, local working hours and activity. End must exceed start.

<a id="m09-1"></a>

#### M09.1

**Missing · P0** — Record each required authorisation by issuer, type, reference, map extent, validity, working hours, conditions and supporting document.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Worker site access is attendance. No issuer-specific permit register. |
| Test evidence | No matching end-to-end test identified |
| Required change | Capture permit conditions, document and validity windows. |
| Acceptance | A permit without an issuer or scope cannot activate. Attach the signed source to the current extent. |

<a id="m09-2"></a>

#### M09.2

**Missing · P0** — Check that the permission covers the correct vendor or delegated scope, place, time and activity before allowing a start.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No permit validation in assignment start. |
| Test evidence | No matching end-to-end test identified |
| Required change | Match vendor, task, location, hours and authority at start. |
| Acceptance | Renew A1 only. Reject A2 and any start outside working hours even with the same contractor. |

<a id="m09-3"></a>

#### M09.3

**Missing · P0** — When permission expires or is withdrawn, deny new starts, alert the site lead about ongoing work and record the authorised response.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No permit expiry worker or active-site response record. |
| Test evidence | No matching end-to-end test identified |
| Required change | Block future starts and escalate withdrawal to site lead. |
| Acceptance | Withdraw a permit mid-shift. Next start fails and the current team sees one response task. |

<a id="m09-4"></a>

#### M09.4

**Missing · P0** — Route emergency access to the designated authority. Log reason, temporary scope and end time. Emergency response must not wait for the app.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No emergency decision log or temporary geography. |
| Test evidence | No matching end-to-end test identified |
| Required change | Record authority-led emergency intervention and re-entry checks. |
| Acceptance | Log urgent access after external response. Preserve previous booking and require reassessment before normal work resumes. |

## M10 · Sequencing and work dispatch

BRD p. 11 · Planning lead · T10 / U03 · BR-10

- **Actors and boundary** — Planning lead approves edges. Assigned supervisor requests a start. All start paths use one server decision.
- **Existing Angular context** — /work-allocation · WorkAllocationPage, /work-allocation/:id · WorkAssignmentDetailPage, /work-dependencies · WorkDependenciesPage, /my-work · VendorWorkPage.
- **Current models and outgoing links** — work_type_dependencies → projects · work_assignments → projects,users,vendors,work_zones · work_zones → projects,users.
- **Business implementation** — `backend/Assignments.cs` · `backend/Dependencies.cs` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAllocationPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` · `frontend/src/pages/WorkDependenciesPage.js`
- **Target dependency** — M08, M09. **AI** — None required.
- **Required control** — Reject duplicate edges, cycles and invalid chronology. Recheck all gates at actual dispatch.

<a id="m10-1"></a>

#### M10.1

**Partially implemented · P0** — Build an activity sequence per segment. Reject cycles, missing predecessors and incompatible dates. Support multiple mandatory predecessors.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-dependencies` · backend/Dependencies.cs:147 · WorkDependencyController<br>`POST /api/v1/work-assignments/validate` · backend/Dependencies.cs:190 · WorkDependencyController |
| Current rule, evidence and gap | Dependencies.cs:27-55 traverses prerequisites and :164 rejects self-edges. No general cycle rejection or segment dates. |
| Test evidence | Earlier HTTP · coverage, portfolio. No complete rule acceptance. |
| Required change | Validate a segment-specific acyclic graph on every edit. |
| Acceptance | Reject A→B→C→A, a missing predecessor and reversed dates. Two mandatory predecessors must both clear. |

<a id="m10-2"></a>

#### M10.2

**Broken · P0** — Check the current order, vendor, permission, occupancy, prior sign-offs and receiver acknowledgement again when start is requested.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `PATCH /api/v1/work-assignments/{id}/status` · backend/Assignments.cs:253 · WorkAssignmentController |
| Current rule, evidence and gap | Assignments.cs:291-320 permits start on accepted status or manager update. Creation checks are not repeated here. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Use one atomic start guard across all status entry points. |
| Acceptance | A direct start during rework or after permit expiry fails. A signed, accepted and permitted segment alone starts. |

<a id="m10-3"></a>

#### M10.3

**Partially implemented · P0** — When blocked, return the reason, responsible party and next action. Preserve planned dates separately from actual starts and pauses.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/validate` · backend/Dependencies.cs:190 · WorkDependencyController<br>`PATCH /api/v1/work-assignments/{id}/status` · backend/Assignments.cs:253 · WorkAssignmentController |
| Current rule, evidence and gap | Blocked DTO carries reason and action. Actual start and planned dates exist without dated pauses or accountable queue. |
| Test evidence | Earlier HTTP · coverage, portfolio. No complete rule acceptance. |
| Required change | Persist each blocked decision, owner and next step. |
| Acceptance | A denied start shows a responsible party and remedy. A later pause changes no original plan date. |

<a id="m10-4"></a>

#### M10.4

**Missing · P0** — Replan delays by affected segment. If a prior decision is revoked, freeze unstarted successors and alert active teams for an authorised site decision.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No downstream revocation or segment-specific replanning operation. |
| Test evidence | No matching end-to-end test identified |
| Required change | Freeze affected successors and alert operating crews. |
| Acceptance | Withdraw a prior signature. Unstarted A2 blocks immediately while active A1 receives a recorded site review if impacted. |

## M11 · Shift planning and daily progress

BRD p. 12 · Site supervisor · T11 / U04 · BR-11

- **Actors and boundary** — Foreperson logs work. Supervisor confirms. Discrepancy owner corrects a new version.
- **Existing Angular context** — /my-work · VendorWorkPage, /work-allocation/:id · WorkAssignmentDetailPage, /my-corrective-actions · VendorCorrectiveActionsPage.
- **Current models and outgoing links** — work_assignments → projects,users,vendors,work_zones · corrective_actions → quality_assessment_findings,quality_assessments,users,vendors,work_assignments · worker_site_access → projects,users,work_zones,workers.
- **Business implementation** — `backend/Assignments.cs` · `backend/CorrectiveActions.cs` · `frontend/src/pages/VendorCorrectiveActionsPage.js` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js`
- **Target dependency** — M10. **AI** — None required.
- **Required control** — Pause and resume must alternate. No negative idle time. Preserve daily revision ancestry.

<a id="m11-1"></a>

#### M11.1

**Partially implemented · P0** — Present the assigned site, open work, dependencies, current drawings, due inspections and pending corrections on the crew’s shift screen.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/vendors/me/work-assignments` · backend/Assignments.cs:123 · WorkAssignmentController<br>`GET /api/v1/vendors/me/corrective-actions` · backend/CorrectiveActions.cs:35 · CorrectiveActionController |
| Current rule, evidence and gap | Personal assignments and corrective actions load separately. No complete shift packet. |
| Test evidence | Earlier HTTP · dashboard, reviews. No complete rule acceptance. |
| Required change | Combine current drawings, dependencies, inspections and actions. |
| Acceptance | An assigned crew sees the latest drawing and due checks on a phone. Unrelated orders remain hidden. |

<a id="m11-2"></a>

#### M11.2

**Missing · P0** — Log completed quantities, unit, crew, plant, batches, weather, obstructions, downtime and prior shift handover against the exact activity.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No activity-level daily output and weather record. |
| Test evidence | No matching end-to-end test identified |
| Required change | Record quantity, resources, downtime and previous shift. |
| Acceptance | Save an interrupted report with batch, plant, idle time and prior shift. Show the same values after reload. |

<a id="m11-3"></a>

#### M11.3

**Missing · P0** — Allow pause and resume with dated reasons. Keep reported quantities distinct from measured and certified values.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Assignment status has start and submission dates. No pause and resume event ledger. |
| Test evidence | No matching end-to-end test identified |
| Required change | Time-stamp interruptions separately from measured quantities. |
| Acceptance | Pause and resume once. Reported quantity changes neither the Measurement Book nor the certified quantity. |

<a id="m11-4"></a>

#### M11.4

**Missing · P0** — Require a supervisor to confirm daily progress. Route discrepancies to the responsible party and preserve subsequent corrections.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No supervisor confirmation or discrepancy routing on daily logs. |
| Test evidence | No matching end-to-end test identified |
| Required change | Require a supervisor disposition for each daily revision. |
| Acceptance | Supervisor returns a quantity mismatch. Author corrects it and the original remains visible before confirmation. |

## M12 · Geofenced photographic proof

BRD p. 12 · Field lead · T12 / U04 · BR-12

- **Actors and boundary** — Assigned crew captures. Site lead reviews uncertain fixes. Only scoped reviewers may retrieve originals.
- **Existing Angular context** — /work-allocation/:id · WorkAssignmentDetailPage, /evidence · EvidencePage.
- **Current models and outgoing links** — work_evidence → projects,users,vendors,work_assignments,work_evidence,work_zones · work_assignments → projects,users,vendors,work_zones · work_zones → projects,users.
- **Business implementation** — `backend/Evidence.cs` · `frontend/src/components/evidence/EvidenceUploadPanel.js` · `frontend/src/pages/EvidencePage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js` · `frontend/src/utils/imageAuthenticity.js`
- **Target dependency** — M10, M11. **AI** — Capture admissibility before optional image screening.
- **Required control** — Latitude must be within ±90 and longitude within ±180. Accuracy and age must meet the approved site policy.

<a id="m12-1"></a>

#### M12.1

**Partially implemented · P0** — Guide live capture of prescribed overview, detail and reference views. Label imported images as supplementary unless separately accepted.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/{assignmentId}/evidence` · backend/Evidence.cs:290 · EvidenceController |
| Current rule, evidence and gap | Image uploads exist. No enforced guided live sequence or supplementary classification. |
| Test evidence | Earlier HTTP · coverage, evidence. No complete rule acceptance. |
| Required change | Guide required views and restrict imported photos. |
| Acceptance | A gallery photo cannot clear a mandatory live view without a recorded exception. Show the next missing view. |

<a id="m12-2"></a>

#### M12.2

**Partially implemented · P0** — Request high-accuracy GPS. Store coordinates, fix age, uncertainty, camera orientation and available gyroscope readings for each image.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/{assignmentId}/evidence` · backend/Evidence.cs:290 · EvidenceController |
| Current rule, evidence and gap | EvidencePage.js:120-144 requests high accuracy. Orientation UI includes fallback values at 663-667. Complete per-file sensor records were not demonstrated. |
| Test evidence | EvidenceUploadPanel.js:153 offers manual GPS entry. No physical device provenance test. Earlier HTTP · coverage, evidence. No complete rule acceptance. |
| Required change | Capture measured sensor values and explicit unavailable states. |
| Acceptance | Disable motion access. Preserve unavailable status rather than sample numbers. Store fix age and uncertainty per photo. |

<a id="m12-3"></a>

#### M12.3

**Partially implemented · P0** — Bind task, actor, device time, server challenge, available device attestation and original image digest. Record server receipt separately.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/{assignmentId}/evidence` · backend/Evidence.cs:290 · EvidenceController<br>`GET /api/v1/evidence/{evidenceId}/integrity` · backend/Evidence.cs:402 · EvidenceController |
| Current rule, evidence and gap | Evidence links assignment, actor and hash. No single-use server challenge and complete device attestation binding. |
| Test evidence | Earlier HTTP · coverage, evidence. No complete rule acceptance. |
| Required change | Issue capture challenges and sign a manifest. |
| Acceptance | Replay a challenge on different bytes. Reject the mismatch. Preserve capture time separately from server receipt. |

<a id="m12-4"></a>

#### M12.4

**Partially implemented · P0** — Withhold automatic acceptance for stale, outside, boundary-uncertain or unsupported capture. Request recapture or a documented site review.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/{assignmentId}/evidence` · backend/Evidence.cs:290 · EvidenceController<br>`POST /api/v1/evidence/{evidenceId}/review` · backend/Evidence.cs:420 · EvidenceController |
| Current rule, evidence and gap | Evidence.cs:35-45 flags low accuracy above 50 m and radius failures. Uncertain boundary treatment is incomplete. |
| Test evidence | Earlier HTTP · coverage, evidence. No complete rule acceptance. |
| Required change | Hold stale, unsupported and boundary-ambiguous captures. |
| Acceptance | An uncertainty circle crossing the edge cannot auto-pass. Show a recapture or documented review path. |

## M13 · Offline queue and evidence register

BRD p. 13 · Evidence custodian · T13 / U04 · BR-13

- **Actors and boundary** — Crew owns draft. Evidence custodian resolves duplicates. Scoped reviewer reads versions.
- **Existing Angular context** — /work-allocation/:id · WorkAssignmentDetailPage, /evidence · EvidencePage.
- **Current models and outgoing links** — work_evidence → projects,users,vendors,work_assignments,work_evidence,work_zones · human_inspection_reviews → quality_assessments,users,work_assignments.
- **Business implementation** — `backend/Evidence.cs` · `backend/Quality.cs` · `frontend/src/pages/EvidencePage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js`
- **Target dependency** — M12. **AI** — Digest and similarity indicators only.
- **Required control** — Require a unique client ID, trusted digest and increasing sequence. Enforce one current revision.

<a id="m13-1"></a>

#### M13.1

**Missing · P0** — Store encrypted offline drafts against a previously issued task. Preserve capture sequence and upload state through loss of connectivity.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No durable encrypted task queue in the reachable browser import graph. |
| Test evidence | No matching end-to-end test identified |
| Required change | Encrypt issued-task drafts and preserve upload sequence. |
| Acceptance | Restart offline for 24 hours. Draft order survives and final start, approval and payout remain disabled. |

<a id="m13-2"></a>

#### M13.2

**Partially implemented · P0** — Assign a stable submission ID. On sync, recheck permissions, clock consistency and task status. Repeated uploads must have a single effect.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/{assignmentId}/evidence` · backend/Evidence.cs:290 · EvidenceController |
| Current rule, evidence and gap | Upload validates assignment and duplicate indicators but no stable offline replay contract was found. |
| Test evidence | Earlier HTTP · coverage, evidence. No complete rule acceptance. |
| Required change | Revalidate scope, task, time and submission ID on sync. |
| Acceptance | Replay one upload twice. Return one receipt. Revoked or changed task produces a review hold and no new acceptance. |

<a id="m13-3"></a>

#### M13.3

**Partially implemented · P0** — Preserve original bytes, digest, evidence manifest, review history and all replacements. Limit original downloads to authorised users.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/evidence/{evidenceId}/file` · backend/Evidence.cs:387 · EvidenceController<br>`GET /api/v1/evidence/{evidenceId}/integrity` · backend/Evidence.cs:402 · EvidenceController<br>`POST /api/v1/evidence/{evidenceId}/review` · backend/Evidence.cs:420 · EvidenceController |
| Current rule, evidence and gap | SQL stores originals and previews. Integrity endpoint exists. No complete replacement chain or party mandate proof. |
| Test evidence | Fresh QA SQL checks confirmed 10 hashes and 10 previews. Original and replacement retrieval across scopes remains unproved. Earlier HTTP · evidence, persistence-after, persistence-before. No complete rule acceptance. |
| Required change | Retain all evidence versions with restricted original access. |
| Acceptance | Download authorised old and new originals. Each digest matches. A different vendor cannot retrieve either. |

<a id="m13-4"></a>

#### M13.4

**Partially implemented · P0** — Flag duplicate or similar images for review. A superseding revision invalidates pending approvals on earlier evidence. Never delete the previous decision.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/{assignmentId}/evidence` · backend/Evidence.cs:290 · EvidenceController<br>`GET /api/v1/quality/assessments/{assessmentId}/revisions` · backend/Quality.cs:109 · QualityInspectionController |
| Current rule, evidence and gap | Evidence.cs:166-184 flags exact, similar and stale captures. Assessment predecessors alone do not invalidate pending signatures. |
| Test evidence | quality-test.mjs:14-17 checks assessment versions, not approval invalidation. Earlier HTTP · coverage, evidence, quality. No complete rule acceptance. |
| Required change | Link supersession to pending decision invalidation. |
| Acceptance | Replace an image after review begins. Flag similarity and reject approval of the prior packet without deleting its history. |

## M14 · Computer vision quality audit

BRD p. 13 · Quality lead · T14 / U05 · BR-14

- **Actors and boundary** — Machine identity scores only. Inspector reviews flags. Independent engineer signs technical decisions.
- **Existing Angular context** — /quality-inspection · QualityInspectionPage, /human-review/:reviewId · InspectionWorkspacePage, /evidence · EvidencePage.
- **Current models and outgoing links** — ai_inferences → projects,users,work_assignments,work_evidence · ai_detections → ai_inferences · ai_image_quality → ai_inferences · quality_assessments → quality_assessments,quality_inspection_templates,users,work_assignments · quality_assessment_findings → quality_assessments,quality_inspection_criteria,work_evidence.
- **Business implementation** — `ai-service/app/services/detection_service.py` · `ai-service/app/services/inference_pipeline.py` · `backend/Milestones.cs` · `backend/Quality.cs` · `backend/Reviews.cs` · `backend/Vision.cs` · `frontend/src/pages/EvidencePage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/QualityInspectionPage.js`
- **Target dependency** — M05, M06, M13. **AI** — OpenCV inference and rule comparison.
- **Required control** — Raw score is decimal 0–100 and confidence is separate. Null means indeterminate. No premature rounding.

<a id="m14-1"></a>

#### M14.1

**Partially implemented · P0** — Run AI screening on every completion packet. Store input revision, model version, criterion results, uncertainty, score and actionable findings.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/evidence/{evidenceId}/analyze` · backend/Vision.cs:94 · AiProcessingController<br>`POST /api/v1/work-assignments/{assignmentId}/quality-assessments` · backend/Quality.cs:113 · QualityInspectionController |
| Current rule, evidence and gap | Manual evidence analysis persists detections and quality. No compulsory whole-packet job on completion. |
| Test evidence | Earlier HTTP · concurrency, evidence, payments, quality, reviews. No complete rule acceptance. |
| Required change | Enqueue an immutable packet screening on every submission. |
| Acceptance | One job exists for each effective revision with model, rubric, findings and uncertainty. Retry creates no duplicate pass. |

<a id="m14-2"></a>

#### M14.2

**Partially implemented · P0** — Assess image usability, segment relevant work, detect visible items and compare observable features with the approved checklist.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/evidence/{evidenceId}/analyze` · backend/Vision.cs:94 · AiProcessingController<br>`GET /api/v1/quality/templates` · backend/Quality.cs:96 · QualityInspectionController |
| Current rule, evidence and gap | OpenCV assesses usability and regions. Checklist comparison is template-driven and lacks validated scene coverage. |
| Test evidence | Fresh pytest image fixtures only. Quality.cs:162 treats an absent matching detection as pass in its detection branch. Distinguish zero hits from unsupported screening. Earlier HTTP · evidence, quality. No complete rule acceptance. |
| Required change | Link observable criteria to validated detections and required views. |
| Acceptance | A missing barrier appears as a specific finding. Unsupported classes and unusable images never score as present. |

<a id="m14-3"></a>

#### M14.3

**Partially implemented · P0** — Use dimensional estimates only for validated capture methods. Missing mandatory views, unsupported tasks or model failures prevent automatic OK.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/{assignmentId}/quality-assessments` · backend/Quality.cs:113 · QualityInspectionController<br>`POST /api/v1/human-reviews/{reviewId}/decisions` · backend/Reviews.cs:229 · HumanReviewController |
| Current rule, evidence and gap | Reviews.cs:220-226 blocks some unresolved findings. Depth rendering is illustrative. No validated method registry. |
| Test evidence | Earlier HTTP · concurrency, payments, quality, reviews. No complete rule acceptance. |
| Required change | Require approved scale and fail closed on absent model or evidence. |
| Acceptance | An unscaled image gives no certified dimension. Missing views and unavailable model withhold OK and show different reasons. |

<a id="m14-4"></a>

#### M14.4

**Broken · P0** — Apply the unrounded 85% threshold. A qualifying score advances only if the independent evidence, tests, critical checks and sign-offs also pass.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/{assignmentId}/quality-assessments` · backend/Quality.cs:113 · QualityInspectionController<br>`POST /api/v1/human-reviews/{reviewId}/decisions` · backend/Reviews.cs:229 · HumanReviewController<br>`GET /api/v1/milestones/{milestoneId}/eligibility` · backend/Milestones.cs:238 · ProjectMilestoneController |
| Current rule, evidence and gap | Quality.cs:126 computes completeness from distinct evidence divided by three. Milestones.cs:55 and Reviews.cs:255-263 do not enforce the required unrounded visual gate. |
| Test evidence | Earlier HTTP · concurrency, finance, payments, quality, reviews. No complete rule acceptance. |
| Required change | Separate rubric score, evidence flags, tests and independent signature. |
| Acceptance | 84.99 goes to review. 85.00 advances only with other gates met. 92 plus failed density test causes rework, never OK. |

## M15 · Inspection, laboratory results and defects

BRD p. 14 · Authorised engineer · T15 / U05 · BR-15

- **Actors and boundary** — Lab signs its own tests. Inspector records findings. Independent engineer decides. Alternate hears appeal.
- **Existing Angular context** — /quality-inspection · QualityInspectionPage, /human-review · HumanReviewQueuePage, /human-review/:reviewId · InspectionWorkspacePage, /corrective-actions · CorrectiveActionsPage, /my-corrective-actions · VendorCorrectiveActionsPage.
- **Current models and outgoing links** — physical_measurements → quality_assessment_findings,quality_assessments,users · human_inspection_reviews → quality_assessments,users,work_assignments · human_inspection_decisions → human_inspection_decisions,human_inspection_reviews,quality_assessments,users,work_assignments · corrective_actions → quality_assessment_findings,quality_assessments,users,vendors,work_assignments · inspection_escalations → human_inspection_reviews,quality_assessments,users.
- **Business implementation** — `backend/CorrectiveActions.cs` · `backend/DefectService.cs` · `backend/Defects.cs` · `backend/IntelligenceOrchestration.cs` · `backend/Measurements.cs` · `backend/Quality.cs` · `backend/Reviews.cs` · `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/HumanReviewQueuePage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/QualityInspectionPage.js` · `frontend/src/pages/VendorCorrectiveActionsPage.js`
- **Target dependency** — M14. **AI** — Read-only model results for appeal and reinspection.
- **Required control** — Require a matching sample and laboratory signature for each prescribed test. A return needs owner, reason and due time.

<a id="m15-1"></a>

#### M15.1

**Partially implemented · P0** — Bind sample, batch, location, layer, measurement, test method, allowable range, signed result and issuing laboratory to the inspected stage.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/quality/assessments/{assessmentId}/measurements` · backend/Measurements.cs:77 · PhysicalMeasurementController<br>`POST /api/v1/quality/measurements/{measurementId}/verify` · backend/Measurements.cs:92 · PhysicalMeasurementController |
| Current rule, evidence and gap | Measurements.cs records method, value, unit and limits. No signed lab, lot and stage chain. |
| Test evidence | Earlier HTTP · concurrency, payments, reviews. No complete rule acceptance. |
| Required change | Bind samples and lab signatures to the exact inspected layer. |
| Acceptance | A passing result from another batch cannot clear this stage. Corrected signed report retains its predecessor. |

<a id="m15-2"></a>

#### M15.2

**Partially implemented · P0** — Require a dated inspection decision on the current evidence. Return incomplete records with a precise reason, action, owner and due date.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/human-reviews/{reviewId}/decisions` · backend/Reviews.cs:229 · HumanReviewController<br>`POST /api/v1/human-reviews/{reviewId}/assign` · backend/Reviews.cs:192 · HumanReviewController |
| Current rule, evidence and gap | Review decisions record reason and time. Current packet binding and complete return routing are open. |
| Test evidence | Earlier HTTP · concurrency, payments, reviews. No complete rule acceptance. |
| Required change | Require current revision and an owned, dated return action. |
| Acceptance | A missing view returns to its author with due date. A signature against a superseded packet fails. |

<a id="m15-3"></a>

#### M15.3

**Partially implemented · P0** — Open a defect for noncompliance. Require correction, a new evidence revision and any specified retest. Preserve the original failure.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/quality/assessments/{assessmentId}/corrective-actions` · backend/CorrectiveActions.cs:41 · CorrectiveActionController<br>`POST /api/v1/corrective-actions/{actionId}/submit` · backend/CorrectiveActions.cs:78 · CorrectiveActionController<br>`POST /api/v1/corrective-actions/{actionId}/verify` · backend/CorrectiveActions.cs:96 · CorrectiveActionController<br>`POST /api/v1/intelligence/defects` · backend/Defects.cs:47 · DefectIntelligenceController |
| Current rule, evidence and gap | Corrective actions support resubmission. IntelligenceOrchestration.cs has no observed caller creating defects from failures. |
| Test evidence | Earlier HTTP · intelligence, reviews. No complete rule acceptance. |
| Required change | Open a linked nonconformance, correction and retest cycle. |
| Acceptance | Fail A2 density, submit revised evidence and pass the retest. Preserve both results and the initial defect. |

<a id="m15-4"></a>

#### M15.4

**Partially implemented · P0** — Provide an independent appeal path. A dispute may trigger reassessment but must never silently edit the AI score or alter a signed result.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/human-reviews/{reviewId}/escalate` · backend/Reviews.cs:296 · HumanReviewController<br>`POST /api/v1/quality/assessments/{assessmentId}/reassess` · backend/Quality.cs:111 · QualityInspectionController |
| Current rule, evidence and gap | Escalation and reassessment exist without a proven independent appeal disposition. |
| Test evidence | reviews-test.mjs:19 checks escalation creation. Independent resolution not proven. Earlier HTTP · quality, reviews. No complete rule acceptance. |
| Required change | Assign an independent appeal and create a new assessment. |
| Acceptance | The original signer cannot decide the appeal. New assessment links to the immutable earlier score and lab report. |

## M16 · Segment verification and handover

BRD p. 14 · Receiving authority · T16 / U06 · BR-16

- **Actors and boundary** — Independent engineer verifies. Receiving contractor accepts extent or objects. Planner dispatches separately.
- **Existing Angular context** — /work-allocation/:id · WorkAssignmentDetailPage, /my-work · VendorWorkPage, /human-review/:reviewId · InspectionWorkspacePage, /milestones · MilestonesPage.
- **Current models and outgoing links** — work_assignments → projects,users,vendors,work_zones · milestone_verifications → project_milestones,users · human_inspection_decisions → human_inspection_decisions,human_inspection_reviews,quality_assessments,users,work_assignments.
- **Business implementation** — `backend/Assignments.cs` · `backend/Milestones.cs` · `backend/Reviews.cs` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/VendorWorkPage.js` · `frontend/src/pages/WorkAssignmentDetailPage.js`
- **Target dependency** — M15. **AI** — Only consume validated revision and signed outcome.
- **Required control** — Check matching current verification, receiver, actual clearance and policy. Objecting requires location and reason.

<a id="m16-1"></a>

#### M16.1

**Broken · P0** — Create one VERIFIED event for the current milestone when every required condition passes. Run handover and eligibility checks independently.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/human-reviews/{reviewId}/decisions` · backend/Reviews.cs:229 · HumanReviewController<br>`POST /api/v1/milestones/{milestoneId}/evaluate-eligibility` · backend/Milestones.cs:238 · ProjectMilestoneController |
| Current rule, evidence and gap | Reviews.cs:255-263 sets COMPLETED and RELEASED during approval. No separate once-only segment verification. |
| Test evidence | reviews-test.mjs:51 asserts RELEASED after approval. Change this legacy expectation when introducing receiver acceptance. Earlier HTTP · concurrency, finance, payments, reviews. No complete rule acceptance. |
| Required change | Emit one verification and initiate separate eligibility and handover checks. |
| Acceptance | Retry approval. One verification event exists, with no successor start or credit posted by the decision. |

<a id="m16-2"></a>

#### M16.2

**Missing · P0** — Share only the approved extent, stage, conditions, inspection reference and outstanding risks with the receiving party.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No receiver-facing packet with bounded sharing. |
| Test evidence | No matching end-to-end test identified |
| Required change | Project a minimal handover record to the named receiver. |
| Acceptance | Receiver sees approved extent, stage, risk, conditions and inspection reference without other contract prices or raw files. |

<a id="m16-3"></a>

#### M16.3

**Missing · P0** — Require acceptance or a location-specific objection. An objection creates a joint review. Silence or elapsed time cannot grant access.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Vendor acceptance of own assignment cannot acknowledge a different contractor’s extent. |
| Test evidence | No matching end-to-end test identified |
| Required change | Collect acceptance or joint review of a location-specific objection. |
| Acceptance | A2 objection creates one joint case. Silence leaves A1 waiting indefinitely until an authorised response. |

<a id="m16-4"></a>

#### M16.4

**Broken · P0** — Release only the authorised segment when predecessor occupancy ends and the new order and permissions are valid. Notify both teams of any reversal.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/work-assignments/{id}/release` · backend/Assignments.cs:351 · WorkAssignmentController<br>`POST /api/v1/human-reviews/{reviewId}/decisions` · backend/Reviews.cs:229 · HumanReviewController |
| Current rule, evidence and gap | Assignment-level release lacks a receiver and separate segment checks. Whole and partial cases are conflated. |
| Test evidence | Earlier HTTP · concurrency, payments, reviews. No complete rule acceptance. |
| Required change | Make discharge conditional on policy, access and current incoming order. |
| Acceptance | Segment mode opens accepted A1 alone. Whole-zone mode holds both. A reversal notifies both teams. |

## M17 · Procurement, stores and materials

BRD p. 15 · Stores lead · T17 / U09 · BR-17

- **Actors and boundary** — Buyer approves order. Storekeeper receives. Independent quality officer releases quarantine. Accounts match invoice.
- **Existing Angular context** — No matching Angular destination.
- **Current models and outgoing links** — No supporting domain relationship found.
- **Business implementation** — No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs.
- **Target dependency** — M02, M06. **AI** — None required.
- **Required control** — Accepted plus rejected equals delivered. Quarantine blocks issue. No issue beyond stock.

<a id="m17-1"></a>

#### M17.1

**Missing · P1** — Record requisition, supplier comparison, approved purchase order, units, agreed price, promised delivery and buyer.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No supplier selection, requisition or purchase order ledger. |
| Test evidence | No matching end-to-end test identified |
| Required change | Approve buyer-specific supply order with delivery terms. |
| Acceptance | An unapproved quote cannot create a purchase commitment. Approved order preserves comparison, units, price and date. |

<a id="m17-2"></a>

#### M17.2

**Missing · P1** — Capture delivery note, accepted and rejected quantities, batch, certificates, inspection status, returns and replacements.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No batch-aware goods receipt model. |
| Test evidence | No matching end-to-end test identified |
| Required change | Separate short delivery, rejects, replacements and certificates. |
| Acceptance | Receive 96 of 100 and reject 4. Exactly 92 are accepted and 8 remain open. |

<a id="m17-3"></a>

#### M17.3

**Missing · P1** — Track material received, issued to a segment, transferred, wasted or returned. Prevent use of a quarantined batch pending authorised release.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No inventory movements or batch release checks. |
| Test evidence | No matching end-to-end test identified |
| Required change | Record segment stock movements and quarantine. |
| Acceptance | A quarantined batch cannot be issued. After release, transfers, waste and returns reconcile to accepted balance. |

<a id="m17-4"></a>

#### M17.4

**Missing · P1** — Match the purchase order, accepted receipt and invoice. Hold excess or disputed quantities and link any credit note to the original invoice.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No supply invoice matching against accepted quantities. |
| Test evidence | No matching end-to-end test identified |
| Required change | Enforce three-way match and referenced credit notes. |
| Acceptance | Hold eight units on a 100-unit invoice against 92 accepted units. Link replacement or credit exactly once. |

## M18 · Workforce, plant and subcontract costs

BRD p. 15 · Contractor operations lead · T18 / U09 · BR-18

- **Actors and boundary** — Agency sends time. Supervisor validates output. Buyer approves undisputed items. Crew cannot view pricing.
- **Existing Angular context** — /workertrust · WorkerTrustDashboardPage.
- **Current models and outgoing links** — workers → users · worker_project_assignments → projects,users,vendors,work_zones,workers · worker_site_access → projects,users,work_zones,workers · worker_incidents → projects,users,work_zones,workers.
- **Business implementation** — `backend/Workers.cs` · `frontend/src/pages/workertrust/WorkerTrustDashboardPage.js`
- **Target dependency** — M02, M06, M11. **AI** — None required.
- **Required control** — End meter cannot precede start. Split approved, idle and contested hours. Require one worker or plant reference.

<a id="m18-1"></a>

#### M18.1

**Partially implemented · P1** — Record assigned crew, agency, shift, attendance, approved output and labour disputes while limiting individual details to authorised staff.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/workertrust/workers` · backend/Workers.cs:226 · WorkerTrustController<br>`POST /api/v1/workertrust/site-access/check-in` · backend/Workers.cs:470 · WorkerTrustController<br>`GET /api/v1/workertrust/site-access/attendance` · backend/Workers.cs:558 · WorkerTrustController |
| Current rule, evidence and gap | Workers.cs tracks assignment, site entry and attendance. No agency shift cost, output approval or labour dispute flow. |
| Test evidence | Earlier HTTP · worker. No complete rule acceptance. |
| Required change | Associate attendance with agency output and authorised reviewers. |
| Acceptance | Check in a worker, dispute a shift and approve only eligible output. Unassigned staff cannot see individual details. |

<a id="m18-2"></a>

#### M18.2

**Missing · P1** — Reserve equipment with hire basis, location, operator, meter readings, fuel responsibility, downtime and agreed standby terms.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No plant reservation or meter-based hire agreement. |
| Test evidence | No matching end-to-end test identified |
| Required change | Register equipment hire, operator and standby terms. |
| Acceptance | Reject overlapping hire and decreasing meter readings. Capture operator, location, idle hours and fuel responsibility. |

<a id="m18-3"></a>

#### M18.3

**Missing · P1** — Match approved hours or output to the correct agency order. Keep unapproved idle time and disputed shifts outside undisputed payables.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Attendance is not an approved cost input for an agency order. |
| Test evidence | No matching end-to-end test identified |
| Required change | Match approved hours and split standby disputes. |
| Acceptance | Approve six worked hours and hold two idle hours. Agency payables include only the six approved hours. |

<a id="m18-4"></a>

#### M18.4

**Missing · P1** — Maintain committed, incurred, invoiced and paid costs by package. Do not count the purchase commitment and its invoice as two costs.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No package cost journal linking commitments to invoices. |
| Test evidence | No matching end-to-end test identified |
| Required change | Record non-duplicating cost movements by lifecycle stage. |
| Acceptance | Convert an existing commitment to an equal invoice. Total incurred cost does not double and paid balance remains separate. |

## M19 · Measurement Book and certification

BRD p. 16 · Measuring engineer · T19 / U07 · BR-19

- **Actors and boundary** — Measuring engineer records. Contractor acknowledges. Separate checker verifies. Delegated engineer certifies.
- **Existing Angular context** — /quality-inspection · QualityInspectionPage, /human-review/:reviewId · InspectionWorkspacePage, /milestones · MilestonesPage.
- **Current models and outgoing links** — physical_measurements → quality_assessment_findings,quality_assessments,users · project_milestones → projects,users,vendor_agreements,vendors · milestone_work_assignments → project_milestones,work_assignments.
- **Business implementation** — `backend/Measurements.cs` · `backend/Milestones.cs` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/QualityInspectionPage.js`
- **Target dependency** — M06, M16. **AI** — None required.
- **Required control** — Require matching units, a controlled formula and non-overlapping current scope. Independent check where specified.

<a id="m19-1"></a>

#### M19.1

**Missing · P0** — Capture order, BOQ line, measured limits, dated dimensions, formula, unit, drawing, measured quantity and signatory in the Measurement Book.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/quality/assessments/{assessmentId}/measurements` · backend/Measurements.cs:77 · PhysicalMeasurementController |
| Current rule, evidence and gap | Physical QA readings have no BOQ detail, formula or signed Measurement Book entry. |
| Test evidence | Earlier HTTP · concurrency, payments, reviews. No complete rule acceptance. |
| Required change | Create signed dimensions linked to BOQ, drawing and accepted limits. |
| Acceptance | Recompute area from recorded dimensions and unit. Missing drawing or signer prevents certification. |

<a id="m19-2"></a>

#### M19.2

**Missing · P0** — Support contractor acknowledgement or objection and a separate check measurement when the inspection plan requires it.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No contractor acknowledgement and independent check measurement workflow. |
| Test evidence | No matching end-to-end test identified |
| Required change | Route contested quantities for separate measurement. |
| Acceptance | Contractor claims 420 m², checker supports 400 m². Keep 20 m² contested and certify at most 400 m². |

<a id="m19-3"></a>

#### M19.3

**Missing · P0** — Reference accepted milestones and prevent overlapping extents, invalid units or excess quantities without an approved variation.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/milestones/{milestoneId}/eligibility` · backend/Milestones.cs:238 · ProjectMilestoneController |
| Current rule, evidence and gap | Milestone eligibility has no spatial measurement interval or BOQ unit constraint. |
| Test evidence | Earlier HTTP · concurrency, finance, payments. No complete rule acceptance. |
| Required change | Check intervals, units, verification and variation authority. |
| Acceptance | Reject overlapping lengths, incompatible units and one excess metre unless a valid variation covers it. |

<a id="m19-4"></a>

#### M19.4

**Missing · P0** — Issue a versioned measurement certificate. Preserve signed history through linked corrections and export for the authority’s accepted process.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No immutable measurement certificate or linked correction export. |
| Test evidence | No matching end-to-end test identified |
| Required change | Version signed certificates and supporting exports. |
| Acceptance | Correct one line. Both signed versions remain accessible and only the current certificate can support a new bill. |

## M20 · Running bills and vendor invoices

BRD p. 16 · Commercial lead · T20 / U07 · BR-20

- **Actors and boundary** — Vendor accounts submits. Billing engineer returns a line. Independent certifier approves the revision.
- **Existing Angular context** — /milestones · MilestonesPage.
- **Current models and outgoing links** — vendor_payment_requests → project_milestones,projects,users,vendor_agreements,vendors · payment_request_documents → users,vendor_payment_requests · invoice_verifications → users,vendor_payment_requests · vendor_agreements → projects,users,vendors.
- **Business implementation** — `backend/Agreements.cs` · `backend/Finance.cs` · `backend/PaymentRequests.cs` · `finance-browser-test.mjs` · `frontend/src/pages/MilestonesPage.js`
- **Target dependency** — M19. **AI** — None required.
- **Required control** — Derive prior quantity server-side. Reject stale certificate, conflicting invoice family or unapproved rate.

<a id="m20-1"></a>

#### M20.1

**Backend only · P0** — Create draft, submitted, returned, revised, certified and rejected records in the user interface. Preserve issuer, payer, evidence and invoice references.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/payment-requests/milestone/{milestoneId}` · backend/PaymentRequests.cs:157 · VendorPaymentRequestController<br>`POST /api/v1/finance/payment-requests/{requestId}/decisions` · backend/Finance.cs:26 · FinanceReviewController<br>`POST /api/v1/payment-requests/{requestId}/clarification` · backend/PaymentRequests.cs:196 · VendorPaymentRequestController |
| Current rule, evidence and gap | Claim and decision endpoints exist. MilestonesPage.js starts late in the process. No complete invoice editor. |
| Test evidence | payments-test.mjs:39-49 drives status, invoice verification and review via API. finance-browser-test.mjs:4-8 prepares these actions before entering Angular. Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Build Angular claim preparation, return, correction and certification. |
| Acceptance | Submit without an order reference, receive a return, correct it and certify on screen. Retain issuer, payer and both versions. |

<a id="m20-2"></a>

#### M20.2

**Missing · P0** — Compute current quantities from accepted cumulative quantities less prior certificates. Use approved milestone or time pricing where applicable.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/payment-requests/milestone/{milestoneId}` · backend/PaymentRequests.cs:157 · VendorPaymentRequestController |
| Current rule, evidence and gap | PaymentRequests.cs:146-151 caps money against balance, without cumulative measured deductions. |
| Test evidence | Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Subtract all earlier certified quantities irrespective of cash received. |
| Acceptance | After 80 m certified and only partly paid, 120 m cumulative gives 40 m new. Negative delta goes to correction. |

<a id="m20-3"></a>

#### M20.3

**Missing · P0** — Apply contract-specific rates, deductions, taxes, advance recoveries and retention with traceable rounding and line-level explanations.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/vendor-agreements` · backend/Agreements.cs:46 · VendorAgreementController |
| Current rule, evidence and gap | Agreement and milestone amounts are not a line-level tax, retention and recovery engine. |
| Test evidence | Earlier HTTP · concurrency, finance, payments. No complete rule acceptance. |
| Required change | Version calculation basis and explain rounded line components. |
| Acceptance | At INR 2,000 per metre and 5% retention on 40 m, show 80,000 gross, 4,000 retained and 76,000 net. |

<a id="m20-4"></a>

#### M20.4

**Backend only · P0** — Route a returned claim to the submitter. Preserve the reason, corrected revision and outstanding dispute. Detect duplicate invoices per supplier and buyer.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/payment-requests/{requestId}/clarification` · backend/PaymentRequests.cs:196 · VendorPaymentRequestController<br>`POST /api/v1/payment-requests/milestone/{milestoneId}` · backend/PaymentRequests.cs:157 · VendorPaymentRequestController<br>`POST /api/v1/finance/payment-requests/{requestId}/decisions` · backend/Finance.cs:26 · FinanceReviewController |
| Current rule, evidence and gap | Clarification API and vendor/project invoice uniqueness exist at PaymentRequests.cs:154. Buyer-level lineage and UI remain open. |
| Test evidence | Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Keep returned line revisions and enforce invoice uniqueness across the buyer pair. |
| Acceptance | Resubmission stays in the original family. A second active copy for the same supplier and buyer fails. |

## M21 · Approval and payment eligibility

BRD p. 17 · Finance approver · T21 / U07 · BR-21

- **Actors and boundary** — Preparer assembles instruction. Separate mandated approver checks delegated limit. Submitter cannot approve.
- **Existing Angular context** — /milestones · MilestonesPage.
- **Current models and outgoing links** — milestone_verifications → project_milestones,users · vendor_payment_requests → project_milestones,projects,users,vendor_agreements,vendors · financial_approval_decisions → financial_approval_decisions,users,vendor_payment_requests · payment_authorizations → project_milestones,projects,users,vendor_payment_requests,vendors.
- **Business implementation** — `backend/Finance.cs` · `backend/Milestones.cs` · `frontend/src/pages/MilestonesPage.js`
- **Target dependency** — M20. **AI** — Read verification only. No AI money decision.
- **Required control** — Check positive unallocated funds, approved mandate, separation of duties and exact payee version.

<a id="m21-1"></a>

#### M21.1

**Partially implemented · P0** — Build an eligibility record from the current verified milestone, certified bill, payable amount, balance, due date, fund source and beneficiary.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/milestones/{milestoneId}/eligibility` · backend/Milestones.cs:238 · ProjectMilestoneController<br>`POST /api/v1/milestones/{milestoneId}/evaluate-eligibility` · backend/Milestones.cs:238 · ProjectMilestoneController<br>`POST /api/v1/finance/payment-requests/{requestId}/authorize` · backend/Finance.cs:64 · FinanceReviewController |
| Current rule, evidence and gap | Milestones.cs checks assignments, payments, physical tests and corrections. No combined funded, due and beneficiary snapshot. |
| Test evidence | Earlier HTTP · concurrency, finance, payments. No complete rule acceptance. |
| Required change | Recompute eligibility for the exact current bill and payee. |
| Acceptance | A verified but unfunded bill stays certified and unpaid. Funding and a current mandate enable only its open amount. |

<a id="m21-2"></a>

#### M21.2

**Partially implemented · P0** — Require separate preparation and authorisation within delegated limits. Invalidate an approval after any material payee, certificate or amount change.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/finance/payment-requests/{requestId}/decisions` · backend/Finance.cs:26 · FinanceReviewController<br>`POST /api/v1/finance/payment-requests/{requestId}/authorize` · backend/Finance.cs:64 · FinanceReviewController |
| Current rule, evidence and gap | Finance.cs:73 blocks the original requester. No independent finance preparer and delegated monetary mandate across changed revisions. |
| Test evidence | Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Sign with an independent approver and invalidate material changes. |
| Acceptance | Same person in two roles cannot approve. Payee change after approval requires a fresh decision before dispatch. |

<a id="m21-3"></a>

#### M21.3

**Partially implemented · P0** — Hold any disputed, unfunded, reversed, superseded or non-positive amount. Route each hold to a named owner with the reason and next action.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/milestones/{milestoneId}/eligibility` · backend/Milestones.cs:238 · ProjectMilestoneController<br>`POST /api/v1/finance/payment-requests/{requestId}/authorize` · backend/Finance.cs:64 · FinanceReviewController |
| Current rule, evidence and gap | Positive amount and milestone blocks exist without an owned financial hold record for every cause. |
| Test evidence | Earlier HTTP · concurrency, finance, payments. No complete rule acceptance. |
| Required change | Create scoped holds with explicit resolution owners. |
| Acceptance | Disputed, unfunded, reversed, stale and zero amounts each produce a reason, owner and next action without dispatch. |

<a id="m21-4"></a>

#### M21.4

**Partially implemented · P0** — Generate a unique authorisation for each approved instalment. Repeated requests return the original record and must never increase the amount.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/finance/payment-requests/{requestId}/authorize` · backend/Finance.cs:64 · FinanceReviewController |
| Current rule, evidence and gap | Finance.cs:68 locks a supplied key then returns the prior record. No immutable instalment fingerprint match proven. |
| Test evidence | concurrency-test.mjs:56 issues four calls with one key. It does not establish protection across distinct keys for the same instalment. Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Bind retries to scope, amount, beneficiary and instalment identity. |
| Acceptance | Two concurrent approvals for one instalment yield one authorisation. Changed payload with reused key conflicts. |

## M22 · Settlement and escrow integration

BRD p. 17 · Treasury lead · T22 / U08 · BR-22

- **Actors and boundary** — Treasury operator runs sandbox. Only a separately approved partner identity could process a live mandate.
- **Existing Angular context** — /milestones · MilestonesPage.
- **Current models and outgoing links** — payment_authorizations → project_milestones,projects,users,vendor_payment_requests,vendors · financial_transactions → payment_authorizations.
- **Business implementation** — `backend/Finance.cs` · `frontend/src/pages/MilestonesPage.js` · `payments-test.mjs`
- **Target dependency** — M21. **AI** — None required.
- **Required control** — Reject mode crossover, altered instruction fingerprint and duplicate effects. Pilot allows sandbox only.

<a id="m22-1"></a>

#### M22.1

**Implemented but unverified · P0** — Separate simulated and live routes. The pilot must produce a labelled simulated outcome without access to a live payment instruction.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/finance/payment-requests/{requestId}/authorize` · backend/Finance.cs:64 · FinanceReviewController<br>`POST /api/v1/payments/{paymentId}/simulate-settlement` · backend/Finance.cs:172 · PaymentAuthorizationController |
| Current rule, evidence and gap | Finance.cs:172-189 labels simulation and earlier Angular reload passed. No live adapter identified. Isolation and downstream labels need fresh proof. |
| Test evidence | finance-browser-test.mjs checks simulation flags and reload. No current isolation proof. Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Verify the sandbox is isolated across UI, routes, ledger and reports. |
| Acceptance | With no partner credentials, settle once in sandbox. Every view says simulated and no live instruction exists. |

<a id="m22-2"></a>

#### M22.2

**Blocked · P3** — Under an approved live mandate, use a signed rule or smart contract to request one capped release from the designated bank or escrow partner.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No supplied approval for a live mandate or evidence of a capped release integration. Business authority explicitly pending. |
| Test evidence | No matching end-to-end test identified |
| Required change | Keep any future live adapter disabled pending separate approval. |
| Acceptance | Without a mandate or above its cap, dispatch remains impossible. Only an authorised future conformance environment may test the adapter. |

<a id="m22-3"></a>

#### M22.3

**Mock or simulated · P0** — Bind the instruction to payer, beneficiary, contract, certificate revision, currency, amount and instalment. Recheck holds before dispatch.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/finance/payment-requests/{requestId}/authorize` · backend/Finance.cs:64 · FinanceReviewController<br>`POST /api/v1/payments/{paymentId}/simulate-settlement` · backend/Finance.cs:172 · PaymentAuthorizationController |
| Current rule, evidence and gap | Simulated authorisation stores vendor, milestone, currency and amount. No independent instruction with a certificate revision and final hold check. |
| Test evidence | Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Bind a sandbox instruction to all financial versions before sending. |
| Acceptance | Place a hold after authorisation. No simulated dispatch occurs. Changing the beneficiary invalidates the old instruction. |

<a id="m22-4"></a>

#### M22.4

**Missing · P0** — Treat unknown outcomes as pending. Query the same reference, verify partner responses and suspend automated sends on unresolved inconsistencies.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/payments/{paymentId}/simulate-settlement` · backend/Finance.cs:172 · PaymentAuthorizationController |
| Current rule, evidence and gap | Immediate simulated finalisation has no pending partner status, reference enquiry or mismatch breaker. |
| Test evidence | Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Add pending, enquiry, verified callback and suspension states to the sandbox. |
| Acceptance | Drop the response. Keep the amount reserved, query the original reference, accept one confirmed result and quarantine inconsistent repeats. |

## M23 · Reconciliation, retention and ledgers

BRD p. 18 · Accounts lead · T23 / U08 · BR-23

- **Actors and boundary** — Accounts allocates credits by payer. Second officer approves reversal or retention release.
- **Existing Angular context** — /milestones · MilestonesPage, /reports · ReportsPage.
- **Current models and outgoing links** — financial_transactions → payment_authorizations · payment_authorizations → project_milestones,projects,users,vendor_payment_requests,vendors · vendor_payment_requests → project_milestones,projects,users,vendor_agreements,vendors.
- **Business implementation** — `backend/Finance.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/ReportsPage.js`
- **Target dependency** — M22. **AI** — None required.
- **Required control** — Allocate in the same currency and payer account. Reversals cannot exceed the remaining original credit.

<a id="m23-1"></a>

#### M23.1

**Missing · P0** — Maintain distinct ledgers for owner-to-prime, prime-to-specialist and buyer-to-supplier obligations. Allocate receipts to named invoices.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Vendor payment history has no separate buyer-pair subledgers or receipt allocations. |
| Test evidence | No matching end-to-end test identified |
| Required change | Partition obligations by payer, payee, contract and currency. |
| Acceptance | Pay the prime. The specialist account at INR 84,000 less 50,000 still shows INR 34,000 due. |

<a id="m23-2"></a>

#### M23.2

**Mock or simulated · P0** — Record partial, full, failed and reversed payment outcomes. A reversal posts a linked correction, retaining the originally confirmed transaction.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/payments/{paymentId}/simulate-settlement` · backend/Finance.cs:172 · PaymentAuthorizationController<br>`GET /api/v1/payments/milestone/{milestoneId}` · backend/Finance.cs:164 · PaymentAuthorizationController |
| Current rule, evidence and gap | Finance.cs:185 updates paid or partially paid on simulation. No reversible receipt journal. |
| Test evidence | Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Append linked failed, partial, full and reversal entries. |
| Acceptance | Reverse one confirmed partial credit. Reopen exactly that amount and keep the original credit and unrelated invoices intact. |

<a id="m23-3"></a>

#### M23.3

**Missing · P0** — Track each retention amount, release event, defect condition and expiry separately from current receivables. Prevent a repeated release.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No individually releasable retention lots tied to defect duties. |
| Test evidence | No matching end-to-end test identified |
| Required change | Track separate retention liabilities and once-only releases. |
| Acceptance | After two bills are paid, INR 12,000 retention remains. Before expiry or during defect hold refuse release. Retry cannot pay twice. |

<a id="m23-4"></a>

#### M23.4

**Partially implemented · P0** — Show due dates, ageing, unmatched references and disputes per payer and currency. Reconcile partner and internal totals before close.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/finance/dashboard/summary` · backend/Finance.cs:96 · FinanceReviewController<br>`GET /api/v1/payments` · backend/Finance.cs:160 · PaymentAuthorizationController |
| Current rule, evidence and gap | Finance dashboard lists amounts. No reconciled ageing by payer, exception reference and currency. |
| Test evidence | Earlier HTTP · concurrency, payments. No complete rule acceptance. |
| Required change | Produce scoped ageing and close reconciliation. |
| Acceptance | One unmatched reference prevents close. Separate currencies and disputes, then reconcile to zero unexplained difference. |

## M24 · Changes, delays and claim decisions

BRD p. 18 · Contract manager · T24 / U10 · BR-24

- **Actors and boundary** — Contract officer binds approved scope. Engineer reviews quantities. Time and cost owners decide separately.
- **Existing Angular context** — /human-review/:reviewId · InspectionWorkspacePage, /corrective-actions · CorrectiveActionsPage, /milestones · MilestonesPage.
- **Current models and outgoing links** — inspection_escalations → human_inspection_reviews,quality_assessments,users · corrective_actions → quality_assessment_findings,quality_assessments,users,vendors,work_assignments · vendor_payment_requests → project_milestones,projects,users,vendor_agreements,vendors.
- **Business implementation** — `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/InspectionWorkspacePage.js` · `frontend/src/pages/MilestonesPage.js`
- **Target dependency** — M06, M10. **AI** — None required.
- **Required control** — Require written authority for changed scope. Separate time from money. No duplicate variation quantity.

<a id="m24-1"></a>

#### M24.1

**Missing · P1** — Record a change request with affected area, scope, quotation, dates, reason, supporting instruction and estimated programme impact.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No scope-change quote and impact record. |
| Test evidence | No matching end-to-end test identified |
| Required change | Record a revision-specific change and instruction. |
| Acceptance | A proposed 12 m detour shows INR 24,000 estimated impact at the sample rate and no payable increase. |

<a id="m24-2"></a>

#### M24.2

**Missing · P0** — Require written approval before altered pricing or scope becomes billable. Recheck permits, drawings, allocation and dependency impacts.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Milestone caps do not establish a signed variation or permit recheck. |
| Test evidence | No matching end-to-end test identified |
| Required change | Hold altered work until written authority and full revalidation. |
| Acceptance | Reject the old quote, approve a different revision and permit only its new quantity after all dependency checks. |

<a id="m24-3"></a>

#### M24.3

**Missing · P1** — Document lost access, weather, standby, mitigation and party positions. Route time extension and cost entitlement as separate decisions.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No separate extension and compensation decisions. |
| Test evidence | No matching end-to-end test identified |
| Required change | Capture delay evidence and separate schedule and price adjudication. |
| Acceptance | Approve a weather extension and deny cost. Dates change only after replanning and billable value stays fixed. |

<a id="m24-4"></a>

#### M24.4

**Missing · P1** — Track notices, review dates, appeals, credits and settlement references. Isolate contested amounts where the agreement permits partial certification.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Quality escalation does not create a commercial claim ledger. |
| Test evidence | No matching end-to-end test identified |
| Required change | Separate notices, contested balances, appeal dates and settlements. |
| Acceptance | Under permitted partial certification isolate the contested line. Otherwise hold the entire claim and retain appeal history. |

## M25 · Completion and defect liability

BRD p. 19 · Asset owner · T25 / U11 · BR-25

- **Actors and boundary** — Engineer signs final inspection. Asset owner accepts custody. Maintenance officer investigates later defects.
- **Existing Angular context** — /projects/:id · ProjectDetailPage, /intelligence · IntelligenceSuitePage, /milestones · MilestonesPage.
- **Current models and outgoing links** — projects → users · infrastructure_defects → projects,users,vendors,work_assignments,work_evidence,work_zones · defect_history_events → infrastructure_defects,users.
- **Business implementation** — `backend/Defects.cs` · `backend/Portfolio.cs` · `frontend/src/pages/MilestonesPage.js` · `frontend/src/pages/ProjectDetailPage.js` · `frontend/src/pages/intelligence/IntelligenceSuitePage.js`
- **Target dependency** — M16, M23, M24. **AI** — Optional similarity hints. Owner decides.
- **Required control** — Require named owner, permit closure and duties. Liability cannot end before takeover.

<a id="m25-1"></a>

#### M25.1

**Missing · P1** — Require final inspection, approved as-built map, outstanding item list, test records, permit closure and the named maintenance owner.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `PATCH /api/v1/projects/{id}/status` · backend/Portfolio.cs:201 · ProjectController |
| Current rule, evidence and gap | Project status alone lacks a final asset readiness checklist. |
| Test evidence | Earlier HTTP · coverage. No complete rule acceptance. |
| Required change | Enforce complete as-built, inspection, permit and custody evidence. |
| Acceptance | Omit permit closure or a maintenance owner. No taking-over record may issue until corrected. |

<a id="m25-2"></a>

#### M25.2

**Missing · P1** — Issue a completion and taking-over record with effective date, remaining duties, warranties, retention conditions and defect liability period.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No effective transfer of maintenance duties or warranty calendar. |
| Test evidence | No matching end-to-end test identified |
| Required change | Issue a dated taking-over certificate and liability schedule. |
| Acceptance | Retrieve owner, duties, warranty and defect liability dates after completion. No retention releases solely on transfer. |

<a id="m25-3"></a>

#### M25.3

**Partially implemented · P1** — Register later defects against the asset and segment. Assign an investigation, correction deadline, new evidence and approved reinspection.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/intelligence/defects` · backend/Defects.cs:47 · DefectIntelligenceController<br>`PATCH /api/v1/intelligence/defects/{id}/status` · backend/Defects.cs:59 · DefectIntelligenceController |
| Current rule, evidence and gap | Defects and history exist by project. Later asset ownership, warranty deadline and retest routing are absent. |
| Test evidence | Earlier HTTP · intelligence. No complete rule acceptance. |
| Required change | Link post-payment defects to assets and responsibility periods. |
| Acceptance | A later excavation triggers investigation before assignment. Require new evidence and reinspection while prior receipt remains intact. |

<a id="m25-4"></a>

#### M25.4

**Missing · P1** — Close the final account only when balances and unresolved claims have an approved disposition. Preserve warranties and record retention duties.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No final account gate tied to open claims and retention duties. |
| Test evidence | No matching end-to-end test identified |
| Required change | Check signed dispositions and keep continuing obligations. |
| Acceptance | One unresolved claim blocks close unless formally disposed. Warranties and legal holds remain queryable afterwards. |

## M26 · Public progress and complaints

BRD p. 19 · Public service lead · T26 / U11 · BR-26

- **Actors and boundary** — Publication officer approves summaries. Resident tracks own reference. Help desk and asset owner investigate.
- **Existing Angular context** — No matching Angular destination.
- **Current models and outgoing links** — No supporting domain relationship found.
- **Business implementation** — No current feature files. Integrate at frontend/src/routes.ts, backend/Program.cs and backend/InfraDb.cs.
- **Target dependency** — M25. **AI** — None required.
- **Required control** — Allowlist public fields. Require location and description for intake. Verify private tracking proof.

<a id="m26-1"></a>

#### M26.1

**Missing · P1** — Publish only approved summaries of location, work category, planned dates, progress, disruption and accountable public contact.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | Protected dashboards do not provide an approved public projection. |
| Test evidence | No matching end-to-end test identified |
| Required change | Publish whitelisted progress fields through an isolated read model. |
| Acceptance | An anonymous visitor sees approved location, dates, contact and disruption only. Draft edits remain private. |

<a id="m26-2"></a>

#### M26.2

**Missing · P1** — Issue a complaint reference for a mapped location, description and optional photo. Allow tracking without exposing the reporter to other users.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No mapped public case intake or private tracking interface. |
| Test evidence | No matching end-to-end test identified |
| Required change | Create a complaint with opaque private tracking proof. |
| Acceptance | A mapped complaint works without a photo. A different reader with only the public reference cannot see the reporter. |

<a id="m26-3"></a>

#### M26.3

**Missing · P1** — Route by affected segment and owner. Check later excavation and maintenance records before attributing responsibility.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No complaint routing or later-work ownership lookup. |
| Test evidence | No matching end-to-end test identified |
| Required change | Route to current responsible authority and review intervening works. |
| Acceptance | A trench concern shows a later utility cut to the case officer before any vendor attribution. |

<a id="m26-4"></a>

#### M26.4

**Missing · P1** — Record acknowledgement, action, resolution and reopening. Keep raw photographs, financial details and personal identifiers out of public summaries.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | No matching ASP.NET business action identified |
| Current rule, evidence and gap | No acknowledgement, reopening or complaint redaction lifecycle. |
| Test evidence | No matching end-to-end test identified |
| Required change | Keep private and publishable case histories separate. |
| Acceptance | Resolve and reopen once. The public response excludes raw media, personal identifiers and financial details. |

## M27 · Notifications, analytics and reporting

BRD p. 20 · Project controls lead · T27 / U12 · BR-27

- **Actors and boundary** — Responsible officer acts. Alternate receives overdue work. Analyst reads permitted metrics. Auditor exports scoped summaries.
- **Existing Angular context** — /overview · OverviewPage, /human-review · HumanReviewQueuePage, /corrective-actions · CorrectiveActionsPage, /analytics · AnalyticsPage, /analytics/projects · ProjectAnalyticsPage, /reports · ReportsPage.
- **Current models and outgoing links** — project_risk_alerts → project_risk_assessments,projects,users,vendors,work_assignments,work_zones · worker_notifications → users · analytics_report_jobs → users.
- **Business implementation** — `backend/Analytics.cs` · `backend/CorrectiveActions.cs` · `backend/Dashboard.cs` · `backend/Finance.cs` · `backend/Reports.cs` · `backend/Reviews.cs` · `backend/Risk.cs` · `frontend/src/pages/AnalyticsPage.js` · `frontend/src/pages/CorrectiveActionsPage.js` · `frontend/src/pages/HumanReviewQueuePage.js` · `frontend/src/pages/OverviewPage.js` · `frontend/src/pages/ProjectAnalyticsPage.js` · `frontend/src/pages/ReportsPage.js`
- **Target dependency** — M01, M03. **AI** — None required.
- **Required control** — Deduplicate by source event, recipient and level. Scope calculations before aggregation.

<a id="m27-1"></a>

#### M27.1

**Partially implemented · P0** — Provide role-specific queues for blocked work, review requests, expiring permits, rework, disputed bills and unreconciled payments.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/human-reviews` · backend/Reviews.cs:73 · HumanReviewController<br>`GET /api/v1/corrective-actions` · backend/CorrectiveActions.cs:17 · CorrectiveActionController<br>`GET /api/v1/finance/review-queue` · backend/Finance.cs:8 · FinanceReviewController<br>`GET /api/v1/intelligence/risk/alerts` · backend/Risk.cs:55 · PredictiveRiskController |
| Current rule, evidence and gap | Separate review, rework, finance and risk lists exist without permit and reconciliation queues. |
| Test evidence | Earlier HTTP · concurrency, intelligence, payments, persistence-before, reviews. No complete rule acceptance. |
| Required change | Consolidate scoped tasks and source links for each accountable role. |
| Acceptance | Each overdue permit, disputed bill and unmatched receipt appears exactly once for its owner, never to another party. |

<a id="m27-2"></a>

#### M27.2

**Partially implemented · P0** — Send deduplicated alerts with reference, reason, owner, due time and next action. Escalate missed reviews under agreed service windows.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/intelligence/risk/alerts` · backend/Risk.cs:55 · PredictiveRiskController<br>`PATCH /api/v1/intelligence/risk/alerts/{id}/status` · backend/Risk.cs:59 · PredictiveRiskController |
| Current rule, evidence and gap | Risk alert state and worker notifications exist. No general delivery or timed escalation worker identified. |
| Test evidence | Earlier HTTP · intelligence. No complete rule acceptance. |
| Required change | Deliver one task per event and escalate to alternate then owner. |
| Acceptance | Replay the event. At one window notify alternate and at two notify owner. No duplicate task or automatic approval. |

<a id="m27-3"></a>

#### M27.3

**Partially implemented · P0** — Filter by PIN, owner, vendor, stage, period and currency. Show data freshness, metric definition and permitted drill-down to the source.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/analytics/dashboard/summary` · backend/Analytics.cs:57 · OperationalAnalyticsController<br>`GET /api/v1/dashboard/summary` · backend/Dashboard.cs:64 · DashboardController |
| Current rule, evidence and gap | Dashboards and filters exist without universal freshness, definition, currency and row-level drill-down. |
| Test evidence | Earlier HTTP · analytics, dashboard. No complete rule acceptance. |
| Required change | Scope metric definitions, filter dimensions and drill-down queries. |
| Acceptance | Combine PIN, period, vendor, stage and currency. Displayed sum equals permitted detail and shows last refresh. |

<a id="m27-4"></a>

#### M27.4

**Partially implemented · P1** — Export a redacted handover log, quality history, outstanding bill register and project summary. Apply the same access rules as the live view.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `POST /api/v1/reports/export` · backend/Reports.cs:88 · ReportExportController<br>`GET /api/v1/reports/jobs/{reportId}/download` · backend/Reports.cs:86 · ReportExportController |
| Current rule, evidence and gap | SQL CSV jobs support owner downloads. No complete redacted handover, quality and open-bill set. |
| Test evidence | Earlier HTTP · analytics. No complete rule acceptance. |
| Required change | Generate four projections with the same permissions as screen reads. |
| Acceptance | Compare each report to the filtered UI. Vendor export excludes unrelated firms, restricted amounts and originals. |

## M28 · Audit, data migration and recovery

BRD p. 20 · Data owner · T28 / U12 · BR-28

- **Actors and boundary** — Records officer manages holds. Auditor reads only. Data owner approves rehearsal. Operations restores into isolation.
- **Existing Angular context** — /audit-trail · AuditTrailPage, /audit-logs · AuditTrailPage, /reports · ReportsPage.
- **Current models and outgoing links** — audit_events → users · audit_chain_heads (root) · authentication_audit (root) · system_metadata (root).
- **Business implementation** — `backend/Audit.cs` · `backend/Identity.cs` · `backend/Portfolio.cs` · `frontend/src/pages/AuditTrailPage.js` · `frontend/src/pages/ReportsPage.js` · `restart-check.py` · `transfer.py`
- **Target dependency** — M01. **AI** — None required.
- **Required control** — Require immutable event identity and approved scope. Block disposal on hold and sends during recovery.

<a id="m28-1"></a>

#### M28.1

**Partially implemented · P0** — Log actor, organisation, delegation, object, prior and new version, reason, server time and correlation reference for every controlled transition.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/audit-events` · backend/Audit.cs:174 · AuditController<br>`GET /api/v1/audit-events/entity/{entityType}/{entityId}` · backend/Audit.cs:221 · AuditController |
| Current rule, evidence and gap | Audit.cs:29 creates a separate transaction. Existing actor and object history lacks guaranteed correlated before and after scope. |
| Test evidence | Earlier HTTP · api, concurrency, coverage. No complete rule acceptance. |
| Required change | Write a durable transactional event with effective grant and record versions. |
| Acceptance | Abort a business transaction. No committed-success event survives. Successful retries yield one fully attributed event. |

<a id="m28-2"></a>

#### M28.2

**Partially implemented · P0** — Protect audit history against silent alteration. Restrict export, apply approved retention and preserve records under a dispute hold.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/v1/audit-events/integrity` · backend/Audit.cs:239 · AuditController<br>`POST /api/v1/audit-events/integrity/verify` · backend/Audit.cs:247 · AuditController |
| Current rule, evidence and gap | Hash chains and verification exist. No complete retention schedule or dispute disposal lock. |
| Test evidence | Earlier HTTP · api, concurrency, coverage, evidence, payments, persistence-after, persistence-before, reviews. No complete rule acceptance. |
| Required change | Protect history, constrain exports and enforce legal holds. |
| Acceptance | Detect altered test history, reject a held disposal and deny auditor edits while allowing scoped read. |

<a id="m28-3"></a>

#### M28.3

**Blocked · P2** — Keep environment identity explicit. Rehearse authorised historical imports with mapping, exception handling, reconciliation and rollback.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `transfer.py` · operator-only tool, no HTTP transfer command |
| Current rule, evidence and gap | transfer.py checks schema and includes gated copy logic. No approved source snapshot, mapping review or rollback proof. |
| Test evidence | Fresh read-only schema and media counts only. No rehearsal authorised. No matching end-to-end test identified |
| Required change | Prepare isolated reconciliation and obtain separate import approval. |
| Acceptance | Without approval no historical run starts. An authorised rehearsal must reconcile counts, keys, files, exceptions and currency totals before sign-off. |

<a id="m28-4"></a>

#### M28.4

**Partially implemented · P0** — Restore files, SQL records and open instructions together. Stop new dispatch until uncertain payment outcomes have been reconciled.


| Trace | Finding |
| --- | --- |
| Existing server operation or nearest reference | `GET /api/health` · backend/Identity.cs:94 · HealthController |
| Current rule, evidence and gap | SQL media and earlier database offline/online digests exist. No coordinated restore and dispatch freeze proof. |
| Test evidence | Earlier restart-check.py compares ordered rows across database OFFLINE and ONLINE. No restored checkpoint checked. Earlier HTTP · api. No complete rule acceptance. |
| Required change | Restore a consistent checkpoint and quarantine open instructions. |
| Acceptance | In an authorised restore drill recover both photo revisions, audit and outstanding instructions. Dispatch stays disabled until reconciliation. |
