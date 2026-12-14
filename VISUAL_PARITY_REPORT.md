> **14 December 2026 update** | [SQL Server verification](SQL_SERVER_VERIFICATION.md) supersedes the earlier database, persistence, fallback and test status below. Earlier screenshots and parity counts are baseline evidence only. The current Angular build requires a real login. Historical data remains pending approval.

# Chromium visual comparison

## Inspect screenshots

[Open the local comparison viewer](visual/compare.html) in a browser to filter by run, role, width and result. Choose side by side, swipe or difference mode. The image pairs remain in the visual folder. The viewer requires no server and is separate from the migrated application.

## Latest comparison and scope

**Parity remains open.** 740 of 850 authenticated route comparisons matched exactly. 0 had a browser exception or capture failure. 55 involved an HTTP error, including access denials. 0 ended at different destinations. The route matrix includes 34 paths per role across all five requested viewports. Login was tested separately. Redirects and shared fallback screens count as visual comparisons. Neither establishes a successful business operation.

| Capture group | Pairs | Exact | Capture or JS error | HTTP error | Different final path |
|---|---|---|---|---|---|
| PLATFORM_ADMIN | 170 | 154 | 0 | 10 | 0 |
| PROJECT_MANAGER | 170 | 148 | 0 | 10 | 0 |
| FINANCE_OFFICER | 170 | 155 | 0 | 0 | 0 |
| FIELD_ENGINEER | 170 | 126 | 0 | 15 | 0 |
| VENDOR | 170 | 157 | 0 | 20 | 0 |

| Capture group | Pairs | Exact | Capture or JS error | HTTP error | Different final path |
|---|---|---|---|---|---|
| 1920 | 170 | 147 | 0 | 11 | 0 |
| 1366 | 170 | 139 | 0 | 11 | 0 |
| 768 | 170 | 154 | 0 | 11 | 0 |
| 390 | 170 | 140 | 0 | 11 | 0 |
| 360 | 170 | 160 | 0 | 11 | 0 |

The route matrix uses visual/current on application data for direct URL loads, visual/roles on QA data for remaining history transitions, visual/layout for repeated desktop navigation and visual/qa for the administrator inspection workspace. Paired browsers used the same API and data for each check. The runs span different builds and QA records. Each case in visual/matrix.json identifies the source directory, URL, request statuses, exceptions, destinations and differing pixel count. Images use the key with -angular.png and -react.png. Review detail uses the screenshotKey field.

The reference was the supplied React UI served as a Vite production preview. Angular ran under the CLI in development mode for the matrix. Role navigation used history events after authentication. The supplemental production run served both local builds, including the Angular output on an ephemeral preview at port 5187. Pixel comparisons used Chromium, a fixed browser date, reduced motion, viewport screenshots, zero tolerance and antialiasing included. Short waits make loading and tile timing visible. Some cases include intentional permission redirects. The matrix recorded 90 responses with 403, 20 responses with 404 across both clients. API_MAPPING.md shows separate direct server tests.

### Runs and retests

| Capture group | Pairs | Exact | Capture or JS error | HTTP error | Different final path |
|---|---|---|---|---|---|
| Full page loads on application data | 345 | 314 | 0 | 30 | 0 |
| QA history navigation, initial | 500 | 384 | 0 | 25 | 0 |
| Desktop layout retest | 200 | 168 | 0 | 10 | 0 |
| Forms, filters and UI actions | 69 | 29 | 10 | 0 | 0 |
| QA workspace and theme checks | 45 | 32 | 0 | 0 | 0 |
| Local production builds | 40 | 23 | 0 | 0 | 0 |

The rows overlap. The first interaction run targeted hidden theme controls and used title selectors on buttons labeled through ARIA. The QA run used visible controls, validated the dark theme class, opened the desktop account menu or mobile navigation, and fetched the current inspection by ID. In the desktop navigation retest, the persistent layout retained expanded sidebar sections across routes. The Angular graph renderer now measures the legend including padding, uses the source tick positions and calls the supplied tooltip functions. The original uses Recharts. Animation timing and pointer interaction parity remain unverified.

Remaining differences include maps, chart frames, text rendering and changing records. External OpenStreetMap tiles, data arrival and browser timing can affect captures. Unmeasured states include some dropdowns, drag and hover actions, long lists, upload dialogs, validation, error variants and animations. Matching screenshots are insufficient to certify all controls. Earlier results follow below for traceability.

### Differences in the route matrix

