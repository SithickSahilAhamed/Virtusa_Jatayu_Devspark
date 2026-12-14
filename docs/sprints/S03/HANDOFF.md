# Sprint 03 handoff

No production release, commercial order issuance, payments or live tender submissions authorised.

## Exit demonstration
The automated synthetic exit demonstration passed. Manager A and manager B read the same corridor dates and separate packages. The tender officer corrected a deadline, the watcher received one alert and withdrawn and cancelled award paths failed. A revised footprint held the planned assignment. The prior shape and active work remained. The direct start was denied. This is technical acceptance of the tested scenarios only. Human acceptance is NOT RUN.

## Run from the migrated repository root
Use the same authorised Windows QA profile, its existing isolated SQL Express sandbox, local SDK and Node installation. The QA vault and latest scenario credentials are protected by Windows DPAPI outside Git. The reports and source exclude their values. Stop any prior QA host you started before reusing its port.

```powershell
npm.cmd ci
powershell -NoProfile -File scripts/Verify.ps1 -Full -SprintTwo
powershell -NoProfile -File scripts/Sprint03.ps1 -Build -Browser
powershell -NoProfile -File scripts/Sprint03.ps1 -Browser -Reuse
powershell -NoProfile -File start-local.ps1 -Qa
```

The first Sprint03 run creates an additional synthetic scenario and launches its host on 8182. The browser test writes a new synthetic hold each run. Reuse compares saved scenario records before performing another hold. The interactive launcher uses http://127.0.0.1:3101/login with QA API 8181 and optional vision 8114. Use /tenders without signing in. Do not run --rehearse-new on a populated database. Do not substitute another database or reprovision an existing one. A fresh workstation needs separate QA provisioning and authorization.

For private browser profiles on the QA desktop, run the following helper once per input. Replace managera with managerb, sponsora, sponsorb, tendera, plannera, roada, utilitya, vendora, vendorb or viewera where required. Use a separate browser profile per role. Clear the clipboard after each paste. QA accounts use a shared per-run test password and actor-specific verification. These are synthetic, time-limited grants.

```powershell
powershell -NoProfile -File scripts/Qa03Input.ps1 -Member managera -Field Email
powershell -NoProfile -File scripts/Qa03Input.ps1 -Member managera -Field Password
powershell -NoProfile -File scripts/Qa03Input.ps1 -Member managera -Field Verification
```

1. Open /operations/packages in each manager profile. Check programme amounts, package P1, exception history and the archived project B transfer.
2. In /operations/notices inspect the two revisions of reference ending -01 and the withdrawn reference ending -03. Use the synthetic issuer and 400001 in /tenders. Select Compare revisions. The in-app alert is visible to the first contractor.
3. In /operations/extents use the planner profile. Expand both editions of A1. Inspect the polygon and named decisions, affected work and HOLD. Compare A1 with the neighbouring zone or use the independent street segment IDs. The script verifies the denied start.

## Open decisions and boundaries
- The funding owner should confirm INR-only funding, two-decimal legacy project budgets, manager-only package ownership and the conservative transfer and overage policies. Certified, paid and retained amounts await verified package-level links.
- Authority operators must verify real signer delegations and integrate a production verification provider. Delegations require explicit duty assignment. Existing users acquire no inferred authority. QA signatures demonstrate authenticated decisions only. No external signature validation, official procurement feed or live alerts.
- Survey owners must review manual geography, PIN policy boundaries and thresholds. Current editor supports local single-ring polygons and buffered point features, using structured JSON fields for complex schedules and map data. Multi-ring geometry, route drawing and full translation are outstanding. The local Leaflet outline uses no third-party map tiles. A revision conservatively holds the entire zone. Revalidation and authority notification delivery require downstream consumers.
- Later BR-06 and BR-08 must bind the exact approved package, current award and map edition to an order, check aggregate funding, handle spatial reservation and implement signed release, revalidation and starts. Until then issuance, reassignment and new starts stay closed. Permit, dependency scheduling, dispatch, handover and financial integrations remain incomplete. Full U02 and U03, production readiness and owner approval are unclaimed.
- Production deployment, live payments, historical transfer and Sprint 04 implementation were outside this work. No production records were changed.
