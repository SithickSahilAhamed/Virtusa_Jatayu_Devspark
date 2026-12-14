import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../../view";

import { X, AlertOctagon, AlertTriangle, Info, HelpCircle, TrendingDown, Wrench, Database, } from "../../../icons";
import { intelligenceService } from '../../../services/intelligenceService';
export const RiskAlertDetailModal = ({ isOpen, onClose, onSuccess, alert, }) => {
    const [resolutionNotes, setResolutionNotes] = localSignal('');
    const [targetStatus, setTargetStatus] = localSignal('ACKNOWLEDGED');
    const [isUpdating, setIsUpdating] = localSignal(false);
    const [error, setError] = localSignal(null);
    if (!isOpen || !alert)
        return null;
    const handleUpdate = async (e) => {
        e.preventDefault();
        setIsUpdating(true);
        setError(null);
        try {
            await intelligenceService.updateRiskAlertStatus(alert.id, {
                status: targetStatus,
                resolutionNotes: resolutionNotes || undefined,
            });
            onSuccess();
            onClose();
        }
        catch (err) {
            setError(err?.response?.data?.message || err?.message || 'Failed to update risk alert');
        }
        finally {
            setIsUpdating(false);
        }
    };
    const levelColor = (lvl) => {
        switch (lvl) {
            case 'CRITICAL':
                return 'bg-red-50 text-red-700 border-red-200';
            case 'HIGH':
                return 'bg-orange-50 text-orange-700 border-orange-200';
            case 'MEDIUM':
                return 'bg-amber-50 text-amber-700 border-amber-200';
            default:
                return 'bg-emerald-50 text-emerald-700 border-emerald-200';
        }
    };
    return (element("div", { className: "fixed inset-0 z-50 flex items-center justify-center bg-navy-950/60 backdrop-blur-xs p-4" },
        element("div", { className: "bg-white border border-surface-border rounded-xl max-w-2xl w-full max-h-[92vh] overflow-y-auto shadow-modal" },
            element("div", { className: "flex items-center justify-between p-5 border-b border-surface-border bg-white" },
                element("div", { className: "flex items-center gap-2.5" },
                    element("div", { className: `p-2 rounded-lg border ${alert.riskLevel === 'CRITICAL' ? 'bg-rose-50 text-rose-600 border-rose-100' : 'bg-amber-50 text-amber-600 border-amber-100'}` },
                        element(AlertOctagon, { className: "w-5 h-5" })),
                    element("div", null,
                        element("div", { className: "flex items-center gap-2" },
                            element("span", { className: `text-[10px] px-2 py-0.5 rounded-full border font-bold ${levelColor(alert.riskLevel)}` }, alert.riskLevel),
                            element("span", { className: "text-xs text-ink-secondary font-medium" }, alert.riskCategory.replace(/_/g, ' ')),
                            element("span", { className: `text-[10px] px-2 py-0.5 rounded-full font-semibold ${alert.alertStatus === 'ACTIVE' ? 'bg-red-50 text-red-700 border border-red-200' : 'bg-slate-100 text-slate-700 border border-slate-200'}` }, alert.alertStatus)),
                        element("h3", { className: "text-base font-bold text-slate-900 mt-1" }, alert.title))),
                element("button", { onClick: onClose, className: "p-1.5 rounded-lg text-ink-muted hover:text-ink-primary hover:bg-slate-100 transition" },
                    element(X, { className: "w-5 h-5" }))),
            element("div", { className: "p-5 space-y-4" },
                error && (element("div", { className: "p-3 bg-red-50 border border-red-200 rounded-lg flex items-center gap-2 text-xs text-red-700" },
                    element(AlertTriangle, { className: "w-4 h-4 text-red-500 shrink-0" }),
                    element("span", null, error))),
                element("div", { className: "space-y-3" },
                    element("div", { className: "p-3.5 bg-rose-50/50 border border-rose-200/80 rounded-xl" },
                        element("div", { className: "flex items-center gap-1.5 text-xs font-bold text-rose-700 uppercase tracking-wider mb-1" },
                            element(AlertCircle, { className: "w-3.5 h-3.5" }),
                            "1. Problem Statement"),
                        element("p", { className: "text-xs text-ink-primary font-medium leading-relaxed" }, alert.problemStatement)),
                    element("div", { className: "p-3.5 bg-blue-50/50 border border-blue-200/80 rounded-xl" },
                        element("div", { className: "flex items-center gap-1.5 text-xs font-bold text-blue-700 uppercase tracking-wider mb-1" },
                            element(Database, { className: "w-3.5 h-3.5" }),
                            "2. Supporting Evidence & Verification Metrics"),
                        element("p", { className: "text-xs text-blue-900 font-mono leading-relaxed font-medium" }, alert.supportingEvidenceData)),
                    element("div", { className: "p-3.5 bg-amber-50/50 border border-amber-200/80 rounded-xl" },
                        element("div", { className: "flex items-center gap-1.5 text-xs font-bold text-amber-800 uppercase tracking-wider mb-1" },
                            element(HelpCircle, { className: "w-3.5 h-3.5" }),
                            "3. Root Cause Analysis"),
                        element("p", { className: "text-xs text-amber-950 font-medium leading-relaxed" }, alert.rootCauseReason)),
                    element("div", { className: "p-3.5 bg-purple-50/50 border border-purple-200/80 rounded-xl" },
                        element("div", { className: "flex items-center gap-1.5 text-xs font-bold text-purple-700 uppercase tracking-wider mb-1" },
                            element(TrendingDown, { className: "w-3.5 h-3.5" }),
                            "4. Operational, Financial & Safety Impact"),
                        element("p", { className: "text-xs text-purple-950 font-medium leading-relaxed" }, alert.operationalImpact)),
                    element("div", { className: "p-3.5 bg-emerald-50/60 border border-emerald-200/90 rounded-xl" },
                        element("div", { className: "flex items-center gap-1.5 text-xs font-bold text-emerald-800 uppercase tracking-wider mb-1" },
                            element(Wrench, { className: "w-3.5 h-3.5" }),
                            "5. Prescriptive Mitigation Action"),
                        element("p", { className: "text-xs text-emerald-950 font-semibold leading-relaxed" }, alert.recommendedAction)),
                    alert.missingDataNotes && (element("div", { className: "p-3 bg-slate-50 border border-surface-border rounded-xl" },
                        element("div", { className: "flex items-center gap-1.5 text-[11px] font-bold text-ink-secondary uppercase tracking-wider mb-1" },
                            element(Info, { className: "w-3 h-3 text-ink-muted" }),
                            "6. Model Assumptions & Unmonitored Data Notes"),
                        element("p", { className: "text-[11px] text-ink-secondary italic" }, alert.missingDataNotes)))),
                element("form", { onSubmit: handleUpdate, className: "pt-4 border-t border-surface-border space-y-3" },
                    element("h4", { className: "text-xs font-bold uppercase tracking-wider text-ink-secondary" }, "Mitigate / Resolve Risk Alert"),
                    element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-3" },
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Alert Decision Status"),
                            element("select", { value: targetStatus, onChange: (e) => setTargetStatus(e.target.value), className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" },
                                element("option", { value: "ACKNOWLEDGED" }, "ACKNOWLEDGED (Under Monitoring)"),
                                element("option", { value: "RESOLVED" }, "RESOLVED (Mitigation Verified)"),
                                element("option", { value: "DISMISSED" }, "DISMISSED (Exception Granted)"))),
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Resolution Summary / Order No."),
                            element("input", { type: "text", value: resolutionNotes, onChange: (e) => setResolutionNotes(e.target.value), placeholder: "e.g. Core test validated 41mm, shift re-sequenced", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" }))),
                    element("div", { className: "pt-3 flex justify-end gap-2 border-t border-surface-border" },
                        element("button", { type: "button", onClick: onClose, className: "px-4 py-2 rounded-lg text-xs font-medium text-ink-secondary hover:text-ink-primary bg-white border border-surface-border hover:bg-slate-50 transition" }, "Close"),
                        element("button", { type: "submit", disabled: isUpdating, className: "px-4 py-2 rounded-lg text-xs font-medium text-white bg-blue-600 hover:bg-blue-700 transition flex items-center gap-1.5 shadow-xs" }, isUpdating ? 'Saving...' : 'Update Risk Status')))))));
};
function AlertCircle(props) {
    return element(AlertOctagon, { ...props });
}
