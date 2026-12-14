import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";

import { routeNavigate } from '../navigation';
import { ClipboardCheck, Search, Filter, CheckCircle2, AlertTriangle, Clock, Ruler, Wrench, RefreshCw, UserCheck, ShieldAlert, ArrowUpRight } from "../icons";
import { humanReviewService } from '../services/humanReviewService';

import { PageContainer } from '../components/layout/PageContainer';
export const HumanReviewQueuePage = () => {
    const navigate = routeNavigate();
    const { user } = authState();
    const [reviews, setReviews] = localSignal([]);
    const [loading, setLoading] = localSignal(true);
    const [error, setError] = localSignal(null);
    // Filters
    const [activeTab, setActiveTab] = localSignal('ALL');
    const [kpiFilter, setKpiFilter] = localSignal('ALL');
    const [selectedPriority, setSelectedPriority] = localSignal('ALL');
    const [searchQuery, setSearchQuery] = localSignal('');
    // Reviewer assignment modal state
    const [assigningReview, setAssigningReview] = localSignal(null);
    const [reviewerIdInput, setReviewerIdInput] = localSignal('');
    const [isAssigning, setIsAssigning] = localSignal(false);
    const fetchQueue = async () => {
        try {
            setLoading(true);
            setError(null);
            const params = {};
            if (activeTab !== 'ALL')
                params.status = activeTab;
            if (selectedPriority !== 'ALL')
                params.priority = selectedPriority;
            if (searchQuery.trim())
                params.search = searchQuery.trim();
            const res = await humanReviewService.getReviewQueue(params);
        setReviews(res.content);
    }catch(err){setReviews([]);setError(err.response?.data?.message||err.message);}
        finally {
            setLoading(false);
        }
    };
    observe(() => {
        fetchQueue();
    }, [activeTab, selectedPriority]);
    const handleSearchSubmit = (e) => {
        e.preventDefault();
        fetchQueue();
    };
    const handleAssignSubmit = async (e) => {
        e.preventDefault();
        if (!assigningReview)
            return;
        try {
            setIsAssigning(true);
            const assignedId = reviewerIdInput.trim() || user?.id || '';
            await humanReviewService.assignReviewer(assigningReview.id, assignedId);
            setAssigningReview(null);
            setReviewerIdInput('');
            await fetchQueue();
        }
        catch (err) {
        setError(err.response?.data?.message||err.message);
        }
        finally {
            setIsAssigning(false);
        }
    };
    // Filtered reviews based on active KPI card, tab, priority, and search
    const filteredReviews = derive(() => {
        return reviews.filter((r) => {
            if (kpiFilter === 'MEASUREMENTS' && (r.pendingMeasurementsCount || 0) <= 0)
                return false;
            if (kpiFilter === 'REWORK' && (r.openCorrectiveActionsCount || 0) <= 0)
                return false;
            if (kpiFilter === 'ESCALATED' && r.status !== 'ESCALATED' && r.priority !== 'CRITICAL')
                return false;
            if (activeTab !== 'ALL' && r.status !== activeTab)
                return false;
            if (selectedPriority !== 'ALL' && r.priority !== selectedPriority)
                return false;
            if (searchQuery.trim()) {
                const q = searchQuery.toLowerCase();
                const match = r.reviewCode.toLowerCase().includes(q) ||
                    r.projectName?.toLowerCase().includes(q) ||
                    r.workZoneName?.toLowerCase().includes(q) ||
                    r.vendorName?.toLowerCase().includes(q) ||
                    r.assignmentCode?.toLowerCase().includes(q);
                if (!match)
                    return false;
            }
            return true;
        });
    }, [reviews, kpiFilter, activeTab, selectedPriority, searchQuery]);
    const handleKpiClick = (target) => {
        if (target === 'ALL') {
            setKpiFilter('ALL');
            setActiveTab('ALL');
            setSelectedPriority('ALL');
            setSearchQuery('');
            return;
        }
        const isAlreadyActive = kpiFilter === target;
        if (isAlreadyActive) {
            setKpiFilter('ALL');
            setActiveTab('ALL');
            return;
        }
        setKpiFilter(target);
        if (target === 'PENDING') {
            setActiveTab('PENDING');
        }
        else if (target === 'IN_REVIEW') {
            setActiveTab('IN_REVIEW');
        }
        else {
            setActiveTab('ALL');
        }
    };
    // Quick metrics
    const stats = derive(() => {
        const total = reviews.length;
        const pending = reviews.filter(r => r.status === 'PENDING').length;
        const inReview = reviews.filter(r => r.status === 'IN_REVIEW').length;
        const pendingMeasurements = reviews.reduce((acc, r) => acc + (r.pendingMeasurementsCount || 0), 0);
        const openRework = reviews.reduce((acc, r) => acc + (r.openCorrectiveActionsCount || 0), 0);
        const escalated = reviews.filter(r => r.status === 'ESCALATED' || r.priority === 'CRITICAL').length;
        return { total, pending, inReview, pendingMeasurements, openRework, escalated };
    }, [reviews]);
    const getPriorityBadge = (p) => {
        switch (p) {
            case 'CRITICAL':
                return element("span", { className: "inline-flex items-center px-2 py-0.5 rounded text-xs font-bold bg-rose-50 text-rose-800 border border-rose-300" }, "CRITICAL");
            case 'HIGH':
                return element("span", { className: "inline-flex items-center px-2 py-0.5 rounded text-xs font-bold bg-amber-50 text-amber-900 border border-amber-300" }, "HIGH");
            case 'MEDIUM':
                return element("span", { className: "inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-blue-50 text-blue-800 border border-blue-200" }, "MEDIUM");
            case 'LOW':
            default:
                return element("span", { className: "inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-slate-100 text-slate-700 border border-slate-300" }, "LOW");
        }
    };
    const getStatusBadge = (s) => {
        switch (s) {
            case 'PENDING':
                return (element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-amber-50 text-amber-900 border border-amber-300 shadow-2xs" },
                    element(Clock, { className: "w-3 h-3 text-amber-700" }),
                    " PENDING"));
            case 'IN_REVIEW':
                return (element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-sky-50 text-sky-900 border border-sky-300 shadow-2xs" },
                    element(RefreshCw, { className: "w-3 h-3 text-sky-700 animate-spin" }),
                    " IN REVIEW"));
            case 'COMPLETED':
                return (element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-emerald-50 text-emerald-900 border border-emerald-300 shadow-2xs" },
                    element(CheckCircle2, { className: "w-3 h-3 text-emerald-700" }),
                    " COMPLETED"));
            case 'ESCALATED':
                return (element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-rose-50 text-rose-900 border border-rose-300 shadow-2xs" },
                    element(ShieldAlert, { className: "w-3 h-3 text-rose-700" }),
                    " ESCALATED"));
            default:
                return element("span", { className: "inline-flex items-center px-2 py-1 rounded text-xs bg-slate-100 text-slate-800 font-medium" }, s);
        }
    };
    return (element(PageContainer, { className: "space-y-6" },
        element("div", { className: "flex flex-col md:flex-row md:items-center justify-between gap-4 pb-5 border-b border-slate-200/90" },
            element("div", { className: "flex items-center gap-3" },
                element("div", { className: "p-2.5 bg-[#2563EB]/15 border border-[#2563EB]/30 rounded-xl text-[#1D4ED8] shadow-xs" },
                    element(ClipboardCheck, { className: "w-6 h-6" })),
                element("div", null,
                    element("h1", { className: "text-2xl font-bold text-slate-900 tracking-tight" }, "Quality Inspection & Human Review"),
                    element("p", { className: "text-sm text-slate-600 mt-0.5" }, "Authoritative human engineering decisions, onsite physical measurement verification, and corrective rework governance."))),
            element("div", { className: "flex items-center gap-2.5" },
                element("button", { onClick: () => fetchQueue(), disabled: loading, className: "flex items-center gap-2 px-4 py-2 bg-white hover:bg-slate-50 text-slate-900 border border-slate-200/90 hover:border-slate-400 rounded-xl text-xs font-semibold transition shadow-xs cursor-pointer" },
                    element(RefreshCw, { className: `w-3.5 h-3.5 ${loading ? 'animate-spin text-[#2563EB]' : 'text-slate-500'}` }),
                    element("span", null, "Refresh")))),
        element("div", { className: "grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3.5" },
            element("button", { type: "button", onClick: () => handleKpiClick('ALL'), "aria-pressed": kpiFilter === 'ALL' && activeTab === 'ALL' && selectedPriority === 'ALL', className: `text-left bg-white rounded-xl p-4 shadow-xs hover:shadow-sm transition-all cursor-pointer border ${kpiFilter === 'ALL' && activeTab === 'ALL' && selectedPriority === 'ALL'
                    ? 'border-[#2563EB] ring-2 ring-blue-500/25'
                    : 'border-slate-200/90 hover:border-blue-300'}` },
                element("div", { className: "flex items-center justify-between gap-1" },
                    element("span", { className: "text-[11px] font-bold text-slate-600 uppercase tracking-wider block" }, "Total Queue"),
                    kpiFilter === 'ALL' && activeTab === 'ALL' && (element("span", { className: "w-2 h-2 rounded-full bg-[#2563EB]" }))),
                element("div", { className: "text-2xl font-bold text-slate-900 mt-1" }, stats.total),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Total assessments")),
            element("button", { type: "button", onClick: () => handleKpiClick('PENDING'), "aria-pressed": kpiFilter === 'PENDING', className: `text-left bg-white rounded-xl p-4 shadow-xs hover:shadow-sm transition-all cursor-pointer border ${kpiFilter === 'PENDING'
                    ? 'border-amber-500 ring-2 ring-amber-500/25'
                    : 'border-amber-200/90 hover:border-amber-400'}` },
                element("div", { className: "flex items-center justify-between gap-1" },
                    element("span", { className: "text-[11px] font-bold text-amber-800 uppercase tracking-wider block" }, "Pending"),
                    kpiFilter === 'PENDING' && element("span", { className: "w-2 h-2 rounded-full bg-amber-500" })),
                element("div", { className: "text-2xl font-bold text-amber-700 mt-1" }, stats.pending),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Awaiting reviewer")),
            element("button", { type: "button", onClick: () => handleKpiClick('IN_REVIEW'), "aria-pressed": kpiFilter === 'IN_REVIEW', className: `text-left bg-white rounded-xl p-4 shadow-xs hover:shadow-sm transition-all cursor-pointer border ${kpiFilter === 'IN_REVIEW'
                    ? 'border-sky-500 ring-2 ring-sky-500/25'
                    : 'border-sky-200/90 hover:border-sky-400'}` },
                element("div", { className: "flex items-center justify-between gap-1" },
                    element("span", { className: "text-[11px] font-bold text-sky-800 uppercase tracking-wider block" }, "In Review"),
                    kpiFilter === 'IN_REVIEW' && element("span", { className: "w-2 h-2 rounded-full bg-sky-500" })),
                element("div", { className: "text-2xl font-bold text-sky-700 mt-1" }, stats.inReview),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Actively evaluating")),
            element("button", { type: "button", onClick: () => handleKpiClick('MEASUREMENTS'), "aria-pressed": kpiFilter === 'MEASUREMENTS', className: `text-left bg-white rounded-xl p-4 shadow-xs hover:shadow-sm transition-all cursor-pointer border ${kpiFilter === 'MEASUREMENTS'
                    ? 'border-purple-500 ring-2 ring-purple-500/25'
                    : 'border-purple-200/90 hover:border-purple-400'}` },
                element("div", { className: "flex items-center justify-between gap-1" },
                    element("span", { className: "text-[11px] font-bold text-purple-800 uppercase tracking-wider block" }, "Measurements"),
                    kpiFilter === 'MEASUREMENTS' && element("span", { className: "w-2 h-2 rounded-full bg-purple-500" })),
                element("div", { className: "text-2xl font-bold text-purple-700 mt-1" }, stats.pendingMeasurements),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Dipstick / tests needed")),
            element("button", { type: "button", onClick: () => handleKpiClick('REWORK'), "aria-pressed": kpiFilter === 'REWORK', className: `text-left bg-white rounded-xl p-4 shadow-xs hover:shadow-sm transition-all cursor-pointer border ${kpiFilter === 'REWORK'
                    ? 'border-orange-500 ring-2 ring-orange-500/25'
                    : 'border-orange-200/90 hover:border-orange-400'}` },
                element("div", { className: "flex items-center justify-between gap-1" },
                    element("span", { className: "text-[11px] font-bold text-orange-800 uppercase tracking-wider block" }, "Open Rework"),
                    kpiFilter === 'REWORK' && element("span", { className: "w-2 h-2 rounded-full bg-orange-500" })),
                element("div", { className: "text-2xl font-bold text-orange-700 mt-1" }, stats.openRework),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Active corrective actions")),
            element("button", { type: "button", onClick: () => handleKpiClick('ESCALATED'), "aria-pressed": kpiFilter === 'ESCALATED', className: `text-left bg-white rounded-xl p-4 shadow-xs hover:shadow-sm transition-all cursor-pointer border ${kpiFilter === 'ESCALATED'
                    ? 'border-rose-500 ring-2 ring-rose-500/25'
                    : 'border-rose-200/90 hover:border-rose-400'}` },
                element("div", { className: "flex items-center justify-between gap-1" },
                    element("span", { className: "text-[11px] font-bold text-rose-800 uppercase tracking-wider block" }, "Escalated"),
                    kpiFilter === 'ESCALATED' && element("span", { className: "w-2 h-2 rounded-full bg-rose-500" })),
                element("div", { className: "text-2xl font-bold text-rose-700 mt-1" }, stats.escalated),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Critical / Dispute"))),
        element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-3 shadow-xs flex flex-col md:flex-row items-stretch md:items-center justify-between gap-3" },
            element("div", { className: "bg-slate-100 p-1 rounded-lg flex flex-wrap gap-1 border border-slate-200/80" }, ['ALL', 'PENDING', 'IN_REVIEW', 'COMPLETED', 'ESCALATED'].map((tab) => (element("button", { key: tab, type: "button", onClick: () => {
                    setActiveTab(tab);
                    setKpiFilter('ALL');
                }, className: `px-3 py-1.5 rounded-md text-xs font-semibold transition cursor-pointer ${activeTab === tab && kpiFilter === 'ALL'
                    ? 'bg-white text-slate-900 shadow-xs border border-slate-200/60'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-200/60'}` }, tab.replace('_', ' '))))),
            element("div", { className: "flex flex-wrap items-center gap-2.5" },
                element("form", { onSubmit: handleSearchSubmit, className: "relative flex-1 sm:w-64" },
                    element(Search, { className: "w-4 h-4 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2" }),
                    element("input", { type: "text", placeholder: "Search code, zone, vendor...", value: searchQuery, onChange: (e) => setSearchQuery(e.target.value), className: "w-full bg-slate-50 border border-slate-200 rounded-lg pl-9 pr-3 py-1.5 text-xs text-slate-900 placeholder:text-slate-400 focus:outline-hidden focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:bg-white transition" })),
                element("div", { className: "flex items-center gap-1.5" },
                    element(Filter, { className: "w-3.5 h-3.5 text-slate-500" }),
                    element("select", { value: selectedPriority, onChange: (e) => setSelectedPriority(e.target.value), "aria-label": "Filter by priority", className: "bg-slate-50 border border-slate-200 rounded-lg px-2.5 py-1.5 text-xs text-slate-800 font-medium focus:outline-hidden focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 cursor-pointer" },
                        element("option", { value: "ALL" }, "All Priorities"),
                        element("option", { value: "CRITICAL" }, "Critical"),
                        element("option", { value: "HIGH" }, "High"),
                        element("option", { value: "MEDIUM" }, "Medium"),
                        element("option", { value: "LOW" }, "Low"))))),
        element("div", { className: "bg-white border border-slate-200/90 rounded-xl overflow-hidden shadow-xs" }, loading ? (element("div", { className: "p-12 text-center text-slate-500 flex flex-col items-center justify-center gap-3" },
            element(RefreshCw, { className: "w-8 h-8 text-[#2563EB] animate-spin" }),
            element("span", { className: "text-sm font-medium" }, "Fetching human inspection reviews..."))) : error ? (element("div", { className: "p-8 text-center bg-rose-50 border-t border-rose-200 text-rose-800 flex flex-col items-center gap-2" },
            element(AlertTriangle, { className: "w-8 h-8 text-rose-600" }),
            element("span", { className: "text-sm font-semibold" }, error))) : filteredReviews.length === 0 ? (element("div", { className: "p-12 text-center text-slate-500 flex flex-col items-center gap-3" },
            element(CheckCircle2, { className: "w-10 h-10 text-emerald-600" }),
            element("div", { className: "text-base font-bold text-slate-900" }, "No Inspection Reviews Found"),
            element("p", { className: "text-xs text-slate-600 max-w-md" }, "There are currently no reviews matching your filters. When quality assessments are generated from submitted vendor evidence, they will appear here."))) : (element("div", { className: "overflow-x-auto" },
            element("table", { className: "w-full text-left border-collapse" },
                element("thead", null,
                    element("tr", { className: "border-b border-slate-200 bg-slate-50 text-[11px] font-bold text-slate-600 uppercase tracking-wider" },
                        element("th", { className: "py-3 px-4" }, "Review ID"),
                        element("th", { className: "py-3 px-4" }, "Work Zone / Project"),
                        element("th", { className: "py-3 px-4" }, "Vendor & Work Type"),
                        element("th", { className: "py-3 px-4" }, "Evidence & Findings"),
                        element("th", { className: "py-3 px-4" }, "Onsite Requirements"),
                        element("th", { className: "py-3 px-4" }, "Status & Priority"),
                        element("th", { className: "py-3 px-4" }, "Reviewer"),
                        element("th", { className: "py-3 px-4 text-right" }, "Action"))),
                element("tbody", { className: "divide-y divide-slate-100 text-xs" }, filteredReviews.map((r) => (element("tr", { key: r.id, className: "hover:bg-slate-50/80 transition" },
                    element("td", { className: "py-3.5 px-4 font-mono font-bold text-[#1D4ED8]" },
                        element("div", null, r.reviewCode),
                        element("div", { className: "text-[10px] text-slate-500 font-sans mt-0.5" }, r.assignmentCode)),
                    element("td", { className: "py-3.5 px-4" },
                        element("div", { className: "font-bold text-slate-900 truncate max-w-[190px]" }, r.workZoneName),
                        element("div", { className: "text-[11px] text-slate-500 truncate max-w-[190px]" },
                            r.projectName,
                            " ",
                            r.pincode ? `(${r.pincode})` : '')),
                    element("td", { className: "py-3.5 px-4" },
                        element("div", { className: "font-semibold text-slate-800" }, r.vendorName),
                        element("span", { className: "inline-block mt-0.5 px-2 py-0.5 bg-slate-100 text-[#1D4ED8] border border-slate-200 rounded text-[10px] font-semibold" }, r.workType?.replace('_', ' '))),
                    element("td", { className: "py-3.5 px-4" },
                        element("div", { className: "flex items-center gap-1.5" },
                            element("span", { className: "text-slate-800 font-bold" },
                                r.evidenceCompletenessScore?.toFixed(0),
                                "%"),
                            element("span", { className: "text-[10px] text-slate-500" }, "completeness")),
                        element("div", { className: "flex items-center gap-1 mt-1 text-[11px]" },
                            element("span", { className: "px-1.5 py-0.2 bg-emerald-50 text-emerald-800 border border-emerald-300 rounded font-bold" },
                                r.passedCount,
                                "P"),
                            element("span", { className: "px-1.5 py-0.2 bg-amber-50 text-amber-800 border border-amber-300 rounded font-bold" },
                                r.flaggedCount,
                                "F"),
                            element("span", { className: "px-1.5 py-0.2 bg-rose-50 text-rose-800 border border-rose-300 rounded font-bold" },
                                r.failedCount,
                                "X"))),
                    element("td", { className: "py-3.5 px-4" },
                        element("div", { className: "space-y-1 text-[11px]" },
                            r.pendingMeasurementsCount > 0 ? (element("div", { className: "flex items-center gap-1.5 text-purple-700 font-semibold" },
                                element(Ruler, { className: "w-3.5 h-3.5" }),
                                element("span", null,
                                    r.pendingMeasurementsCount,
                                    " measurement(s)"))) : (element("div", { className: "text-slate-400 text-[10px]" }, "No pending measurements")),
                            r.openCorrectiveActionsCount > 0 && (element("div", { className: "flex items-center gap-1.5 text-orange-700 font-semibold" },
                                element(Wrench, { className: "w-3.5 h-3.5" }),
                                element("span", null,
                                    r.openCorrectiveActionsCount,
                                    " rework notice(s)"))))),
                    element("td", { className: "py-3.5 px-4" },
                        element("div", { className: "space-y-1" },
                            element("div", null, getStatusBadge(r.status)),
                            element("div", { className: "mt-0.5" }, getPriorityBadge(r.priority)))),
                    element("td", { className: "py-3.5 px-4 text-slate-700" }, r.assignedReviewerName ? (element("div", { className: "flex items-center gap-1.5 text-xs font-medium text-slate-800" },
                        element(UserCheck, { className: "w-3.5 h-3.5 text-[#1D4ED8]" }),
                        element("span", null, r.assignedReviewerName))) : (element("button", { onClick: () => setAssigningReview(r), className: "px-2 py-1 bg-white hover:bg-slate-50 text-[#1D4ED8] border border-blue-200 rounded text-[11px] font-semibold transition cursor-pointer" }, "+ Assign Reviewer"))),
                    element("td", { className: "py-3.5 px-4 text-right" },
                        element("button", { onClick: () => navigate(`/human-review/${r.id}`), className: "inline-flex items-center gap-1.5 px-3 py-1.5 bg-blue-50 hover:bg-blue-100 text-[#1D4ED8] border border-blue-200 rounded-lg text-xs font-bold transition group shadow-2xs cursor-pointer" },
                            "Open Workspace",
                            element(ArrowUpRight, { className: "w-3.5 h-3.5 group-hover:translate-x-0.5 group-hover:-translate-y-0.5 transition-transform" }))))))))))),
        assigningReview && (element("div", { className: "fixed inset-0 z-50 bg-[#10243A]/60 backdrop-blur-xs flex items-center justify-center p-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-2xl max-w-md w-full p-6 shadow-2xl space-y-4" },
                element("div", { className: "flex items-center justify-between border-b border-[#E2E8F0] pb-3" },
                    element("h3", { className: "text-base font-bold text-slate-900 flex items-center gap-2" },
                        element(UserCheck, { className: "w-5 h-5 text-[#1D4ED8]" }),
                        "Assign Reviewer"),
                    element("button", { onClick: () => setAssigningReview(null), className: "text-slate-400 hover:text-slate-700 text-sm font-bold cursor-pointer" }, "\u2715")),
                element("p", { className: "text-xs text-slate-600 leading-relaxed" },
                    "Assign inspection review ",
                    element("strong", { className: "text-[#1D4ED8] font-mono" }, assigningReview.reviewCode),
                    " to a Field Engineer or Project Manager for authoritative assessment."),
                element("form", { onSubmit: handleAssignSubmit, className: "space-y-4" },
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Reviewer User ID (or assign to self)"),
                        element("input", { type: "text", placeholder: user?.fullName ? `Assign to me (${user.fullName})` : 'Enter Reviewer User ID', value: reviewerIdInput, onChange: (e) => setReviewerIdInput(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg px-3 py-2 text-xs text-slate-900 focus:outline-hidden focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:bg-white" }),
                        element("span", { className: "text-[11px] text-slate-500 mt-1 block" },
                            "Leave blank to self-assign as current operator (",
                            user?.fullName || 'Current User',
                            ").")),
                    element("div", { className: "flex items-center justify-end gap-2.5 pt-3 border-t border-[#E2E8F0]" },
                        element("button", { type: "button", onClick: () => setAssigningReview(null), className: "px-3 py-1.5 text-xs text-slate-600 hover:text-slate-900 font-semibold cursor-pointer" }, "Cancel"),
                        element("button", { type: "submit", disabled: isAssigning, className: "px-4 py-2 bg-[#2563EB] hover:bg-[#1D4ED8] text-white font-bold rounded-lg text-xs shadow-xs disabled:opacity-50 cursor-pointer" }, isAssigning ? 'Assigning...' : 'Confirm Assignment'))))))));
};
export default HumanReviewQueuePage;
