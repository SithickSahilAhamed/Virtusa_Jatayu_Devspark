# Sprint 02 access and audit

## 14 December 2026, opening review

Scoped identity verified on S01. The S01 version of Audit.cs used its own transaction. BR-28a replaced the writer and tested rollback below.

## BR-02 implementation

MANAGE plus project manager role handles qualifications and officer decisions. A signed-in invitation recipient accepts once using a hashed secret. QA delivery uses the Windows user-local inbox. Work authority remains separate. A vendor submits for its own verified prime. No active specialist order can be created.

## BR-02 QA

Verified vendor B could not see A’s qualification. Acceptance did not qualify A. Verification by a distinct officer succeeded. No assignment removed. Requalification invalidates earlier memberships.

## BR-28a QA

Only the issuing MANAGE officer can release a hold. Holds cover an entire project or a single evidence ID. Unknown disposal authority prevents withdrawal even with no active hold. QA reader could see history, could not create or release holds, export or open originals. Reordered properties yielded a replay with one attributed success, changed content returned 409. Proof still binds submitted bytes. Actor and operation ID scope idempotency for privileged commands. Legacy mutations without operation IDs do not all have retry guarantees.

## EN-02 design and first run

Mobile tests use separate browser contexts. Desktop means 1366 CSS pixels. Role and expected heading checks supplement the absolute URL check. Action column records the first enabled visible control chosen for keyboard reachability, not a claim to exercise every command. Snapshot checks inspect accessible names for the dialog, notes, close button and assignment. No native screen reader result is inferred.

## Compatibility and operating boundaries

| Identity | Allowed in test | Denied or deferred |
| --- | --- | --- |
| Officer | MANAGE for the shared project, qualifies, verifies a different representative, invites, suspends, resolves cases and preserves records | The same verifier could not review the specialist delegation |
| A representative | Own qualification, recipient-bound invitation, specialist proposal after proof | A token issued for another party, premature authority or replay |
| B representative | Own membership and scoped data | A’s qualification and invitation |
| Contract manager | Separate project officer reviews the proposal | No activation or new access until authorised order integration |
| Auditor | Project-filtered decisions and holds | Commands, export jobs, originals and hold release |
| Reviewer and alternate | Existing S01 session and task checks | Superseded grant and own submissions cannot authorise reviews |

The role names in the UI are existing roles backed by action grants. The QA auditor is an audit-only mandate on an existing role. Record release is restricted to the issuing officer. Issuance stores only the secret hash in SQL and delivers the private code locally after commit. The delivery files belong to the operator on this test machine. Tests consumed only files created for the run. Delivery failure requires reissue. No external notification service was contacted.

The audit writer locks the global head inside the current transaction. Event payloads are excluded from raw JSON responses. Internal verification checks the whole chain to avoid a false broken link from filtered rows. Responses restrict the visible event count and suppress internal violation detail. The authentication and denial logs are separate. Exceptions log HTTP status and correlation reference. Unhandled failures do not become successful decisions. Numeric before and after revisions are explicitly surfaced for the new transitions. Earlier records without that metadata are left unchanged.

## Final integrated regression

The combined run opened a decision in a reviewer browser before the officer revoked the mandate. Submitting the old challenge failed. The alternate received exactly one pending task and signed once at revision 3. SQL verification after API restart retained the earlier signature and original evidence checksum. A multi-role submitter could not approve their own evidence. A report created before revocation was denied on subsequent download. The audit export, evidence original and preview returned 403 to the same former reviewer.

A separate read-only sqlcmd snapshot found 136 global events at head 136 with 136 distinct sequence numbers. All 14 recorded assurance events had different operation IDs and non-null party, grant, grant revision, correlation reference and before and after revisions. No synthetic rollback event, duplicate open case or untrusted check constraint was found. The original S01 signature still matched actor and grant version. Counts are snapshots, synthetic reruns append events.

An additional Node probe against the QA host on 8182 after releasing holds confirmed 409 on the uploader’s direct withdrawal without an approved policy. The independent reviewer could still read the original, integrity returned VALID and the audit list omitted the raw event payload. Production policy, destructive disposal, offline recovery and historical migration were not exercised.

## Final mobile and SQL checks

The final isolated mobile session exercised authorised creation and retrieval of a new organisation and an evidence hold through release. Synthetic rows were retained for inspection. No active hold was left by those checks. End-of-run counts are in VERIFICATION.md. A history row is immutable in the application SQL schema via the audit and party-decision triggers. The tamper test modified a synthetic event value in memory and compared hashes. No historical row was overwritten.
