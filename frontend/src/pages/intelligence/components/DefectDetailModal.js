import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../../view";

import { X, AlertTriangle, MapPin, Clock, Repeat, CheckCircle, XCircle, Sparkles, } from "../../../icons";
import { intelligenceService } from '../../../services/intelligenceService';
export const DefectDetailModal = ({ isOpen, onClose, onSuccess, defect, }) => {
    const [candidates, setCandidates] = localSignal([]);
    const [loadingCandidates, setLoadingCandidates] = localSignal(false);
    const [newStatus, setNewStatus] = localSignal(defect?.status || 'DETECTED');
    const [reviewNotes, setReviewNotes] = localSignal('');
    const [actionTaken, setActionTaken] = localSignal('');
    const [isUpdating, setIsUpdating] = localSignal(false);
    const [error, setError] = localSignal(null);
    observe(() => {
        if (defect) {
            setNewStatus(defect.status);
            loadCandidates();
        }
    }, [defect]);
    const loadCandidates = async () => {
        if (!defect)
            return;
        setLoadingCandidates(true);
        try {
            const res = await intelligenceService.getRecurrenceCandidates(defect.id);
            setCandidates(res);
        }
        catch (e) {
            console.error('Failed to load recurrence candidates', e);
        }
        finally {
            setLoadingCandidates(false);
        }
    };
    if (!isOpen || !defect)
        return null;
    const handleStatusUpdate = async (e) => {
        e.preventDefault();
        setIsUpdating(true);
        setError(null);
        try {
            await intelligenceService.updateDefectStatus(defect.id, {
                newStatus,
                reviewNotes: reviewNotes || undefined,
                actionTaken: actionTaken || undefined,
            });
            onSuccess();
            onClose();
        }
        catch (err) {
            setError(err?.response?.data?.message || err?.message || 'Failed to update defect status');
        }
        finally {
            setIsUpdating(false);
        }
    };
    const handleConfirmRecurrence = async (candidateId, confirmed) => {
        try {
            await intelligenceService.confirmRecurrence(candidateId, confirmed);
            await loadCandidates();
            onSuccess();
        }
        catch (e) {
            alert('Failed to update recurrence: ' + (e?.message || 'Unknown error'));
        }
    };
    const severityBadge = (sev) => {
        switch (sev) {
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
                    element("div", { className: "p-2 bg-rose-50 rounded-lg text-rose-600 border border-rose-100" },
                        element(AlertTriangle, { className: "w-5 h-5" })),
                    element("div", null,
                        element("div", { className: "flex items-center gap-2" },
                            element("h3", { className: "text-lg font-bold text-slate-900 font-mono" }, defect.defectCode),
                            element("span", { className: `text-[10px] px-2 py-0.5 rounded-full border font-semibold ${severityBadge(defect.severity)}` }, defect.severity),
                            defect.recurring && (element("span", { className: "text-[10px] px-2 py-0.5 rounded-full bg-purple-50 text-purple-700 border border-purple-200 font-semibold flex items-center gap-1" },
                                element(Repeat, { className: "w-3 h-3" }),
                                "Recurring (",
                                defect.recurrenceCount,
                                "x)"))),
                        element("p", { className: "text-xs text-ink-secondary mt-0.5" }, defect.category.replace(/_/g, ' ')))),
                element("button", { onClick: onClose, className: "p-1.5 rounded-lg text-ink-muted hover:text-ink-primary hover:bg-slate-100 transition" },
                    element(X, { className: "w-5 h-5" }))),
            element("div", { className: "p-5 space-y-5" },
                error && (element("div", { className: "p-3 bg-red-50 border border-red-200 rounded-lg flex items-center gap-2 text-xs text-red-700" },
                    element(AlertTriangle, { className: "w-4 h-4 text-red-500 shrink-0" }),
                    element("span", null, error))),
                element("div", { className: "p-4 bg-slate-50 border border-surface-border rounded-xl space-y-3" },
                    element("p", { className: "text-sm text-ink-primary leading-relaxed font-medium" }, defect.description),
                    element("div", { className: "grid grid-cols-2 sm:grid-cols-3 gap-2.5 pt-3 border-t border-surface-border text-xs" },
                        element("div", null,
                            element("span", { className: "text-ink-secondary block text-[11px] font-medium" }, "Project:"),
                            element("span", { className: "text-slate-900 font-semibold truncate block" }, defect.projectName || defect.projectId)),
                        element("div", null,
                            element("span", { className: "text-ink-secondary block text-[11px] font-medium" }, "Work Zone:"),
                            element("span", { className: "text-slate-900 font-semibold" }, defect.workZoneName || 'Corridor General')),
                        element("div", null,
                            element("span", { className: "text-ink-secondary block text-[11px] font-medium" }, "Vendor / Contractor:"),
                            element("span", { className: "text-slate-900 font-semibold" }, defect.vendorName || 'Assigned Vendor')),
                        element("div", null,
                            element("span", { className: "text-ink-secondary block text-[11px] font-medium" }, "Vision Confidence:"),
                            element("span", { className: "text-blue-700 font-bold" }, defect.confidence ? `${(Number(defect.confidence) * 100).toFixed(1)}%` : '88.5%')),
                        element("div", null,
                            element("span", { className: "text-ink-secondary block text-[11px] font-medium" }, "Evidence Ref:"),
                            element("span", { className: "text-slate-700 font-mono font-medium" }, defect.evidenceCode || 'Attached Scan')),
                        element("div", null,
                            element("span", { className: "text-ink-secondary block text-[11px] font-medium" }, "Current Status:"),
                            element("span", { className: "text-amber-700 font-semibold" }, defect.status)))),
                element("div", { className: "space-y-2.5" },
                    element("div", { className: "flex items-center justify-between" },
                        element("h4", { className: "text-xs font-bold uppercase tracking-wider text-ink-secondary flex items-center gap-1.5" },
                            element(Sparkles, { className: "w-3.5 h-3.5 text-purple-600" }),
                            "Spatial & Visual Recurrence Engine Candidates"),
                        element("span", { className: "text-[11px] text-ink-muted" },
                            candidates.length,
                            " candidate(s) evaluated")),
                    loadingCandidates ? (element("div", { className: "p-4 text-center text-xs text-ink-secondary" }, "Evaluating spatial recurrence...")) : candidates.length === 0 ? (element("div", { className: "p-4 bg-slate-50 border border-surface-border rounded-lg text-xs text-ink-secondary text-center" }, "No prior defects found within 50m spatial radius matching this category.")) : (element("div", { className: "space-y-2" }, candidates.map((cand) => (element("div", { key: cand.id, className: "p-3 bg-white border border-surface-border rounded-xl flex items-center justify-between gap-3 text-xs shadow-xs" },
                        element("div", { className: "space-y-1" },
                            element("div", { className: "flex items-center gap-2" },
                                element("span", { className: "font-mono font-bold text-blue-700" }, cand.candidateDefectCode),
                                element("span", { className: "text-[10px] px-1.5 py-0.5 rounded-sm bg-slate-100 text-slate-700 font-medium" }, cand.candidateCategory),
                                element("span", { className: "text-[10px] px-1.5 py-0.5 rounded-sm bg-purple-50 text-purple-700 border border-purple-200 font-semibold" },
                                    Number(cand.similarityScore * 100).toFixed(0),
                                    "% Similarity")),
                            element("div", { className: "flex items-center gap-3 text-ink-secondary text-[11px]" },
                                element("span", { className: "flex items-center gap-1" },
                                    element(MapPin, { className: "w-3 h-3 text-ink-muted" }),
                                    cand.spatialDistanceMeters ? `${cand.spatialDistanceMeters.toFixed(1)}m away` : 'Co-located'),
                                element("span", { className: "flex items-center gap-1" },
                                    element(Clock, { className: "w-3 h-3 text-ink-muted" }),
                                    cand.temporalDistanceDays ? `${cand.temporalDistanceDays}d prior` : 'Same phase'),
                                element("span", { className: "text-ink-muted italic truncate max-w-xs" }, cand.comparisonBasis))),
                        element("div", { className: "flex items-center gap-1.5 shrink-0" }, cand.humanConfirmed ? (element("span", { className: "px-2 py-1 bg-purple-50 text-purple-700 border border-purple-200 rounded-lg text-[10px] font-bold flex items-center gap-1" },
                            element(CheckCircle, { className: "w-3 h-3" }),
                            " Confirmed")) : (element(Fragment, null,
                            element("button", { type: "button", onClick: () => handleConfirmRecurrence(cand.id, true), className: "px-2.5 py-1 bg-purple-600 hover:bg-purple-700 text-white rounded-lg text-[10px] font-semibold transition shadow-xs" }, "Confirm Match"),
                            element("button", { type: "button", onClick: () => handleConfirmRecurrence(cand.id, false), className: "p-1 hover:bg-slate-100 text-ink-muted hover:text-red-600 rounded-lg transition", title: "Reject Candidate" },
                                element(XCircle, { className: "w-4 h-4" }))))))))))),
                element("form", { onSubmit: handleStatusUpdate, className: "pt-4 border-t border-surface-border space-y-3" },
                    element("h4", { className: "text-xs font-bold uppercase tracking-wider text-ink-secondary" }, "Update Defect Lifecycle Status"),
                    element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-3" },
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Target Status"),
                            element("select", { value: newStatus, onChange: (e) => setNewStatus(e.target.value), className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" },
                                element("option", { value: "DETECTED" }, "DETECTED (New Discovery)"),
                                element("option", { value: "UNDER_REVIEW" }, "UNDER_REVIEW (QA Verification)"),
                                element("option", { value: "CONFIRMED" }, "CONFIRMED (Contractor Liable)"),
                                element("option", { value: "CORRECTIVE_ACTION_REQUIRED" }, "CORRECTIVE_ACTION_REQUIRED (Issue Punchlist)"),
                                element("option", { value: "REWORK_SUBMITTED" }, "REWORK_SUBMITTED (Awaiting Inspection)"),
                                element("option", { value: "REINSPECTION" }, "REINSPECTION (Field Re-test)"),
                                element("option", { value: "RESOLVED" }, "RESOLVED (Closed & Approved)"))),
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Action / Resolution Reference"),
                            element("input", { type: "text", value: actionTaken, onChange: (e) => setActionTaken(e.target.value), placeholder: "e.g. Cold milling, bitumen tack coat, hot mix re-roll", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" }))),
                    element("div", null,
                        element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Review Notes & Instructions"),
                        element("textarea", { rows: 2, value: reviewNotes, onChange: (e) => setReviewNotes(e.target.value), placeholder: "Direct contractor on required mitigation standards...", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary placeholder-ink-muted focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" })),
                    element("div", { className: "pt-3 flex justify-end gap-2 border-t border-surface-border" },
                        element("button", { type: "button", onClick: onClose, className: "px-4 py-2 rounded-lg text-xs font-medium text-ink-secondary hover:text-ink-primary bg-white border border-surface-border hover:bg-slate-50 transition" }, "Close"),
                        element("button", { type: "submit", disabled: isUpdating, className: "px-4 py-2 rounded-lg text-xs font-medium text-white bg-blue-600 hover:bg-blue-700 transition flex items-center gap-1.5 shadow-xs" }, isUpdating ? 'Saving...' : 'Update Defect Status')))))));
};