| Capture | Different pixels | Directory |
|---|---|---|
| 1920-PROJECT_MANAGER-work-zones | 412354 | visual/layout |
| 768-FINANCE_OFFICER-work-zones | 265009 | visual/roles |
| 768-PROJECT_MANAGER-work-zones | 259577 | visual/roles |
| 1366-FINANCE_OFFICER-overview | 233671 | visual/current |
| 1366-PLATFORM_ADMIN-overview | 233642 | visual/current |
| 1366-PROJECT_MANAGER-work-zones | 204390 | visual/layout |
| 1366-FIELD_ENGINEER-work-zones | 204390 | visual/layout |
| 1366-FINANCE_OFFICER-work-zones | 165770 | visual/layout |
| 768-PROJECT_MANAGER-analytics_vendors | 140560 | visual/roles |
| 1920-FIELD_ENGINEER-workertrust | 83602 | visual/layout |
| 1920-FIELD_ENGINEER-work-zones | 47351 | visual/layout |
| 360-PROJECT_MANAGER-overview | 32987 | visual/current |
| 1920-PLATFORM_ADMIN-analytics | 19873 | visual/current |
| 1920-PLATFORM_ADMIN-analytics_vendor-comparison | 19815 | visual/current |
| 390-PROJECT_MANAGER-work-zones | 17314 | visual/roles |
| 1366-PLATFORM_ADMIN-analytics_vendor-comparison | 15572 | visual/current |
| 360-FINANCE_OFFICER-work-zones | 12477 | visual/roles |
| 360-FIELD_ENGINEER-work-zones | 12477 | visual/roles |
| 1920-FINANCE_OFFICER-overview | 10254 | visual/current |
| 1920-PLATFORM_ADMIN-overview | 10248 | visual/current |
| 1920-PROJECT_MANAGER-overview | 10248 | visual/current |
| 1920-FIELD_ENGINEER-overview | 10071 | visual/current |
| 1920-FINANCE_OFFICER-analytics | 7701 | visual/layout |
| 1920-PROJECT_MANAGER-analytics | 7460 | visual/layout |
| 768-PLATFORM_ADMIN-analytics_vendor-comparison | 7010 | visual/current |
| 1920-FIELD_ENGINEER-analytics | 6731 | visual/layout |
| 1920-VENDOR-analytics | 5645 | visual/layout |
| 360-PROJECT_MANAGER-work-zones | 2699 | visual/roles |
| 390-FINANCE_OFFICER-intelligence | 2074 | visual/roles |
| 360-PLATFORM_ADMIN-intelligence | 2061 | visual/current |
| 1920-FINANCE_OFFICER-work-zones | 1576 | visual/layout |
| 390-FIELD_ENGINEER-my-corrective-actions | 1072 | visual/roles |
| 768-FIELD_ENGINEER-work-zones | 959 | visual/roles |
| 390-FIELD_ENGINEER-projects_id | 770 | visual/roles |
| 390-FIELD_ENGINEER-vendors_id | 769 | visual/roles |
| 390-FIELD_ENGINEER-workertrust | 734 | visual/roles |
| 390-FIELD_ENGINEER-audit-trail | 634 | visual/roles |
| 390-FIELD_ENGINEER-audit-logs | 634 | visual/roles |
| 390-FIELD_ENGINEER-human-review_reviewId | 554 | visual/roles |
| 390-FIELD_ENGINEER-projects_id_activity | 543 | visual/roles |
| 390-FIELD_ENGINEER-reports | 527 | visual/roles |
| 360-PLATFORM_ADMIN-human-review_reviewId | 509 | visual/qa |
| 390-FIELD_ENGINEER-analytics_vendors | 467 | visual/roles |
| 768-PLATFORM_ADMIN-work-zones | 426 | visual/current |
| 390-FIELD_ENGINEER-intelligence | 416 | visual/roles |
| 390-FIELD_ENGINEER-work-allocation_id | 383 | visual/roles |
| 390-FIELD_ENGINEER-work-assignments_id | 383 | visual/roles |
| 390-FIELD_ENGINEER-analytics | 348 | visual/roles |
| 390-FIELD_ENGINEER-analytics_projects | 337 | visual/roles |
| 390-FIELD_ENGINEER-analytics_vendor-comparison | 331 | visual/roles |
| 390-FIELD_ENGINEER-vendors_id_activity | 326 | visual/roles |
| 390-FIELD_ENGINEER-unauthorized | 301 | visual/roles |
| 390-FIELD_ENGINEER-evidence | 301 | visual/roles |
| 390-FIELD_ENGINEER-users | 301 | visual/roles |
| 390-FIELD_ENGINEER-analytics_vendors_id | 287 | visual/roles |
| 390-FIELD_ENGINEER-corrective-actions | 276 | visual/roles |
| 390-FIELD_ENGINEER-work-dependencies | 225 | visual/roles |
| 390-FIELD_ENGINEER-work-zones | 193 | visual/roles |
| 1366-PLATFORM_ADMIN-work-zones | 66 | visual/current |
| 390-VENDOR-workertrust | 55 | visual/roles |
| 360-PLATFORM_ADMIN-reports | 46 | visual/current |
| 1366-FIELD_ENGINEER-reports | 46 | visual/layout |
| 1920-FINANCE_OFFICER-reports | 46 | visual/layout |
| 768-PROJECT_MANAGER-reports | 46 | visual/roles |
| 768-FIELD_ENGINEER-reports | 46 | visual/roles |
| 390-PROJECT_MANAGER-reports | 46 | visual/roles |
| 390-FINANCE_OFFICER-reports | 46 | visual/roles |
| 360-FINANCE_OFFICER-reports | 46 | visual/roles |
| 360-FIELD_ENGINEER-reports | 46 | visual/roles |
| 390-FIELD_ENGINEER-missing | 40 | visual/roles |
| 1366-PROJECT_MANAGER-overview | 29 | visual/current |
| 1366-VENDOR-analytics | 29 | visual/layout |
| 1920-VENDOR-intelligence | 27 | visual/layout |
| 768-FIELD_ENGINEER-workertrust | 25 | visual/roles |
| 768-FIELD_ENGINEER-overview | 22 | visual/current |
| 360-FIELD_ENGINEER-workertrust | 19 | visual/roles |
| 768-PROJECT_MANAGER-evidence | 18 | visual/roles |
| 768-PLATFORM_ADMIN-evidence | 17 | visual/current |
| 1920-VENDOR-work-dependencies | 17 | visual/layout |
| 1366-VENDOR-analytics_vendors | 15 | visual/layout |
| 1366-VENDOR-analytics_vendors_id | 15 | visual/layout |
| 1366-VENDOR-analytics_vendor-comparison | 15 | visual/layout |
| 1366-VENDOR-analytics_projects | 15 | visual/layout |
| 1920-PROJECT_MANAGER-intelligence | 15 | visual/layout |
| 768-VENDOR-analytics_vendor-comparison | 12 | visual/roles |
| 1920-PLATFORM_ADMIN-work-zones | 11 | visual/current |
| 1366-PROJECT_MANAGER-analytics | 11 | visual/layout |
| 1366-PROJECT_MANAGER-analytics_vendors | 11 | visual/layout |
| 1366-PROJECT_MANAGER-analytics_vendors_id | 11 | visual/layout |
| 1366-PROJECT_MANAGER-analytics_vendor-comparison | 11 | visual/layout |
| 1366-PROJECT_MANAGER-analytics_projects | 11 | visual/layout |
| 1366-FIELD_ENGINEER-overview | 7 | visual/current |
| 768-VENDOR-evidence | 7 | visual/roles |
| 1920-VENDOR-work-allocation | 5 | visual/current |
| 768-PROJECT_MANAGER-overview | 5 | visual/current |
| 768-FINANCE_OFFICER-overview | 5 | visual/current |
| 1366-PLATFORM_ADMIN-evidence | 4 | visual/current |
| 1366-FIELD_ENGINEER-quality-inspection | 4 | visual/current |
| 1366-VENDOR-profile | 4 | visual/current |
| 1366-PLATFORM_ADMIN-work-dependencies | 2 | visual/current |
| 1366-PROJECT_MANAGER-work-allocation | 2 | visual/current |
| 1366-FINANCE_OFFICER-profile | 2 | visual/current |
| 1366-FIELD_ENGINEER-milestones | 2 | visual/current |
| 1920-PLATFORM_ADMIN-work-dependencies | 2 | visual/current |
| 1366-PROJECT_MANAGER-work-dependencies | 2 | visual/layout |
| 1366-FINANCE_OFFICER-work-dependencies | 2 | visual/layout |
| 1366-FIELD_ENGINEER-work-dependencies | 2 | visual/layout |
| 1366-FIELD_ENGINEER-analytics | 2 | visual/layout |
| 1920-FINANCE_OFFICER-work-dependencies | 2 | visual/layout |
| 1920-FIELD_ENGINEER-work-dependencies | 2 | visual/layout |

