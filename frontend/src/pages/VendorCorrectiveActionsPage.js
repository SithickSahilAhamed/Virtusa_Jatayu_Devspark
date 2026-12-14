import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";

import { Wrench, Camera, CheckCircle2, AlertTriangle, RefreshCw, Calendar, ShieldAlert } from "../icons";
import { humanReviewService } from '../services/humanReviewService';
import { PageContainer } from '../components/layout/PageContainer';
export const VendorCorrectiveActionsPage = () => {
    const {user}=authState();
    const [actions, setActions] = localSignal([]);
    const [loading, setLoading] = localSignal(true);
    const [error, setError] = localSignal(null);
    // Submit proof modal state
    const [submittingAction, setSubmittingAction] = localSignal(null);
    const [evidenceIdInput, setEvidenceIdInput] = localSignal('');
    const [vendorNotes, setVendorNotes] = localSignal('');
    const [isSubmitting, setIsSubmitting] = localSignal(false);
    const fetchMyActions = async () => {
        try {
            setLoading(true);
            setError(null);
            const data = user.role==='VENDOR'?await humanReviewService.getMyVendorCorrectiveActions():(await humanReviewService.getCorrectiveActions({size:100})).content;
        setActions(data);
    }catch(err){setActions([]);setError(err.response?.data?.message||err.message);}
        finally {
            setLoading(false);
        }
    };
    observe(() => {
        fetchMyActions();
    }, []);
    const handleSubmitProof = async (e) => {
        e.preventDefault();
        if (!submittingAction || !evidenceIdInput.trim())
            return;
        try {
            setIsSubmitting(true);
            await humanReviewService.submitReworkEvidence(submittingAction.id, {
                evidenceId: evidenceIdInput.trim(),
                vendorReworkNotes: vendorNotes.trim() || undefined,
                submissionComment: 'Vendor submitted remediation proof for engineering verification.'
            });
            setSubmittingAction(null);
            setEvidenceIdInput('');
            setVendorNotes('');
            await fetchMyActions();
        }
        catch (err) {
        setError(err.response?.data?.message||err.message);
        }
        finally {
            setIsSubmitting(false);
        }
    };
    return (element(PageContainer, { className: "space-y-6" },
        element("div", { className: "flex flex-col md:flex-row md:items-center justify-between gap-4 border-b border-slate-200/90 pb-5" },
            element("div", { className: "flex items-center gap-3" },
                element("div", { className: "p-2.5 bg-orange-50 border border-orange-200 rounded-xl text-orange-700 shadow-2xs" },
                    element(Wrench, { className: "w-6 h-6" })),
                element("div", null,
                    element("h1", { className: "text-2xl font-bold text-slate-900 tracking-tight" }, "Vendor Remediation & Rework Portal"),
                    element("p", { className: "text-sm text-slate-600 mt-0.5" }, "Review engineer defect notices, implement field remediation, and upload photo evidence for inspector verification."))),
            element("button", { onClick: () => fetchMyActions(), disabled: loading, className: "flex items-center gap-2 px-4 py-2 bg-white hover:bg-slate-50 text-slate-900 border border-slate-200/90 hover:border-slate-400 rounded-xl text-xs font-semibold transition shadow-xs cursor-pointer" },
                element(RefreshCw, { className: `w-3.5 h-3.5 ${loading ? 'animate-spin text-[#2563EB]' : 'text-slate-500'}` }),
                element("span", null, "Refresh Notices"))),
        element("div", { className: "bg-amber-50 border border-amber-300 rounded-xl p-4 flex items-start gap-3 shadow-2xs" },
            element(ShieldAlert, { className: "w-5 h-5 text-amber-700 shrink-0 mt-0.5" }),
            element("div", { className: "space-y-1 text-xs" },
                element("div", { className: "font-bold text-amber-950" }, "Engineering Governance & Verification Policy"),
                element("p", { className: "text-amber-900/90 leading-relaxed font-medium" },
                    "As an assigned vendor, you may review engineer defect descriptions and submit photographic proof of remediation. Per compliance standards, ",
                    element("strong", { className: "text-amber-950 font-bold" }, "vendors cannot self-approve or close corrective actions"),
                    ". Once you submit proof, a certified Field Engineer or Project Manager will verify compliance onsite and clear the notice."))),
        element("div", { className: "space-y-4" }, loading ? (element("div", { className: "p-12 text-center text-slate-500 flex flex-col items-center justify-center gap-3 bg-white border border-slate-200/90 rounded-xl shadow-xs" },
            element(RefreshCw, { className: "w-8 h-8 text-[#2563EB] animate-spin" }),
            element("span", { className: "text-sm font-semibold text-slate-900" }, "Fetching your rework notices..."))) : error ? (element("div", { className: "p-8 text-center text-rose-800 bg-rose-50 border border-rose-200 rounded-xl flex flex-col items-center gap-2 shadow-xs" },
            element(AlertTriangle, { className: "w-8 h-8 text-rose-600" }),
            element("span", { className: "text-sm font-bold" }, error))) : actions.length === 0 ? (element("div", { className: "p-12 bg-white border border-slate-200/90 rounded-xl text-center text-slate-500 flex flex-col items-center gap-3 shadow-xs" },
            element(CheckCircle2, { className: "w-10 h-10 text-emerald-600" }),
            element("div", { className: "text-base font-bold text-slate-900" }, "No Outstanding Corrective Actions"),
            element("p", { className: "text-xs text-slate-600 max-w-md" }, "Congratulations! All your submitted work assignments are compliant with no open defect notices."))) : (actions.map((ca) => (element("div", { key: ca.id, className: `bg-white border rounded-xl p-5 space-y-4 shadow-xs hover:shadow-sm transition ${ca.status === 'SUBMITTED_FOR_VERIFICATION'
                ? 'border-sky-300 ring-1 ring-sky-300/40'
                : ca.status === 'VERIFIED_CLOSED'
                    ? 'border-emerald-300'
                    : 'border-orange-300 ring-1 ring-orange-300/30'}` },
            element("div", { className: "flex flex-col sm:flex-row sm:items-start justify-between gap-3" },
                element("div", { className: "space-y-1.5" },
                    element("div", { className: "flex flex-wrap items-center gap-2" },
                        element("span", { className: "font-mono text-xs font-bold text-orange-800 px-2 py-0.5 bg-orange-50 rounded border border-orange-200" }, ca.actionCode),
                        element("span", { className: "font-bold text-slate-900 text-base" }, ca.actionType.replace(/_/g, ' ')),
                        element("span", { className: `inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-bold border ${ca.status === 'VERIFIED_CLOSED'
                                ? 'bg-emerald-50 text-emerald-800 border-emerald-300'
                                : ca.status === 'SUBMITTED_FOR_VERIFICATION'
                                    ? 'bg-sky-50 text-sky-800 border-sky-300'
                                    : 'bg-amber-50 text-amber-900 border-amber-300'}` }, ca.status.replace(/_/g, ' ')),
                        element("span", { className: "px-2 py-0.5 rounded text-[11px] font-semibold bg-slate-100 text-slate-700 border border-slate-200" },
                            "Priority: ",
                            ca.priority)),
                    element("div", { className: "text-xs font-semibold text-rose-800 bg-rose-50/70 border border-rose-200/80 rounded-lg p-2.5" },
                        "Defect Identified by Inspector: ",
                        ca.problemDescription),
                    element("div", { className: "text-xs text-slate-900 bg-slate-50 border border-slate-200/80 rounded-lg p-2.5 leading-relaxed font-medium" },
                        "Required Rework: ",
                        element("strong", { className: "text-slate-900 font-bold" }, ca.requiredAction)),
                    ca.vendorReworkNotes && (element("div", { className: "text-xs text-sky-900 bg-sky-50/70 border border-sky-200/80 rounded-lg p-2.5" },
                        element("strong", { className: "text-sky-950 font-bold" }, "Your Submitted Notes:"),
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
                    ca.status !== 'VERIFIED_CLOSED' && (element("button", { onClick: () => setSubmittingAction(ca), className: "px-4 py-2 bg-orange-700 hover:bg-orange-800 text-white font-bold rounded-lg text-xs shadow-xs transition flex items-center gap-1.5 cursor-pointer" },
                        element(Camera, { className: "w-4 h-4" }),
                        "Submit Rework Proof")),
                    ca.status === 'VERIFIED_CLOSED' && (element("div", { className: "flex items-center gap-1 text-xs text-emerald-800 font-bold bg-emerald-50 border border-emerald-200 px-3 py-1 rounded-lg" },
                        element(CheckCircle2, { className: "w-3.5 h-3.5 text-emerald-600" }),
                        element("span", null, "Verified & Cleared by Inspector"))))),
            ca.evidenceList && ca.evidenceList.length > 0 && (element("div", { className: "bg-slate-50 rounded-xl p-3.5 border border-slate-200 space-y-2" },
                element("div", { className: "text-[11px] font-bold text-slate-600 flex items-center gap-1.5" },
                    element(CheckCircle2, { className: "w-3.5 h-3.5 text-[#1D4ED8]" }),
                    "Uploaded Proofs Pending Engineering Sign-off (",
                    ca.evidenceList.length,
                    ")"),
                element("div", { className: "grid grid-cols-1 md:grid-cols-2 gap-2 text-xs" }, ca.evidenceList.map((ev) => (element("div", { key: ev.id, className: "p-3 bg-white rounded-lg border border-slate-200 space-y-1 shadow-2xs" },
                    element("div", { className: "flex items-center justify-between text-[11px]" },
                        element("span", { className: "font-mono text-[#1D4ED8] font-bold" }, ev.evidenceCode),
                        element("span", { className: "text-slate-500" }, new Date(ev.submittedAt).toLocaleDateString())),
                    element("div", { className: "text-slate-700 text-xs" }, ev.vendorNotes || 'Proof submitted')))))))))))),
        submittingAction && (element("div", { className: "fixed inset-0 z-50 bg-[#10243A]/60 backdrop-blur-xs flex items-center justify-center p-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-2xl max-w-md w-full p-6 shadow-xl space-y-4" },
                element("div", { className: "flex items-center justify-between border-b border-slate-200/90 pb-3" },
                    element("h3", { className: "text-base font-bold text-slate-900 flex items-center gap-2" },
                        element(Camera, { className: "w-5 h-5 text-orange-700" }),
                        "Submit Remediation Proof"),
                    element("button", { onClick: () => setSubmittingAction(null), className: "text-slate-400 hover:text-slate-700 text-sm font-bold cursor-pointer" }, "\u2715")),
                element("p", { className: "text-xs text-slate-700" },
                    "Provide photographic proof of completed rework for defect notice ",
                    element("strong", { className: "text-orange-800" }, submittingAction.actionCode),
                    "."),
                element("form", { onSubmit: handleSubmitProof, className: "space-y-3" },
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Work Evidence ID / Storage Key (Mandatory)"),
                        element("input", { type: "text", required: true, placeholder: "Enter Evidence ID from Evidence Center", value: evidenceIdInput, onChange: (e) => setEvidenceIdInput(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2.5 text-xs text-slate-900 font-mono focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" }),
                        element("span", { className: "text-[10px] text-slate-500 mt-1 block" }, "Upload photographic proof to Evidence Center first, then enter its Evidence ID here.")),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Vendor Remediation Notes"),
                        element("textarea", { rows: 3, placeholder: "Describe the corrective steps performed onsite (e.g., excavated to 1.25m depth, installed warning tape 30cm above conduit)...", value: vendorNotes, onChange: (e) => setVendorNotes(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2.5 text-xs text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", { className: "flex items-center justify-end gap-2 pt-3 border-t border-slate-200/90" },
                        element("button", { type: "button", onClick: () => setSubmittingAction(null), className: "px-3.5 py-1.5 text-xs text-slate-600 hover:text-slate-900 font-semibold cursor-pointer" }, "Cancel"),
                        element("button", { type: "submit", disabled: isSubmitting, className: "px-4 py-2 bg-orange-700 hover:bg-orange-800 text-white font-bold rounded-lg text-xs shadow-xs cursor-pointer transition" }, isSubmitting ? 'Submitting Proof...' : 'Submit for Verification'))))))));
};
export default VendorCorrectiveActionsPage;
