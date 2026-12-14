> **14 December 2026 update** | [SQL Server verification](SQL_SERVER_VERIFICATION.md) supersedes the earlier database, persistence, fallback and test status below. Earlier screenshots and parity counts are baseline evidence only. The current Angular build requires a real login. Historical data remains pending approval.

# Feature coverage

The original route manifest is implemented with Angular Router. The renderer uses generated JavaScript view functions, Angular Signals and Renderer2. Child view functions are not individual Angular template components. Converted means source translated, with functional parity still open. Some supplied screens use local fallback records, which can conceal missing or failing HTTP calls.

## Server features

| Spring controller | Contracts | Matching routes | Paths exercised |
|---|---|---|---|
| AuditController | 9 | 9 | 9 |
| AiProcessingController | 4 | 4 | 4 |
| OperationalAnalyticsController | 5 | 5 | 5 |
| ProjectAnalyticsController | 3 | 3 | 3 |
| ReportExportController | 7 | 7 | 7 |
| ScoringConfigurationController | 10 | 10 | 10 |
| VendorAnalyticsController | 5 | 5 | 5 |
| AuthController | 5 | 5 | 5 |
| UserController | 5 | 5 | 5 |
| DashboardController | 8 | 8 | 8 |
| EvidenceController | 8 | 8 | 8 |
| FinanceReviewController | 7 | 7 | 7 |
| PaymentAuthorizationController | 4 | 4 | 4 |
| ProjectMilestoneController | 10 | 10 | 10 |
| VendorAgreementController | 5 | 5 | 5 |
| VendorPaymentRequestController | 5 | 5 | 5 |
| HealthController | 1 | 1 | 1 |
| CorrectiveActionController | 14 | 14 | 14 |
| HumanReviewController | 14 | 14 | 14 |
| PhysicalMeasurementController | 8 | 8 | 8 |
| ContractIntelligenceController | 15 | 15 | 15 |
| DefectIntelligenceController | 8 | 8 | 8 |
| IntelligenceSuiteController | 1 | 1 | 1 |
| PredictiveRiskController | 6 | 6 | 6 |
| ProjectController | 16 | 16 | 16 |
| QualityInspectionController | 6 | 6 | 6 |
| VendorController | 10 | 10 | 10 |
| WorkAssignmentController | 9 | 9 | 9 |
| WorkDependencyController | 6 | 6 | 6 |
| WorkerTrustController | 44 | 44 | 44 |
| WorkZoneController | 5 | 5 | 5 |

## Original route guards

The root redirects to /overview. An empty permission means no additional permission guard. /login and /unauthorized are public. The fallback route is protected.