### Local production comparison differences

| Capture | Different pixels | Directory |
|---|---|---|
| 1920-PLATFORM_ADMIN-work-zones | 310051 | visual/production |
| 1920-PLATFORM_ADMIN-analytics | 6608 | visual/production |
| 768-PLATFORM_ADMIN-zone-modal | 2583 | visual/production |
| 768-PLATFORM_ADMIN-work-zones | 2359 | visual/production |
| 768-PLATFORM_ADMIN-vendor-modal | 2197 | visual/production |
| 768-PLATFORM_ADMIN-project-modal | 1494 | visual/production |
| 1920-PLATFORM_ADMIN-overview | 1280 | visual/production |
| 768-PLATFORM_ADMIN-analytics_vendor-comparison | 1116 | visual/production |
| 768-PLATFORM_ADMIN-overview | 1100 | visual/production |
| 768-PLATFORM_ADMIN-analytics | 915 | visual/production |
| 768-PLATFORM_ADMIN-projects | 785 | visual/production |
| 390-PLATFORM_ADMIN-zone-modal | 476 | visual/production |
| 360-PLATFORM_ADMIN-zone-modal | 60 | visual/production |
| 1366-PLATFORM_ADMIN-zone-modal | 6 | visual/production |
| 1920-PLATFORM_ADMIN-zone-modal | 3 | visual/production |
| 390-PLATFORM_ADMIN-project-modal | 1 | visual/production |
| 360-PLATFORM_ADMIN-project-modal | 1 | visual/production |

The original Vite frontend ran on 5174 and Angular CLI on 3000 with the local API offline. Both used the supplied browser profile fallback, a fixed browser date, reduced motion and identical viewports. visual.mjs compares viewport PNGs with pixelmatch at threshold zero, including antialiasing. The first pass had 149 exact matches in 230 cases. The latest results below replace only the five work-zone captures with the Leaflet development remount retest and add ten login and quick-fill cases. 158 of 240 matched exactly. A matching redirect is a comparison of the destination screen.

These images do not certify complete pixel or workflow parity. The dashboard charts use a custom SVG implementation. Text rasterization, timing, external map tiles, focus and chart rendering can affect comparisons. This offline run excludes authenticated records. The later checks above cover details, roles, dark mode and selected modal states.

## Summary

| Viewport | Cases | Zero differences | Different pixels |
|---|---|---|---|
| 1920 × 1080 | 48 | 39 | 102560 |
| 1366 × 768 | 48 | 34 | 429 |
| 768 × 1024 | 48 | 36 | 689 |
| 390 × 844 | 48 | 3 | 21720 |
| 360 × 800 | 48 | 46 | 149 |

## Captures

Original images are in visual/before. Angular images and difference masks are in visual/after. For work-zones use visual/map-check. Login captures are in visual/login. The filenames use the case IDs below.

