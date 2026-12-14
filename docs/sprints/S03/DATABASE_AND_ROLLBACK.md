# Sprint 03 database and rollback

Guarded local synthetic SQL sandbox only. Verify instance, catalog, version and ownership marker before rehearsal.

## Migration rehearsal — PASS
QA identity and extended-property marker checked through Bootstrap.Target on the previously authorised local SQLEXPRESS InfraPulse_S01_Sandbox. Release build 0 warnings, 0 errors. dotnet ef migrations add CapitalNoticeExtents --project backend --configuration S02 --no-build exited 0. New migration includes a geography auto-grid index and a history write-protection trigger. dotnet InfraPulse.dll --dry-run succeeded. --rehearse-new exited 0 and reported apply, rollback to 20261214161303_TransactionalAssurance and reapply 20261214170806_CapitalNoticeExtents. This occurred before inserting any Sprint 03 records. Down drops the new tables and Duty column. Do not roll back a populated register without a separate backup and recovery review. No legacy approvals invented.

## Live schema observations
Read through sqlcmd with integrated authentication, guarded by local machine, instance, SQL major 16, database and extended property checks. SQL Server Express 16.0.1220.3 returned 8 migration history records, 93 application tables excluding migration history and 257 foreign keys. No untrusted or disabled foreign keys. The migration adds nullable access_grants.Duty and the following 19 tables. Counts below are foreign keys and indexes including primary keys.

| SQL table | FKs | Indexes | Purpose |
|---|---:|---:|---|
| corridors | 2 | 4 | Owning and invited party, coordination dates |
| funding_programmes | 5 | 6 | One programme per project, sponsor and authority |
| project_packages | 3 | 4 | Unique project and reference |
| measured_stages | 1 | 2 | Package edition and activity |
| package_dependencies | 2 | 3 | Distinct predecessor within edition |
| budget_entries | 4 | 5 | Project and source uniqueness, linked reversal |
| obligation_transfers | 3 | 4 | Source work version and signed scope |
| controlled_history | 3 | 4 | Unique actor and operation, active protection trigger |
| tender_revisions | 5 | 7 | Unique issuer / reference / revision and root / revision |
| tender_pins | 1 | 2 | Checked six-digit PIN on exact revision |
| notice_watch | 1 | 3 | One user per followed root |
| notice_alerts | 2 | 3 | Unique watch and revision |
| bid_references | 2 | 3 | Reference without sealed content |
| award_records | 8 | 9 | Exact tender revision, package, vendor and signing grants |
| extent_revisions | 6 | 9 | Zone edition, approved-only uniqueness and spatial index |
| extent_segments | 1 | 2 | Named child with parent revision and geometry |
| conflict_features | 1 | 2 | Named points with radius on exact revision |
| map_signatures | 3 | 4 | One decision per required duty and edition |
| extent_impacts | 4 | 5 | Previous and replacement map, work and notified authority |

SSMS can inspect the same local instance using the authorised Windows account. SSMS GUI interaction was not tested. IX_extent_geography reported SPATIAL. No invalid or non-4326 extent rows. Amounts are decimal(19,4) and chainage and buffers decimal(19,6). The earlier numeric(15,2) projects.budget remains unchanged.

## Transaction evidence
At the checkpoint after the integrated browser run the final synthetic fixture had 66 distinct controlled operations and 66 matching audit payload operations. The global audit head, last sequence and distinct sequence count all equalled 423 at that instant. Regression traffic adds later events. A later browser rerun may add a distinct held request. No duplicate watcher/revision pairs were found. The serializable decision lock protects package and funding checks together. It serializes unrelated decisions too, so production throughput remains unmeasured.

Authority A was ACTIVE at 110000.0000 with 100001.0000 net posted and one browser hold. B was ARCHIVED at 100000.0000 with 95000.0000 posted and one rejected request. Four notice roots had eight revisions and one watcher alert. Six SRID 4326 maps comprised four approved, one replaced and one returned. One HOLD and one NOTIFY were persisted. The QA rollback probe observed a new held entry together with its correlated audit row, rolled the transaction back and rechecked both absent. API and browser processes were restarted. No SQL instance service restart was performed.
