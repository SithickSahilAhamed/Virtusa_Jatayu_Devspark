import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";

import { routeNavigate } from '../navigation';
import { FolderKanban, HardHat, PlayCircle, FileCheck, ShieldAlert, Award, RefreshCw, Building, Shield, ArrowRight, MapPin, Sliders, Landmark, } from "../icons";
import { PageContainer } from '../components/layout/PageContainer';
import { MetricCard } from '../components/dashboard/MetricCard';
import { AssignmentStatusChart } from '../components/dashboard/AssignmentStatusChart';
import { ProjectProgressList } from '../components/dashboard/ProjectProgressList';
import { WorkZoneTable } from '../components/dashboard/WorkZoneTable';
import { DependencyMonitor } from '../components/dashboard/DependencyMonitor';
import { VendorWorkloadTable } from '../components/dashboard/VendorWorkloadTable';
import { RecentActivityTimeline } from '../components/dashboard/RecentActivityTimeline';
import { DashboardFilters } from '../components/dashboard/DashboardFilters';
import { DashboardSkeleton } from '../components/dashboard/DashboardSkeleton';
import { WorkZoneMap } from '../components/maps/WorkZoneMap';

import { dashboardService } from '../services/dashboardService';
import { projectService } from '../services/projectService';
import { vendorService } from '../services/vendorService';
import {backendClient} from '../services/api';
export const OverviewPage = () => {
    const navigate = routeNavigate();
    const { user } = authState();
    // State
    const [isLoading, setIsLoading] = localSignal(true);
    const [isRefreshing, setIsRefreshing] = localSignal(false);
    const [filters, setFilters] = localSignal({});
    const [projectsList, setProjectsList] = localSignal([]);
    // Analytics data
    const [summary, setSummary] = localSignal(null);
    const [distribution, setDistribution] = localSignal([]);
    const [distributionTotal, setDistributionTotal] = localSignal(0);
    const [selectedStatus, setSelectedStatus] = localSignal(undefined);
    const [projectsProgress, setProjectsProgress] = localSignal([]);
    const [workZones, setWorkZones] = localSignal([]);
    const [selectedZone, setSelectedZone] = localSignal(undefined);
    const [blockedDependencies, setBlockedDependencies] = localSignal([]);
    const [readyDependencies, setReadyDependencies] = localSignal([]);
    const [totalBlocked, setTotalBlocked] = localSignal(0);
    const [totalReady, setTotalReady] = localSignal(0);
    const [vendorsWorkload, setVendorsWorkload] = localSignal([]);
    const [recentEvents, setRecentEvents] = localSignal([]);
    const [recentTotal, setRecentTotal] = localSignal(0);
    const [activityPage, setActivityPage] = localSignal(0);
    const [hasMoreEvents, setHasMoreEvents] = localSignal(false);
    const [isLoadingMoreActivity, setIsLoadingMoreActivity] = localSignal(false);
    const [registeredVendors,setRegisteredVendors]=localSignal(0);
    const [milestones,setMilestones]=localSignal([]);
    // Load project options for the global selector
    observe(() => {
        projectService.getProjects({ size: 100 })
            .then((res) => {
        const raw=res.content;
            const options = raw.map((p) => ({
                id: p.id,
                code: p.projectCode,
                name: p.projectName,
            }));
            setProjectsList(options);
        })
            .catch((err) => {
        setProjectsList([]);
        });
    }, []);
    const loadDashboardData = stable(async (currentFilters, showLoading = true) => {
        if (showLoading)
            setIsLoading(true);
        try {
            const [summaryData, distData, progressData, zonesData, depData, workloadData, activityData, vendorsData,] = await Promise.all([
                dashboardService.getSummary(currentFilters).catch(() => null),
                dashboardService.getAssignmentDistribution(currentFilters).catch(() => null),
                dashboardService.getProjectProgress(currentFilters.projectId).catch(() => null),
                dashboardService.getWorkZones({ ...currentFilters, size: 50 }).catch(() => null),
                dashboardService.getDependencyMonitoring(currentFilters.projectId, currentFilters.workZoneId).catch(() => null),
                dashboardService.getVendorWorkload(currentFilters.projectId).catch(() => null),
                dashboardService.getRecentActivity(currentFilters.projectId, 0, 10).catch(() => null),
        vendorService.getVendors({size:100}).catch(()=>null),
            ]);
        setSummary(summaryData);
        setDistribution(distData?.distribution||[]);setDistributionTotal(distData?.total||0);
        setProjectsProgress(progressData?.projects||[]);
        const resolvedZones=zonesData?.workZones||[];
        const ms=await backendClient.get('/v1/milestones',{params:{size:100}}).catch(()=>null);
        setMilestones((ms?.data.data.content||[]).filter(m=>!currentFilters.projectId||m.projectId===currentFilters.projectId));
            setWorkZones(resolvedZones);
            if (resolvedZones.length > 0) {
                setSelectedZone(resolvedZones[0]);
            }
            else {
                setSelectedZone(undefined);
            }
        setBlockedDependencies(depData?.blockedAssignments||[]);setReadyDependencies(depData?.readyAssignments||[]);
        setTotalBlocked(depData?.totalBlocked||0);setTotalReady(depData?.totalReady||0);
        setVendorsWorkload(workloadData?.vendors||[]);setRecentEvents(activityData?.events||[]);setRecentTotal(activityData?.totalElements||0);
            setActivityPage(0);
            setHasMoreEvents(activityData ? activityData.page + 1 < activityData.totalPages : false);
        setRegisteredVendors(vendorsData?.totalElements??workloadData?.vendors?.length??0);
    }catch(err){console.error(err);setSummary(null);
        }
        finally {
            if (showLoading)
                setIsLoading(false);
        }
    }, []);
    observe(() => {
        loadDashboardData(filters, true);
    }, [loadDashboardData, filters]);
    const handleRefresh = async () => {
        setIsRefreshing(true);
        await loadDashboardData(filters, false);
        setTimeout(() => setIsRefreshing(false), 500);
    };
    const handleApplyFilters = (newFilters) => {
        setFilters(newFilters);
    };
    const handleClearFilters = () => {
        setFilters({});
    };
    const handleLoadMoreActivity = async () => {
        setIsLoadingMoreActivity(true);
        try {
            const nextPage = activityPage + 1;
            const data = await dashboardService.getRecentActivity(filters.projectId, nextPage, 10);
            setRecentEvents((prev) => [...prev, ...(data.events || [])]);
            setActivityPage(nextPage);
            setHasMoreEvents(nextPage + 1 < data.totalPages);
        }
        catch (err) {
            console.error('Failed to load more activity events', err);
        }
        finally {
            setIsLoadingMoreActivity(false);
        }
    };
    // Convert WorkZoneOverviewItem to MapZoneData for the GIS Leaflet Map
    const mapZones = derive(() => {
        return workZones
            .filter((z) => z.centerLatitude !== null && z.centerLongitude !== null)
            .map((z) => ({
            id: z.workZoneId,
            code: z.zoneCode,
            name: z.zoneName,
            pinCode: z.pincode,
            projectName: z.projectName,
            status: z.operationalStatus,
            activeWork: z.activeWork,
            blockedWork: z.blockedWork,
            completedWork: z.completedWork,
            lat: Number(z.centerLatitude),
            lng: Number(z.centerLongitude),
        }));
    }, [workZones]);
    // Active filters count
    const activeFilterCount = Object.values(filters).filter((v) => v !== undefined && v !== '' && v !== 'ALL').length;
    const currentDateFormatted = new Date().toLocaleDateString(undefined, {
        weekday: 'long',
        year: 'numeric',
        month: 'long',
        day: 'numeric',
    });
    const isVendorRole = user?.role === 'VENDOR';
    const isFieldEngineer = user?.role === 'FIELD_ENGINEER';
    const activeProjectsCount = projectsProgress.filter(p => p.projectStatus === 'ACTIVE').length || (summary?.totalProjects ?? 0);
    const pendingMilestonesCount=milestones.filter(m=>!['PAID','CANCELLED'].includes(m.status)).length;
    const pendingPaymentsCount=milestones.filter(m=>['ELIGIBLE_FOR_PAYMENT','PARTIALLY_PAID'].includes(m.status)).length;
    return (element(PageContainer, null,
        element("div", { className: "flex flex-col lg:flex-row lg:items-center justify-between gap-4 mb-6 pb-4 border-b border-slate-200/90" },
            element("div", null,
                element("div", { className: "flex items-center gap-2.5 flex-wrap" },
                    element("h1", { className: "text-xl md:text-2xl font-black tracking-tight text-slate-900" }, "Infrastructure Operations Overview"),
                    element("span", { className: "inline-flex items-center gap-1.5 px-3 py-1 rounded-full text-xs font-semibold bg-emerald-50 text-emerald-700 border border-emerald-200 whitespace-nowrap shrink-0" },
                        element("span", { className: "w-2 h-2 rounded-full bg-emerald-500 animate-pulse" }),
                        "Live Operations Command")),
                element("p", { className: "text-xs text-[#718096] mt-1 font-medium" }, "Monitor projects, coordinate vendors, track work execution and verify infrastructure quality.")),
            element("div", { className: "flex items-center gap-2.5 flex-wrap" },
                element("span", { className: "text-xs font-medium text-ink-muted hidden md:inline" }, currentDateFormatted),
                element("div", { className: "flex items-center gap-1.5 px-3 py-1.5 bg-white border border-surface-border rounded-lg shadow-sm text-xs text-ink-primary" },
                    element(Building, { className: "w-3.5 h-3.5 text-slate-400 shrink-0" }),
                    element("select", { value: filters.projectId || 'ALL', onChange: (e) => {
                            const val = e.target.value === 'ALL' ? undefined : e.target.value;
                            setFilters((prev) => ({ ...prev, projectId: val }));
                        }, className: "bg-transparent font-semibold focus:outline-none cursor-pointer max-w-[160px] truncate" },
                        element("option", { value: "ALL" }, "All Authorized Projects"),
                        projectsList.map((p) => (element("option", { key: p.id, value: p.id },
                            p.code,
                            " - ",
                            p.name))))),
                user && (element("div", { className: "flex items-center gap-1.5 px-3 py-1.5 bg-white border border-slate-200 rounded-xl text-xs font-medium text-slate-800 shadow-xs" },
                    element(Shield, { className: "w-3.5 h-3.5 text-[#2563EB]" }),
                    element("span", { className: "font-semibold" }, user.fullName),
                    element("span", { className: "text-[10px] uppercase font-mono font-bold px-2 py-0.5 rounded-md bg-blue-50 text-[#1D4ED8] border border-blue-200" }, user.role))),
                element("button", { type: "button", onClick: handleRefresh, className: "flex items-center gap-1.5 px-3 py-1.5 bg-white border border-slate-200 rounded-xl text-xs font-semibold text-slate-700 hover:text-[#2563EB] hover:border-blue-200 hover:bg-blue-50/40 transition-all shadow-xs", title: "Refresh operational data" },
                    element(RefreshCw, { className: `w-3.5 h-3.5 text-[#2563EB] ${isRefreshing ? 'animate-spin' : ''}` }),
                    element("span", { className: "hidden sm:inline" }, "Refresh")))),
        element(DashboardFilters, { filters: filters, projects: projectsList, onApplyFilters: handleApplyFilters, onClearFilters: handleClearFilters, activeCount: activeFilterCount }),
        isVendorRole && (element("div", { className: "mb-6 p-4 rounded-2xl bg-gradient-to-r from-[#EFF6FF] via-white to-[#F0F9FF] text-slate-900 shadow-[0_2px_10px_rgba(37,99,235,0.06)] border border-blue-200/90 flex items-center justify-between gap-4" },
            element("div", { className: "flex items-center gap-3.5" },
                element("div", { className: "w-10 h-10 rounded-xl bg-[#2563EB] text-white flex items-center justify-center shadow-[0_2px_8px_rgba(37,99,235,0.28)] shrink-0" },
                    element(HardHat, { className: "w-5 h-5" })),
                element("div", null,
                    element("h3", { className: "font-bold text-sm text-slate-900" }, "Contractor Work Allocation Hub"),
                    element("p", { className: "text-xs text-slate-600 mt-0.5" }, "Displaying only authorized work packages assigned directly to your organization."))),
            element("button", { type: "button", onClick: () => navigate('/work-allocation'), className: "px-4 py-2 rounded-xl bg-[#2563EB] hover:bg-[#1D4ED8] text-white font-bold text-xs flex items-center gap-1.5 transition-colors shadow-[0_2px_8px_rgba(37,99,235,0.25)] whitespace-nowrap shrink-0" },
                element("span", null, "My Work Orders"),
                element(ArrowRight, { className: "w-3.5 h-3.5" })))),
        isFieldEngineer && (element("div", { className: "mb-6 p-4 rounded-2xl bg-gradient-to-r from-[#EFF6FF] via-white to-[#F0FDFA] text-slate-900 shadow-[0_2px_10px_rgba(37,99,235,0.06)] border border-blue-200/90 flex items-center justify-between gap-4" },
            element("div", { className: "flex items-center gap-3.5" },
                element("div", { className: "w-10 h-10 rounded-xl bg-[#2563EB] text-white flex items-center justify-center shadow-[0_2px_8px_rgba(37,99,235,0.28)] shrink-0" },
                    element(FileCheck, { className: "w-5 h-5" })),
                element("div", null,
                    element("h3", { className: "font-bold text-sm text-slate-900" }, "Field Engineering & Prerequisite Clearance Hub"),
                    element("p", { className: "text-xs text-slate-600 mt-0.5" }, "Review submitted work assignments and authorize release clearance for downstream activities."))),
            element("button", { type: "button", onClick: () => navigate('/work-allocation?status=SUBMITTED_FOR_REVIEW'), className: "px-4 py-2 rounded-xl bg-[#2563EB] hover:bg-[#1D4ED8] text-white font-bold text-xs flex items-center gap-1.5 transition-colors shadow-[0_2px_8px_rgba(37,99,235,0.25)] whitespace-nowrap shrink-0" },
                element("span", null, "Review Queue"),
                element(ArrowRight, { className: "w-3.5 h-3.5" })))),
        isLoading ? (element(DashboardSkeleton, null)) : (element("div", { className: "space-y-6" },
            element("div", { className: "grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4" },
                element(MetricCard, { title: "Total Projects", value: summary?.totalProjects ?? 0, subtitle: "Portfolio scope", icon: FolderKanban, accentColor: "navy", onClick: () => navigate('/projects') }),
                element(MetricCard, { title: "Active Projects", value: activeProjectsCount, subtitle: "Under execution", icon: PlayCircle, accentColor: "teal", onClick: () => navigate('/projects') }),
                element(MetricCard, { title: "Registered Vendors", value: registeredVendors, subtitle: "Qualified contractors", icon: HardHat, accentColor: "amber", onClick: () => navigate('/vendors') }),
                element(MetricCard, { title: "Active Work Assignments", value: summary?.activeAssignments ?? 0, subtitle: "Field work orders", icon: Sliders, accentColor: "blue", onClick: () => navigate('/work-allocation') }),
                element(MetricCard, { title: "Work Awaiting Inspection", value: summary?.awaitingReview ?? 0, subtitle: "Submitted packages", icon: FileCheck, accentColor: "purple", alertBadge: summary && summary.awaitingReview > 0 ? 'Review' : undefined, onClick: () => navigate('/quality-inspection') }),
                element(MetricCard, { title: "Quality Issues", value: summary?.dependencyBlocked ?? 0, subtitle: "Dependency blockers", icon: ShieldAlert, accentColor: "rose", alertBadge: summary && summary.dependencyBlocked > 0 ? 'BLOCKED' : undefined, onClick: () => {
                        const el = document.getElementById('dependency-monitor-section');
                        if (el)
                            el.scrollIntoView({ behavior: 'smooth' });
                    } }),
                element(MetricCard, { title: "Pending Milestones", value: pendingMilestonesCount, subtitle: "Approval checkpoints", icon: Landmark, accentColor: "amber", onClick: () => navigate('/milestones') }),
                element(MetricCard, { title: "Pending Payments", value: pendingPaymentsCount, subtitle: "Eligible for release", icon: Award, accentColor: "emerald", onClick: () => navigate('/milestones') })),
            element("div", { className: "grid grid-cols-1 lg:grid-cols-12 gap-6" },
                element("div", { className: "lg:col-span-5" },
                    element(AssignmentStatusChart, { data: distribution, total: distributionTotal, selectedStatus: selectedStatus, onSelectStatus: (status) => {
                            setSelectedStatus(status === selectedStatus ? undefined : status);
                            navigate(`/work-allocation?status=${status}`);
                        } })),
                element("div", { className: "lg:col-span-7" },
                    element(ProjectProgressList, { projects: projectsProgress }))),
            element("div", { id: "dependency-monitor-section" },
                element(DependencyMonitor, { blockedAssignments: blockedDependencies, readyAssignments: readyDependencies, totalBlocked: totalBlocked, totalReady: totalReady })),
            element("div", { className: "grid grid-cols-1 lg:grid-cols-12 gap-6 items-stretch" },
                element("div", { className: "lg:col-span-5 flex flex-col" },
                    element("div", { className: "bg-white rounded-xl p-5 border border-surface-border shadow-card flex flex-col flex-1 h-full" },
                        element("div", { className: "shrink-0 flex items-center justify-between pb-3 mb-3 border-b border-surface-border" },
                            element("div", null,
                                element("h3", { className: "font-bold text-sm text-ink-primary flex items-center gap-2" },
                                    element(MapPin, { className: "w-4 h-4 text-blue-600" }),
                                    "Spatial Operational Work-Zone Grid"),
                                element("p", { className: "text-xs text-ink-secondary" }, "Leaflet GIS mapping with persisted coordinates")),
                            selectedZone && (element("span", { className: "text-[11px] font-mono px-2 py-0.5 rounded bg-slate-100 text-navy-800 font-bold" }, selectedZone.zoneCode))),
                        element("div", { className: "flex-1 min-h-[420px] flex flex-col" },
                            element(WorkZoneMap, { zones: mapZones, selectedZoneId: selectedZone?.workZoneId, onSelectZone: (zone) => {
                                    const match = workZones.find((z) => z.workZoneId === zone.id);
                                    if (match)
                                        setSelectedZone(match);
                                }, height: "100%" })),
                        selectedZone && (element("div", { className: "shrink-0 mt-3 p-3 rounded-lg bg-slate-50 border border-slate-200 flex items-center justify-between text-xs" },
                            element("div", null,
                                element("div", { className: "font-bold text-ink-primary" }, selectedZone.zoneName),
                                element("div", { className: "text-[11px] text-ink-muted" },
                                    "PIN: ",
                                    element("strong", null, selectedZone.pincode),
                                    " \u2022 ",
                                    selectedZone.locality)),
                            element("div", { className: "text-right" },
                                element("span", { className: `inline-block px-2 py-0.5 rounded text-[10px] font-bold ${selectedZone.operationalStatus === 'BLOCKED'
                                        ? 'bg-rose-50 text-rose-700 border border-rose-200'
                                        : selectedZone.operationalStatus === 'ACTIVE'
                                            ? 'bg-blue-50 text-blue-700 border border-blue-200'
                                            : 'bg-slate-100 text-slate-700'}` }, selectedZone.operationalStatus)))))),
                element("div", { className: "lg:col-span-7" },
                    element(WorkZoneTable, { workZones: workZones, selectedZoneId: selectedZone?.workZoneId, onSelectZone: (zone) => setSelectedZone(zone) }))),
            element("div", { className: "grid grid-cols-1 lg:grid-cols-12 gap-6" },
                element("div", { className: "lg:col-span-6" },
                    element(VendorWorkloadTable, { vendors: vendorsWorkload })),
                element("div", { className: "lg:col-span-6" },
                    element(RecentActivityTimeline, { events: recentEvents, totalElements: recentTotal, hasMore: hasMoreEvents, onLoadMore: handleLoadMoreActivity, isLoadingMore: isLoadingMoreActivity })))))));
};