| Case | Observed destination | Different pixels |
|---|---|---|
| 1366-PLATFORM_ADMIN-unauthorized | /unauthorized | 0 |
| 1366-PLATFORM_ADMIN-overview | /overview | 18 |
| 1366-PLATFORM_ADMIN-projects | /projects | 0 |
| 1366-PLATFORM_ADMIN-work-zones | /work-zones | 137 |
| 1366-PLATFORM_ADMIN-work-allocation | /work-allocation | 0 |
| 1366-PLATFORM_ADMIN-work-dependencies | /work-dependencies | 0 |
| 1366-PLATFORM_ADMIN-my-work | /my-work | 0 |
| 1366-PLATFORM_ADMIN-vendors | /vendors | 0 |
| 1366-PLATFORM_ADMIN-workertrust | /workertrust | 0 |
| 1366-PLATFORM_ADMIN-intelligence | /intelligence | 0 |
| 1366-PLATFORM_ADMIN-quality-inspection | /quality-inspection | 4 |
| 1366-PLATFORM_ADMIN-human-review | /human-review | 0 |
| 1366-PLATFORM_ADMIN-corrective-actions | /corrective-actions | 0 |
| 1366-PLATFORM_ADMIN-my-corrective-actions | /my-corrective-actions | 0 |
| 1366-PLATFORM_ADMIN-evidence | /evidence | 4 |
| 1366-PLATFORM_ADMIN-milestones | /milestones | 0 |
| 1366-PLATFORM_ADMIN-analytics | /analytics | 0 |
| 1366-PLATFORM_ADMIN-analytics_vendors | /analytics/vendors | 0 |
| 1366-PLATFORM_ADMIN-analytics_vendor-comparison | /analytics/vendor-comparison | 0 |
| 1366-PLATFORM_ADMIN-analytics_projects | /analytics/projects | 0 |
| 1366-PLATFORM_ADMIN-audit-trail | /audit-trail | 0 |
| 1366-PLATFORM_ADMIN-audit-logs | /audit-logs | 0 |
| 1366-PLATFORM_ADMIN-reports | /reports | 46 |
| 1366-PLATFORM_ADMIN-users | /users | 0 |
| 1366-PLATFORM_ADMIN-profile | /profile | 0 |
| 1366-PLATFORM_ADMIN-missing | /missing | 0 |
| 1366-PROJECT_MANAGER-overview | /overview | 18 |
| 1366-PROJECT_MANAGER-my-work | /my-work | 0 |
| 1366-PROJECT_MANAGER-quality-inspection | /unauthorized | 0 |
| 1366-PROJECT_MANAGER-milestones | /milestones | 4 |
| 1366-PROJECT_MANAGER-profile | /profile | 4 |
| 1366-FIELD_ENGINEER-overview | /overview | 18 |
| 1366-FIELD_ENGINEER-my-work | /my-work | 0 |
| 1366-FIELD_ENGINEER-quality-inspection | /quality-inspection | 0 |
| 1366-FIELD_ENGINEER-milestones | /milestones | 4 |
| 1366-FIELD_ENGINEER-profile | /profile | 0 |
| 1366-FINANCE_OFFICER-overview | /overview | 18 |
| 1366-FINANCE_OFFICER-my-work | /unauthorized | 0 |
| 1366-FINANCE_OFFICER-quality-inspection | /unauthorized | 0 |
| 1366-FINANCE_OFFICER-milestones | /milestones | 0 |
| 1366-FINANCE_OFFICER-profile | /profile | 0 |
| 1366-VENDOR-overview | /unauthorized | 0 |
| 1366-VENDOR-my-work | /my-work | 0 |
| 1366-VENDOR-quality-inspection | /unauthorized | 0 |
| 1366-VENDOR-milestones | /milestones | 4 |
| 1366-VENDOR-profile | /profile | 2 |
| 1920-PLATFORM_ADMIN-unauthorized | /unauthorized | 0 |
| 1920-PLATFORM_ADMIN-overview | /overview | 10133 |
| 1920-PLATFORM_ADMIN-projects | /projects | 0 |
| 1920-PLATFORM_ADMIN-work-zones | /work-zones | 0 |
| 1920-PLATFORM_ADMIN-work-allocation | /work-allocation | 58243 |
| 1920-PLATFORM_ADMIN-work-dependencies | /work-dependencies | 0 |
| 1920-PLATFORM_ADMIN-my-work | /my-work | 0 |
| 1920-PLATFORM_ADMIN-vendors | /vendors | 0 |
| 1920-PLATFORM_ADMIN-workertrust | /workertrust | 0 |
| 1920-PLATFORM_ADMIN-intelligence | /intelligence | 16 |
| 1920-PLATFORM_ADMIN-quality-inspection | /quality-inspection | 15 |
| 1920-PLATFORM_ADMIN-human-review | /human-review | 0 |
| 1920-PLATFORM_ADMIN-corrective-actions | /corrective-actions | 0 |
| 1920-PLATFORM_ADMIN-my-corrective-actions | /my-corrective-actions | 0 |
| 1920-PLATFORM_ADMIN-evidence | /evidence | 2 |
| 1920-PLATFORM_ADMIN-milestones | /milestones | 0 |
| 1920-PLATFORM_ADMIN-analytics | /analytics | 3919 |
| 1920-PLATFORM_ADMIN-analytics_vendors | /analytics/vendors | 0 |
| 1920-PLATFORM_ADMIN-analytics_vendor-comparison | /analytics/vendor-comparison | 0 |
| 1920-PLATFORM_ADMIN-analytics_projects | /analytics/projects | 0 |
| 1920-PLATFORM_ADMIN-audit-trail | /audit-trail | 0 |
| 1920-PLATFORM_ADMIN-audit-logs | /audit-logs | 0 |
| 1920-PLATFORM_ADMIN-reports | /reports | 0 |
| 1920-PLATFORM_ADMIN-users | /users | 0 |
| 1920-PLATFORM_ADMIN-profile | /profile | 0 |
| 1920-PLATFORM_ADMIN-missing | /missing | 0 |
| 1920-PROJECT_MANAGER-overview | /overview | 10133 |
| 1920-PROJECT_MANAGER-my-work | /my-work | 0 |
| 1920-PROJECT_MANAGER-quality-inspection | /unauthorized | 0 |
| 1920-PROJECT_MANAGER-milestones | /milestones | 0 |
| 1920-PROJECT_MANAGER-profile | /profile | 0 |
| 1920-FIELD_ENGINEER-overview | /overview | 9966 |
| 1920-FIELD_ENGINEER-my-work | /my-work | 0 |
| 1920-FIELD_ENGINEER-quality-inspection | /quality-inspection | 0 |
| 1920-FIELD_ENGINEER-milestones | /milestones | 0 |
| 1920-FIELD_ENGINEER-profile | /profile | 0 |
| 1920-FINANCE_OFFICER-overview | /overview | 10133 |
| 1920-FINANCE_OFFICER-my-work | /unauthorized | 0 |
| 1920-FINANCE_OFFICER-quality-inspection | /unauthorized | 0 |
| 1920-FINANCE_OFFICER-milestones | /milestones | 0 |
| 1920-FINANCE_OFFICER-profile | /profile | 0 |
| 1920-VENDOR-overview | /unauthorized | 0 |
| 1920-VENDOR-my-work | /my-work | 0 |
| 1920-VENDOR-quality-inspection | /unauthorized | 0 |
| 1920-VENDOR-milestones | /milestones | 0 |
| 1920-VENDOR-profile | /profile | 0 |
| 768-PLATFORM_ADMIN-unauthorized | /unauthorized | 0 |
| 768-PLATFORM_ADMIN-overview | /overview | 47 |
| 768-PLATFORM_ADMIN-projects | /projects | 0 |
| 768-PLATFORM_ADMIN-work-zones | /work-zones | 10 |
| 768-PLATFORM_ADMIN-work-allocation | /work-allocation | 0 |
| 768-PLATFORM_ADMIN-work-dependencies | /work-dependencies | 0 |
| 768-PLATFORM_ADMIN-my-work | /my-work | 30 |
| 768-PLATFORM_ADMIN-vendors | /vendors | 16 |
| 768-PLATFORM_ADMIN-workertrust | /workertrust | 0 |
| 768-PLATFORM_ADMIN-intelligence | /intelligence | 0 |
| 768-PLATFORM_ADMIN-quality-inspection | /quality-inspection | 0 |
| 768-PLATFORM_ADMIN-human-review | /human-review | 0 |
| 768-PLATFORM_ADMIN-corrective-actions | /corrective-actions | 0 |
| 768-PLATFORM_ADMIN-my-corrective-actions | /my-corrective-actions | 0 |
| 768-PLATFORM_ADMIN-evidence | /evidence | 10 |
| 768-PLATFORM_ADMIN-milestones | /milestones | 0 |
| 768-PLATFORM_ADMIN-analytics | /analytics | 0 |
| 768-PLATFORM_ADMIN-analytics_vendors | /analytics/vendors | 0 |
| 768-PLATFORM_ADMIN-analytics_vendor-comparison | /analytics/vendor-comparison | 0 |
| 768-PLATFORM_ADMIN-analytics_projects | /analytics/projects | 0 |
| 768-PLATFORM_ADMIN-audit-trail | /audit-trail | 0 |
| 768-PLATFORM_ADMIN-audit-logs | /audit-logs | 0 |
| 768-PLATFORM_ADMIN-reports | /reports | 87 |
| 768-PLATFORM_ADMIN-users | /users | 0 |
| 768-PLATFORM_ADMIN-profile | /profile | 0 |
| 768-PLATFORM_ADMIN-missing | /missing | 0 |
| 768-PROJECT_MANAGER-overview | /overview | 4 |
| 768-PROJECT_MANAGER-my-work | /my-work | 30 |
| 768-PROJECT_MANAGER-quality-inspection | /unauthorized | 0 |
| 768-PROJECT_MANAGER-milestones | /milestones | 0 |
| 768-PROJECT_MANAGER-profile | /profile | 0 |
| 768-FIELD_ENGINEER-overview | /overview | 47 |
| 768-FIELD_ENGINEER-my-work | /my-work | 30 |
| 768-FIELD_ENGINEER-quality-inspection | /quality-inspection | 0 |
| 768-FIELD_ENGINEER-milestones | /milestones | 0 |
| 768-FIELD_ENGINEER-profile | /profile | 0 |
| 768-FINANCE_OFFICER-overview | /overview | 0 |
| 768-FINANCE_OFFICER-my-work | /unauthorized | 0 |
| 768-FINANCE_OFFICER-quality-inspection | /unauthorized | 0 |
| 768-FINANCE_OFFICER-milestones | /milestones | 0 |
| 768-FINANCE_OFFICER-profile | /profile | 0 |
| 768-VENDOR-overview | /unauthorized | 0 |
| 768-VENDOR-my-work | /my-work | 30 |
| 768-VENDOR-quality-inspection | /unauthorized | 0 |
| 768-VENDOR-milestones | /milestones | 0 |
| 768-VENDOR-profile | /profile | 0 |
| 390-PLATFORM_ADMIN-unauthorized | /unauthorized | 241 |
| 390-PLATFORM_ADMIN-overview | /overview | 176 |
| 390-PLATFORM_ADMIN-projects | /projects | 265 |
| 390-PLATFORM_ADMIN-work-zones | /work-zones | 0 |
| 390-PLATFORM_ADMIN-work-allocation | /work-allocation | 896 |
| 390-PLATFORM_ADMIN-work-dependencies | /work-dependencies | 273 |
| 390-PLATFORM_ADMIN-my-work | /my-work | 238 |
| 390-PLATFORM_ADMIN-vendors | /vendors | 295 |
| 390-PLATFORM_ADMIN-workertrust | /workertrust | 811 |
| 390-PLATFORM_ADMIN-intelligence | /intelligence | 423 |
| 390-PLATFORM_ADMIN-quality-inspection | /quality-inspection | 738 |
| 390-PLATFORM_ADMIN-human-review | /human-review | 456 |
| 390-PLATFORM_ADMIN-corrective-actions | /corrective-actions | 266 |
| 390-PLATFORM_ADMIN-my-corrective-actions | /my-corrective-actions | 1072 |
| 390-PLATFORM_ADMIN-evidence | /evidence | 554 |
| 390-PLATFORM_ADMIN-milestones | /milestones | 628 |
| 390-PLATFORM_ADMIN-analytics | /analytics | 348 |
| 390-PLATFORM_ADMIN-analytics_vendors | /analytics/vendors | 543 |
| 390-PLATFORM_ADMIN-analytics_vendor-comparison | /analytics/vendor-comparison | 354 |
| 390-PLATFORM_ADMIN-analytics_projects | /analytics/projects | 252 |
| 390-PLATFORM_ADMIN-audit-trail | /audit-trail | 672 |
| 390-PLATFORM_ADMIN-audit-logs | /audit-logs | 672 |
| 390-PLATFORM_ADMIN-reports | /reports | 481 |
| 390-PLATFORM_ADMIN-users | /users | 328 |
| 390-PLATFORM_ADMIN-profile | /profile | 765 |
| 390-PLATFORM_ADMIN-missing | /missing | 40 |
| 390-PROJECT_MANAGER-overview | /overview | 662 |
| 390-PROJECT_MANAGER-my-work | /my-work | 238 |
| 390-PROJECT_MANAGER-quality-inspection | /unauthorized | 276 |
| 390-PROJECT_MANAGER-milestones | /milestones | 628 |
| 390-PROJECT_MANAGER-profile | /profile | 796 |
| 390-FIELD_ENGINEER-overview | /overview | 504 |
| 390-FIELD_ENGINEER-my-work | /my-work | 238 |
| 390-FIELD_ENGINEER-quality-inspection | /quality-inspection | 738 |
| 390-FIELD_ENGINEER-milestones | /milestones | 628 |
| 390-FIELD_ENGINEER-profile | /profile | 802 |
| 390-FINANCE_OFFICER-overview | /overview | 178 |
| 390-FINANCE_OFFICER-my-work | /unauthorized | 295 |
| 390-FINANCE_OFFICER-quality-inspection | /unauthorized | 295 |
| 390-FINANCE_OFFICER-milestones | /milestones | 628 |
| 390-FINANCE_OFFICER-profile | /profile | 674 |
| 390-VENDOR-overview | /unauthorized | 299 |
| 390-VENDOR-my-work | /my-work | 238 |
| 390-VENDOR-quality-inspection | /unauthorized | 299 |
| 390-VENDOR-milestones | /milestones | 628 |
| 390-VENDOR-profile | /profile | 889 |
| 360-PLATFORM_ADMIN-unauthorized | /unauthorized | 0 |
| 360-PLATFORM_ADMIN-overview | /overview | 0 |
| 360-PLATFORM_ADMIN-projects | /projects | 0 |
| 360-PLATFORM_ADMIN-work-zones | /work-zones | 0 |
| 360-PLATFORM_ADMIN-work-allocation | /work-allocation | 0 |
| 360-PLATFORM_ADMIN-work-dependencies | /work-dependencies | 0 |
| 360-PLATFORM_ADMIN-my-work | /my-work | 0 |
| 360-PLATFORM_ADMIN-vendors | /vendors | 0 |
| 360-PLATFORM_ADMIN-workertrust | /workertrust | 0 |
| 360-PLATFORM_ADMIN-intelligence | /intelligence | 0 |
| 360-PLATFORM_ADMIN-quality-inspection | /quality-inspection | 0 |
| 360-PLATFORM_ADMIN-human-review | /human-review | 0 |
| 360-PLATFORM_ADMIN-corrective-actions | /corrective-actions | 0 |
| 360-PLATFORM_ADMIN-my-corrective-actions | /my-corrective-actions | 0 |
| 360-PLATFORM_ADMIN-evidence | /evidence | 0 |
| 360-PLATFORM_ADMIN-milestones | /milestones | 0 |
| 360-PLATFORM_ADMIN-analytics | /analytics | 0 |
| 360-PLATFORM_ADMIN-analytics_vendors | /analytics/vendors | 0 |
| 360-PLATFORM_ADMIN-analytics_vendor-comparison | /analytics/vendor-comparison | 0 |
| 360-PLATFORM_ADMIN-analytics_projects | /analytics/projects | 0 |
| 360-PLATFORM_ADMIN-audit-trail | /audit-trail | 0 |
| 360-PLATFORM_ADMIN-audit-logs | /audit-logs | 0 |
| 360-PLATFORM_ADMIN-reports | /reports | 0 |
| 360-PLATFORM_ADMIN-users | /users | 0 |
| 360-PLATFORM_ADMIN-profile | /profile | 0 |
| 360-PLATFORM_ADMIN-missing | /missing | 0 |
| 360-PROJECT_MANAGER-overview | /overview | 0 |
| 360-PROJECT_MANAGER-my-work | /my-work | 0 |
| 360-PROJECT_MANAGER-quality-inspection | /unauthorized | 0 |
| 360-PROJECT_MANAGER-milestones | /milestones | 0 |
| 360-PROJECT_MANAGER-profile | /profile | 0 |
| 360-FIELD_ENGINEER-overview | /overview | 1 |
| 360-FIELD_ENGINEER-my-work | /my-work | 0 |
| 360-FIELD_ENGINEER-quality-inspection | /quality-inspection | 0 |
| 360-FIELD_ENGINEER-milestones | /milestones | 0 |
| 360-FIELD_ENGINEER-profile | /profile | 0 |
| 360-FINANCE_OFFICER-overview | /overview | 0 |
| 360-FINANCE_OFFICER-my-work | /unauthorized | 0 |
| 360-FINANCE_OFFICER-quality-inspection | /unauthorized | 0 |
| 360-FINANCE_OFFICER-milestones | /milestones | 0 |
| 360-FINANCE_OFFICER-profile | /profile | 0 |
| 360-VENDOR-overview | /unauthorized | 0 |
| 360-VENDOR-my-work | /my-work | 0 |
| 360-VENDOR-quality-inspection | /unauthorized | 0 |
| 360-VENDOR-milestones | /milestones | 0 |
| 360-VENDOR-profile | /profile | 0 |
| 1366-login | /login | 0 |
| 1366-quick-fill | /login | 148 |
| 1920-login | /login | 0 |
| 1920-quick-fill | /login | 0 |
| 768-login | /login | 0 |
| 768-quick-fill | /login | 348 |
| 390-login | /login | 0 |
| 390-quick-fill | /login | 0 |
| 360-login | /login | 0 |
| 360-quick-fill | /login | 148 |

