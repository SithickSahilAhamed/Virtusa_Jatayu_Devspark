import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";

import { routeParams, Link } from '../navigation';
import { ArrowLeft, HardHat, AlertTriangle, RefreshCw, Download, Activity, Sliders, Award, Layers, AlertCircle, TrendingUp } from "../icons";
import { PageContainer } from '../components/layout/PageContainer';
import { analyticsService } from '../services/analyticsService';
export const VendorPerformanceDetailPage = () => {
    const { id: vendorId } = routeParams();
    const [loading, setLoading] = localSignal(true);
    const [performance, setPerformance] = localSignal(null);
    const [scoringConfig, setScoringConfig] = localSignal(null);
    const [exporting, setExporting] = localSignal(false);
    const loadData = stable(async () => {
        if (!vendorId)
            return;
        setLoading(true);
        try {
            const [perf, config] = await Promise.all([
                analyticsService.getVendorPerformance(vendorId),
                analyticsService.getActiveScoringConfiguration().catch(() => null),
            ]);
            setPerformance(perf);
            setScoringConfig(config);
        }
        catch (err) {
            console.error('Failed to load contractor performance detail:', err);
        }
        finally {
            setLoading(false);
        }
    }, [vendorId]);
    observe(() => {
        loadData();
    }, [loadData]);
    const handleExportCsv = async () => {
        if (!vendorId)
            return;
        setExporting(true);
        try {
            const job = await analyticsService.exportReport({
                reportType: 'VENDOR_PERFORMANCE',
                format: 'CSV',
                vendorId,
            });
            const blob = await analyticsService.downloadReportContent(job.id);
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = `contractor_${performance?.vendorCode || 'perf'}_report.csv`;
            a.click();
            window.URL.revokeObjectURL(url);
        }
        catch (err) {
            console.error('Failed to export contractor report:', err);
            alert('Failed to export contractor report');
        }
        finally {
            setExporting(false);
        }
    };
    const getTierBadge = (tier) => {
        switch (tier) {
            case 'PLATINUM':
                return (element("span", { className: "px-3 py-1 rounded-full text-xs font-bold bg-purple-100 text-purple-800 border border-purple-300 flex items-center gap-1.5" },
                    element(Award, { className: "w-4 h-4 text-purple-600" }),
                    " PLATINUM TIER"));
            case 'GOLD':
                return (element("span", { className: "px-3 py-1 rounded-full text-xs font-bold bg-amber-100 text-amber-800 border border-amber-300 flex items-center gap-1.5" },
                    element(Award, { className: "w-4 h-4 text-amber-600" }),
                    " GOLD TIER"));
            case 'SILVER':
                return (element("span", { className: "px-3 py-1 rounded-full text-xs font-bold bg-slate-100 text-slate-800 border border-slate-300 flex items-center gap-1.5" },
                    element(Award, { className: "w-4 h-4 text-slate-600" }),
                    " SILVER TIER"));
            case 'BRONZE':
                return (element("span", { className: "px-3 py-1 rounded-full text-xs font-bold bg-orange-100 text-orange-900 border border-orange-300 flex items-center gap-1.5" },
                    element(Award, { className: "w-4 h-4 text-orange-600" }),
                    " BRONZE TIER"));
            case 'PROBATION':
                return (element("span", { className: "px-3 py-1 rounded-full text-xs font-bold bg-rose-100 text-rose-800 border border-rose-300 flex items-center gap-1.5" },
                    element(AlertTriangle, { className: "w-4 h-4 text-rose-600" }),
                    " PROBATION STATUS"));
            default:
                return (element("span", { className: "px-3 py-1 rounded-full text-xs font-semibold bg-slate-100 text-slate-700" }, tier));
        }
    };
    if (loading) {
        return (element(PageContainer, null,
            element("div", { className: "py-24 text-center text-slate-400 text-xs" },
                element(RefreshCw, { className: "w-8 h-8 animate-spin mx-auto text-blue-600 mb-3" }),
                "Loading real contractor KPI analytics and scoring weights...")));
    }
    if (!performance) {
        return (element(PageContainer, null,
            element("div", { className: "py-16 text-center text-slate-500" },
                element(AlertTriangle, { className: "w-10 h-10 text-amber-500 mx-auto mb-3" }),
                element("h3", { className: "text-base font-bold text-slate-800" }, "Contractor Analytics Not Found"),
                element("p", { className: "text-xs text-slate-500 mt-1" },
                    "Unable to locate records for vendor #",
                    vendorId),
                element(Link, { to: "/analytics/vendors", className: "inline-block mt-4 px-4 py-2 bg-blue-600 text-white rounded-lg text-xs font-semibold" }, "Return to Vendor Directory"))));
    }
    const score = performance.overallScore ?? 0;
    const qW = scoringConfig?.qualityWeight ?? 30;
    const oW = scoringConfig?.onTimeWeight ?? 25;
    const eW = scoringConfig?.evidenceWeight ?? 15;
    const rW = scoringConfig?.reworkWeight ?? 15;
    const cW = scoringConfig?.completionWeight ?? 15;
    return (element(PageContainer, null,
        element("div", { className: "mb-4" },
            element(Link, { to: "/analytics/vendors", className: "inline-flex items-center gap-1.5 text-xs font-medium text-slate-500 hover:text-blue-600 transition-colors" },
                element(ArrowLeft, { className: "w-3.5 h-3.5" }),
                element("span", null, "Back to Contractor Directory"))),
        element("div", { className: "bg-white rounded-xl p-6 border border-surface-border shadow-card mb-6" },
            element("div", { className: "flex flex-col md:flex-row md:items-center justify-between gap-4" },
                element("div", { className: "flex items-start gap-4" },
                    element("div", { className: "w-14 h-14 rounded-2xl bg-blue-50 border border-blue-200 flex items-center justify-center shrink-0" },
                        element(HardHat, { className: "w-7 h-7 text-blue-600" })),
                    element("div", null,
                        element("div", { className: "flex flex-wrap items-center gap-2 mb-1" },
                            element("h1", { className: "text-xl font-bold text-slate-900" }, performance.companyName),
                            element("span", { className: "font-mono text-xs px-2 py-0.5 bg-slate-100 text-slate-600 rounded font-semibold" }, performance.vendorCode),
                            getTierBadge(performance.rankingTier)),
                        element("p", { className: "text-xs text-slate-500" },
                            "Vendor ID: ",
                            element("span", { className: "font-mono" }, performance.vendorId),
                            " \u2022 Scoring Version: v",
                            performance.scoringConfigurationVersion))),
                element("div", { className: "flex flex-wrap items-center gap-2" },
                    element(Link, { to: `/vendors/${vendorId}/activity`, className: "px-3 py-1.5 text-xs font-semibold text-slate-700 bg-white border border-slate-200 rounded-lg hover:bg-slate-50 flex items-center gap-1.5" },
                        element(Activity, { className: "w-3.5 h-3.5 text-slate-600" }),
                        "Activity Log"),
                    element(Link, { to: `/analytics/vendor-comparison?vendors=${vendorId}`, className: "px-3 py-1.5 text-xs font-semibold text-slate-700 bg-white border border-slate-200 rounded-lg hover:bg-slate-50 flex items-center gap-1.5" },
                        element(TrendingUp, { className: "w-3.5 h-3.5 text-blue-600" }),
                        "Compare"),
                    element("button", { onClick: handleExportCsv, disabled: exporting, className: "px-3 py-1.5 text-xs font-semibold text-white bg-blue-600 rounded-lg hover:bg-blue-700 flex items-center gap-1.5 disabled:opacity-50" },
                        element(Download, { className: `w-3.5 h-3.5 ${exporting ? 'animate-bounce' : ''}` }),
                        "Export CSV")))),
        performance.dataSufficiencyStatus === 'INSUFFICIENT_DATA' && (element("div", { className: "bg-amber-500/10 border border-amber-500/30 rounded-xl p-4 mb-6 flex items-start gap-3" },
            element(AlertTriangle, { className: "w-5 h-5 text-amber-500 shrink-0 mt-0.5" }),
            element("div", { className: "text-xs text-amber-900/90 leading-relaxed" },
                element("span", { className: "font-bold uppercase tracking-wider text-[11px] block mb-0.5 text-amber-800" }, "Provisional Status \u2014 Insufficient Data Sample"),
                "This contractor has completed ",
                performance.sampleCounts?.completedAssignments ?? 0,
                " work assignments, which is below the minimum statistical confidence threshold (3 completed assignments). Calculated rates are provisional indicators and should not be used for definitive contractual penalties."))),
        element("div", { className: "bg-blue-500/10 border border-blue-500/20 rounded-xl p-3.5 mb-6 flex items-start gap-3" },
            element(AlertCircle, { className: "w-5 h-5 text-blue-500 shrink-0 mt-0.5" }),
            element("div", { className: "text-xs text-blue-900/90 leading-relaxed" },
                element("span", { className: "font-bold uppercase tracking-wider text-[11px] block mb-0.5 text-blue-800" }, "Simulated Settlement Ledger Notice"),
                performance.simulationDisclaimer ||
                    'Payment authorizations and settlements displayed are simulated workflow records for governance simulation. No actual banking transfers or statutory disbursements are executed.')),
        element("div", { className: "bg-white rounded-xl p-6 border border-surface-border shadow-card mb-6" },
            element("div", { className: "flex items-center justify-between pb-3 border-b border-slate-200 mb-4" },
                element("div", { className: "flex items-center gap-2" },
                    element(Sliders, { className: "w-5 h-5 text-blue-600" }),
                    element("h3", { className: "font-bold text-sm text-slate-800" },
                        "Explainable Scoring Engine Breakdown (v",
                        performance.scoringConfigurationVersion,
                        ")")),
                element("div", { className: "text-right" },
                    element("span", { className: "text-[11px] text-slate-400 block" }, "Overall Weighted Score:"),
                    element("span", { className: "text-2xl font-black text-blue-700" },
                        score.toFixed(1),
                        " / 100"))),
            element("div", { className: "grid grid-cols-1 md:grid-cols-5 gap-3 text-xs" },
                element("div", { className: "p-3 bg-slate-50 rounded-lg border border-slate-200" },
                    element("div", { className: "text-[10px] text-slate-400 uppercase font-semibold" }, "1. Quality Pass"),
                    element("div", { className: "font-bold text-slate-800 text-sm mt-1" },
                        performance.qualityPassRate?.toFixed(1) ?? '0.0',
                        "%"),
                    element("div", { className: "text-[11px] text-blue-600 font-mono mt-1" },
                        "\u00D7 ",
                        qW,
                        "% = ",
                        ((performance.qualityPassRate * qW) / 100).toFixed(1),
                        " pts")),
                element("div", { className: "p-3 bg-slate-50 rounded-lg border border-slate-200" },
                    element("div", { className: "text-[10px] text-slate-400 uppercase font-semibold" }, "2. On-Time Delivery"),
                    element("div", { className: "font-bold text-slate-800 text-sm mt-1" },
                        performance.onTimeRate?.toFixed(1) ?? '0.0',
                        "%"),
                    element("div", { className: "text-[11px] text-blue-600 font-mono mt-1" },
                        "\u00D7 ",
                        oW,
                        "% = ",
                        ((performance.onTimeRate * oW) / 100).toFixed(1),
                        " pts")),
                element("div", { className: "p-3 bg-slate-50 rounded-lg border border-slate-200" },
                    element("div", { className: "text-[10px] text-slate-400 uppercase font-semibold" }, "3. Evidence Compliance"),
                    element("div", { className: "font-bold text-slate-800 text-sm mt-1" },
                        performance.evidenceComplianceRate?.toFixed(1) ?? '0.0',
                        "%"),
                    element("div", { className: "text-[11px] text-blue-600 font-mono mt-1" },
                        "\u00D7 ",
                        eW,
                        "% = ",
                        ((performance.evidenceComplianceRate * eW) / 100).toFixed(1),
                        " pts")),
                element("div", { className: "p-3 bg-slate-50 rounded-lg border border-slate-200" },
                    element("div", { className: "text-[10px] text-slate-400 uppercase font-semibold" }, "4. Rework Inverse"),
                    element("div", { className: "font-bold text-slate-800 text-sm mt-1" },
                        (100 - performance.reworkRate).toFixed(1),
                        "%"),
                    element("div", { className: "text-[11px] text-blue-600 font-mono mt-1" },
                        "\u00D7 ",
                        rW,
                        "% = ",
                        (((100 - performance.reworkRate) * rW) / 100).toFixed(1),
                        " pts")),
                element("div", { className: "p-3 bg-slate-50 rounded-lg border border-slate-200" },
                    element("div", { className: "text-[10px] text-slate-400 uppercase font-semibold" }, "5. Work Completion"),
                    element("div", { className: "font-bold text-slate-800 text-sm mt-1" },
                        performance.completionRate?.toFixed(1) ?? '0.0',
                        "%"),
                    element("div", { className: "text-[11px] text-blue-600 font-mono mt-1" },
                        "\u00D7 ",
                        cW,
                        "% = ",
                        ((performance.completionRate * cW) / 100).toFixed(1),
                        " pts")))),
        element("div", { className: "mb-6" },
            element("h3", { className: "font-bold text-sm text-slate-800 mb-3 flex items-center gap-2" },
                element(Layers, { className: "w-4 h-4 text-blue-600" }),
                element("span", null, "10 Empirical Performance KPIs")),
            element("div", { className: "grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4" },
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 1 \u2022 Completion Rate"),
                    element("div", { className: "text-xl font-bold text-slate-900" },
                        performance.completionRate?.toFixed(1) ?? '0.0',
                        "%"),
                    element("div", { className: "text-[11px] text-slate-500 mt-1" }, "Approved completed / Eligible")),
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 2 \u2022 On-Time Delivery"),
                    element("div", { className: "text-xl font-bold text-slate-900" },
                        performance.onTimeRate?.toFixed(1) ?? '0.0',
                        "%"),
                    element("div", { className: "text-[11px] text-slate-500 mt-1" }, "Completed before due date")),
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 3 \u2022 Quality Pass Rate"),
                    element("div", { className: "text-xl font-bold text-blue-700" },
                        performance.qualityPassRate?.toFixed(1) ?? '0.0',
                        "%"),
                    element("div", { className: "text-[11px] text-slate-500 mt-1" }, "First-pass QA approval")),
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 4 \u2022 Rework Rate"),
                    element("div", { className: "text-xl font-bold text-rose-700" },
                        performance.reworkRate?.toFixed(1) ?? '0.0',
                        "%"),
                    element("div", { className: "text-[11px] text-slate-500 mt-1" }, "Failed inspections / total")),
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 5 \u2022 Evidence Compliance"),
                    element("div", { className: "text-xl font-bold text-blue-700" },
                        performance.evidenceComplianceRate?.toFixed(1) ?? '0.0',
                        "%"),
                    element("div", { className: "text-[11px] text-slate-500 mt-1" }, "Compliant photo / GPS evidence")),
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 6 \u2022 Avg Turnaround Time"),
                    element("div", { className: "text-xl font-bold text-slate-900" },
                        performance.avgInspectionTurnaroundHours?.toFixed(1) ?? '0.0',
                        "h"),
                    element("div", { className: "text-[11px] text-slate-500 mt-1" }, "Inspection review elapsed")),
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 7 \u2022 Corrective Action Time"),
                    element("div", { className: "text-xl font-bold text-slate-900" },
                        performance.avgCorrectiveActionResolutionHours?.toFixed(1) ?? '0.0',
                        "h"),
                    element("div", { className: "text-[11px] text-slate-500 mt-1" }, "Rework resolution elapsed")),
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 8 \u2022 Overdue Assignments"),
                    element("div", { className: "text-xl font-bold text-rose-700" }, performance.overdueAssignmentsCount ?? 0),
                    element("div", { className: "text-[11px] text-slate-500 mt-1" }, "Breached target delivery date")),
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 9 \u2022 Delay Magnitude"),
                    element("div", { className: "text-xl font-bold text-slate-900" },
                        performance.avgDelayDays?.toFixed(1) ?? '0.0',
                        " days"),
                    element("div", { className: "text-[11px] text-slate-500 mt-1" }, "Mean days over deadline")),
                element("div", { className: "bg-white rounded-xl p-4 border border-surface-border shadow-card" },
                    element("div", { className: "text-slate-400 text-[10px] font-bold uppercase tracking-wider mb-1" }, "KPI 10 \u2022 Simulated Settlement"),
                    element("div", { className: "text-xl font-bold text-emerald-700 font-mono" },
                        "\u20B9",
                        ((performance.totalSimulatedSettled || 0) / 100000).toFixed(2),
                        " L"),
                    element("div", { className: "text-[11px] text-amber-600 font-medium mt-1" }, "Simulated payment records")))),
        element("div", { className: "bg-white rounded-xl p-5 border border-surface-border shadow-card" },
            element("h4", { className: "font-bold text-xs uppercase tracking-wider text-slate-500 mb-3" }, "Statistical Sample Diagnostics & Entity Volume"),
            element("div", { className: "grid grid-cols-2 sm:grid-cols-5 gap-3 text-xs" },
                element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                    element("span", { className: "text-slate-400 block" }, "Total Work Orders"),
                    element("span", { className: "font-bold text-slate-800 text-sm" }, performance.sampleCounts?.totalAssignments ?? 0)),
                element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                    element("span", { className: "text-slate-400 block" }, "Completed Work Orders"),
                    element("span", { className: "font-bold text-slate-800 text-sm" }, performance.sampleCounts?.completedAssignments ?? 0)),
                element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                    element("span", { className: "text-slate-400 block" }, "Inspections Evaluated"),
                    element("span", { className: "font-bold text-slate-800 text-sm" }, performance.sampleCounts?.inspectedAssignments ?? 0)),
                element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                    element("span", { className: "text-slate-400 block" }, "Corrective Action Tickets"),
                    element("span", { className: "font-bold text-slate-800 text-sm" }, performance.sampleCounts?.correctiveActionsTotal ?? 0)),
                element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                    element("span", { className: "text-slate-400 block" }, "Milestone Claims Filed"),
                    element("span", { className: "font-bold text-slate-800 text-sm" }, performance.sampleCounts?.financialRequestsTotal ?? 0))))));
};
export default VendorPerformanceDetailPage;
