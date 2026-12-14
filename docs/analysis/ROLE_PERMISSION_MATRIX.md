# Role and permission matrix

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Gaps](BRD_GAP_ANALYSIS.md) · [Traceability](REQUIREMENTS_TRACEABILITY_MATRIX.md) · [SRS](SOFTWARE_REQUIREMENTS_SPECIFICATION.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Workflows](BUSINESS_WORKFLOW_ANALYSIS.md) · [Database](DATABASE_GAP_ANALYSIS.md) · [API](API_GAP_ANALYSIS.md) · [AI](AI_FEASIBILITY_AND_GAP_ANALYSIS.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

## Actual grant model

`backend/Permissions.cs` declares the grants below. `backend/Program.cs:34-81` reloads role and active user at token validation. `backend/Identity.cs` supplies public vendor registration, user operations, login and refresh. Policy combinations, ownership and status checks in individual controllers further constrain access. This list describes static grants. It cannot demonstrate object-level enforcement or delegated authority.


| Current role | Count | Declared grants |
| --- | --- | --- |
| PLATFORM_ADMIN | 63 | ALLOCATE_WORK, APPROVE_QUALITY_REVIEW, AUTHORIZE_PAYMENTS, CONTRACT_MANAGE, CONTRACT_VIEW, DEFECT_MANAGE, DEFECT_VIEW, DEPENDENCY_MANAGE, DEPENDENCY_VIEW, EXPORT_REPORTS, INTELLIGENCE_VIEW, MANAGE_AGREEMENTS, MANAGE_MILESTONES, MANAGE_PROJECTS, MANAGE_SCORING_CONFIG, MANAGE_USERS, PROJECT_CREATE, PROJECT_MANAGER_ASSIGN, PROJECT_STATUS_MANAGE, PROJECT_UPDATE, PROJECT_VENDOR_ASSOCIATE, REVIEW_EVIDENCE, REVIEW_PAYMENT_REQUEST, RISK_MANAGE, RISK_VIEW, SUBMIT_EVIDENCE, SUBMIT_PAYMENT_REQUEST, VENDOR_CREATE, VENDOR_PROJECT_ASSOCIATE, VENDOR_STATUS_MANAGE, VENDOR_UPDATE, VENDOR_VIEW, VERIFY_AUDIT_INTEGRITY, VIEW_AGREEMENTS, VIEW_ANALYTICS, VIEW_ASSIGNED_WORK, VIEW_AUDIT_TRAIL, VIEW_MILESTONES, VIEW_OVERVIEW, VIEW_PROJECTS, VIEW_WORK_ZONES, WORKER_ANALYTICS, WORKER_APPROVE, WORKER_ASSIGN, WORKER_HEADCOUNT, WORKER_REGISTER, WORKER_SAFETY, WORKER_SITE_ACCESS, WORKER_VERIFY, WORKER_VIEW, WORK_ASSIGNMENT_ACCEPT, WORK_ASSIGNMENT_CANCEL, WORK_ASSIGNMENT_COMPLETE, WORK_ASSIGNMENT_CREATE, WORK_ASSIGNMENT_REJECT, WORK_ASSIGNMENT_RELEASE, WORK_ASSIGNMENT_START, WORK_ASSIGNMENT_UPDATE, WORK_ASSIGNMENT_VIEW, WORK_ZONE_CREATE, WORK_ZONE_STATUS_MANAGE, WORK_ZONE_UPDATE, WORK_ZONE_VIEW |
| PROJECT_MANAGER | 47 | ALLOCATE_WORK, APPROVE_QUALITY_REVIEW, CONTRACT_MANAGE, CONTRACT_VIEW, DEFECT_MANAGE, DEFECT_VIEW, DEPENDENCY_VIEW, EXPORT_REPORTS, INTELLIGENCE_VIEW, MANAGE_AGREEMENTS, MANAGE_MILESTONES, MANAGE_PROJECTS, PROJECT_UPDATE, PROJECT_VENDOR_ASSOCIATE, REVIEW_EVIDENCE, REVIEW_PAYMENT_REQUEST, RISK_MANAGE, RISK_VIEW, SUBMIT_EVIDENCE, VENDOR_PROJECT_ASSOCIATE, VENDOR_VIEW, VIEW_AGREEMENTS, VIEW_ANALYTICS, VIEW_ASSIGNED_WORK, VIEW_AUDIT_TRAIL, VIEW_MILESTONES, VIEW_OVERVIEW, VIEW_PROJECTS, VIEW_WORK_ZONES, WORKER_ANALYTICS, WORKER_APPROVE, WORKER_ASSIGN, WORKER_HEADCOUNT, WORKER_SAFETY, WORKER_SITE_ACCESS, WORKER_VERIFY, WORKER_VIEW, WORK_ASSIGNMENT_CANCEL, WORK_ASSIGNMENT_COMPLETE, WORK_ASSIGNMENT_CREATE, WORK_ASSIGNMENT_RELEASE, WORK_ASSIGNMENT_UPDATE, WORK_ASSIGNMENT_VIEW, WORK_ZONE_CREATE, WORK_ZONE_STATUS_MANAGE, WORK_ZONE_UPDATE, WORK_ZONE_VIEW |
| VENDOR | 21 | CONTRACT_VIEW, DEFECT_VIEW, DEPENDENCY_VIEW, INTELLIGENCE_VIEW, SUBMIT_EVIDENCE, SUBMIT_PAYMENT_REQUEST, VENDOR_VIEW, VIEW_AGREEMENTS, VIEW_ANALYTICS, VIEW_ASSIGNED_WORK, VIEW_MILESTONES, VIEW_PROJECTS, WORKER_REGISTER, WORKER_SAFETY, WORKER_VIEW, WORK_ASSIGNMENT_ACCEPT, WORK_ASSIGNMENT_COMPLETE, WORK_ASSIGNMENT_REJECT, WORK_ASSIGNMENT_START, WORK_ASSIGNMENT_VIEW, WORK_ZONE_VIEW |
| FIELD_ENGINEER | 25 | APPROVE_QUALITY_REVIEW, CONTRACT_VIEW, DEFECT_MANAGE, DEFECT_VIEW, DEPENDENCY_VIEW, EXPORT_REPORTS, INTELLIGENCE_VIEW, REVIEW_EVIDENCE, RISK_VIEW, VENDOR_VIEW, VIEW_AGREEMENTS, VIEW_ANALYTICS, VIEW_ASSIGNED_WORK, VIEW_AUDIT_TRAIL, VIEW_MILESTONES, VIEW_OVERVIEW, VIEW_PROJECTS, VIEW_WORK_ZONES, WORKER_HEADCOUNT, WORKER_SAFETY, WORKER_SITE_ACCESS, WORKER_VIEW, WORK_ASSIGNMENT_RELEASE, WORK_ASSIGNMENT_VIEW, WORK_ZONE_VIEW |
| FINANCE_OFFICER | 19 | AUTHORIZE_PAYMENTS, CONTRACT_VIEW, DEPENDENCY_VIEW, EXPORT_REPORTS, INTELLIGENCE_VIEW, REVIEW_PAYMENT_REQUEST, RISK_VIEW, VENDOR_VIEW, VIEW_AGREEMENTS, VIEW_ANALYTICS, VIEW_AUDIT_TRAIL, VIEW_MILESTONES, VIEW_OVERVIEW, VIEW_PROJECTS, VIEW_WORK_ZONES, WORKER_ANALYTICS, WORKER_VIEW, WORK_ASSIGNMENT_VIEW, WORK_ZONE_VIEW |

The broad PLATFORM_ADMIN role is especially different from the BRD support role. The current FIELD_ENGINEER did not reach the general evidence page under its UI claim in the earlier audit. The five roles do not define separate departments, laboratory signers, calibrated financial mandates, residents or a receiving contractor acting under another order. Keep the existing development roles for regression. A business-approved permission mapping must precede operational transition.

## Target decision rights

All rights below are proposed and default-denied outside the stated scope. Evaluate active membership, effective interval, contract and record scope, site or extent, monetary limit where relevant and independence from prior actors. The platform must not merge permissions across unrelated mandates. Log denied decisions without disclosing unrelated entities.

| Target actor | Areas | Permitted | Prohibited or limited |
| --- | --- | --- | --- |
| Sponsor / funding owner | M03, M21 | Approve objective, funding ceiling and release authority | No technical override or self-approved payment |
| Government department officer | M02, M03, M07 | Verify issuer, party and shared corridor agreement | Other authority’s commercial ledger remains private |
| Tender officer | M04 | Verify sources and publish official revisions | No automatic award, custody or ability to start work |
| Contract manager / officer | M02, M05, M06, M24 | Confirm award, approved subcontract limits, agreements and written changes | Only delegated contracting scope, no self-review |
| Planner / project manager | M07, M08, M10 | Propose geometry, reserve and resolve conflicts, plan edges | Cannot waive permissions or sign technical release as planner |
| Road owner / permit authority | M07, M09 | Approve policy, access windows, withdrawals and emergency decisions | Only issuing or specifically delegated authority |
| Prime / vendor manager | M02, M06, M11, M15, M20 | Accept current scope, propose specialists, submit claims and corrections | Own order only, no approval of own delivery |
| Foreperson / subcontractor / crew | M11, M12, M13 | Log assigned shifts, capture and synchronise evidence | No unrelated orders or contract pricing |
| Receiving contractor | M16 | Acknowledge specific safe extent or raise objection | No authority over earlier vendor’s bill |
| Supplier / plant owner / labour agency | M17, M18, M23 | Respond to buyer orders, record delivery, time and own invoices | No right to upstream payment or other vendors’ rates |
| Storekeeper / supervisor | M11, M17, M18 | Confirm quantities, shift records and disputed units within grant | Cannot approve own work or release quarantine without authority |
| Evidence custodian | M12, M13 | Control revisions and scoped originals | No alteration of originals or retrospective location fabrication |
| Inspector / quality lead | M14, M15 | Review usability, findings and rework | No substitution for external lab signature |
| Testing laboratory | M15 | Sign exact method, batch and sample result | Cannot approve the milestone |
| Authorised engineer / independent checker | M06, M15, M16, M19 | Sign plan, technical decision and measurement revision | Must recuse on conflicts and cannot bypass tests |
| Billing engineer / contractor accounts | M19, M20, M24 | Prepare quantities, claims, revisions and variation statements | No unilateral certification of own claim |
| Finance preparer | M21, M22 | Check payee version, funds, terms and prepare reservation | Cannot authorise the instruction |
| Independent finance approver | M21, M22 | Approve a capped instalment within current mandate | No initiation and approval by same person, reapprove changes |
| Treasury or approved partner identity | M22, M23 | Return sandbox outcome or separately approved execution reference | Only verified reference changes receipt state, no pilot live dispatch |
| Accounts lead | M23 | Allocate receipts and reconcile holds by currency | Separate officer approves reversals and retention release |
| Asset / maintenance owner | M25, M26 | Accept asset, investigate later defects and close warranty cases | No retroactive receipt edits |
| Resident / help desk | M26 | Submit or route concerns, track private reference and reopen | No raw public images, other reporters, finances or workforce data |
| Project controls lead | M27 | Read scoped metrics, route alerts and export approved projections | No bypass through aggregation or CSV |
| Platform administrator / support | M01, M02 | Provision, recover and maintain accounts | No automatic evidence, inspection or payment authority |
| Auditor / records officer | M28 | Auditor reads scoped history. Officer manages retention and authorised disposal | Auditor cannot mutate. Dispute hold prevents disposal |
| Operations / data owner | M28 | Approve rehearsal scope, restore isolation and reopening checks | No import without explicit authority. Finance independently clears dispatch |
| Machine identities | M05, M13, M14, M27, M28 | Enqueue, score, calculate, monitor or deliver only assigned jobs | No human impersonation, award, technical certification or independent financial release |

## Required verification

For every read, download, edit, export and decision test a permitted user, a different party, an expired delegate, a disabled account and an unauthorised direct request. Test role changes with an existing session. Verify the next attempt is rejected, open tasks move once to a valid alternate and old signatures retain the prior effective grant. Test a multi-role actor against their own submission, a payee substitution after approval and a revoked grant while offline. Public and bidder responses must use allowlists. Review the in-action checks for project activity, vendor lists and cross-portfolio metrics separately. U01, U07, U12 and U14 are minimum cross-role release evidence.
