# InfraPulse migration analysis

This migration uses only the supplied repository. inventory.json records hashes and byte counts for 1443 source-tree files, including compiled items and assets, with symbol, import and annotation extraction for source files. This is an automated inventory. Manual service-by-service review is incomplete. There are 466 Java main sources and 35 explicit React path entries plus the index route. API_MAPPING.md expands aliases, DATABASE_MAPPING.md covers the SQL translation and FEATURE_PARITY_REPORT.md lists client sources and feature counts.

The source application defines PLATFORM_ADMIN, PROJECT_MANAGER, VENDOR, FIELD_ENGINEER and FINANCE_OFFICER. WARD_OFFICER, QUALITY_INSPECTOR, VENDOR_REPRESENTATIVE and AUDITOR have no independent source definitions. There is no independent public landing screen. The index goes to overview. Permissions in backend/Permissions.cs come from Permission.java and UserRole.java. The client has its own permission map and profile fallback. They differ.

The local reference is a separate frontend copy installed with npm ci. The original Spring stack was not run because this machine had no supplied PostgreSQL/PostGIS source and no Maven command. It has not been used as a live behavioral oracle. The actual comparisons use the source frontend. The FastAPI source and requirements were copied unchanged. 27 of 27 original AI files match by SHA-256. The registered pipeline is the original OpenCV service. No model training or replacement was performed.

## Original issues and compatibility risks

* The original auth provider selects a field engineer when refresh fails without a stored profile. Original demo login and several screens can fall back to local data on request failures. Those states cannot prove authenticated server access.
* The client and server role permissions are different. Rehydration merges client defaults. Real API requests must still pass the server policies.
* The source development build remounts the map and retains the zone ID set. The Angular dev build reproduces the initial map framing. A separate production comparison covers the initial map and its zone form. Tile loading varied between runs.
* The Java AI evidence check allows an unlinked vendor to pass through an optional association lookup. The migrated API denies that access for isolation. Token reuse revocations are explicitly committed. The original unchecked exception can roll them back.
* SQL cascade restrictions and differing image codecs need further comparison. No existing databases were used as a source.

* In development the original React client can issue simultaneous refresh requests. The migrated server can reject the second rotated cookie. Both clients sent the vendor returning to /overview to /unauthorized.
* The source corrective-action status endpoint omits a vendor ownership check and the submission endpoint omits a check for the evidence vendor. The migration checks ownership in both cases to prevent cross-vendor changes.
* The source paginated milestone list ignores projectId. The separate per-project endpoint applies it. Eligibility uses evidence completeness if an assessment has scored criteria or evidence. Review approval can accept any passing measurement on the assessment.
* Source payments are explicitly simulated. The migrated financial transactions use the same simulation flag and disclaimer. No funds are transferred.

## Source-specific behavior and exceptions

* The intelligence orchestration helpers exist in the Java tree without call sites. IntelligenceOrchestration.cs preserves the internal mapping and inspection operations. They are not triggered on upload or added as endpoints.
* The original intelligence overview uses the count requiring physical measurement for waivedRequirements. The project analytics response sets openCorrectiveActions and qualityPassRate to zero and the project CSV uses 100.00 for milestone progress. These source values were retained.
* The vendor analytics endpoint uses the authenticated user ID for vendor lookup. Where these IDs differ, the direct requests may return 404 or 403. The client can then display its fallback data.
* The migration checks QR token and worker-code consistency and enforces vendor ownership of worker operations. Refresh-token revocation is persisted on reuse. These isolation changes need separate review against the original permission contract.
* The report counter uses a SQL sequence across process restarts. Extracted requirements receive separate sequence numbers within a batch to satisfy SQL uniqueness. Compare generated codes when importing historical records.
* The original audit counter is process-local. Event codes may repeat on restart. The audit chain tracks its own sequence. Event categories and context fields, JSON precision, image transformations and exception details require independent checks.
* Source inventory verification found 1,443 unchanged hashes and no additional files in the supplied tree. The isolated reference copy is only a comparison fixture and the source of demo account values.

The Java audit category function matches event type substrings in order. AUTH precedes PAYMENT, so PAYMENT_AUTHORIZED_SIMULATED is classified as AUTHENTICATION in the source. The same ordering is used here. WorkerTrust receives two site-access requests while the project list initializes. An omitted project filter means all projects. An explicitly empty filter is passed through to the query as in the source repository.
