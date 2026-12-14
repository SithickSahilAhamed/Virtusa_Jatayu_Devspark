-- Use Windows Authentication on .\SQLEXPRESS. Select the target database before executing.
SET NOCOUNT ON;
IF DB_NAME() NOT IN ('InfraPulse_Migrated_20261214','InfraPulse_Migrated_QA_20261214')
    THROW 51000, 'Select the migrated InfraPulse database before running this report', 1;
SELECT @@SERVERNAME AS instance_name,SERVERPROPERTY('Edition') AS edition,
    SERVERPROPERTY('ProductVersion') AS version, DB_NAME() AS database_name,
    d.state_desc,d.compatibility_level,CONNECTIONPROPERTY('auth_scheme') AS authentication
FROM sys.databases d WHERE d.database_id=DB_ID();
SELECT MigrationId,ProductVersion FROM dbo.__EFMigrationsHistory ORDER BY MigrationId;
SELECT t.name AS [table],
    (SELECT COUNT(*) FROM sys.columns c WHERE c.object_id=t.object_id) AS [columns],
    (SELECT STRING_AGG(c.name,',') WITHIN GROUP(ORDER BY ic.key_ordinal)
     FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
     JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
     WHERE i.object_id=t.object_id AND i.is_primary_key=1) AS primary_key,
    (SELECT COUNT(*) FROM sys.foreign_keys fk WHERE fk.parent_object_id=t.object_id) AS [foreign_keys],
    (SELECT COUNT(*) FROM sys.indexes i WHERE i.object_id=t.object_id AND i.index_id>0 AND i.is_primary_key=0) AS [secondary_indexes],
    (SELECT COUNT(*) FROM sys.check_constraints ck WHERE ck.parent_object_id=t.object_id) AS [checks],
    (SELECT SUM(p.rows) FROM sys.partitions p WHERE p.object_id=t.object_id AND p.index_id IN (0,1)) AS [rows]
FROM sys.tables t WHERE t.is_ms_shipped=0 AND t.name<>'__EFMigrationsHistory' ORDER BY t.name;
SELECT COUNT(*) AS evidence_rows,COUNT(file_content) AS stored_files,COUNT(preview_content) AS previews,
    COUNT(CASE WHEN HASHBYTES('SHA2_256',file_content)=CONVERT(binary(32),checksum_sha256,2) THEN 1 END) AS matching_hashes FROM dbo.work_evidence;
SELECT COUNT(*) AS contract_rows,COUNT(document_content) AS stored_documents,
    COUNT(CASE WHEN HASHBYTES('SHA2_256',document_content)=CONVERT(binary(32),sha256_hash,2) THEN 1 END) AS matching_hashes FROM dbo.contract_documents;
SELECT COUNT(*) AS untrusted_foreign_keys FROM sys.foreign_keys WHERE is_disabled=1 OR is_not_trusted=1;
SELECT COUNT(*) AS untrusted_checks FROM sys.check_constraints WHERE is_disabled=1 OR is_not_trusted=1;