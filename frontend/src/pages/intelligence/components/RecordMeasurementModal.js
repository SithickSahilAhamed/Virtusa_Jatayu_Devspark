import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../../view";

import { X, Ruler, CheckCircle, AlertTriangle } from "../../../icons";
import { intelligenceService } from '../../../services/intelligenceService';
export const RecordMeasurementModal = ({ isOpen, onClose, onSuccess, evidenceLink, }) => {
    const [measuredValue, setMeasuredValue] = localSignal('');
    const [measurementUnit, setMeasurementUnit] = localSignal(evidenceLink?.measurementUnit || 'mm');
    const [physicalMeasurementTool, setPhysicalMeasurementTool] = localSignal('Digital Vernier Caliper (Calibrated)');
    const [measurementNotes, setMeasurementNotes] = localSignal('');
    const [isSubmitting, setIsSubmitting] = localSignal(false);
    const [error, setError] = localSignal(null);
    if (!isOpen || !evidenceLink)
        return null;
    const handleSubmit = async (e) => {
        e.preventDefault();
        if (!measuredValue.trim()) {
            setError('Measured value is required');
            return;
        }
        if (!physicalMeasurementTool.trim()) {
            setError('Measurement tool / calibration device is required');
            return;
        }
        setIsSubmitting(true);
        setError(null);
        try {
            await intelligenceService.recordPhysicalMeasurement(evidenceLink.id, {
                measuredValue,
                measurementUnit: measurementUnit || 'mm',
                physicalMeasurementTool,
                measurementNotes: measurementNotes || undefined,
            });
            onSuccess();
            onClose();
        }
        catch (err) {
            setError(err?.response?.data?.message || err?.message || 'Failed to record physical measurement');
        }
        finally {
            setIsSubmitting(false);
        }
    };
    return (element("div", { className: "fixed inset-0 z-50 flex items-center justify-center bg-navy-950/60 backdrop-blur-xs p-4" },
        element("div", { className: "bg-white border border-surface-border rounded-xl max-w-lg w-full max-h-[90vh] overflow-y-auto shadow-modal" },
            element("div", { className: "flex items-center justify-between p-5 border-b border-surface-border bg-white" },
                element("div", { className: "flex items-center gap-2.5" },
                    element("div", { className: "p-2 bg-amber-50 rounded-lg text-amber-600 border border-amber-100" },
                        element(Ruler, { className: "w-5 h-5" })),
                    element("div", null,
                        element("h3", { className: "text-lg font-bold text-slate-900" }, "Record Calibrated Physical Measurement"),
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
                element("div", { className: "p-3.5 bg-slate-50 border border-surface-border rounded-xl space-y-2 text-xs" },
                    element("div", { className: "flex justify-between text-ink-secondary" },
                        element("span", { className: "font-medium" }, "Attached Evidence:"),
                        element("span", { className: "font-mono text-blue-700 font-bold" }, evidenceLink.evidenceCode || 'N/A')),
                    element("div", { className: "flex justify-between text-ink-secondary" },
                        element("span", { className: "font-medium" }, "Work Assignment:"),
                        element("span", { className: "font-mono text-slate-900 font-semibold" }, evidenceLink.assignmentCode || 'General Project Scope')),
                    element("div", { className: "flex justify-between text-ink-secondary" },
                        element("span", { className: "font-medium" }, "Current Status:"),
                        element("span", { className: "text-amber-700 font-bold" }, evidenceLink.status))),
                element("div", { className: "grid grid-cols-2 gap-3" },
                    element("div", null,
                        element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Measured Value *"),
                        element("input", { type: "text", required: true, value: measuredValue, onChange: (e) => setMeasuredValue(e.target.value), placeholder: "e.g. 41.5", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" })),
                    element("div", null,
                        element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Measurement Unit *"),
                        element("input", { type: "text", required: true, value: measurementUnit, onChange: (e) => setMeasurementUnit(e.target.value), placeholder: "e.g. mm, %, cm, MPa", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" }))),
                element("div", null,
                    element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Calibrated Measurement Tool / Serial Number *"),
                    element("input", { type: "text", required: true, value: physicalMeasurementTool, onChange: (e) => setPhysicalMeasurementTool(e.target.value), placeholder: "e.g. Mitutoyo Vernier Caliper S/N 8934, Nuclear Gauge Troxler 3440", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" })),
                element("div", null,
                    element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Verification & Field Sampling Notes"),
                    element("textarea", { rows: 3, value: measurementNotes, onChange: (e) => setMeasurementNotes(e.target.value), placeholder: "Record sample extraction station (e.g. Ch 1+240 LHS), ambient temperature, compaction pass count, and test certificate reference...", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary placeholder-ink-muted focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" })),
                element("div", { className: "pt-3 flex justify-end gap-2 border-t border-surface-border" },
                    element("button", { type: "button", onClick: onClose, disabled: isSubmitting, className: "px-4 py-2 rounded-lg text-xs font-medium text-ink-secondary hover:text-ink-primary bg-white border border-surface-border hover:bg-slate-50 transition" }, "Cancel"),
                    element("button", { type: "submit", disabled: isSubmitting, className: "px-4 py-2 rounded-lg text-xs font-medium text-white bg-blue-600 hover:bg-blue-700 transition flex items-center gap-1.5 shadow-xs" }, isSubmitting ? (element(Fragment, null,
                        element("div", { className: "w-3.5 h-3.5 border-2 border-white/30 border-t-white rounded-full animate-spin" }),
                        element("span", null, "Recording..."))) : (element(Fragment, null,
                        element(CheckCircle, { className: "w-4 h-4" }),
                        element("span", null, "Verify & Submit Measurement")))))))));
};