## Earlier authenticated frontend comparison

In the authenticated capture run, 306 of 345 pairs matched exactly. 0 cases recorded browser exceptions or capture errors. 90 cases included at least one HTTP error or access denial. 0 pairs ended at different paths. The original Vite production preview on 5175 and Angular development build on 3000 shared the .NET API on 8080 and the same initial SQL Server records. Both sessions were established by real login requests. This early API build did not yet include quality, review or finance routes. Some shared fallbacks and permission-denied screens matched exactly. The results cannot establish parity of the underlying services.

The admin run includes seeded project, vendor and assignment details. Four other roles each cover nine paths. Review detail was excluded from this run. See live-visual.mjs, visual/live/results.json and the matching -react.png and -angular.png files in visual/live. The comparison includes antialiasing and uses a zero pixelmatch threshold. Both pages had reduced motion and the same fixed browser clock.

| Width | Cases | Exact | Browser or capture errors | HTTP error cases | Different paths |
|---|---|---|---|---|---|
| 1920 | 69 | 46 | 0 | 18 | 0 |
| 1366 | 69 | 59 | 0 | 18 | 0 |
| 768 | 69 | 66 | 0 | 18 | 0 |
| 390 | 69 | 67 | 0 | 18 | 0 |
| 360 | 69 | 68 | 0 | 18 | 0 |