| Original path | Page | Permission |
|---|---|---|
| /login | LoginPage |  |
| /unauthorized | UnauthorizedPage |  |
| /overview | OverviewPage | VIEW_OVERVIEW |
| /projects | ProjectsPage | VIEW_PROJECTS |
| /projects/:id | ProjectDetailPage | VIEW_PROJECTS |
| /projects/:id/activity | ProjectActivityPage | VIEW_PROJECTS |
| /work-zones | WorkZonesPage | VIEW_WORK_ZONES |
| /work-allocation | WorkAllocationPage | VIEW_ASSIGNED_WORK |
| /work-allocation/:id | WorkAssignmentDetailPage | VIEW_ASSIGNED_WORK |
| /work-assignments/:id | WorkAssignmentDetailPage | VIEW_ASSIGNED_WORK |
| /work-dependencies | WorkDependenciesPage | DEPENDENCY_VIEW |
| /my-work | VendorWorkPage | VIEW_ASSIGNED_WORK |
| /vendors | VendorsPage | VENDOR_VIEW |
| /vendors/:id | VendorDetailPage | VENDOR_VIEW |
| /vendors/:id/activity | VendorActivityPage | VIEW_ASSIGNED_WORK |
| /workertrust | WorkerTrustDashboardPage | WORKER_VIEW |
| /intelligence | IntelligenceSuitePage | VIEW_PROJECTS |
| /quality-inspection | QualityInspectionPage | REVIEW_EVIDENCE |
| /human-review | HumanReviewQueuePage | REVIEW_EVIDENCE |
| /human-review/:reviewId | InspectionWorkspacePage | REVIEW_EVIDENCE |
| /corrective-actions | CorrectiveActionsPage | REVIEW_EVIDENCE |
| /my-corrective-actions | VendorCorrectiveActionsPage | VIEW_ASSIGNED_WORK |
| /evidence | EvidencePage | SUBMIT_EVIDENCE |
| /milestones | MilestonesPage | VIEW_MILESTONES |
| /analytics | AnalyticsPage | VIEW_ANALYTICS |
| /analytics/vendors | VendorAnalyticsDirectoryPage | VIEW_ANALYTICS |
| /analytics/vendors/:id | VendorPerformanceDetailPage | VIEW_ANALYTICS |
| /analytics/vendor-comparison | VendorComparisonPage | VIEW_ANALYTICS |
| /analytics/projects | ProjectAnalyticsPage | VIEW_ANALYTICS |
| /audit-trail | AuditTrailPage | VIEW_AUDIT_TRAIL |
| /audit-logs | AuditTrailPage | VIEW_AUDIT_TRAIL |
| /reports | ReportsPage | EXPORT_REPORTS |
| /users | UserManagementPage | MANAGE_USERS |
| /profile | ProfilePage |  |
| /* | NotFoundPage |  |

## Client files

| Original relative to frontend/src | Target | Status |
|---|---|---|
| App.tsx | frontend/src/main.ts | Converted |
| auth/AuthContext.ts | frontend/src/page.ts | Converted |
| auth/AuthProvider.tsx | frontend/src/auth/AuthProvider.js | Converted |
| auth/PermissionGuard.tsx | frontend/src/auth/PermissionGuard.js | Converted |
| auth/ProtectedRoute.tsx | frontend/src/auth/ProtectedRoute.js | Converted |
| auth/RoleGuard.tsx | frontend/src/auth/RoleGuard.js | Converted |
| auth/auth.test.ts | frontend/src/auth/auth.test.ts | Vitest passed |
| auth/authTypes.ts | frontend/src/auth/authTypes.js | Converted |
| auth/useAuth.ts | frontend/src/page.ts | Converted |
| components/common/BrandLogo.tsx | frontend/src/components/common/BrandLogo.js | Converted |
| components/common/EmptyState.tsx | frontend/src/components/common/EmptyState.js | Converted |
| components/common/FilterBar.tsx | frontend/src/components/common/FilterBar.js | Converted |
| components/common/Modal.tsx | frontend/src/components/common/Modal.js | Converted |
| components/common/PageHeader.tsx | frontend/src/components/common/PageHeader.js | Converted |
| components/common/SearchInput.tsx | frontend/src/components/common/SearchInput.js | Converted |
| components/common/StatusBadge.tsx | frontend/src/components/common/StatusBadge.js | Converted |
| components/common/ThemeSwitcher.tsx | frontend/src/components/common/ThemeSwitcher.js | Converted |
| components/dashboard/ActivityTimeline.tsx | frontend/src/components/dashboard/ActivityTimeline.js | Converted |
| components/dashboard/AssignmentStatusChart.tsx | frontend/src/components/dashboard/AssignmentStatusChart.js | Converted |
| components/dashboard/DashboardFilters.tsx | frontend/src/components/dashboard/DashboardFilters.js | Converted |
| components/dashboard/DashboardSkeleton.tsx | frontend/src/components/dashboard/DashboardSkeleton.js | Converted |
| components/dashboard/DependencyMonitor.tsx | frontend/src/components/dashboard/DependencyMonitor.js | Converted |
| components/dashboard/InfrastructureOverview.tsx | frontend/src/components/dashboard/InfrastructureOverview.js | Converted |
| components/dashboard/MetricCard.tsx | frontend/src/components/dashboard/MetricCard.js | Converted |
| components/dashboard/ProjectProgressList.tsx | frontend/src/components/dashboard/ProjectProgressList.js | Converted |
| components/dashboard/RecentActivityTimeline.tsx | frontend/src/components/dashboard/RecentActivityTimeline.js | Converted |
| components/dashboard/VendorPerformancePreview.tsx | frontend/src/components/dashboard/VendorPerformancePreview.js | Converted |
| components/dashboard/VendorWorkloadTable.tsx | frontend/src/components/dashboard/VendorWorkloadTable.js | Converted |
| components/dashboard/WorkZoneTable.tsx | frontend/src/components/dashboard/WorkZoneTable.js | Converted |
| components/evidence/EvidenceGallery.tsx | frontend/src/components/evidence/EvidenceGallery.js | Converted |
| components/evidence/EvidenceIntegrityIndicator.tsx | frontend/src/components/evidence/EvidenceIntegrityIndicator.js | Converted |
| components/evidence/EvidencePreviewModal.tsx | frontend/src/components/evidence/EvidencePreviewModal.js | Converted |
| components/evidence/EvidenceUploadPanel.tsx | frontend/src/components/evidence/EvidenceUploadPanel.js | Converted |
| components/index.ts | frontend/src/components/index.js | Converted |
| components/layout/AppSidebar.tsx | frontend/src/components/layout/AppSidebar.js | Converted |
| components/layout/MobileBottomNav.tsx | frontend/src/components/layout/MobileBottomNav.js | Converted |
| components/layout/PageContainer.tsx | frontend/src/components/layout/PageContainer.js | Converted |
| components/layout/TopNavbar.tsx | frontend/src/components/layout/TopNavbar.js | Converted |
| components/maps/WorkZoneMap.tsx | frontend/src/components/maps/WorkZoneMap.js | Converted |
| context/ThemeContext.tsx | frontend/src/context/ThemeContext.js | Converted |
| data/fallbackAssignments.ts | frontend/src/data/fallbackAssignments.js | Converted |
| data/fallbackDashboard.ts | frontend/src/data/fallbackDashboard.js | Converted |
| data/fallbackProjects.ts | frontend/src/data/fallbackProjects.js | Converted |
| data/fallbackVendors.ts | frontend/src/data/fallbackVendors.js | Converted |
| data/fallbackWorkZones.ts | frontend/src/data/fallbackWorkZones.js | Converted |
| data/mockAssignments.ts | frontend/src/data/mockAssignments.js | Converted |
| data/mockAuditEvents.ts | frontend/src/data/mockAuditEvents.js | Converted |
| data/mockEvidence.ts | frontend/src/data/mockEvidence.js | Converted |
| data/mockInspections.ts | frontend/src/data/mockInspections.js | Converted |
| data/mockIntelligence.ts | frontend/src/data/mockIntelligence.js | Converted |
| data/mockMilestones.ts | frontend/src/data/mockMilestones.js | Converted |
| data/mockProjects.ts | frontend/src/data/mockProjects.js | Converted |
| data/mockVendors.ts | frontend/src/data/mockVendors.js | Converted |
| data/mockWorkZones.ts | frontend/src/data/mockWorkZones.js | Converted |
| hooks/index.ts | frontend/src/hooks/index.js | Converted |
| layouts/DashboardLayout.tsx | frontend/src/layouts/DashboardLayout.js | Converted |
| layouts/index.ts | frontend/src/layouts/index.js | Converted |
| main.tsx | frontend/src/main.ts | Converted |
| pages/AnalyticsPage.tsx | frontend/src/pages/AnalyticsPage.js | Converted |
| pages/AuditTrailPage.tsx | frontend/src/pages/AuditTrailPage.js | Converted |
| pages/CorrectiveActionsPage.tsx | frontend/src/pages/CorrectiveActionsPage.js | Converted |
| pages/EvidencePage.tsx | frontend/src/pages/EvidencePage.js | Converted |
| pages/HumanReviewQueuePage.tsx | frontend/src/pages/HumanReviewQueuePage.js | Converted |
| pages/InspectionWorkspacePage.tsx | frontend/src/pages/InspectionWorkspacePage.js | Converted |
| pages/LandingPage.tsx | frontend/src/pages/LandingPage.js | Converted |
| pages/LoginPage.tsx | frontend/src/pages/LoginPage.js | Converted |
| pages/MilestonesPage.tsx | frontend/src/pages/MilestonesPage.js | Converted |
| pages/NotFoundPage.tsx | frontend/src/pages/NotFoundPage.js | Converted |
| pages/OverviewPage.tsx | frontend/src/pages/OverviewPage.js | Converted |
| pages/ProfilePage.tsx | frontend/src/pages/ProfilePage.js | Converted |
| pages/ProjectActivityPage.tsx | frontend/src/pages/ProjectActivityPage.js | Converted |
| pages/ProjectAnalyticsPage.tsx | frontend/src/pages/ProjectAnalyticsPage.js | Converted |
| pages/ProjectDetailPage.tsx | frontend/src/pages/ProjectDetailPage.js | Converted |
| pages/ProjectsPage.tsx | frontend/src/pages/ProjectsPage.js | Converted |
| pages/QualityInspectionPage.tsx | frontend/src/pages/QualityInspectionPage.js | Converted |
| pages/ReportsPage.tsx | frontend/src/pages/ReportsPage.js | Converted |
| pages/UnauthorizedPage.tsx | frontend/src/pages/UnauthorizedPage.js | Converted |
| pages/UserManagementPage.tsx | frontend/src/pages/UserManagementPage.js | Converted |
| pages/VendorActivityPage.tsx | frontend/src/pages/VendorActivityPage.js | Converted |
| pages/VendorAnalyticsDirectoryPage.tsx | frontend/src/pages/VendorAnalyticsDirectoryPage.js | Converted |
| pages/VendorComparisonPage.tsx | frontend/src/pages/VendorComparisonPage.js | Converted |
| pages/VendorCorrectiveActionsPage.tsx | frontend/src/pages/VendorCorrectiveActionsPage.js | Converted |
| pages/VendorDetailPage.tsx | frontend/src/pages/VendorDetailPage.js | Converted |
| pages/VendorPerformanceDetailPage.tsx | frontend/src/pages/VendorPerformanceDetailPage.js | Converted |
| pages/VendorWorkPage.tsx | frontend/src/pages/VendorWorkPage.js | Converted |
| pages/VendorsPage.tsx | frontend/src/pages/VendorsPage.js | Converted |
| pages/WorkAllocationPage.tsx | frontend/src/pages/WorkAllocationPage.js | Converted |
| pages/WorkAssignmentDetailPage.tsx | frontend/src/pages/WorkAssignmentDetailPage.js | Converted |
| pages/WorkDependenciesPage.tsx | frontend/src/pages/WorkDependenciesPage.js | Converted |
| pages/WorkZonesPage.tsx | frontend/src/pages/WorkZonesPage.js | Converted |
| pages/intelligence/IntelligenceSuitePage.tsx | frontend/src/pages/intelligence/IntelligenceSuitePage.js | Converted |
| pages/intelligence/components/ContractUploadModal.tsx | frontend/src/pages/intelligence/components/ContractUploadModal.js | Converted |
| pages/intelligence/components/DefectDetailModal.tsx | frontend/src/pages/intelligence/components/DefectDetailModal.js | Converted |
| pages/intelligence/components/RecordMeasurementModal.tsx | frontend/src/pages/intelligence/components/RecordMeasurementModal.js | Converted |
| pages/intelligence/components/RiskAlertDetailModal.tsx | frontend/src/pages/intelligence/components/RiskAlertDetailModal.js | Converted |
| pages/intelligence/components/WaiverModal.tsx | frontend/src/pages/intelligence/components/WaiverModal.js | Converted |
| pages/workertrust/WorkerDetailModal.tsx | frontend/src/pages/workertrust/WorkerDetailModal.js | Converted |
| pages/workertrust/WorkerTrustDashboardPage.tsx | frontend/src/pages/workertrust/WorkerTrustDashboardPage.js | Converted |
| routes/index.tsx | frontend/src/routes.ts | Converted |
| services/aiVisionService.ts | frontend/src/services/aiVisionService.js | Converted |
| services/analyticsService.ts | frontend/src/services/analyticsService.js | Converted |
| services/api.ts | frontend/src/services/api.js | Converted |
| services/auditService.ts | frontend/src/services/auditService.js | Converted |
| services/authService.ts | frontend/src/services/authService.js | Converted |
| services/dashboardService.ts | frontend/src/services/dashboardService.js | Converted |
| services/evidenceService.ts | frontend/src/services/evidenceService.js | Converted |
| services/humanReviewService.ts | frontend/src/services/humanReviewService.js | Converted |
| services/intelligenceService.ts | frontend/src/services/intelligenceService.js | Converted |
| services/projectService.ts | frontend/src/services/projectService.js | Converted |
| services/userService.ts | frontend/src/services/userService.js | Converted |
| services/vendorService.ts | frontend/src/services/vendorService.js | Converted |
| services/workAssignmentService.ts | frontend/src/services/workAssignmentService.js | Converted |
| services/workDependencyService.ts | frontend/src/services/workDependencyService.js | Converted |
| services/workZoneService.ts | frontend/src/services/workZoneService.js | Converted |
| services/workertrustService.ts | frontend/src/services/workertrustService.js | Converted |
| tests/analytics.test.ts | frontend/src/tests/analytics.test.ts | Vitest passed |
| tests/dashboard.test.ts | frontend/src/tests/dashboard.test.ts | Vitest passed |
| tests/evidence.test.ts | frontend/src/tests/evidence.test.ts | Vitest passed |
| tests/humanReview.test.ts | frontend/src/tests/humanReview.test.ts | Vitest passed |
| tests/intelligence.test.ts | frontend/src/tests/intelligence.test.ts | Vitest passed |
| tests/milestones.test.ts | frontend/src/tests/milestones.test.ts | Vitest passed |
| tests/projectVendor.test.ts | frontend/src/tests/projectVendor.test.ts | Vitest passed |
| tests/workAllocation.test.ts | frontend/src/tests/workAllocation.test.ts | Vitest passed |
| tests/workZoneMap.test.ts | frontend/src/tests/workZoneMap.test.ts | Vitest passed |
| tests/workertrust.test.ts | frontend/src/tests/workertrust.test.ts | Vitest passed |
| types/ai.ts | frontend/src/types/ai.js | Converted |
| types/analytics.ts | frontend/src/types/analytics.js | Converted |
| types/dashboard.ts | frontend/src/types/dashboard.js | Converted |
| types/evidence.ts | frontend/src/types/evidence.js | Converted |
| types/humanReview.ts | frontend/src/types/humanReview.js | Converted |
| types/index.ts | frontend/src/types/index.js | Converted |
| types/intelligence.ts | frontend/src/types/intelligence.js | Converted |
| types/project.ts | frontend/src/types/project.js | Converted |
| types/vendor.ts | frontend/src/types/vendor.js | Converted |
| types/workAssignment.ts | frontend/src/types/workAssignment.js | Converted |
| types/workZone.ts | frontend/src/types/workZone.js | Converted |
| types/workertrust.ts | frontend/src/types/workertrust.js | Converted |
| utils/imageAuthenticity.ts | frontend/src/utils/imageAuthenticity.js | Converted |
| utils/index.ts | frontend/src/utils/index.js | Converted |
| vite-env.d.ts | proxy.json | Converted |


## Java file index

The table maps original sources under backend/src/main/java/com/infrapulse to the corresponding files under backend. Module scope indicates the implementation area to review. The C# code combines several Java types into controller actions, services, EF queries, request records, anonymous response projections and string validation. Name and table matches identify code locations. They do not establish behavioral equivalence.

| Original Java source | C# implementation area | Basis |
|---|---|---|
| bootstrap/IntelligenceSuiteDemoSeedRunner.java | IntelligenceSeed.cs | Module scope |
| bootstrap/ProjectVendorDemoSeedRunner.java | ProjectSeed.cs | Module scope |
| bootstrap/WorkerTrustDemoSeedRunner.java | WorkerSeed.cs | Module scope |
| common/ApiResponse.java | Program.cs, Portfolio.cs | Module scope |
| common/audit/AuditCategory.java | Audit.cs | Module scope |
| common/audit/AuditChainHead.java | InfraDb.cs / AuditChainHeadsRow | Table audit_chain_heads |
| common/audit/AuditChainHeadRepository.java | InfraDb.cs, Program.cs, Portfolio.cs | EF queries by module |
| common/audit/AuditController.java | Audit.cs | Controller name and route |
| common/audit/AuditEvent.java | InfraDb.cs / AuditEventsRow | Table audit_events |
| common/audit/AuditEventRepository.java | InfraDb.cs, Program.cs, Portfolio.cs | EF queries by module |
| common/audit/AuditIntegrityReport.java | Audit.cs | Module scope |
| common/audit/AuditIntegrityService.java | Audit.cs | Module scope |
| common/audit/AuditIntegrityStatus.java | Audit.cs | Module scope |
| common/audit/AuditOutcome.java | Audit.cs | Module scope |
| common/audit/AuditService.java | Audit.cs | Module scope |
| common/dto/AuditEventDto.java | Program.cs, Portfolio.cs | Module scope |
| common/dto/UserSummaryDto.java | Program.cs, Portfolio.cs | Module scope |
| common/exception/ApiException.java | Program.cs, Portfolio.cs | Module scope |
| common/exception/BadRequestException.java | Program.cs, Portfolio.cs | Module scope |
| common/exception/DependencyValidationException.java | Program.cs, Portfolio.cs | Module scope |
| common/exception/ForbiddenException.java | Program.cs, Portfolio.cs | Module scope |
| common/exception/ResourceNotFoundException.java | Program.cs, Portfolio.cs | Module scope |
| common/GlobalExceptionHandler.java | Program.cs, Portfolio.cs | Module scope |
| config/CorsConfig.java | Program.cs | Module scope |
| InfraPulseApplication.java | Program.cs | Module scope |
| modules/ai/client/AiInferenceClient.java | Vision.cs | Module scope |
| modules/ai/controller/AiProcessingController.java | Vision.cs | Controller name and route |
| modules/ai/dto/AiDetectionDto.java | Vision.cs | Module scope |
| modules/ai/dto/AiImageQualityDto.java | Vision.cs | Module scope |
| modules/ai/dto/AiInferenceResponse.java | Vision.cs | Module scope |
| modules/ai/dto/AiModelMetadataDto.java | Vision.cs | Module scope |
| modules/ai/dto/BoundingBoxDto.java | Vision.cs | Module scope |
| modules/ai/entity/AiDetectionResult.java | InfraDb.cs / AiDetectionsRow | Table ai_detections |
| modules/ai/entity/AiImageQualityResult.java | InfraDb.cs / AiImageQualityRow | Table ai_image_quality |
| modules/ai/entity/AiInferenceResult.java | InfraDb.cs / AiInferencesRow | Table ai_inferences |
| modules/ai/model/AiProcessingStatus.java | Vision.cs | Module scope |
| modules/ai/model/InferenceType.java | Vision.cs | Module scope |
| modules/ai/repository/AiDetectionRepository.java | InfraDb.cs, Vision.cs | EF queries by module |
| modules/ai/repository/AiImageQualityRepository.java | InfraDb.cs, Vision.cs | EF queries by module |
| modules/ai/repository/AiInferenceRepository.java | InfraDb.cs, Vision.cs | EF queries by module |
| modules/ai/service/AiProcessingService.java | Vision.cs | Module scope |
| modules/analytics/controller/OperationalAnalyticsController.java | Analytics.cs | Controller name and route |
| modules/analytics/controller/ProjectAnalyticsController.java | Analytics.cs | Controller name and route |
| modules/analytics/controller/ReportExportController.java | Reports.cs | Controller name and route |
| modules/analytics/controller/ScoringConfigurationController.java | Analytics.cs | Controller name and route |
| modules/analytics/controller/VendorAnalyticsController.java | VendorAnalytics.cs | Controller name and route |
| modules/analytics/dto/ExportReportRequestDto.java | Reports.cs | Module scope |
| modules/analytics/dto/OperationalDashboardDto.java | Analytics.cs | Module scope |
| modules/analytics/dto/ProjectPerformanceDto.java | Analytics.cs | Module scope |
| modules/analytics/dto/ReportJobResponseDto.java | Reports.cs | Module scope |
| modules/analytics/dto/ScoringConfigurationDto.java | Analytics.cs | Module scope |
| modules/analytics/dto/VendorComparisonDto.java | Analytics.cs | Module scope |
| modules/analytics/dto/VendorPerformanceDto.java | VendorAnalytics.cs | Module scope |
| modules/analytics/dto/VendorRankingDto.java | Analytics.cs | Module scope |
| modules/analytics/entity/AnalyticsReportJob.java | InfraDb.cs / AnalyticsReportJobsRow | Table analytics_report_jobs |
| modules/analytics/entity/VendorPerformanceSnapshot.java | InfraDb.cs / VendorPerformanceSnapshotsRow | Table vendor_performance_snapshots |
| modules/analytics/entity/VendorScoringConfiguration.java | InfraDb.cs / VendorScoringConfigurationsRow | Table vendor_scoring_configurations |
| modules/analytics/enums/DataSufficiencyStatus.java | Analytics.cs | Module scope |
| modules/analytics/enums/ReportFormat.java | Reports.cs | Module scope |
| modules/analytics/enums/ReportJobStatus.java | Reports.cs | Module scope |
| modules/analytics/enums/ReportType.java | Reports.cs | Module scope |
| modules/analytics/repository/AnalyticsReportJobRepository.java | InfraDb.cs, Analytics.cs, VendorAnalytics.cs, Reports.cs | EF queries by module |
| modules/analytics/repository/VendorPerformanceSnapshotRepository.java | InfraDb.cs, Analytics.cs, VendorAnalytics.cs, Reports.cs | EF queries by module |
| modules/analytics/repository/VendorScoringConfigurationRepository.java | InfraDb.cs, Analytics.cs, VendorAnalytics.cs, Reports.cs | EF queries by module |
| modules/analytics/service/OperationalAnalyticsService.java | Analytics.cs | Module scope |
| modules/analytics/service/ProjectPerformanceAnalyticsService.java | Analytics.cs | Module scope |
| modules/analytics/service/ReportExportService.java | Reports.cs | Module scope |
| modules/analytics/service/VendorPerformanceAnalyticsService.java | VendorAnalytics.cs | Module scope |
| modules/analytics/service/VendorScoringConfigurationService.java | Analytics.cs | Module scope |
| modules/auth/AuthController.java | Identity.cs | Controller name and route |
| modules/auth/dto/AuthResponse.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/dto/CreateUserRequest.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/dto/CurrentUserResponse.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/dto/LoginRequest.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/dto/RegisterRequest.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/dto/UpdateRoleRequest.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/dto/UpdateStatusRequest.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/dto/UserDto.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/model/AuthenticationAudit.java | InfraDb.cs / AuthenticationAuditRow | Table authentication_audit |
| modules/auth/model/Permission.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/model/RefreshToken.java | InfraDb.cs / RefreshTokensRow | Table refresh_tokens |
| modules/auth/model/User.java | InfraDb.cs / UsersRow | Table users |
| modules/auth/model/UserRole.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/model/UserStatus.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/repository/AuthenticationAuditRepository.java | InfraDb.cs, Identity.cs, Permissions.cs | EF queries by module |
| modules/auth/repository/RefreshTokenRepository.java | InfraDb.cs, Identity.cs, Permissions.cs | EF queries by module |
| modules/auth/repository/UserRepository.java | InfraDb.cs, Identity.cs, Permissions.cs | EF queries by module |
| modules/auth/service/AuthService.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/service/UserService.java | Identity.cs, Permissions.cs | Module scope |
| modules/auth/UserController.java | Identity.cs | Controller name and route |
| modules/dashboard/controller/DashboardController.java | Dashboard.cs | Controller name and route |
| modules/dashboard/dto/AssignmentDistributionItem.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/AssignmentDistributionResponse.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/BlockedDependencyItem.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/DashboardSearchItem.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/DashboardSearchResponse.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/DashboardSummaryResponse.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/DependencyMonitoringResponse.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/ProjectProgressItem.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/ProjectProgressResponse.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/ReadyDependencyItem.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/RecentActivityItem.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/RecentActivityResponse.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/VendorWorkloadItem.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/VendorWorkloadResponse.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/WorkZoneOverviewItem.java | Dashboard.cs | Module scope |
| modules/dashboard/dto/WorkZoneOverviewResponse.java | Dashboard.cs | Module scope |
| modules/dashboard/service/DashboardAnalyticsService.java | Dashboard.cs | Module scope |
| modules/evidence/controller/EvidenceController.java | Evidence.cs | Controller name and route |
| modules/evidence/dto/EvidenceDetailResponse.java | Evidence.cs | Module scope |
| modules/evidence/dto/EvidenceIntegrityResponse.java | Evidence.cs | Module scope |
| modules/evidence/dto/EvidenceListResponse.java | Evidence.cs | Module scope |
| modules/evidence/dto/EvidenceReviewRequest.java | Evidence.cs | Module scope |
| modules/evidence/dto/EvidenceUploadRequest.java | Evidence.cs | Module scope |
| modules/evidence/entity/WorkEvidence.java | InfraDb.cs / WorkEvidenceRow | Table work_evidence |
| modules/evidence/model/DeviceIntegrityStatus.java | Evidence.cs | Module scope |
| modules/evidence/model/DuplicateStatus.java | Evidence.cs | Module scope |
| modules/evidence/model/EvidenceCategory.java | Evidence.cs | Module scope |
| modules/evidence/model/EvidenceProcessingStatus.java | Evidence.cs | Module scope |
| modules/evidence/model/EvidenceReviewStatus.java | Evidence.cs | Module scope |
| modules/evidence/model/GeofenceStatus.java | Evidence.cs | Module scope |
| modules/evidence/model/StorageProvider.java | Evidence.cs | Module scope |
| modules/evidence/repository/WorkEvidenceRepository.java | InfraDb.cs, Evidence.cs | EF queries by module |
| modules/evidence/service/DuplicateEvidenceDetectionService.java | Evidence.cs | Module scope |
| modules/evidence/service/EvidenceMetadataService.java | Evidence.cs | Module scope |
| modules/evidence/service/EvidenceProcessingService.java | Evidence.cs | Module scope |
| modules/evidence/service/EvidenceService.java | Evidence.cs | Module scope |
| modules/evidence/service/EvidenceValidationService.java | Evidence.cs | Module scope |
| modules/evidence/service/GeofenceVerificationService.java | Evidence.cs | Module scope |
| modules/evidence/storage/EvidenceStorageService.java | Evidence.cs | Module scope |
| modules/evidence/storage/LocalEvidenceStorageService.java | Evidence.cs | Module scope |
| modules/finance/controller/FinanceReviewController.java | Finance.cs | Controller name and route |
| modules/finance/controller/PaymentAuthorizationController.java | Finance.cs | Controller name and route |
| modules/finance/controller/ProjectMilestoneController.java | Milestones.cs | Controller name and route |
| modules/finance/controller/VendorAgreementController.java | Agreements.cs | Controller name and route |
| modules/finance/controller/VendorPaymentRequestController.java | PaymentRequests.cs | Controller name and route |
| modules/finance/dto/AssociateMilestoneAssignmentsRequest.java | Requests.cs | Request type name |
| modules/finance/dto/AuthorizePaymentRequest.java | Requests.cs | Request type name |
| modules/finance/dto/CreateAgreementRequest.java | Requests.cs | Request type name |
| modules/finance/dto/CreateMilestoneRequest.java | Requests.cs | Request type name |
| modules/finance/dto/CreatePaymentRequestDto.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/dto/FinanceDashboardSummaryResponse.java | Finance.cs | Module scope |
| modules/finance/dto/FinancialApprovalDecisionResponse.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/dto/FinancialCalculationBreakdownDto.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/dto/FinancialDecisionRequest.java | Requests.cs | Request type name |
| modules/finance/dto/FinancialTransactionResponse.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/dto/MilestoneEligibilityResponse.java | Milestones.cs | Module scope |
| modules/finance/dto/PaymentAuthorizationResponse.java | Finance.cs | Module scope |
| modules/finance/dto/PaymentRequestDocumentResponse.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/dto/ProjectMilestoneResponse.java | Milestones.cs | Module scope |
| modules/finance/dto/SubmitClarificationRequest.java | Requests.cs | Request type name |
| modules/finance/dto/UpdateAgreementRequest.java | Requests.cs | Request type name |
| modules/finance/dto/UpdateMilestoneRequest.java | Requests.cs | Request type name |
| modules/finance/dto/VendorAgreementResponse.java | Agreements.cs | Module scope |
| modules/finance/dto/VendorAgreementVersionResponse.java | Agreements.cs | Module scope |
| modules/finance/dto/VendorPaymentRequestResponse.java | PaymentRequests.cs | Module scope |
| modules/finance/dto/VerifyInvoiceRequest.java | Requests.cs | Request type name |
| modules/finance/entity/FinancialApprovalDecision.java | InfraDb.cs / FinancialApprovalDecisionsRow | Table financial_approval_decisions |
| modules/finance/entity/FinancialTransaction.java | InfraDb.cs / FinancialTransactionsRow | Table financial_transactions |
| modules/finance/entity/InvoiceVerification.java | InfraDb.cs / InvoiceVerificationsRow | Table invoice_verifications |
| modules/finance/entity/MilestoneVerification.java | InfraDb.cs / MilestoneVerificationsRow | Table milestone_verifications |
| modules/finance/entity/MilestoneWorkAssignment.java | InfraDb.cs / MilestoneWorkAssignmentsRow | Table milestone_work_assignments |
| modules/finance/entity/PaymentAuthorization.java | InfraDb.cs / PaymentAuthorizationsRow | Table payment_authorizations |
| modules/finance/entity/PaymentRequestDocument.java | InfraDb.cs / PaymentRequestDocumentsRow | Table payment_request_documents |
| modules/finance/entity/ProjectMilestone.java | InfraDb.cs / ProjectMilestonesRow | Table project_milestones |
| modules/finance/entity/VendorAgreement.java | InfraDb.cs / VendorAgreementsRow | Table vendor_agreements |
| modules/finance/entity/VendorAgreementVersion.java | InfraDb.cs / VendorAgreementVersionsRow | Table vendor_agreement_versions |
| modules/finance/entity/VendorPaymentRequest.java | InfraDb.cs / VendorPaymentRequestsRow | Table vendor_payment_requests |
| modules/finance/enums/AgreementStatus.java | Agreements.cs | Module scope |
| modules/finance/enums/FinanceDecisionType.java | Finance.cs | Module scope |
| modules/finance/enums/InvoiceVerificationStatus.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/enums/MilestoneStatus.java | Milestones.cs | Module scope |
| modules/finance/enums/PaymentAuthorizationStatus.java | Finance.cs | Module scope |
| modules/finance/enums/PaymentDocumentType.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/enums/PaymentPolicy.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/enums/PaymentRequestStatus.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/enums/TransactionStatus.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/enums/TransactionType.java | Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | Module scope |
| modules/finance/repository/FinancialApprovalDecisionRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/FinancialTransactionRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/InvoiceVerificationRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/MilestoneVerificationRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/MilestoneWorkAssignmentRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/PaymentAuthorizationRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/PaymentRequestDocumentRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/ProjectMilestoneRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/VendorAgreementRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/VendorAgreementVersionRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/repository/VendorPaymentRequestRepository.java | InfraDb.cs, Agreements.cs, Milestones.cs, PaymentRequests.cs, Finance.cs | EF queries by module |
| modules/finance/service/FinanceApprovalService.java | Finance.cs | Module scope |
| modules/finance/service/FinanceDashboardService.java | Finance.cs | Module scope |
| modules/finance/service/MilestoneEligibilityService.java | Milestones.cs | Module scope |
| modules/finance/service/PaymentAuthorizationService.java | Finance.cs | Module scope |
| modules/finance/service/PaymentValidationService.java | PaymentRequests.cs | Module scope |
| modules/finance/service/ProjectMilestoneService.java | Milestones.cs | Module scope |
| modules/finance/service/VendorAgreementService.java | Agreements.cs | Module scope |
| modules/finance/service/VendorPaymentRequestService.java | PaymentRequests.cs | Module scope |
| modules/health/dto/HealthResponse.java | Identity.cs | Module scope |
| modules/health/HealthController.java | Identity.cs | Controller name and route |
| modules/humanreview/controller/CorrectiveActionController.java | CorrectiveActions.cs | Controller name and route |
| modules/humanreview/controller/HumanReviewController.java | Reviews.cs | Controller name and route |
| modules/humanreview/controller/PhysicalMeasurementController.java | Measurements.cs | Controller name and route |
| modules/humanreview/dto/CorrectiveActionDto.java | CorrectiveActions.cs | Module scope |
| modules/humanreview/dto/CreateCorrectiveActionRequest.java | Requests.cs | Request type name |
| modules/humanreview/dto/CreateEscalationRequest.java | Requests.cs | Request type name |
| modules/humanreview/dto/DecisionResponseDto.java | Reviews.cs | Module scope |
| modules/humanreview/dto/HumanReviewDetailDto.java | Reviews.cs | Module scope |
| modules/humanreview/dto/HumanReviewSummaryDto.java | Reviews.cs | Module scope |
| modules/humanreview/dto/InspectionDetectionDto.java | Reviews.cs | Module scope |
| modules/humanreview/dto/InspectionEscalationDto.java | Reviews.cs | Module scope |
| modules/humanreview/dto/InspectionEvidenceItemDto.java | Reviews.cs | Module scope |
| modules/humanreview/dto/PhysicalMeasurementDto.java | Measurements.cs | Module scope |
| modules/humanreview/dto/RecordDecisionRequest.java | Requests.cs | Request type name |
| modules/humanreview/dto/RecordMeasurementRequest.java | Requests.cs | Request type name |
| modules/humanreview/dto/SubmitCorrectiveEvidenceRequest.java | Requests.cs | Request type name |
| modules/humanreview/dto/VerifyCorrectiveActionRequest.java | Requests.cs | Request type name |
| modules/humanreview/dto/VerifyMeasurementRequest.java | Requests.cs | Request type name |
| modules/humanreview/entity/CorrectiveAction.java | InfraDb.cs / CorrectiveActionsRow | Table corrective_actions |
| modules/humanreview/entity/CorrectiveActionEvidence.java | InfraDb.cs / CorrectiveActionEvidenceRow | Table corrective_action_evidence |
| modules/humanreview/entity/HumanInspectionDecision.java | InfraDb.cs / HumanInspectionDecisionsRow | Table human_inspection_decisions |
| modules/humanreview/entity/HumanInspectionReview.java | InfraDb.cs / HumanInspectionReviewsRow | Table human_inspection_reviews |
| modules/humanreview/entity/InspectionEscalation.java | InfraDb.cs / InspectionEscalationsRow | Table inspection_escalations |
| modules/humanreview/entity/PhysicalMeasurement.java | InfraDb.cs / PhysicalMeasurementsRow | Table physical_measurements |
| modules/humanreview/model/CorrectiveActionStatus.java | CorrectiveActions.cs | Module scope |
| modules/humanreview/model/CorrectiveActionType.java | CorrectiveActions.cs | Module scope |
| modules/humanreview/model/MeasurementUnit.java | Measurements.cs | Module scope |
| modules/humanreview/model/MeasurementVerificationStatus.java | Measurements.cs | Module scope |
| modules/humanreview/model/PhysicalMeasurementType.java | Measurements.cs | Module scope |
| modules/humanreview/model/ReviewDecisionType.java | Reviews.cs | Module scope |
| modules/humanreview/model/ReviewPriority.java | Reviews.cs | Module scope |
| modules/humanreview/model/ReviewStatus.java | Reviews.cs | Module scope |
| modules/humanreview/repository/CorrectiveActionEvidenceRepository.java | InfraDb.cs, Reviews.cs, Measurements.cs, CorrectiveActions.cs | EF queries by module |
| modules/humanreview/repository/CorrectiveActionRepository.java | InfraDb.cs, Reviews.cs, Measurements.cs, CorrectiveActions.cs | EF queries by module |
| modules/humanreview/repository/HumanInspectionDecisionRepository.java | InfraDb.cs, Reviews.cs, Measurements.cs, CorrectiveActions.cs | EF queries by module |
| modules/humanreview/repository/HumanInspectionReviewRepository.java | InfraDb.cs, Reviews.cs, Measurements.cs, CorrectiveActions.cs | EF queries by module |
| modules/humanreview/repository/InspectionEscalationRepository.java | InfraDb.cs, Reviews.cs, Measurements.cs, CorrectiveActions.cs | EF queries by module |
| modules/humanreview/repository/PhysicalMeasurementRepository.java | InfraDb.cs, Reviews.cs, Measurements.cs, CorrectiveActions.cs | EF queries by module |
| modules/humanreview/service/CorrectiveActionService.java | CorrectiveActions.cs | Module scope |
| modules/humanreview/service/HumanReviewService.java | Reviews.cs | Module scope |
| modules/humanreview/service/PhysicalMeasurementService.java | Measurements.cs | Module scope |
| modules/intelligence/contract/controller/ContractIntelligenceController.java | Contracts.cs | Controller name and route |
| modules/intelligence/contract/dto/ContractComplianceSummaryDto.java | Contracts.cs | Module scope |
| modules/intelligence/contract/dto/ContractRequirementDto.java | Contracts.cs | Module scope |
| modules/intelligence/contract/dto/ContractResponse.java | Contracts.cs | Module scope |
| modules/intelligence/contract/dto/CreateContractRequest.java | Requests.cs | Request type name |
| modules/intelligence/contract/dto/CreateRequirementRequest.java | Requests.cs | Request type name |
| modules/intelligence/contract/dto/RecordMeasurementRequest.java | Requests.cs | Request type name |
| modules/intelligence/contract/dto/RequirementEvidenceDto.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/contract/dto/WaiverRequest.java | Requests.cs | Request type name |
| modules/intelligence/contract/entity/ContractDocument.java | InfraDb.cs / ContractDocumentsRow | Table contract_documents |
| modules/intelligence/contract/entity/ContractRequirement.java | InfraDb.cs / ContractRequirementsRow | Table contract_requirements |
| modules/intelligence/contract/entity/ContractRequirementEvidence.java | InfraDb.cs / ContractRequirementEvidenceRow | Table contract_requirement_evidence |
| modules/intelligence/contract/entity/ProjectContract.java | InfraDb.cs / ProjectContractsRow | Table project_contracts |
| modules/intelligence/contract/model/ContractStatus.java | Contracts.cs | Module scope |
| modules/intelligence/contract/model/ContractType.java | Contracts.cs | Module scope |
| modules/intelligence/contract/model/RequirementApprovalStatus.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/contract/model/RequirementCategory.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/contract/model/RequirementEvidenceStatus.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/contract/model/VerificationMethod.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/contract/repository/ContractDocumentRepository.java | InfraDb.cs, Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | EF queries by module |
| modules/intelligence/contract/repository/ContractRequirementEvidenceRepository.java | InfraDb.cs, Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | EF queries by module |
| modules/intelligence/contract/repository/ContractRequirementRepository.java | InfraDb.cs, Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | EF queries by module |
| modules/intelligence/contract/repository/ProjectContractRepository.java | InfraDb.cs, Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | EF queries by module |
| modules/intelligence/contract/service/ContractExtractionClient.java | Contracts.cs | Module scope |
| modules/intelligence/contract/service/ContractIntelligenceService.java | Contracts.cs | Module scope |
| modules/intelligence/defect/controller/DefectIntelligenceController.java | Defects.cs | Controller name and route |
| modules/intelligence/defect/dto/CreateDefectRequest.java | Requests.cs | Request type name |
| modules/intelligence/defect/dto/DefectDashboardSummaryDto.java | Defects.cs, DefectService.cs | Module scope |
| modules/intelligence/defect/dto/DefectDto.java | Defects.cs, DefectService.cs | Module scope |
| modules/intelligence/defect/dto/DefectRecurrenceCandidateDto.java | Defects.cs, DefectService.cs | Module scope |
| modules/intelligence/defect/dto/DefectStatusUpdateRequest.java | Requests.cs | Request type name |
| modules/intelligence/defect/dto/VendorDefectScorecardDto.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/defect/entity/DefectHistoryEvent.java | InfraDb.cs / DefectHistoryEventsRow | Table defect_history_events |
| modules/intelligence/defect/entity/DefectSimilarityCandidate.java | InfraDb.cs / DefectSimilarityCandidatesRow | Table defect_similarity_candidates |
| modules/intelligence/defect/entity/InfrastructureDefect.java | InfraDb.cs / InfrastructureDefectsRow | Table infrastructure_defects |
| modules/intelligence/defect/model/DefectCategory.java | Defects.cs, DefectService.cs | Module scope |
| modules/intelligence/defect/model/DefectSeverity.java | Defects.cs, DefectService.cs | Module scope |
| modules/intelligence/defect/model/DefectStatus.java | Defects.cs, DefectService.cs | Module scope |
| modules/intelligence/defect/repository/DefectHistoryEventRepository.java | InfraDb.cs, Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | EF queries by module |
| modules/intelligence/defect/repository/DefectSimilarityCandidateRepository.java | InfraDb.cs, Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | EF queries by module |
| modules/intelligence/defect/repository/InfrastructureDefectRepository.java | InfraDb.cs, Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | EF queries by module |
| modules/intelligence/defect/service/DefectIntelligenceService.java | Defects.cs, DefectService.cs | Module scope |
| modules/intelligence/defect/service/DefectRecurrenceClient.java | Defects.cs, DefectService.cs | Module scope |
| modules/intelligence/orchestration/controller/IntelligenceSuiteController.java | Risk.cs | Controller name and route |
| modules/intelligence/orchestration/dto/IntelligenceOverviewDto.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/orchestration/service/IntelligenceOrchestrationService.java | IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/risk/controller/PredictiveRiskController.java | Risk.cs | Controller name and route |
| modules/intelligence/risk/dto/ProjectRiskAlertDto.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/risk/dto/ProjectRiskAssessmentDto.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/risk/dto/RiskDashboardSummaryDto.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/risk/dto/RiskResolutionRequest.java | Requests.cs | Request type name |
| modules/intelligence/risk/entity/ProjectRiskAlert.java | InfraDb.cs / ProjectRiskAlertsRow | Table project_risk_alerts |
| modules/intelligence/risk/entity/ProjectRiskAssessment.java | InfraDb.cs / ProjectRiskAssessmentsRow | Table project_risk_assessments |
| modules/intelligence/risk/model/RiskAlertStatus.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/risk/model/RiskCategory.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/risk/model/RiskLevel.java | Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | Module scope |
| modules/intelligence/risk/repository/ProjectRiskAlertRepository.java | InfraDb.cs, Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | EF queries by module |
| modules/intelligence/risk/repository/ProjectRiskAssessmentRepository.java | InfraDb.cs, Contracts.cs, Defects.cs, DefectService.cs, Risk.cs, IntelligenceOrchestration.cs | EF queries by module |
| modules/intelligence/risk/service/PredictiveRiskService.java | Risk.cs | Module scope |
| modules/project/controller/ProjectController.java | Portfolio.cs | Controller name and route |
| modules/project/dto/AssignProjectManagerRequest.java | Requests.cs | Request type name |
| modules/project/dto/CreateProjectRequest.java | Requests.cs | Request type name |
| modules/project/dto/ProjectDetailResponse.java | Portfolio.cs | Module scope |
| modules/project/dto/ProjectManagerAssignmentDto.java | Portfolio.cs | Module scope |
| modules/project/dto/ProjectResponse.java | Portfolio.cs | Module scope |
| modules/project/dto/ProjectVendorDto.java | Portfolio.cs | Module scope |
| modules/project/dto/UpdateProjectRequest.java | Requests.cs | Request type name |
| modules/project/dto/UpdateProjectStatusRequest.java | Requests.cs | Request type name |
| modules/project/entity/Project.java | InfraDb.cs / ProjectsRow | Table projects |
| modules/project/entity/ProjectManagerAssignment.java | InfraDb.cs / ProjectManagerAssignmentsRow | Table project_manager_assignments |
| modules/project/entity/ProjectVendor.java | InfraDb.cs / ProjectVendorsRow | Table project_vendors |
| modules/project/enums/ProjectStatus.java | Portfolio.cs | Module scope |
| modules/project/enums/ProjectType.java | Portfolio.cs | Module scope |
| modules/project/repository/ProjectManagerAssignmentRepository.java | InfraDb.cs, Portfolio.cs | EF queries by module |
| modules/project/repository/ProjectRepository.java | InfraDb.cs, Portfolio.cs | EF queries by module |
| modules/project/repository/ProjectVendorRepository.java | InfraDb.cs, Portfolio.cs | EF queries by module |
| modules/project/service/ProjectService.java | Portfolio.cs | Module scope |
| modules/quality/controller/QualityInspectionController.java | Quality.cs | Controller name and route |
| modules/quality/dto/QualityAssessmentResponse.java | Quality.cs | Module scope |
| modules/quality/dto/QualityCriterionDto.java | Quality.cs | Module scope |
| modules/quality/dto/QualityFindingDto.java | Quality.cs | Module scope |
| modules/quality/dto/QualityTemplateDto.java | Quality.cs | Module scope |
| modules/quality/entity/QualityAssessment.java | InfraDb.cs / QualityAssessmentsRow | Table quality_assessments |
| modules/quality/entity/QualityAssessmentFinding.java | InfraDb.cs / QualityAssessmentFindingsRow | Table quality_assessment_findings |
| modules/quality/entity/QualityInspectionCriterion.java | InfraDb.cs / QualityInspectionCriteriaRow | Table quality_inspection_criteria |
| modules/quality/entity/QualityInspectionTemplate.java | InfraDb.cs / QualityInspectionTemplatesRow | Table quality_inspection_templates |
| modules/quality/model/AssessmentStatus.java | Quality.cs | Module scope |
| modules/quality/model/CriterionCategory.java | Quality.cs | Module scope |
| modules/quality/model/FindingOutcome.java | Quality.cs | Module scope |
| modules/quality/model/FindingSeverity.java | Quality.cs | Module scope |
| modules/quality/repository/QualityAssessmentFindingRepository.java | InfraDb.cs, Quality.cs | EF queries by module |
| modules/quality/repository/QualityAssessmentRepository.java | InfraDb.cs, Quality.cs | EF queries by module |
| modules/quality/repository/QualityInspectionCriterionRepository.java | InfraDb.cs, Quality.cs | EF queries by module |
| modules/quality/repository/QualityInspectionTemplateRepository.java | InfraDb.cs, Quality.cs | EF queries by module |
| modules/quality/service/QualityInspectionService.java | Quality.cs | Module scope |
| modules/vendor/controller/VendorController.java | Vendors.cs | Controller name and route |
| modules/vendor/dto/AssociateVendorRequest.java | Requests.cs | Request type name |
| modules/vendor/dto/CreateVendorRequest.java | Requests.cs | Request type name |
| modules/vendor/dto/UpdateVendorRequest.java | Requests.cs | Request type name |
| modules/vendor/dto/UpdateVendorStatusRequest.java | Requests.cs | Request type name |
| modules/vendor/dto/VendorDetailResponse.java | Vendors.cs | Module scope |
| modules/vendor/dto/VendorProjectDto.java | Vendors.cs | Module scope |
| modules/vendor/dto/VendorResponse.java | Vendors.cs | Module scope |
| modules/vendor/entity/Vendor.java | InfraDb.cs / VendorsRow | Table vendors |
| modules/vendor/enums/ServiceCategory.java | Vendors.cs | Module scope |
| modules/vendor/enums/VendorStatus.java | Vendors.cs | Module scope |
| modules/vendor/repository/VendorRepository.java | InfraDb.cs, Vendors.cs | EF queries by module |
| modules/vendor/service/VendorService.java | Vendors.cs | Module scope |
| modules/workassignment/controller/WorkAssignmentController.java | Assignments.cs | Controller name and route |
| modules/workassignment/dto/CancelAssignmentRequest.java | Requests.cs | Request type name |
| modules/workassignment/dto/CreateWorkAssignmentRequest.java | Requests.cs | Request type name |
| modules/workassignment/dto/UpdateAssignmentStatusRequest.java | Requests.cs | Request type name |
| modules/workassignment/dto/UpdateWorkAssignmentRequest.java | Requests.cs | Request type name |
| modules/workassignment/dto/WorkAssignmentResponse.java | Assignments.cs | Module scope |
| modules/workassignment/entity/WorkAssignment.java | InfraDb.cs / WorkAssignmentsRow | Table work_assignments |
| modules/workassignment/enums/AssignmentPriority.java | Assignments.cs | Module scope |
| modules/workassignment/enums/AssignmentStatus.java | Assignments.cs | Module scope |
| modules/workassignment/enums/ReleaseStatus.java | Assignments.cs | Module scope |
| modules/workassignment/enums/WorkType.java | Assignments.cs | Module scope |
| modules/workassignment/repository/WorkAssignmentRepository.java | InfraDb.cs, Assignments.cs | EF queries by module |
| modules/workassignment/service/WorkAssignmentService.java | Assignments.cs | Module scope |
| modules/workassignment/service/WorkAssignmentValidationService.java | Assignments.cs | Module scope |
| modules/workdependency/controller/WorkDependencyController.java | Dependencies.cs | Controller name and route |
| modules/workdependency/dto/AssignmentValidationRequest.java | Dependencies.cs | Module scope |
| modules/workdependency/dto/BlockedDependencyDetail.java | Dependencies.cs | Module scope |
| modules/workdependency/dto/CreateDependencyRequest.java | Dependencies.cs | Module scope |
| modules/workdependency/dto/PrerequisiteReleaseRequest.java | Dependencies.cs | Module scope |
| modules/workdependency/dto/SchedulingConflictDetail.java | Dependencies.cs | Module scope |
| modules/workdependency/dto/UpdateDependencyRequest.java | Dependencies.cs | Module scope |
| modules/workdependency/dto/ValidationResultResponse.java | Dependencies.cs | Module scope |
| modules/workdependency/dto/WorkTypeDependencyResponse.java | Dependencies.cs | Module scope |
| modules/workdependency/entity/WorkTypeDependency.java | InfraDb.cs / WorkTypeDependenciesRow | Table work_type_dependencies |
| modules/workdependency/repository/WorkTypeDependencyRepository.java | InfraDb.cs, Dependencies.cs | EF queries by module |
| modules/workdependency/service/WorkConflictDetectionService.java | Dependencies.cs | Module scope |
| modules/workdependency/service/WorkDependencyService.java | Dependencies.cs | Module scope |
| modules/workertrust/controller/WorkerTrustController.java | Workers.cs | Controller name and route |
| modules/workertrust/dto/AddCertificationRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/AssignWorkerRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/EmergencyHeadcountResponse.java | Workers.cs | Module scope |
| modules/workertrust/dto/ReactivateWorkerRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/RegisterWorkerRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/ReportIncidentRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/ResolveIncidentRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/ReviewDocumentRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/SiteAccessScanResult.java | Workers.cs | Module scope |
| modules/workertrust/dto/SiteCheckInRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/SiteCheckOutRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/SuspendWorkerRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/UpdateVerificationRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/WorkerApprovalRequest.java | Requests.cs | Request type name |
| modules/workertrust/dto/WorkerAssignmentDto.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkerCertificationDto.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkerDetailResponse.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkerDocumentDto.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkerIncidentDto.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkerQrBadgeResponse.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkerSiteAccessDto.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkerSummaryResponse.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkerSuspensionDto.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkerVerificationDto.java | Workers.cs | Module scope |
| modules/workertrust/dto/WorkforceAnalyticsResponse.java | Workers.cs | Module scope |
| modules/workertrust/entity/Worker.java | InfraDb.cs / WorkersRow | Table workers |
| modules/workertrust/entity/WorkerAccessSuspension.java | InfraDb.cs / WorkerAccessSuspensionsRow | Table worker_access_suspensions |
| modules/workertrust/entity/WorkerApproval.java | InfraDb.cs / WorkerApprovalsRow | Table worker_approvals |
| modules/workertrust/entity/WorkerCertification.java | InfraDb.cs / WorkerCertificationsRow | Table worker_certifications |
| modules/workertrust/entity/WorkerConsent.java | InfraDb.cs / WorkerConsentsRow | Table worker_consents |
| modules/workertrust/entity/WorkerDocument.java | InfraDb.cs / WorkerDocumentsRow | Table worker_documents |
| modules/workertrust/entity/WorkerIdentityVerification.java | InfraDb.cs / WorkerIdentityVerificationsRow | Table worker_identity_verifications |
| modules/workertrust/entity/WorkerIncident.java | InfraDb.cs / WorkerIncidentsRow | Table worker_incidents |
| modules/workertrust/entity/WorkerNotification.java | InfraDb.cs / WorkerNotificationsRow | Table worker_notifications |
| modules/workertrust/entity/WorkerProjectAssignment.java | InfraDb.cs / WorkerProjectAssignmentsRow | Table worker_project_assignments |
| modules/workertrust/entity/WorkerQrCredential.java | InfraDb.cs / WorkerQrCredentialsRow | Table worker_qr_credentials |
| modules/workertrust/entity/WorkerSiteAccess.java | InfraDb.cs / WorkerSiteAccessRow | Table worker_site_access |
| modules/workertrust/entity/WorkerVendorAssociation.java | InfraDb.cs / WorkerVendorAssociationsRow | Table worker_vendor_associations |
| modules/workertrust/enums/ApprovalDecision.java | Workers.cs | Module scope |
| modules/workertrust/enums/AssignmentStatus.java | Workers.cs | Module scope |
| modules/workertrust/enums/CertificationStatus.java | Workers.cs | Module scope |
| modules/workertrust/enums/CertificationType.java | Workers.cs | Module scope |
| modules/workertrust/enums/CredentialStatus.java | Workers.cs | Module scope |
| modules/workertrust/enums/DocumentStatus.java | Workers.cs | Module scope |
| modules/workertrust/enums/DocumentType.java | Workers.cs | Module scope |
| modules/workertrust/enums/IncidentSeverity.java | Workers.cs | Module scope |
| modules/workertrust/enums/IncidentStatus.java | Workers.cs | Module scope |
| modules/workertrust/enums/IncidentType.java | Workers.cs | Module scope |
| modules/workertrust/enums/SiteAccessStatus.java | Workers.cs | Module scope |
| modules/workertrust/enums/SiteBlockingReason.java | Workers.cs | Module scope |
| modules/workertrust/enums/SuspensionStatus.java | Workers.cs | Module scope |
| modules/workertrust/enums/VerificationMethod.java | Workers.cs | Module scope |
| modules/workertrust/enums/VerificationStatus.java | Workers.cs | Module scope |
| modules/workertrust/enums/WorkerStatus.java | Workers.cs | Module scope |
| modules/workertrust/repository/WorkerAccessSuspensionRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerApprovalRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerCertificationRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerConsentRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerDocumentRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerIdentityVerificationRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerIncidentRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerNotificationRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerProjectAssignmentRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerQrCredentialRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerSiteAccessRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/repository/WorkerVendorAssociationRepository.java | InfraDb.cs, Workers.cs | EF queries by module |
| modules/workertrust/service/WorkerAnalyticsService.java | Workers.cs | Module scope |
| modules/workertrust/service/WorkerAssignmentService.java | Workers.cs | Module scope |
| modules/workertrust/service/WorkerIncidentService.java | Workers.cs | Module scope |
| modules/workertrust/service/WorkerService.java | Workers.cs | Module scope |
| modules/workertrust/service/WorkerSiteAccessService.java | Workers.cs | Module scope |
| modules/workzone/controller/WorkZoneController.java | Zones.cs | Controller name and route |
| modules/workzone/dto/CreateWorkZoneRequest.java | Requests.cs | Request type name |
| modules/workzone/dto/UpdateWorkZoneRequest.java | Requests.cs | Request type name |
| modules/workzone/dto/UpdateZoneStatusRequest.java | Requests.cs | Request type name |
| modules/workzone/dto/WorkZoneResponse.java | Zones.cs | Module scope |
| modules/workzone/entity/WorkZone.java | InfraDb.cs / WorkZonesRow | Table work_zones |
| modules/workzone/enums/ZoneStatus.java | Zones.cs | Module scope |
| modules/workzone/repository/WorkZoneRepository.java | InfraDb.cs, Zones.cs | EF queries by module |
| modules/workzone/service/WorkZoneService.java | Zones.cs | Module scope |
| security/AdminBootstrapRunner.java | Bootstrap.cs | Module scope |
| security/CustomUserDetailsService.java | Identity.cs, Program.cs, Permissions.cs | Module scope |
| security/HashUtil.java | Identity.cs, Program.cs, Permissions.cs | Module scope |
| security/JwtAuthenticationFilter.java | Identity.cs, Program.cs, Permissions.cs | Module scope |
| security/JwtTokenProvider.java | Identity.cs, Program.cs, Permissions.cs | Module scope |
| security/RestAccessDeniedHandler.java | Identity.cs, Program.cs, Permissions.cs | Module scope |
| security/RestAuthenticationEntryPoint.java | Identity.cs, Program.cs, Permissions.cs | Module scope |
| security/SecurityConfig.java | Identity.cs, Program.cs, Permissions.cs | Module scope |
| security/UserPrincipal.java | Identity.cs, Program.cs, Permissions.cs | Module scope |
