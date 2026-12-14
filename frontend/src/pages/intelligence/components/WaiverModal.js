import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../../view";

import { X, ShieldAlert, CheckCircle, AlertTriangle } from "../../../icons";
import { intelligenceService } from '../../../services/intelligenceService';
export const WaiverModal = ({ isOpen, onClose, onSuccess, evidenceLink, }) => {
    const [waiverReason, setWaiverReason] = localSignal('');
    const [isSubmitting, setIsSubmitting] = localSignal(false);
    const [error, setError] = localSignal(null);
    if (!isOpen || !evidenceLink)
        return null;
    const handleSubmit = async (e) => {
        e.preventDefault();
        if (!waiverReason.trim() || waiverReason.trim().length < 15) {
            setError('A comprehensive engineering waiver justification (minimum 15 characters) is required');
            return;
        }
        setIsSubmitting(true);
        setError(null);
        try {
            await intelligenceService.requestWaiver(evidenceLink.id, {
                waiverReason: waiverReason.trim(),
            });
            onSuccess();
            onClose();
        }
        catch (err) {
            setError(err?.response?.data?.message || err?.message || 'Failed to submit authorized waiver');
        }
        finally {
            setIsSubmitting(false);
        }
    };
    return (element("div", { className: "fixed inset-0 z-50 flex items-center justify-center bg-navy-950/60 backdrop-blur-xs p-4" },
        element("div", { className: "bg-white border border-surface-border rounded-xl max-w-lg w-full max-h-[90vh] overflow-y-auto shadow-modal" },
            element("div", { className: "flex items-center justify-between p-5 border-b border-surface-border bg-white" },
                element("div", { className: "flex items-center gap-2.5" },
                    element("div", { className: "p-2 bg-purple-50 rounded-lg text-purple-600 border border-purple-100" },
                        element(ShieldAlert, { className: "w-5 h-5" })),
                    element("div", null,
                        element("h3", { className: "text-lg font-bold text-slate-900" }, "Authorize Contract Specification Waiver"),
                        element("p", { className: "text-xs text-ink-secondary mt-0.5" },
                            evidenceLink.requirementCode,
                            ": ",
                            evidenceLink.requirementTitle))),
                element("button", { onClick: onClose, className: "p-1.5 rounded-lg text-ink-muted hover:text-ink-primary hover:bg-slate-100 transition" },
                    element(X, { className: "w-5 h-5" }))),
            element("form", { onSubmit: handleSubmit, className: "p-5 space-y-4" },
                error && (element("div", { className: "p-3 bg-red-50 border border-red-200 rounded-lg flex items-center gap-2 text-xs text-red-700" },
                    element(AlertTriangle, { className: "w-4 h-4 text-red-500 shrink-0" }),
                    element("span", null, error))),
                element("div", { className: "p-3.5 bg-purple-50/80 border border-purple-200 rounded-xl text-xs text-purple-900" },
                    element("span", { className: "font-bold block mb-1 text-purple-950" }, "Administrative Audit Rule:"),
                    "Waivers must be authorized by an Executive Engineer or Project Manager. All waivers create an irrevocable audit event and are factored into vendor quality scorecards."),
                element("div", null,
                    element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Engineering Waiver Justification & Technical Mitigation *"),
                    element("textarea", { rows: 4, required: true, value: waiverReason, onChange: (e) => setWaiverReason(e.target.value), placeholder: "State the site constraint, structural equivalence assessment, laboratory test clearance, and executive approval dispatch reference...", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary placeholder-ink-muted focus:outline-none focus:border-purple-500 focus:ring-1 focus:ring-purple-500" })),
                element("div", { className: "pt-3 flex justify-end gap-2 border-t border-surface-border" },
                    element("button", { type: "button", onClick: onClose, disabled: isSubmitting, className: "px-4 py-2 rounded-lg text-xs font-medium text-ink-secondary hover:text-ink-primary bg-white border border-surface-border hover:bg-slate-50 transition" }, "Cancel"),
                    element("button", { type: "submit", disabled: isSubmitting, className: "px-4 py-2 rounded-lg text-xs font-semibold text-white bg-purple-600 hover:bg-purple-700 transition flex items-center gap-1.5 shadow-xs" }, isSubmitting ? (element(Fragment, null,
                        element("div", { className: "w-3.5 h-3.5 border-2 border-white/30 border-t-white rounded-full animate-spin" }),
                        element("span", null, "Authorizing..."))) : (element(Fragment, null,
                        element(CheckCircle, { className: "w-4 h-4" }),
                        element("span", null, "Authorize Waiver")))))))));
};