### Remaining authenticated differences

| Capture | Different pixels |
|---|---|
| 1920-FIELD_ENGINEER-overview | 12254 |
| 1920-FINANCE_OFFICER-overview | 10184 |
| 1920-PROJECT_MANAGER-overview | 10165 |
| 1920-PLATFORM_ADMIN-overview | 9909 |
| 1920-FIELD_ENGINEER-milestones | 4565 |
| 1920-VENDOR-milestones | 4449 |
| 1920-FIELD_ENGINEER-quality-inspection | 3932 |
| 1920-PLATFORM_ADMIN-analytics | 3919 |
| 1920-FIELD_ENGINEER-projects | 3549 |
| 1920-FIELD_ENGINEER-profile | 3429 |
| 1920-VENDOR-profile | 3113 |
| 1920-VENDOR-work-allocation | 2801 |
| 1920-FIELD_ENGINEER-work-allocation | 2789 |
| 1920-VENDOR-my-work | 2687 |
| 1920-VENDOR-projects | 2468 |
| 1920-FIELD_ENGINEER-human-review | 2423 |
| 1920-FIELD_ENGINEER-vendors | 1423 |
| 1920-VENDOR-vendors | 1224 |
| 1920-FIELD_ENGINEER-my-work | 1223 |
| 1920-VENDOR-overview | 379 |
| 1920-VENDOR-quality-inspection | 379 |
| 1920-VENDOR-human-review | 379 |
| 768-PLATFORM_ADMIN-work-zones | 158 |
| 1920-PLATFORM_ADMIN-work-zones | 150 |
| 1366-PLATFORM_ADMIN-quality-inspection | 31 |
| 1366-PROJECT_MANAGER-quality-inspection | 31 |
| 768-PLATFORM_ADMIN-evidence | 6 |
| 1366-PLATFORM_ADMIN-human-review | 4 |
| 1366-PLATFORM_ADMIN-evidence | 4 |
| 1366-VENDOR-profile | 4 |
| 768-PLATFORM_ADMIN-overview | 4 |
| 390-PROJECT_MANAGER-overview | 3 |
| 1366-PLATFORM_ADMIN-work-dependencies | 2 |
| 1366-PROJECT_MANAGER-milestones | 2 |
| 1366-FINANCE_OFFICER-profile | 2 |
| 1366-FIELD_ENGINEER-milestones | 2 |
| 1366-VENDOR-milestones | 2 |
| 390-FINANCE_OFFICER-overview | 1 |
| 360-FINANCE_OFFICER-overview | 1 |

