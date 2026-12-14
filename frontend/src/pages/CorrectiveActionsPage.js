import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";

import { Wrench, Search, Filter, CheckCircle2, AlertTriangle, Clock, Camera, UserCheck, RefreshCw, Calendar } from "../icons";
import { humanReviewService } from '../services/humanReviewService';
import { PageContainer } from '../components/layout/PageContainer';
export const CorrectiveActionsPage = () => {
    const [actions, setActions] = localSignal([]);
    const [loading, setLoading] = localSignal(true);
    const [error, setError] = localSignal(null);
    // Filters
    const [activeTab, setActiveTab] = localSignal('ALL');
    const [selectedPriority, setSelectedPriority] = localSignal('ALL');
    const [searchQuery, setSearchQuery] = localSignal('');
    // Verification modal state
    const [verifyingAction, setVerifyingAction] = localSignal(null);
    const [resolutionNotes, setResolutionNotes] = localSignal('');
    const [isVerifying, setIsVerifying] = localSignal(false);
    const fetchActions = async () => {
        try {
            setLoading(true);
            setError(null);
            const params = {};
            if (activeTab !== 'ALL')
                params.status = activeTab;
            if (selectedPriority !== 'ALL')
                params.priority = selectedPriority;
            const res = await humanReviewService.getCorrectiveActions(params);
        setActions(res.content);
    }catch(err){setActions([]);setError(err.response?.data?.message||err.message);}
        finally {
            setLoading(false);
        }
    };
    observe(() => {
        fetchActions();
    }, [activeTab, selectedPriority]);
    const handleVerifySubmit = async (approved) => {
        if (!verifyingAction)
            return;
        try {
            setIsVerifying(true);
            await humanReviewService.verifyCorrectiveAction(verifyingAction.id, {
                approved,
                resolutionNotes: resolutionNotes || (approved ? 'Rework verified and compliant' : 'Rework rejected - re-work required')
            });
            setVerifyingAction(null);
            setResolutionNotes('');
            await fetchActions();
        }
        catch (err) {
        setError(err.response?.data?.message||err.message);
        }
        finally {
            setIsVerifying(false);
        }
    };
    const filteredActions = derive(() => {
        return actions.filter((a) => {
            if (activeTab !== 'ALL' && a.status !== activeTab)
                return false;
            if (selectedPriority !== 'ALL' && a.priority !== selectedPriority)
                return false;
            if (searchQuery.trim()) {
                const q = searchQuery.toLowerCase();
                const match = a.actionCode.toLowerCase().includes(q) ||
                    a.actionType.toLowerCase().includes(q) ||
                    a.problemDescription.toLowerCase().includes(q) ||
                    a.requiredAction.toLowerCase().includes(q);
                if (!match)
                    return false;
            }
            return true;
        });
    }, [actions, activeTab, selectedPriority, searchQuery]);
    const stats = derive(() => {
        const total = actions.length;
        const open = actions.filter((a) => a.status === 'OPEN' || a.status === 'IN_PROGRESS').length;
        const awaitingVerification = actions.filter((a) => a.status === 'SUBMITTED_FOR_VERIFICATION').length;
        const closed = actions.filter((a) => a.status === 'VERIFIED_CLOSED').length;
        return { total, open, awaitingVerification, closed };
    }, [actions]);
    const getStatusBadge = (s) => {
        switch (s) {
            case 'OPEN':
                return (element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-rose-50 text-rose-800 border border-rose-300 shadow-2xs" },
                    element(Clock, { className: "w-3 h-3 text-rose-700" }),
                    " OPEN"));
            case 'IN_PROGRESS':
                return (element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-amber-50 text-amber-900 border border-amber-300 shadow-2xs" },
                    element(Wrench, { className: "w-3 h-3 text-amber-700" }),
                    " IN PROGRESS"));
            case 'SUBMITTED_FOR_VERIFICATION':
                return (element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-sky-50 text-sky-900 border border-sky-300 shadow-2xs" },
                    element(Camera, { className: "w-3 h-3 text-sky-700" }),
                    " AWAITING INSPECTOR"));
            case 'VERIFIED_CLOSED':
                return (element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-emerald-50 text-emerald-900 border border-emerald-300 shadow-2xs" },
                    element(CheckCircle2, { className: "w-3 h-3 text-emerald-700" }),
                    " VERIFIED & CLOSED"));
            case 'REJECTED':
                return (element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-red-50 text-red-900 border border-red-300 shadow-2xs" },
                    element(AlertTriangle, { className: "w-3 h-3 text-red-700" }),
                    " REJECTED"));
            default:
                return element("span", { className: "px-2 py-0.5 rounded text-xs bg-slate-100 text-slate-700 font-medium" }, s);
        }
    };
    return (element(PageContainer, { className: "space-y-6" },
        element("div", { className: "flex flex-col md:flex-row md:items-center justify-between gap-4 border-b border-slate-200/90 pb-5" },
            element("div", { className: "flex items-center gap-3" },
                element("div", { className: "p-2.5 bg-orange-50 border border-orange-200 rounded-xl text-orange-700 shadow-2xs" },
                    element(Wrench, { className: "w-6 h-6" })),
                element("div", null,
                    element("h1", { className: "text-2xl font-bold text-slate-900 tracking-tight" }, "Corrective Action & Rework Ledger"),
                    element("p", { className: "text-sm text-slate-600 mt-0.5" }, "Field Engineer and Project Manager oversight of civil defects, warning tape remediation, and vendor rework proof."))),
            element("button", { onClick: () => fetchActions(), disabled: loading, className: "flex items-center gap-2 px-4 py-2 bg-white hover:bg-slate-50 text-slate-900 border border-slate-200/90 hover:border-slate-400 rounded-xl text-xs font-semibold transition shadow-xs cursor-pointer" },
                element(RefreshCw, { className: `w-3.5 h-3.5 ${loading ? 'animate-spin text-[#2563EB]' : 'text-slate-500'}` }),
                element("span", null, "Refresh"))),
        element("div", { className: "grid grid-cols-2 md:grid-cols-4 gap-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-4 shadow-xs hover:shadow-sm transition" },
                element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider block" }, "Total Notices"),
                element("div", { className: "text-2xl font-bold text-slate-900 mt-1" }, stats.total),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Across all projects")),
            element("div", { className: "bg-white border border-rose-200/90 rounded-xl p-4 shadow-xs hover:shadow-sm transition" },
                element("span", { className: "text-[11px] font-bold text-rose-800 uppercase tracking-wider block" }, "Open / In Progress"),
                element("div", { className: "text-2xl font-bold text-rose-700 mt-1" }, stats.open),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Vendor remediation required")),
            element("div", { className: "bg-white border border-sky-200/90 rounded-xl p-4 shadow-xs hover:shadow-sm transition" },
                element("span", { className: "text-[11px] font-bold text-sky-800 uppercase tracking-wider block" }, "Awaiting Verification"),
                element("div", { className: "text-2xl font-bold text-sky-700 mt-1" }, stats.awaitingVerification),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Vendor uploaded proof")),
            element("div", { className: "bg-white border border-emerald-200/90 rounded-xl p-4 shadow-xs hover:shadow-sm transition" },
                element("span", { className: "text-[11px] font-bold text-emerald-800 uppercase tracking-wider block" }, "Verified & Closed"),
                element("div", { className: "text-2xl font-bold text-emerald-700 mt-1" }, stats.closed),
                element("span", { className: "text-[11px] text-slate-500 mt-0.5 block" }, "Remediation cleared"))),
        element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-4 space-y-3 shadow-xs" },
            element("div", { className: "flex flex-col lg:flex-row lg:items-center justify-between gap-3" },
                element("div", { className: "flex flex-wrap items-center gap-1.5 bg-slate-100 p-1 rounded-xl border border-slate-200/80" }, ['ALL', 'OPEN', 'IN_PROGRESS', 'SUBMITTED_FOR_VERIFICATION', 'VERIFIED_CLOSED'].map((tab) => (element("button", { key: tab, onClick: () => setActiveTab(tab), className: `px-3 py-1.5 rounded-lg text-xs font-bold transition cursor-pointer ${activeTab === tab
                        ? 'bg-white text-orange-950 font-bold shadow-xs border border-slate-200/60'
                        : 'text-slate-600 hover:text-slate-900 hover:bg-slate-200/60'}` }, tab.replace(/_/g, ' '))))),
                element("div", { className: "flex flex-wrap items-center gap-2.5" },
                    element("div", { className: "relative min-w-[240px]" },
                        element(Search, { className: "w-4 h-4 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2" }),
                        element("input", { type: "text", placeholder: "Search action code, defect, remediation...", value: searchQuery, onChange: (e) => setSearchQuery(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-xl pl-9 pr-3 py-2 text-xs text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", { className: "flex items-center gap-1.5" },
                        element(Filter, { className: "w-3.5 h-3.5 text-slate-400" }),
                        element("select", { value: selectedPriority, onChange: (e) => setSelectedPriority(e.target.value), "aria-label": "Filter by priority", className: "bg-slate-50 border border-slate-300 rounded-xl px-3 py-2 text-xs text-slate-900 font-medium focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden cursor-pointer" },
                            element("option", { value: "ALL" }, "All Priorities"),
                            element("option", { value: "CRITICAL" }, "Critical"),
                            element("option", { value: "HIGH" }, "High"),
                            element("option", { value: "MEDIUM" }, "Medium"),
                            element("option", { value: "LOW" }, "Low")))))),
        element("div", { className: "space-y-4" }, loading ? (element("div", { className: "p-12 text-center text-slate-500 flex flex-col items-center justify-center gap-3 bg-white border border-slate-200/90 rounded-xl shadow-xs" },
            element(RefreshCw, { className: "w-8 h-8 text-[#2563EB] animate-spin" }),
            element("span", { className: "text-sm font-semibold text-slate-900" }, "Loading corrective actions..."))) : error ? (element("div", { className: "p-8 text-center text-rose-800 bg-rose-50 border border-rose-200 rounded-xl flex flex-col items-center gap-2 shadow-xs" },
            element(AlertTriangle, { className: "w-8 h-8 text-rose-600" }),
            element("span", { className: "text-sm font-bold" }, error))) : filteredActions.length === 0 ? (element("div", { className: "p-12 bg-white border border-slate-200/90 rounded-xl text-center text-slate-500 flex flex-col items-center gap-3 shadow-xs" },
            element(CheckCircle2, { className: "w-10 h-10 text-emerald-600" }),
            element("div", { className: "text-base font-bold text-slate-900" }, "No Corrective Actions Found"),
            element("p", { className: "text-xs text-slate-600 max-w-md" }, "No rework notices match your active filters. All inspection criteria are either compliant or have already been resolved."))) : (filteredActions.map((ca) => (element("div", { key: ca.id, className: `bg-white border rounded-xl p-5 space-y-4 shadow-xs hover:shadow-sm transition ${ca.status === 'SUBMITTED_FOR_VERIFICATION'
                ? 'border-sky-300 ring-1 ring-sky-300/40'
                : ca.status === 'OPEN'
                    ? 'border-rose-300 ring-1 ring-rose-300/40'
                    : ca.status === 'IN_PROGRESS'
                        ? 'border-amber-300 ring-1 ring-amber-300/30'
                        : 'border-slate-200/90'}` },
            element("div", { className: "flex flex-col sm:flex-row sm:items-start justify-between gap-3" },
                element("div", { className: "space-y-1.5" },
                    element("div", { className: "flex flex-wrap items-center gap-2" },
                        element("span", { className: "font-mono text-xs font-bold text-orange-800 px-2 py-0.5 bg-orange-50 rounded border border-orange-200" }, ca.actionCode),
                        element("span", { className: "font-bold text-slate-900 text-base" }, ca.actionType.replace(/_/g, ' ')),
                        element("div", null, getStatusBadge(ca.status)),
                        element("span", { className: "px-2 py-0.5 rounded text-[11px] font-semibold bg-slate-100 text-slate-700 border border-slate-200" },
                            "Priority: ",
                            ca.priority),
                        element("span", { className: "px-1.5 py-0.5 rounded text-[10px] font-semibold bg-slate-100 text-slate-600 border border-slate-200" }, ca.severity)),
                    element("div", { className: "text-xs font-semibold text-rose-800 bg-rose-50/70 border border-rose-200/80 rounded-lg p-2.5" },
                        "Defect Identified: ",
                        ca.problemDescription),
                    element("div", { className: "text-xs text-slate-900 bg-slate-50 border border-slate-200/80 rounded-lg p-2.5 leading-relaxed font-medium" },
                        "Required Remediation: ",
                        element("strong", { className: "text-slate-900 font-bold" }, ca.requiredAction)),
                    ca.vendorReworkNotes && (element("div", { className: "text-xs text-sky-900 bg-sky-50/70 border border-sky-200/80 rounded-lg p-2.5" },
                        element("strong", { className: "text-sky-950 font-bold" }, "Vendor Rework Note:"),
                        " ",
                        ca.vendorReworkNotes)),
                    ca.inspectorResolutionNotes && (element("div", { className: "text-xs text-emerald-900 bg-emerald-50/70 border border-emerald-200/80 rounded-lg p-2.5" },
                        element("strong", { className: "text-emerald-950 font-bold" }, "Inspector Resolution:"),
                        " ",
                        ca.inspectorResolutionNotes))),
                element("div", { className: "flex flex-col sm:items-end gap-2.5 shrink-0" },
                    ca.dueDate && (element("div", { className: "flex items-center gap-1.5 text-xs text-slate-600 font-medium" },
                        element(Calendar, { className: "w-3.5 h-3.5 text-slate-500" }),
                        element("span", null,
                            "Due: ",
                            new Date(ca.dueDate).toLocaleDateString()))),
                    ca.status === 'SUBMITTED_FOR_VERIFICATION' && (element("button", { onClick: () => setVerifyingAction(ca), className: "px-4 py-2 bg-[#2563EB] hover:bg-[#1D4ED8] text-white rounded-lg text-xs font-bold transition shadow-xs cursor-pointer flex items-center gap-1.5" },
                        element(UserCheck, { className: "w-4 h-4" }),
                        "Verify Vendor Proof")),
                    ca.status === 'VERIFIED_CLOSED' && (element("div", { className: "flex items-center gap-1 text-xs text-emerald-800 font-bold bg-emerald-50 border border-emerald-200 px-3 py-1 rounded-lg" },
                        element(CheckCircle2, { className: "w-3.5 h-3.5 text-emerald-600" }),
                        element("span", null,
                            "Closed by ",
                            ca.verifiedByName || 'Field Engineer'))))),
            ca.evidenceList && ca.evidenceList.length > 0 && (element("div", { className: "bg-slate-50 rounded-xl p-3.5 border border-slate-200 space-y-2" },
                element("div", { className: "text-[11px] font-bold text-slate-600 flex items-center gap-1.5" },
                    element(Camera, { className: "w-3.5 h-3.5 text-[#1D4ED8]" }),
                    "Submitted Vendor Proof Documents (",
                    ca.evidenceList.length,
                    ")"),
                element("div", { className: "grid grid-cols-1 md:grid-cols-2 gap-2 text-xs" }, ca.evidenceList.map((ev) => (element("div", { key: ev.id, className: "p-3 bg-white rounded-lg border border-slate-200 space-y-1 shadow-2xs" },
                    element("div", { className: "flex items-center justify-between" },
                        element("span", { className: "font-mono text-[#1D4ED8] text-[11px] font-bold" }, ev.evidenceCode),
                        element("span", { className: "text-[10px] text-slate-500" }, new Date(ev.submittedAt).toLocaleString())),
                    element("div", { className: "text-slate-700 text-xs" }, ev.vendorNotes || 'Remediation proof uploaded by vendor.')))))))))))),
        verifyingAction && (element("div", { className: "fixed inset-0 z-50 bg-[#10243A]/60 backdrop-blur-xs flex items-center justify-center p-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-2xl max-w-md w-full p-6 shadow-xl space-y-4" },
                element("div", { className: "flex items-center justify-between border-b border-slate-200/90 pb-3" },
                    element("h3", { className: "text-base font-bold text-slate-900 flex items-center gap-2" },
                        element(UserCheck, { className: "w-5 h-5 text-[#1D4ED8]" }),
                        "Sign-off Corrective Action"),
                    element("button", { onClick: () => setVerifyingAction(null), className: "text-slate-400 hover:text-slate-700 text-sm font-bold cursor-pointer" }, "\u2715")),
                element("p", { className: "text-xs text-slate-700" },
                    "Evaluating remediation proof submitted for notice ",
                    element("strong", { className: "text-orange-800" }, verifyingAction.actionCode),
                    " (",
                    verifyingAction.actionType,
                    ")."),
                element("div", null,
                    element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Inspector Sign-off Comments"),
                    element("textarea", { rows: 3, value: resolutionNotes, onChange: (e) => setResolutionNotes(e.target.value), placeholder: "Detail verification results, physical inspection observations, or reasons for rejection...", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2.5 text-xs text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                element("div", { className: "flex items-center justify-end gap-2 pt-3 border-t border-slate-200/90" },
                    element("button", { type: "button", disabled: isVerifying, onClick: () => handleVerifySubmit(false), className: "px-3.5 py-2 bg-rose-50 hover:bg-rose-100 text-rose-800 border border-rose-300 rounded-lg text-xs font-bold cursor-pointer transition" }, "Reject Rework"),
                    element("button", { type: "button", disabled: isVerifying, onClick: () => handleVerifySubmit(true), className: "px-4 py-2 bg-[#2563EB] hover:bg-[#1D4ED8] text-white font-bold rounded-lg text-xs shadow-xs cursor-pointer transition" }, isVerifying ? 'Verifying...' : 'Approve & Close Notice')))))));
};
export default CorrectiveActionsPage;