## Production retest after chart alignment changes

A separate production retest revisited all 110 differing routes. 68 pairs matched exactly, 25 differed by 1 to 100 pixels and 17 had larger differences. There were 0 capture or browser errors and 0 different final paths. These results are separate because the retest used full page loads and longer waits in both production builds. The historical route matrix remains unchanged.

The retest uses the original API destination for each pair. production-recheck.mjs uses 5175 and 5187, including the same QA routing for cases that previously used 8084. Changes included constraining the inner SVG wrapper to the rounded chart width, matching pie-label alignment and rounding connector coordinates. Tile counts and visible text comparisons are in visual/recheck/results.json. During the earlier 1920 ? 1080 production comparison, the React work zone screen had 282,116 gray pixels at RGB 221, 221, 221 and Angular had one. This was consistent with delayed tile loading. No screenshot pixels were masked.

| Capture | Different pixels | Directory |
|---|---|---|
| 1920-FIELD_ENGINEER-workertrust | 83602 | visual/recheck |
| 1920-VENDOR-work-allocation | 60991 | visual/recheck |
| 768-FIELD_ENGINEER-workertrust | 29176 | visual/recheck |
| 360-PLATFORM_ADMIN-intelligence | 19969 | visual/recheck |
| 1920-VENDOR-intelligence | 3977 | visual/recheck |
| 1920-VENDOR-work-dependencies | 3279 | visual/recheck |
| 1920-FINANCE_OFFICER-reports | 2675 | visual/recheck |
| 1366-VENDOR-analytics_vendor-comparison | 1761 | visual/recheck |
| 1366-FIELD_ENGINEER-work-dependencies | 1300 | visual/recheck |
| 768-FINANCE_OFFICER-work-zones | 1198 | visual/recheck |
| 390-FIELD_ENGINEER-audit-trail | 1181 | visual/recheck |
| 768-PROJECT_MANAGER-work-zones | 1043 | visual/recheck |
| 360-FIELD_ENGINEER-workertrust | 585 | visual/recheck |
| 360-FIELD_ENGINEER-reports | 381 | visual/recheck |
| 390-FIELD_ENGINEER-evidence | 301 | visual/recheck |
| 1366-FINANCE_OFFICER-work-zones | 245 | visual/recheck |
| 1920-PLATFORM_ADMIN-work-zones | 150 | visual/recheck |
| 1920-PROJECT_MANAGER-work-zones | 99 | visual/recheck |
| 1920-FIELD_ENGINEER-work-zones | 99 | visual/recheck |
| 1366-PLATFORM_ADMIN-work-zones | 74 | visual/recheck |
| 1366-FIELD_ENGINEER-work-zones | 29 | visual/recheck |
| 1366-PROJECT_MANAGER-work-zones | 28 | visual/recheck |
| 768-PROJECT_MANAGER-overview | 26 | visual/recheck |
| 768-FINANCE_OFFICER-overview | 26 | visual/recheck |
| 1920-PLATFORM_ADMIN-overview | 25 | visual/recheck |
| 1920-PROJECT_MANAGER-overview | 25 | visual/recheck |
| 1920-FINANCE_OFFICER-overview | 25 | visual/recheck |
| 1920-FIELD_ENGINEER-overview | 25 | visual/recheck |
| 1366-PROJECT_MANAGER-overview | 22 | visual/recheck |
| 1366-FINANCE_OFFICER-overview | 22 | visual/recheck |
| 1366-PROJECT_MANAGER-analytics_vendors | 8 | visual/recheck |
| 1366-VENDOR-analytics_vendors | 8 | visual/recheck |
| 1920-PROJECT_MANAGER-intelligence | 8 | visual/recheck |
| 1366-PLATFORM_ADMIN-overview | 7 | visual/recheck |
| 1920-FINANCE_OFFICER-work-zones | 6 | visual/recheck |
| 1366-PLATFORM_ADMIN-evidence | 4 | visual/recheck |
| 1366-FINANCE_OFFICER-profile | 2 | visual/recheck |
| 1920-PLATFORM_ADMIN-work-dependencies | 2 | visual/recheck |
| 1366-PROJECT_MANAGER-work-dependencies | 2 | visual/recheck |
| 1366-PROJECT_MANAGER-analytics | 2 | visual/recheck |
| 1920-FINANCE_OFFICER-work-dependencies | 2 | visual/recheck |
| 360-PROJECT_MANAGER-overview | 1 | visual/recheck |

The five larger text mismatches were investigated again in visual/textcheck. After waiting 4.5 seconds, three were exact, one WorkerTrust case differed by 22 pixels and one still had a different personnel count. The headcount query now distinguishes an empty project ID from an omitted filter. Four repeated 768 ? 1024 FIELD_ENGINEER cases after that correction matched exactly. See visual/headcount-final/results.json. The earlier results above are preserved.
