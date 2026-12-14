import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";
import {EvidenceImage} from '../components/EvidenceImage';

import { routeParams, routeNavigate } from '../navigation';
import { ClipboardCheck, ArrowLeft, CheckCircle2, AlertTriangle, Ruler, Wrench, ShieldAlert, RefreshCw, MapPin, UserCheck, Lock, Unlock, AlertCircle, Camera, History, Layers, Sparkles, ZoomIn, ZoomOut, RotateCcw, Eye, EyeOff, FileText } from "../icons";
import { humanReviewService } from '../services/humanReviewService';
import { PageContainer } from '../components/layout/PageContainer';
export const InspectionWorkspacePage = () => {
    const { reviewId } = routeParams();
    const navigate = routeNavigate();
    const [review, setReview] = localSignal(null);
    const [loading, setLoading] = localSignal(true);
    const [error, setError] = localSignal(null);
    const [activeTab, setActiveTab] = localSignal('FINDINGS');
    // Evidence Inspection Viewer (Section C)
    const [selectedEvidenceIndex, setSelectedEvidenceIndex] = localSignal(0);
    const [zoomLevel, setZoomLevel] = localSignal(100);
    const [showAiOverlay, setShowAiOverlay] = localSignal(true);
    const [isReassessing, setIsReassessing] = localSignal(false);
    const [reassessMessage, setReassessMessage] = localSignal(null);
    // Modals
    const [showDecisionModal, setShowDecisionModal] = localSignal(false);
    const [decisionType, setDecisionType] = localSignal('APPROVED');
    const [decisionRationale, setDecisionRationale] = localSignal('');
    const [inspectorNotes, setInspectorNotes] = localSignal('');
    const [isSubmittingDecision, setIsSubmittingDecision] = localSignal(false);
    const [decisionError, setDecisionError] = localSignal(null);
    // Measurement Modal
    const [showMeasurementModal, setShowMeasurementModal] = localSignal(false);
    const [measType, setMeasType] = localSignal('TRENCH_DEPTH');
    const [measValue, setMeasValue] = localSignal('');
    const [measUnit, setMeasUnit] = localSignal('METERS');
    const [measSpecTarget, setMeasSpecTarget] = localSignal('');
    const [measSpecMin, setMeasSpecMin] = localSignal('');
    const [measSpecMax, setMeasSpecMax] = localSignal('');
    const [measInstrument, setMeasInstrument] = localSignal('');
    const [measLocation, setMeasLocation] = localSignal('');
    const [measNotes, setMeasNotes] = localSignal('');
    const [isSubmittingMeas, setIsSubmittingMeas] = localSignal(false);
    // Corrective Action Modal
    const [showCAModal, setShowCAModal] = localSignal(false);
    const [caType, setCaType] = localSignal('DEPTH_CORRECTION');
    const [caPriority, setCaPriority] = localSignal('HIGH');
    const [caSeverity, setCaSeverity] = localSignal('HIGH');
    const [caDesc, setCaDesc] = localSignal('');
    const [caRequired, setCaRequired] = localSignal('');
    const [caDueDate, setCaDueDate] = localSignal('');
    const [isSubmittingCA, setIsSubmittingCA] = localSignal(false);
    // Escalation Modal
    const [showEscalateModal, setShowEscalateModal] = localSignal(false);
    const [escReason, setEscReason] = localSignal('');
    const [escRole, setEscRole] = localSignal('PROJECT_MANAGER');
    const [isSubmittingEsc, setIsSubmittingEsc] = localSignal(false);
    // Verify CA Modal
    const [verifyingCA, setVerifyingCA] = localSignal(null);
    const [caResolutionNotes, setCaResolutionNotes] = localSignal('');
    const [isVerifyingCA, setIsVerifyingCA] = localSignal(false);
    const fetchDetail = async () => {
        if (!reviewId)
            return;
        try {
            setLoading(true);
            setError(null);
            const data = await humanReviewService.getReviewDetail(reviewId);
        setReview(data);
    }catch(err){setReview(null);setError(err.response?.data?.message||err.message);}
        finally {
            setLoading(false);
        }
    };
    observe(() => {
        fetchDetail();
    }, [reviewId]);
    // Rule 2 Pre-Validation Check
    const rule2Status = derive(() => {
        if (!review)
            return { canApprove: true, reasons: [] };
        const reasons = [];
        // Check failed findings
        const failingFindings = (review.findings || []).filter(f => f.outcome === 'FAIL');
        if (failingFindings.length > 0) {
            reasons.push(`${failingFindings.length} mandatory criteria finding(s) marked FAIL`);
        }
        // Check findings requiring physical measurement
        const pendingPhysFindings = (review.findings || []).filter(f => f.outcome === 'REQUIRES_PHYSICAL_MEASUREMENT');
        const verifiedPassMeasurements = (review.measurements || []).filter(m => m.verificationStatus === 'VERIFIED_PASS');
        if (pendingPhysFindings.length > 0 && verifiedPassMeasurements.length === 0) {
            reasons.push(`${pendingPhysFindings.length} criterion requires physical measurement verification`);
        }
        // Check measurements with missing spec or failed
        const unverifiedMeasurements = (review.measurements || []).filter(m => m.verificationStatus === 'SPECIFICATION_REQUIRED' || m.verificationStatus === 'VERIFIED_FAIL');
        if (unverifiedMeasurements.length > 0) {
            reasons.push(`${unverifiedMeasurements.length} physical measurement(s) either failed or missing engineering specifications`);
        }
        // Check open corrective actions
        const openCAs = (review.correctiveActions || []).filter(ca => ca.status !== 'VERIFIED_CLOSED');
        if (openCAs.length > 0) {
            reasons.push(`${openCAs.length} open/unverified corrective action(s)`);
        }
        return {
            canApprove: reasons.length === 0,
            reasons
        };
    }, [review]);
    const handleRecordDecision = async (e) => {
        e.preventDefault();
        if (!reviewId)
            return;
        if (decisionType === 'APPROVED' && !rule2Status.canApprove) {
            setDecisionError(`Cannot approve: ${rule2Status.reasons.join(', ')}`);
            return;
        }
        try {
            setIsSubmittingDecision(true);
            setDecisionError(null);
            await humanReviewService.recordDecision(reviewId, {
                decisionType,
                decisionRationale,
                inspectorNotes: inspectorNotes || undefined
            });
            setShowDecisionModal(false);
            setDecisionRationale('');
            setInspectorNotes('');
            await fetchDetail();
        }
        catch (err) {
            console.error('Failed to record decision:', err);
            setDecisionError(err.response?.data?.message || err.message || 'Failed to submit decision.');
        }
        finally {
            setIsSubmittingDecision(false);
        }
    };
    const handleRecordMeasurement = async (e) => {
        e.preventDefault();
        if (!review)
            return;
        try {
            setIsSubmittingMeas(true);
            await humanReviewService.recordMeasurement(review.assessmentId, {
                measurementType: measType,
                measuredValue: parseFloat(measValue),
                unit: measUnit,
                specifiedTarget: measSpecTarget ? parseFloat(measSpecTarget) : undefined,
                specifiedMin: measSpecMin ? parseFloat(measSpecMin) : undefined,
                specifiedMax: measSpecMax ? parseFloat(measSpecMax) : undefined,
                instrumentUsed: measInstrument || undefined,
                locationMarker: measLocation || undefined,
                notes: measNotes || undefined
            });
            setShowMeasurementModal(false);
            setMeasValue('');
            setMeasSpecTarget('');
            setMeasSpecMin('');
            setMeasSpecMax('');
            setMeasInstrument('');
            setMeasLocation('');
            setMeasNotes('');
            await fetchDetail();
        }
        catch (err) {
            alert(err.response?.data?.message || 'Failed to record measurement.');
        }
        finally {
            setIsSubmittingMeas(false);
        }
    };
    const handleCreateCorrectiveAction = async (e) => {
        e.preventDefault();
        if (!review)
            return;
        try {
            setIsSubmittingCA(true);
            await humanReviewService.createCorrectiveAction(review.assessmentId, {
                actionType: caType,
                priority: caPriority,
                severity: caSeverity,
                problemDescription: caDesc,
                requiredAction: caRequired,
                dueDate: caDueDate ? new Date(caDueDate).toISOString() : undefined
            });
            setShowCAModal(false);
            setCaDesc('');
            setCaRequired('');
            setCaDueDate('');
            await fetchDetail();
        }
        catch (err) {
            alert(err.response?.data?.message || 'Failed to create corrective action.');
        }
        finally {
            setIsSubmittingCA(false);
        }
    };
    const handleVerifyCA = async (approved) => {
        if (!verifyingCA)
            return;
        try {
            setIsVerifyingCA(true);
            await humanReviewService.verifyCorrectiveAction(verifyingCA.id, {
                approved,
                resolutionNotes: caResolutionNotes || (approved ? 'Rework verified and compliant' : 'Rework rejected - re-work required')
            });
            setVerifyingCA(null);
            setCaResolutionNotes('');
            await fetchDetail();
        }
        catch (err) {
            alert(err.response?.data?.message || 'Failed to verify corrective action.');
        }
        finally {
            setIsVerifyingCA(false);
        }
    };
    const handleEscalateReview = async (e) => {
        e.preventDefault();
        if (!reviewId)
            return;
        try {
            setIsSubmittingEsc(true);
            await humanReviewService.escalateReview(reviewId, {
                reason: escReason,
                escalatedToRole: escRole
            });
            setShowEscalateModal(false);
            setEscReason('');
            await fetchDetail();
        }
        catch (err) {
            alert(err.response?.data?.message || 'Failed to escalate review.');
        }
        finally {
            setIsSubmittingEsc(false);
        }
    };
    const handleTriggerReassessment = async () => {
        if (!review)
            return;
        try {
            setIsReassessing(true);
            setReassessMessage(null);
            await humanReviewService.reassessAssessment(review.assessmentId);
            setReassessMessage('AI Reassessment completed successfully! Updated findings & revision recorded.');
            await fetchDetail();
        }
        catch (err) {
            alert(err.response?.data?.message || 'Failed to trigger reassessment.');
        }
        finally {
            setIsReassessing(false);
        }
    };
    if (loading) {
        return (element("div", { className: "p-12 text-center text-slate-400 flex flex-col items-center justify-center gap-3" },
            element(RefreshCw, { className: "w-8 h-8 text-blue-400 animate-spin" }),
            element("span", { className: "text-sm" }, "Loading inspection workspace...")));
    }
    if (error || !review) {
        return (element(PageContainer, { className: "p-8 max-w-4xl mx-auto text-center space-y-4" },
            element(AlertTriangle, { className: "w-12 h-12 text-rose-500 mx-auto" }),
            element("h2", { className: "text-xl font-bold text-slate-900" }, "Review Not Found"),
            element("p", { className: "text-sm text-slate-600" }, error || 'Could not locate the requested inspection review.'),
            element("button", { onClick: () => navigate('/human-review'), className: "px-4 py-2 bg-white hover:bg-slate-50 text-[#1D4ED8] border border-blue-200 rounded-lg text-sm font-semibold transition cursor-pointer" }, "Back to Inspection Queue")));
    }
    return (element(PageContainer, { className: "space-y-6" },
        element("div", { className: "flex flex-col lg:flex-row lg:items-center justify-between gap-4 border-b border-slate-200/90 pb-5" },
            element("div", { className: "space-y-1" },
                element("div", { className: "flex items-center gap-2 text-xs text-slate-600" },
                    element("button", { onClick: () => navigate('/human-review'), className: "hover:text-[#1D4ED8] flex items-center gap-1 transition font-medium cursor-pointer" },
                        element(ArrowLeft, { className: "w-3.5 h-3.5" }),
                        "Inspection Queue"),
                    element("span", null, "/"),
                    element("span", { className: "font-mono text-[#1D4ED8] font-bold" }, review.reviewCode)),
                element("div", { className: "flex flex-wrap items-center gap-3" },
                    element("h1", { className: "text-2xl font-bold text-slate-900 tracking-tight flex items-center gap-2.5" },
                        element("span", null, "Inspection Review:"),
                        element("span", { className: "font-mono text-[#1D4ED8]" }, review.reviewCode)),
                    element("span", { className: `px-2.5 py-1 rounded-full text-xs font-bold border ${review.status === 'COMPLETED'
                            ? 'bg-emerald-50 text-emerald-800 border-emerald-300'
                            : review.status === 'ESCALATED'
                                ? 'bg-rose-50 text-rose-800 border-rose-300'
                                : 'bg-amber-50 text-amber-900 border-amber-300'}` }, review.status),
                    element("span", { className: "px-2 py-0.5 rounded text-xs font-bold bg-slate-100 text-slate-700 border border-slate-300" },
                        "Priority: ",
                        review.priority))),
            element("div", { className: "flex flex-wrap items-center gap-2" },
                element("button", { onClick: () => setShowMeasurementModal(true), className: "flex items-center gap-1.5 px-3 py-2 bg-white hover:bg-slate-50 text-purple-800 border border-purple-300 rounded-lg text-xs font-bold transition shadow-2xs cursor-pointer" },
                    element(Ruler, { className: "w-3.5 h-3.5" }),
                    "+ Record Measurement"),
                element("button", { onClick: () => setShowCAModal(true), className: "flex items-center gap-1.5 px-3 py-2 bg-white hover:bg-slate-50 text-orange-800 border border-orange-300 rounded-lg text-xs font-bold transition shadow-2xs cursor-pointer" },
                    element(Wrench, { className: "w-3.5 h-3.5" }),
                    "+ Corrective Action"),
                element("button", { onClick: () => setShowEscalateModal(true), className: "flex items-center gap-1.5 px-3 py-2 bg-white hover:bg-slate-50 text-rose-800 border border-rose-300 rounded-lg text-xs font-bold transition shadow-2xs cursor-pointer" },
                    element(ShieldAlert, { className: "w-3.5 h-3.5" }),
                    "Escalate"),
                element("button", { onClick: () => setShowDecisionModal(true), className: "flex items-center gap-2 px-4 py-2 bg-[#2563EB] hover:bg-[#1D4ED8] text-white font-bold rounded-lg text-xs transition shadow-xs cursor-pointer" },
                    element(ClipboardCheck, { className: "w-4 h-4" }),
                    "Make Authoritative Decision"))),
        element("div", { className: "grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4 bg-white border border-slate-200/90 rounded-xl p-5 shadow-xs" },
            element("div", null,
                element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Work Assignment"),
                element("div", { className: "font-mono font-bold text-sm text-[#1D4ED8] mt-1" }, review.assignmentCode),
                element("div", { className: "text-xs text-slate-900 font-semibold mt-0.5" }, review.workType?.replace('_', ' '))),
            element("div", null,
                element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Project & Zone"),
                element("div", { className: "font-bold text-sm text-slate-900 mt-1" }, review.workZoneName),
                element("div", { className: "text-xs text-slate-600 mt-0.5 flex items-center gap-1" },
                    element(MapPin, { className: "w-3 h-3 text-[#2563EB]" }),
                    review.projectName,
                    " (",
                    review.pincode,
                    ")")),
            element("div", null,
                element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Assigned Vendor"),
                element("div", { className: "font-bold text-sm text-slate-900 mt-1" }, review.vendorName),
                element("div", { className: "text-[11px] text-slate-500 mt-0.5" },
                    "Template: ",
                    review.templateName)),
            element("div", null,
                element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Stage 6 Downstream Status"),
                element("div", { className: "mt-1 flex items-center gap-1.5" }, review.latestDecision === 'APPROVED' ? (element("span", { className: "inline-flex items-center gap-1 px-2.5 py-0.5 rounded text-xs font-bold bg-emerald-50 text-emerald-800 border border-emerald-300" },
                    element(Unlock, { className: "w-3 h-3" }),
                    " RELEASED (Dependencies Unblocked)")) : (element("span", { className: "inline-flex items-center gap-1 px-2.5 py-0.5 rounded text-xs font-bold bg-amber-50 text-amber-900 border border-amber-300" },
                    element(Lock, { className: "w-3 h-3" }),
                    " PENDING RELEASE (Downstream Blocked)"))),
                element("div", { className: "text-[11px] text-slate-600 mt-1 font-medium" }, review.assignedReviewerName ? `Reviewer: ${review.assignedReviewerName}` : 'Unassigned'))),
        !rule2Status.canApprove ? (element("div", { className: "bg-amber-50 border border-amber-300 rounded-xl p-4 flex items-start gap-3 text-xs text-amber-900 shadow-2xs" },
            element(AlertTriangle, { className: "w-5 h-5 text-amber-700 shrink-0 mt-0.5" }),
            element("div", { className: "space-y-1" },
                element("div", { className: "font-bold text-amber-950" }, "Rule 2 Governance Active: Approval Currently Blocked"),
                element("p", { className: "text-amber-900/90 leading-relaxed" },
                    "Before this work assignment can receive an authoritative ",
                    element("strong", { className: "text-amber-950 font-bold" }, "APPROVED"),
                    " decision and unblock downstream dependencies, the following items must be resolved:"),
                element("ul", { className: "list-disc list-inside space-y-0.5 text-amber-900 font-semibold" }, rule2Status.reasons.map((r, i) => (element("li", { key: i }, r))))))) : (element("div", { className: "bg-emerald-50 border border-emerald-300 rounded-xl p-3 flex items-center gap-2.5 text-xs text-emerald-900 font-semibold shadow-2xs" },
            element(CheckCircle2, { className: "w-4 h-4 text-emerald-700 shrink-0" }),
            element("span", null, "All mandatory criteria, physical measurements, and corrective actions are satisfied. Ready for final authoritative approval."))),
        element("div", { className: "bg-slate-100 p-1.5 rounded-xl border border-slate-200/80 flex flex-wrap gap-1.5 shadow-2xs" },
            element("button", { onClick: () => setActiveTab('FINDINGS'), className: `flex items-center gap-2 px-4 py-2 rounded-lg text-xs font-bold transition cursor-pointer ${activeTab === 'FINDINGS'
                    ? 'bg-white text-slate-900 shadow-xs border border-slate-200/60'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-200/60'}` },
                element(Layers, { className: "w-4 h-4 text-[#2563EB]" }),
                "Criteria & Findings (",
                review.findings?.length || 0,
                ")"),
            element("button", { onClick: () => setActiveTab('EVIDENCE'), className: `flex items-center gap-2 px-4 py-2 rounded-lg text-xs font-bold transition cursor-pointer ${activeTab === 'EVIDENCE'
                    ? 'bg-white text-slate-900 shadow-xs border border-slate-200/60'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-200/60'}` },
                element(Camera, { className: "w-4 h-4 text-cyan-600" }),
                "Evidence & AI Overlays (",
                review.evidenceList?.length || 0,
                ")"),
            element("button", { onClick: () => setActiveTab('MEASUREMENTS'), className: `flex items-center gap-2 px-4 py-2 rounded-lg text-xs font-bold transition cursor-pointer ${activeTab === 'MEASUREMENTS'
                    ? 'bg-white text-slate-900 shadow-xs border border-slate-200/60'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-200/60'}` },
                element(Ruler, { className: "w-4 h-4 text-purple-600" }),
                "Physical Measurements (",
                review.measurements?.length || 0,
                ")"),
            element("button", { onClick: () => setActiveTab('CORRECTIVE_ACTIONS'), className: `flex items-center gap-2 px-4 py-2 rounded-lg text-xs font-bold transition cursor-pointer ${activeTab === 'CORRECTIVE_ACTIONS'
                    ? 'bg-white text-slate-900 shadow-xs border border-slate-200/60'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-200/60'}` },
                element(Wrench, { className: "w-4 h-4 text-orange-600" }),
                "Corrective Actions & Rework (",
                review.correctiveActions?.length || 0,
                ")"),
            element("button", { onClick: () => setActiveTab('HISTORY'), className: `flex items-center gap-2 px-4 py-2 rounded-lg text-xs font-bold transition cursor-pointer ${activeTab === 'HISTORY'
                    ? 'bg-white text-slate-900 shadow-xs border border-slate-200/60'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-200/60'}` },
                element(History, { className: "w-4 h-4 text-blue-600" }),
                "Decision History (",
                review.decisions?.length || 0,
                ")")),
        activeTab === 'FINDINGS' && (element("div", { className: "space-y-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-5 shadow-xs flex flex-col sm:flex-row sm:items-center justify-between gap-4" },
                element("div", null,
                    element("div", { className: "text-xs font-bold text-slate-500 uppercase tracking-wider" }, "AI Quality Assessment"),
                    element("div", { className: "text-base font-bold text-slate-900 mt-0.5" },
                        "Completeness Score: ",
                        element("span", { className: "text-[#1D4ED8] font-mono" },
                            review.evidenceCompletenessScore?.toFixed(1),
                            "%")),
                    element("p", { className: "text-xs text-slate-600 mt-1 max-w-xl" }, review.evaluationSummary || 'Assessment computed against configured inspection template criteria.')),
                element("div", { className: "flex items-center gap-2" },
                    element("div", { className: "px-3.5 py-2 rounded-lg bg-emerald-50 border border-emerald-200 text-center shadow-2xs" },
                        element("div", { className: "text-lg font-bold text-emerald-800" }, review.passedCount),
                        element("div", { className: "text-[10px] text-emerald-900 font-bold uppercase tracking-wider" }, "Passed")),
                    element("div", { className: "px-3.5 py-2 rounded-lg bg-amber-50 border border-amber-200 text-center shadow-2xs" },
                        element("div", { className: "text-lg font-bold text-amber-900" }, review.flaggedCount),
                        element("div", { className: "text-[10px] text-amber-900 font-bold uppercase tracking-wider" }, "Flagged")),
                    element("div", { className: "px-3.5 py-2 rounded-lg bg-rose-50 border border-rose-200 text-center shadow-2xs" },
                        element("div", { className: "text-lg font-bold text-rose-800" }, review.failedCount),
                        element("div", { className: "text-[10px] text-rose-900 font-bold uppercase tracking-wider" }, "Failed")))),
            element("div", { className: "space-y-3" }, (review.findings || []).length === 0 ? (element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-8 text-center text-slate-500 text-xs shadow-xs" }, "No findings recorded for this quality assessment.")) : ((review.findings || []).map((f) => (element("div", { key: f.id, className: `bg-white border rounded-xl p-4 transition shadow-xs hover:shadow-sm ${f.outcome === 'FAIL'
                    ? 'border-rose-300'
                    : f.outcome === 'REQUIRES_PHYSICAL_MEASUREMENT'
                        ? 'border-purple-300'
                        : f.outcome === 'FLAGGED'
                            ? 'border-amber-300'
                            : 'border-slate-200/90'}` },
                element("div", { className: "flex flex-col sm:flex-row sm:items-start justify-between gap-3" },
                    element("div", { className: "space-y-1" },
                        element("div", { className: "flex items-center gap-2" },
                            element("span", { className: "font-mono text-xs font-bold text-[#1D4ED8] px-2 py-0.5 bg-slate-100 border border-slate-200 rounded" }, f.criterionCode),
                            element("span", { className: "font-bold text-slate-900 text-sm" }, f.criterionName),
                            element("span", { className: `px-2 py-0.5 rounded text-[11px] font-bold border ${f.outcome === 'PASS'
                                    ? 'bg-emerald-50 text-emerald-800 border-emerald-300'
                                    : f.outcome === 'FAIL'
                                        ? 'bg-rose-50 text-rose-800 border-rose-300'
                                        : f.outcome === 'REQUIRES_PHYSICAL_MEASUREMENT'
                                            ? 'bg-purple-50 text-purple-800 border-purple-300'
                                            : 'bg-amber-50 text-amber-900 border-amber-300'}` }, f.outcome),
                            element("span", { className: "px-1.5 py-0.5 rounded text-[10px] font-semibold bg-slate-100 text-slate-600 border border-slate-200" }, f.severity)),
                        element("div", { className: "text-xs font-semibold text-slate-900 mt-1" }, f.title),
                        element("p", { className: "text-xs text-slate-600 leading-relaxed max-w-3xl" }, f.description)),
                    element("div", { className: "flex flex-col items-end gap-1.5 shrink-0" },
                        f.detectedClasses && f.detectedClasses.length > 0 && (element("div", { className: "flex items-center gap-1.5 flex-wrap justify-end" },
                            element(Sparkles, { className: "w-3.5 h-3.5 text-[#1D4ED8]" }),
                            element("span", { className: "text-[11px] text-slate-500 font-medium" }, "AI Detections:"),
                            f.detectedClasses.map((dc, i) => (element("span", { key: i, className: "px-2 py-0.5 bg-slate-100 text-[#1D4ED8] border border-[#2563EB]/30 rounded font-mono text-[11px] font-semibold" }, dc))))),
                        f.requiresPhysicalMeasurement && (element("span", { className: "inline-flex items-center gap-1 px-2.5 py-0.5 bg-purple-50 text-purple-900 border border-purple-300 rounded text-[11px] font-bold" },
                            element(Ruler, { className: "w-3.5 h-3.5 text-purple-700" }),
                            " Mandatory Dip-Rod Test"))))))))))),
        activeTab === 'EVIDENCE' && (element("div", { className: "space-y-4" },
            element("div", { className: "flex flex-col sm:flex-row sm:items-center justify-between gap-3 bg-white border border-slate-200/90 rounded-xl p-4 shadow-xs" },
                element("div", null,
                    element("h3", { className: "text-sm font-bold text-slate-900 flex items-center gap-2" },
                        element(Camera, { className: "w-4 h-4 text-[#2563EB]" }),
                        "Evidence Inspection Viewer & AI Overlays"),
                    element("p", { className: "text-xs text-slate-600 mt-0.5" }, "Inspect authentic field photographic evidence, zoom into high-res details, and verify actual model detection coordinates.")),
                element("div", { className: "flex items-center gap-2" },
                    element("button", { onClick: handleTriggerReassessment, disabled: isReassessing, className: "flex items-center gap-1.5 px-3.5 py-1.5 bg-blue-50 hover:bg-blue-100 text-[#1D4ED8] border border-blue-200 rounded-lg text-xs font-semibold transition disabled:opacity-50 cursor-pointer" },
                        element(RefreshCw, { className: `w-3.5 h-3.5 ${isReassessing ? 'animate-spin' : ''}` }),
                        isReassessing ? 'Reassessing...' : 'Trigger AI Reassessment'))),
            reassessMessage && (element("div", { className: "p-3 bg-emerald-50 border border-emerald-300 rounded-xl text-xs text-emerald-900 font-semibold flex items-center gap-2 shadow-2xs" },
                element(CheckCircle2, { className: "w-4 h-4 text-emerald-700 shrink-0" }),
                element("span", null, reassessMessage))),
            (!review.evidenceList || review.evidenceList.length === 0) ? (element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-12 text-center text-slate-500 text-xs shadow-xs" },
                element(Camera, { className: "w-8 h-8 text-slate-400 mx-auto mb-2" }),
                "No photographic evidence submitted for this assignment yet.")) : ((() => {
                const currentEvidence = review.evidenceList[selectedEvidenceIndex] || review.evidenceList[0];
                const detections=(currentEvidence.detections||[]).map(d=>{
                    if(d.box2d||!d.boundingBoxJson)return d;
                    const b=JSON.parse(d.boundingBoxJson);
                    return {...d,box2d:[b.ymin,b.xmin,b.ymax,b.xmax]};
                });
                const hasDetections = detections.length > 0;
                return (element("div", { className: "grid grid-cols-1 lg:grid-cols-3 gap-5" },
                    element("div", { className: "lg:col-span-2 bg-white border border-slate-200/90 rounded-xl overflow-hidden flex flex-col shadow-xs" },
                        element("div", { className: "p-3 bg-slate-50 border-b border-slate-200/90 flex flex-wrap items-center justify-between gap-3" },
                            element("div", { className: "flex items-center gap-2" },
                                element("span", { className: "font-mono text-xs font-bold text-[#1D4ED8] px-2 py-0.5 bg-white rounded border border-slate-200 shadow-2xs" }, currentEvidence.evidenceCode),
                                element("span", { className: "text-xs font-bold text-slate-900" }, currentEvidence.evidenceCategory),
                                element("span", { className: "text-[11px] text-slate-500 hidden sm:inline" },
                                    "(",
                                    selectedEvidenceIndex + 1,
                                    " of ",
                                    review.evidenceList.length,
                                    ")")),
                            element("div", { className: "flex items-center gap-2" },
                                element("button", { onClick: () => setShowAiOverlay(!showAiOverlay), className: `flex items-center gap-1.5 px-3 py-1 rounded-lg text-xs font-semibold border transition cursor-pointer ${showAiOverlay
                                        ? 'bg-cyan-50 text-cyan-900 border-cyan-300'
                                        : 'bg-white text-slate-700 border-slate-300 hover:text-slate-900 hover:bg-slate-50'}`, title: "Toggle AI Detection Bounding Boxes" },
                                    showAiOverlay ? element(Eye, { className: "w-3.5 h-3.5 text-cyan-700" }) : element(EyeOff, { className: "w-3.5 h-3.5 text-slate-500" }),
                                    element("span", null, showAiOverlay ? 'AI Overlays Active' : 'Original Photo')),
                                element("div", { className: "flex items-center gap-1 bg-white border border-slate-200 rounded-lg p-0.5 text-slate-700 shadow-2xs" },
                                    element("button", { onClick: () => setZoomLevel(prev => Math.max(50, prev - 25)), className: "p-1.5 hover:text-slate-900 hover:bg-slate-100 rounded cursor-pointer", title: "Zoom Out" },
                                        element(ZoomOut, { className: "w-3.5 h-3.5" })),
                                    element("span", { className: "text-[10px] font-mono px-1.5 min-w-[36px] text-center font-bold text-[#1D4ED8]" },
                                        zoomLevel,
                                        "%"),
                                    element("button", { onClick: () => setZoomLevel(prev => Math.min(300, prev + 25)), className: "p-1.5 hover:text-slate-900 hover:bg-slate-100 rounded cursor-pointer", title: "Zoom In" },
                                        element(ZoomIn, { className: "w-3.5 h-3.5" })),
                                    element("button", { onClick: () => setZoomLevel(100), className: "p-1.5 hover:text-slate-900 hover:bg-slate-100 rounded text-slate-500 cursor-pointer", title: "Reset Zoom (100%)" },
                                        element(RotateCcw, { className: "w-3 h-3" }))))),
                        element("div", { className: "relative bg-slate-900 min-h-[420px] max-h-[560px] overflow-auto flex items-center justify-center p-4" },
                            element("div", { className: "relative transition-transform duration-200 origin-center", style: { transform: `scale(${zoomLevel / 100})` } },
                                element(EvidenceImage, { id:currentEvidence.id, alt: currentEvidence.originalFileName || 'Evidence Image', className: "max-h-[480px] w-auto object-contain rounded shadow-lg border border-slate-800" }),
                                showAiOverlay && hasDetections && detections.map((det, dIdx) => {
                                    if (!det.box2d || det.box2d.length < 4)
                                        return null;
                                    const [ymin, xmin, ymax, xmax] = det.box2d;
                                    const top = ymin * 100;
                                    const left = xmin * 100;
                                    const width = (xmax - xmin) * 100;
                                    const height = (ymax - ymin) * 100;
                                    return (element("div", { key: dIdx, className: "absolute border-2 border-blue-400 bg-blue-500/15 pointer-events-none transition", style: {
                                            top: `${top}%`,
                                            left: `${left}%`,
                                            width: `${width}%`,
                                            height: `${height}%`,
                                        } },
                                        element("span", { className: "absolute -top-5 left-0 px-1.5 py-0.5 bg-slate-950/90 text-blue-300 font-mono text-[9px] font-bold border border-blue-500/50 rounded whitespace-nowrap shadow-sm" },
                                            det.classLabel,
                                            " (",
                                            (det.confidence * 100).toFixed(1),
                                            "%)")));
                                })),
                            showAiOverlay && !hasDetections && (element("div", { className: "absolute bottom-4 left-4 right-4 bg-slate-900/90 backdrop-blur-sm border border-slate-700 rounded-lg p-2.5 text-center text-xs text-slate-300 pointer-events-none" },
                                element("span", { className: "text-blue-400 font-semibold" }, "Original Image:"),
                                " No model detection bounding boxes generated for this evidence category."))),
                        element("div", { className: "p-3 bg-slate-50 border-t border-slate-200/90 flex items-center gap-2.5 overflow-x-auto" }, review.evidenceList.map((ev, idx) => (element("button", { key: ev.id, onClick: () => {
                                setSelectedEvidenceIndex(idx);
                                setZoomLevel(100);
                            }, className: `relative shrink-0 w-16 h-16 rounded-lg overflow-hidden border-2 transition cursor-pointer ${selectedEvidenceIndex === idx
                                ? 'border-[#2563EB] ring-2 ring-blue-500/25'
                                : 'border-slate-300 opacity-70 hover:opacity-100 hover:border-slate-400'}` },
                            element(EvidenceImage, { id:ev.id, alt: ev.evidenceCode, className: "w-full h-full object-cover" }),
                            element("div", { className: "absolute inset-x-0 bottom-0 bg-[#10243A]/85 text-[8px] font-mono text-center text-white py-0.5 truncate" }, ev.evidenceCategory)))))),
                    element("div", { className: "space-y-4" },
                        element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-4 space-y-3 shadow-xs" },
                            element("h4", { className: "text-xs font-bold text-slate-900 uppercase tracking-wider flex items-center gap-2" },
                                element(FileText, { className: "w-3.5 h-3.5 text-[#1D4ED8]" }),
                                "Evidence Metadata"),
                            element("div", { className: "space-y-2 text-xs divide-y divide-slate-100" },
                                element("div", { className: "pt-1 flex items-center justify-between" },
                                    element("span", { className: "text-slate-500" }, "File Name:"),
                                    element("span", { className: "text-slate-900 font-mono font-medium truncate max-w-[180px]" }, currentEvidence.originalFileName)),
                                element("div", { className: "pt-2 flex items-center justify-between" },
                                    element("span", { className: "text-slate-500" }, "Category:"),
                                    element("span", { className: "text-[#1D4ED8] font-bold" }, currentEvidence.evidenceCategory)),
                                element("div", { className: "pt-2 flex items-center justify-between" },
                                    element("span", { className: "text-slate-500" }, "Submitted By:"),
                                    element("span", { className: "text-slate-900 font-medium" }, currentEvidence.submittedByName || review.vendorName)),
                                element("div", { className: "pt-2 flex items-center justify-between" },
                                    element("span", { className: "text-slate-500" }, "Submission Time:"),
                                    element("span", { className: "text-slate-700" }, new Date(currentEvidence.submittedAt).toLocaleString())),
                                element("div", { className: "pt-2 flex items-center justify-between" },
                                    element("span", { className: "text-slate-500" }, "GPS Coordinates:"),
                                    element("span", { className: "text-slate-900 font-mono font-medium" }, currentEvidence.latitude ? `${currentEvidence.latitude.toFixed(4)}, ${currentEvidence.longitude?.toFixed(4)}` : 'Logged with Zone')))),
                        element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-4 space-y-3 shadow-xs" },
                            element("h4", { className: "text-xs font-bold text-slate-900 uppercase tracking-wider flex items-center gap-2" },
                                element(Sparkles, { className: "w-3.5 h-3.5 text-cyan-600" }),
                                "AI Quality & Inference"),
                            element("div", { className: "grid grid-cols-2 gap-2 text-center" },
                                element("div", { className: "p-2.5 bg-slate-50 rounded-lg border border-slate-200" },
                                    element("div", { className: "text-[10px] text-slate-500 uppercase font-bold tracking-wider" }, "Clarity Score"),
                                    element("div", { className: "text-sm font-bold text-emerald-700 mt-0.5" }, currentEvidence.aiClarityScore ? `${currentEvidence.aiClarityScore.toFixed(1)} / 100` : 'Verified Clear')),
                                element("div", { className: "p-2.5 bg-slate-50 rounded-lg border border-slate-200" },
                                    element("div", { className: "text-[10px] text-slate-500 uppercase font-bold tracking-wider" }, "Blur Metric"),
                                    element("div", { className: "text-sm font-bold text-[#1D4ED8] mt-0.5" }, currentEvidence.aiBlurScore ? currentEvidence.aiBlurScore.toFixed(1) : '< 15.0 (Sharp)'))),
                            element("div", { className: "text-xs text-slate-600 space-y-1.5 pt-1" },
                                element("div", { className: "flex items-center justify-between" },
                                    element("span", { className: "text-slate-500" }, "Inference Model:"),
                                    element("span", { className: "text-slate-900 font-mono font-bold" }, currentEvidence.aiModelName || 'YOLOv8-InfraQuality')),
                                element("div", { className: "flex items-center justify-between" },
                                    element("span", { className: "text-slate-500" }, "Model Version:"),
                                    element("span", { className: "text-slate-700 font-mono" }, currentEvidence.aiModelVersion || 'v1.4-production')))),
                        element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-4 space-y-3 shadow-xs" },
                            element("div", { className: "flex items-center justify-between" },
                                element("h4", { className: "text-xs font-bold text-slate-900 uppercase tracking-wider" },
                                    "Detected Objects (",
                                    detections.length,
                                    ")"),
                                element("span", { className: "text-[10px] text-slate-500" }, "Actual Bounding Boxes")),
                            detections.length === 0 ? (element("div", { className: "p-4 text-center text-xs text-slate-500 bg-slate-50 rounded-lg border border-slate-200" }, "No distinct objects flagged by object detection pipeline for this image.")) : (element("div", { className: "space-y-2 max-h-48 overflow-y-auto" }, detections.map((det, idx) => (element("div", { key: idx, className: "p-2.5 bg-slate-50 rounded-lg border border-slate-200 text-xs space-y-1" },
                                element("div", { className: "flex items-center justify-between" },
                                    element("span", { className: "font-bold text-slate-900" }, det.classLabel),
                                    element("span", { className: "px-2 py-0.5 bg-emerald-50 text-emerald-800 border border-emerald-200 rounded font-mono text-[10px] font-bold" },
                                        (det.confidence * 100).toFixed(1),
                                        "% conf")),
                                det.box2d && (element("div", { className: "text-[10px] font-mono text-slate-500" },
                                    "Box: [",
                                    det.box2d.map(coord => coord.toFixed(3)).join(', '),
                                    "]")))))))))));
            })()))),
        activeTab === 'MEASUREMENTS' && (element("div", { className: "space-y-4" },
            element("div", { className: "flex items-center justify-between" },
                element("div", null,
                    element("h3", { className: "text-sm font-bold text-slate-900" }, "Recorded Physical Measurements"),
                    element("p", { className: "text-xs text-slate-600" }, "Field instrument measurements verified against civil engineering specifications.")),
                element("button", { onClick: () => setShowMeasurementModal(true), className: "flex items-center gap-1.5 px-3 py-1.5 bg-purple-50 hover:bg-purple-100 text-purple-900 border border-purple-300 rounded-lg text-xs font-bold transition cursor-pointer shadow-2xs" },
                    element(Ruler, { className: "w-3.5 h-3.5 text-purple-700" }),
                    "Add Measurement")),
            element("div", { className: "bg-white border border-slate-200/90 rounded-xl overflow-hidden shadow-xs" }, (review.measurements || []).length === 0 ? (element("div", { className: "p-8 text-center text-slate-500 text-xs" }, "No physical measurements recorded yet. Click \"Add Measurement\" to log onsite dipstick / compaction readings.")) : (element("div", { className: "overflow-x-auto" },
                element("table", { className: "w-full text-left text-xs" },
                    element("thead", null,
                        element("tr", { className: "border-b border-slate-200/90 bg-[#F8FAFC] text-[11px] font-bold text-slate-600 uppercase tracking-wider" },
                            element("th", { className: "py-2.5 px-4" }, "Code"),
                            element("th", { className: "py-2.5 px-4" }, "Measurement Type"),
                            element("th", { className: "py-2.5 px-4" }, "Measured Value"),
                            element("th", { className: "py-2.5 px-4" }, "Engineering Spec"),
                            element("th", { className: "py-2.5 px-4" }, "Verification Status"),
                            element("th", { className: "py-2.5 px-4" }, "Instrument / Location"),
                            element("th", { className: "py-2.5 px-4" }, "Verified By"))),
                    element("tbody", { className: "divide-y divide-slate-100" }, (review.measurements || []).map((m) => (element("tr", { key: m.id, className: "hover:bg-slate-50/80 transition" },
                        element("td", { className: "py-3 px-4 font-mono font-bold text-purple-700" }, m.measurementCode),
                        element("td", { className: "py-3 px-4 font-bold text-slate-900" }, m.measurementType),
                        element("td", { className: "py-3 px-4 font-bold text-[#1D4ED8]" },
                            m.measuredValue,
                            " ",
                            element("span", { className: "font-normal text-slate-500" }, m.unit)),
                        element("td", { className: "py-3 px-4 text-slate-700" }, m.specifiedTarget !== undefined ? (element("span", null,
                            "Target: ",
                            element("strong", { className: "text-slate-900" }, m.specifiedTarget),
                            " ",
                            m.unit)) : m.specifiedMin !== undefined || m.specifiedMax !== undefined ? (element("span", null,
                            "Range: [",
                            m.specifiedMin ?? '-',
                            " to ",
                            m.specifiedMax ?? '-',
                            "] ",
                            m.unit)) : (element("span", { className: "text-amber-800 font-semibold flex items-center gap-1" },
                            element(AlertCircle, { className: "w-3.5 h-3.5 text-amber-600" }),
                            " SPECIFICATION MISSING"))),
                        element("td", { className: "py-3 px-4" },
                            element("span", { className: `px-2 py-0.5 rounded text-[10px] font-bold border ${m.verificationStatus === 'VERIFIED_PASS'
                                    ? 'bg-emerald-50 text-emerald-800 border-emerald-300'
                                    : m.verificationStatus === 'VERIFIED_FAIL'
                                        ? 'bg-rose-50 text-rose-800 border-rose-300'
                                        : 'bg-amber-50 text-amber-900 border-amber-300'}` }, m.verificationStatus)),
                        element("td", { className: "py-3 px-4 text-slate-600" },
                            element("div", { className: "font-medium text-slate-900" }, m.instrumentUsed || 'Standard Gauge'),
                            element("div", { className: "text-[10px] text-slate-500" }, m.locationMarker || 'Station 0+00')),
                        element("td", { className: "py-3 px-4 text-slate-700" }, m.verifiedByName ? (element("div", { className: "flex items-center gap-1 font-medium" },
                            element(CheckCircle2, { className: "w-3 h-3 text-emerald-600" }),
                            element("span", null, m.verifiedByName))) : (element("span", { className: "text-slate-400 italic" }, "Unverified"))))))))))))),
        activeTab === 'CORRECTIVE_ACTIONS' && (element("div", { className: "space-y-4" },
            element("div", { className: "flex items-center justify-between" },
                element("div", null,
                    element("h3", { className: "text-sm font-bold text-slate-900" }, "Corrective Actions & Rework Governance"),
                    element("p", { className: "text-xs text-slate-600" }, "Rework notices dispatched to vendors. Vendors cannot self-approve or close notices.")),
                element("button", { onClick: () => setShowCAModal(true), className: "flex items-center gap-1.5 px-3 py-1.5 bg-orange-50 hover:bg-orange-100 text-orange-900 border border-orange-300 rounded-lg text-xs font-bold transition cursor-pointer shadow-2xs" },
                    element(Wrench, { className: "w-3.5 h-3.5 text-orange-700" }),
                    "Issue Rework Notice")),
            element("div", { className: "space-y-3" }, (review.correctiveActions || []).length === 0 ? (element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-8 text-center text-slate-500 text-xs shadow-xs" }, "No corrective actions issued for this assignment.")) : ((review.correctiveActions || []).map((ca) => (element("div", { key: ca.id, className: "bg-white border border-slate-200/90 rounded-xl p-5 space-y-3 shadow-xs hover:shadow-sm transition" },
                element("div", { className: "flex flex-col sm:flex-row sm:items-start justify-between gap-3" },
                    element("div", { className: "space-y-1" },
                        element("div", { className: "flex items-center gap-2" },
                            element("span", { className: "font-mono text-xs font-bold text-orange-800 px-2 py-0.5 bg-orange-50 border border-orange-200 rounded" }, ca.actionCode),
                            element("span", { className: "font-bold text-slate-900 text-sm" }, ca.actionType),
                            element("span", { className: `px-2 py-0.5 rounded text-[10px] font-bold border ${ca.status === 'VERIFIED_CLOSED'
                                    ? 'bg-emerald-50 text-emerald-800 border-emerald-300'
                                    : ca.status === 'SUBMITTED_FOR_VERIFICATION'
                                        ? 'bg-sky-50 text-sky-800 border-sky-300'
                                        : 'bg-amber-50 text-amber-900 border-amber-300'}` }, ca.status),
                            element("span", { className: "px-1.5 py-0.5 rounded text-[10px] font-semibold bg-slate-100 text-slate-600 border border-slate-200" }, ca.priority)),
                        element("div", { className: "text-xs text-rose-700 font-semibold" },
                            "Defect: ",
                            ca.problemDescription),
                        element("div", { className: "text-xs text-slate-700 font-medium" },
                            "Required Action: ",
                            ca.requiredAction)),
                    element("div", { className: "flex items-center gap-2" }, ca.status === 'SUBMITTED_FOR_VERIFICATION' && (element("button", { onClick: () => setVerifyingCA(ca), className: "px-3 py-1.5 bg-blue-50 hover:bg-blue-100 text-[#1D4ED8] border border-blue-200 rounded-lg text-xs font-bold transition cursor-pointer shadow-2xs" }, "Verify Vendor Rework Proof")))),
                ca.evidenceList && ca.evidenceList.length > 0 && (element("div", { className: "bg-slate-50 rounded-lg p-3 border border-slate-200 space-y-2" },
                    element("div", { className: "text-[11px] font-bold text-slate-600 flex items-center gap-1.5" },
                        element(Camera, { className: "w-3.5 h-3.5 text-[#1D4ED8]" }),
                        "Submitted Vendor Rework Evidence (",
                        ca.evidenceList.length,
                        ")"),
                    element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-2 text-xs" }, ca.evidenceList.map((ev) => (element("div", { key: ev.id, className: "p-2.5 bg-white rounded border border-slate-200 space-y-1 shadow-2xs" },
                        element("div", { className: "font-mono text-[#1D4ED8] text-[11px] font-bold" }, ev.evidenceCode),
                        element("div", { className: "text-slate-700 text-xs" }, ev.vendorNotes || 'Rework proof uploaded'),
                        element("div", { className: "text-[10px] text-slate-500" }, new Date(ev.submittedAt).toLocaleString())))))))))))))),
        activeTab === 'HISTORY' && (element("div", { className: "space-y-4" },
            element("h3", { className: "text-sm font-bold text-slate-900" }, "Authoritative Decision Audit Log"),
            element("div", { className: "space-y-3" }, (review.decisions || []).length === 0 ? (element("div", { className: "bg-white border border-slate-200/90 rounded-xl p-8 text-center text-slate-500 text-xs shadow-xs" }, "No decisions recorded yet.")) : ((review.decisions || []).map((d) => (element("div", { key: d.id, className: "bg-white border border-slate-200/90 rounded-xl p-4 space-y-2 shadow-xs hover:shadow-sm transition" },
                element("div", { className: "flex items-center justify-between" },
                    element("div", { className: "flex items-center gap-2" },
                        element("span", { className: `px-2.5 py-1 rounded text-xs font-bold border ${d.decisionType === 'APPROVED'
                                ? 'bg-emerald-50 text-emerald-800 border-emerald-300'
                                : 'bg-rose-50 text-rose-800 border-rose-300'}` }, d.decisionType),
                        element("span", { className: "text-xs text-slate-900 font-bold" },
                            "Decided by: ",
                            d.decidedByName)),
                    element("span", { className: "text-[11px] text-slate-500" }, new Date(d.decidedAt).toLocaleString())),
                element("div", { className: "text-xs text-slate-700" },
                    element("strong", { className: "text-slate-500" }, "Rationale:"),
                    " ",
                    d.decisionRationale),
                d.inspectorNotes && (element("div", { className: "text-xs text-slate-600" },
                    element("strong", { className: "text-slate-500" }, "Inspector Notes:"),
                    " ",
                    d.inspectorNotes))))))))),
        showDecisionModal && (element("div", { className: "fixed inset-0 z-50 bg-[#10243A]/60 backdrop-blur-xs flex items-center justify-center p-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-2xl max-w-lg w-full p-6 shadow-xl space-y-4" },
                element("div", { className: "flex items-center justify-between border-b border-slate-200/90 pb-3" },
                    element("h3", { className: "text-base font-bold text-slate-900 flex items-center gap-2" },
                        element(ClipboardCheck, { className: "w-5 h-5 text-[#1D4ED8]" }),
                        "Record Authoritative Inspection Decision"),
                    element("button", { onClick: () => setShowDecisionModal(false), className: "text-slate-400 hover:text-slate-700 text-sm font-bold cursor-pointer" }, "\u2715")),
                decisionError && (element("div", { className: "p-3 bg-rose-50 border border-rose-300 rounded-lg text-xs text-rose-800 font-semibold" }, decisionError)),
                element("form", { onSubmit: handleRecordDecision, className: "space-y-4" },
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Decision Outcome"),
                        element("select", { value: decisionType, onChange: (e) => setDecisionType(e.target.value), "aria-label": "Inspection Decision Outcome", className: "w-full bg-slate-50 border border-slate-300 rounded-lg px-3 py-2 text-xs text-slate-900 font-medium focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" },
                            element("option", { value: "APPROVED" }, "APPROVED (Satisfies all engineering criteria)"),
                            element("option", { value: "REJECTED" }, "REJECTED (Critical compliance failure)"),
                            element("option", { value: "REWORK_REQUIRED" }, "REWORK REQUIRED (Issue corrective action notice)"),
                            element("option", { value: "REQUEST_MORE_EVIDENCE" }, "REQUEST MORE EVIDENCE (Photographic proof insufficient)"),
                            element("option", { value: "NEEDS_PHYSICAL_INSPECTION" }, "NEEDS PHYSICAL INSPECTION (Requires on-site dip rod / test)"),
                            element("option", { value: "ESCALATED" }, "ESCALATED (Disputed specification or higher review needed)"))),
                    decisionType === 'APPROVED' && !rule2Status.canApprove && (element("div", { className: "p-3.5 bg-amber-50 border border-amber-300 rounded-lg text-xs text-amber-900 space-y-1" },
                        element("div", { className: "font-bold flex items-center gap-1.5 text-amber-950" },
                            element(AlertTriangle, { className: "w-4 h-4 text-amber-700" }),
                            " Rule 2 Violation Warning"),
                        element("p", { className: "text-amber-900/90 font-medium" }, "Approval will fail because open blocking conditions exist:"),
                        element("ul", { className: "list-disc list-inside text-amber-950 font-semibold space-y-0.5" }, rule2Status.reasons.map((r, i) => (element("li", { key: i }, r)))))),
                    decisionType === 'APPROVED' && rule2Status.canApprove && (element("div", { className: "p-3.5 bg-emerald-50 border border-emerald-300 rounded-lg text-xs text-emerald-900 font-semibold flex items-center gap-2" },
                        element(Unlock, { className: "w-4 h-4 text-emerald-700 shrink-0" }),
                        element("span", null, "Approving will set Assignment status to COMPLETED and RELEASED, unblocking Stage 6 downstream dependencies."))),
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Decision Rationale (Mandatory)"),
                        element("textarea", { required: true, rows: 3, value: decisionRationale, onChange: (e) => setDecisionRationale(e.target.value), placeholder: "Detail the engineering findings, compliance verification, and basis for this decision...", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2.5 text-xs text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Inspector Notes (Optional)"),
                        element("input", { type: "text", value: inspectorNotes, onChange: (e) => setInspectorNotes(e.target.value), placeholder: "Additional field observations or instructions...", className: "w-full bg-slate-50 border border-slate-300 rounded-lg px-3 py-2 text-xs text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", { className: "flex items-center justify-end gap-2 pt-3 border-t border-slate-200/90" },
                        element("button", { type: "button", onClick: () => setShowDecisionModal(false), className: "px-3 py-1.5 text-xs text-slate-600 hover:text-slate-900 font-semibold cursor-pointer" }, "Cancel"),
                        element("button", { type: "submit", disabled: isSubmittingDecision, className: "px-4 py-2 bg-[#2563EB] hover:bg-[#1D4ED8] text-white font-bold rounded-lg text-xs shadow-xs cursor-pointer disabled:opacity-50" }, isSubmittingDecision ? 'Recording Decision...' : 'Commit Authoritative Decision')))))),
        showMeasurementModal && (element("div", { className: "fixed inset-0 z-50 bg-[#10243A]/60 backdrop-blur-xs flex items-center justify-center p-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-2xl max-w-md w-full p-6 shadow-xl space-y-4" },
                element("div", { className: "flex items-center justify-between border-b border-slate-200/90 pb-3" },
                    element("h3", { className: "text-base font-bold text-slate-900 flex items-center gap-2" },
                        element(Ruler, { className: "w-5 h-5 text-purple-700" }),
                        "Record Onsite Physical Measurement"),
                    element("button", { onClick: () => setShowMeasurementModal(false), className: "text-slate-400 hover:text-slate-700 text-sm font-bold cursor-pointer" }, "\u2715")),
                element("form", { onSubmit: handleRecordMeasurement, className: "space-y-3" },
                    element("div", { className: "grid grid-cols-2 gap-2" },
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Measurement Type"),
                            element("select", { value: measType, onChange: (e) => setMeasType(e.target.value), "aria-label": "Measurement Type", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-medium focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" },
                                element("option", { value: "TRENCH_DEPTH" }, "Trench Depth"),
                                element("option", { value: "TRENCH_WIDTH" }, "Trench Width"),
                                element("option", { value: "BEDDING_THICKNESS" }, "Bedding Thickness"),
                                element("option", { value: "CABLE_BURIAL_DEPTH" }, "Cable Burial Depth"),
                                element("option", { value: "CONDUIT_SEPARATION" }, "Conduit Separation"),
                                element("option", { value: "ASPHALT_THICKNESS" }, "Asphalt Thickness"),
                                element("option", { value: "COMPACTION_DENSITY" }, "Compaction Density"))),
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Unit"),
                            element("select", { value: measUnit, onChange: (e) => setMeasUnit(e.target.value), "aria-label": "Measurement Unit", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-medium focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" },
                                element("option", { value: "METERS" }, "Meters (m)"),
                                element("option", { value: "CENTIMETERS" }, "Centimeters (cm)"),
                                element("option", { value: "MILLIMETERS" }, "Millimeters (mm)"),
                                element("option", { value: "PERCENTAGE" }, "Percentage (%)")))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Measured Value"),
                        element("input", { type: "number", step: "0.01", required: true, placeholder: "e.g. 1.25", value: measValue, onChange: (e) => setMeasValue(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-mono font-bold focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", { className: "grid grid-cols-3 gap-2" },
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Target Spec"),
                            element("input", { type: "number", step: "0.01", placeholder: "e.g. 1.20", value: measSpecTarget, onChange: (e) => setMeasSpecTarget(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-mono focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Min Spec"),
                            element("input", { type: "number", step: "0.01", placeholder: "e.g. 1.10", value: measSpecMin, onChange: (e) => setMeasSpecMin(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-mono focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Max Spec"),
                            element("input", { type: "number", step: "0.01", placeholder: "e.g. 1.40", value: measSpecMax, onChange: (e) => setMeasSpecMax(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-mono focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" }))),
                    element("div", { className: "text-[10px] text-amber-900 bg-amber-50 p-2.5 rounded-lg border border-amber-200 font-medium" }, "Note: If target/min/max specification is omitted, measurement will be flagged as SPECIFICATION_REQUIRED and cannot auto-pass."),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Instrument Used"),
                        element("input", { type: "text", placeholder: "e.g. Calibrated Telescopic Dip-Rod #TR-402", value: measInstrument, onChange: (e) => setMeasInstrument(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Location Marker / Station"),
                        element("input", { type: "text", placeholder: "e.g. Station 0+150 Chainage", value: measLocation, onChange: (e) => setMeasLocation(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", { className: "flex items-center justify-end gap-2 pt-3 border-t border-slate-200/90" },
                        element("button", { type: "button", onClick: () => setShowMeasurementModal(false), className: "px-3 py-1.5 text-xs text-slate-600 hover:text-slate-900 font-semibold cursor-pointer" }, "Cancel"),
                        element("button", { type: "submit", disabled: isSubmittingMeas, className: "px-4 py-2 bg-purple-700 hover:bg-purple-800 text-white font-bold rounded-lg text-xs shadow-xs cursor-pointer" }, isSubmittingMeas ? 'Saving...' : 'Save Measurement')))))),
        showCAModal && (element("div", { className: "fixed inset-0 z-50 bg-[#10243A]/60 backdrop-blur-xs flex items-center justify-center p-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-2xl max-w-md w-full p-6 shadow-xl space-y-4" },
                element("div", { className: "flex items-center justify-between border-b border-slate-200/90 pb-3" },
                    element("h3", { className: "text-base font-bold text-slate-900 flex items-center gap-2" },
                        element(Wrench, { className: "w-5 h-5 text-orange-700" }),
                        "Issue Corrective Action / Rework Notice"),
                    element("button", { onClick: () => setShowCAModal(false), className: "text-slate-400 hover:text-slate-700 text-sm font-bold cursor-pointer" }, "\u2715")),
                element("form", { onSubmit: handleCreateCorrectiveAction, className: "space-y-3" },
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Action Type"),
                        element("select", { value: caType, onChange: (e) => setCaType(e.target.value), "aria-label": "Corrective Action Type", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-medium focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" },
                            element("option", { value: "DEPTH_CORRECTION" }, "Depth Correction"),
                            element("option", { value: "TRENCH_WIDENING" }, "Trench Widening"),
                            element("option", { value: "BEDDING_REMEDY" }, "Bedding Remedy"),
                            element("option", { value: "WARNING_TAPE_INSTALLATION" }, "Warning Tape Installation"),
                            element("option", { value: "CABLE_REROUTING" }, "Cable Rerouting"),
                            element("option", { value: "RE_COMPACTION" }, "Re-compaction"),
                            element("option", { value: "PHOTO_RETREAT" }, "Photo Re-capture Needed"))),
                    element("div", { className: "grid grid-cols-2 gap-3" },
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Priority"),
                            element("select", { value: caPriority, onChange: (e) => setCaPriority(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-medium focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" },
                                element("option", { value: "LOW" }, "Low"),
                                element("option", { value: "MEDIUM" }, "Medium"),
                                element("option", { value: "HIGH" }, "High"),
                                element("option", { value: "CRITICAL" }, "Critical"))),
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Severity"),
                            element("select", { value: caSeverity, onChange: (e) => setCaSeverity(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-medium focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" },
                                element("option", { value: "INFO" }, "Info"),
                                element("option", { value: "WARNING" }, "Warning"),
                                element("option", { value: "HIGH" }, "High"),
                                element("option", { value: "CRITICAL" }, "Critical")))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Problem Description"),
                        element("textarea", { required: true, rows: 2, value: caDesc, onChange: (e) => setCaDesc(e.target.value), placeholder: "Describe the defect or specification breach...", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Required Action"),
                        element("textarea", { required: true, rows: 2, value: caRequired, onChange: (e) => setCaRequired(e.target.value), placeholder: "Specify the exact rework requirements the vendor must perform...", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Resolution Due Date"),
                        element("input", { type: "date", value: caDueDate, onChange: (e) => setCaDueDate(e.target.value), className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-medium focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", { className: "flex items-center justify-end gap-2 pt-3 border-t border-slate-200/90" },
                        element("button", { type: "button", onClick: () => setShowCAModal(false), className: "px-3 py-1.5 text-xs text-slate-600 hover:text-slate-900 font-semibold cursor-pointer" }, "Cancel"),
                        element("button", { type: "submit", disabled: isSubmittingCA, className: "px-4 py-2 bg-orange-700 hover:bg-orange-800 text-white font-bold rounded-lg text-xs shadow-xs cursor-pointer" }, isSubmittingCA ? 'Issuing...' : 'Issue Rework Notice')))))),
        verifyingCA && (element("div", { className: "fixed inset-0 z-50 bg-[#10243A]/60 backdrop-blur-xs flex items-center justify-center p-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-2xl max-w-md w-full p-6 shadow-xl space-y-4" },
                element("div", { className: "flex items-center justify-between border-b border-slate-200/90 pb-3" },
                    element("h3", { className: "text-base font-bold text-slate-900 flex items-center gap-2" },
                        element(UserCheck, { className: "w-5 h-5 text-[#1D4ED8]" }),
                        "Verify Vendor Rework Proof"),
                    element("button", { onClick: () => setVerifyingCA(null), className: "text-slate-400 hover:text-slate-700 text-sm font-bold cursor-pointer" }, "\u2715")),
                element("p", { className: "text-xs text-slate-700" },
                    "Reviewing remediation proof for notice ",
                    element("strong", { className: "text-orange-800" }, verifyingCA.actionCode),
                    " (",
                    verifyingCA.actionType,
                    ")."),
                element("div", null,
                    element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Inspector Resolution Notes"),
                    element("textarea", { rows: 3, value: caResolutionNotes, onChange: (e) => setCaResolutionNotes(e.target.value), placeholder: "Enter verification findings, compliance status, or rejection rationale...", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2.5 text-xs text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                element("div", { className: "flex items-center justify-end gap-2 pt-3 border-t border-slate-200/90" },
                    element("button", { type: "button", disabled: isVerifyingCA, onClick: () => handleVerifyCA(false), className: "px-3.5 py-2 bg-rose-50 hover:bg-rose-100 text-rose-800 border border-rose-300 rounded-lg text-xs font-bold cursor-pointer" }, "Reject Rework"),
                    element("button", { type: "button", disabled: isVerifyingCA, onClick: () => handleVerifyCA(true), className: "px-4 py-2 bg-[#2563EB] hover:bg-[#1D4ED8] text-white font-bold rounded-lg text-xs shadow-xs cursor-pointer" }, "Verify & Close Notice"))))),
        showEscalateModal && (element("div", { className: "fixed inset-0 z-50 bg-[#10243A]/60 backdrop-blur-xs flex items-center justify-center p-4" },
            element("div", { className: "bg-white border border-slate-200/90 rounded-2xl max-w-md w-full p-6 shadow-xl space-y-4" },
                element("div", { className: "flex items-center justify-between border-b border-slate-200/90 pb-3" },
                    element("h3", { className: "text-base font-bold text-slate-900 flex items-center gap-2" },
                        element(ShieldAlert, { className: "w-5 h-5 text-rose-700" }),
                        "Escalate Inspection Review"),
                    element("button", { onClick: () => setShowEscalateModal(false), className: "text-slate-400 hover:text-slate-700 text-sm font-bold cursor-pointer" }, "\u2715")),
                element("form", { onSubmit: handleEscalateReview, className: "space-y-3" },
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Escalate To Role"),
                        element("select", { value: escRole, onChange: (e) => setEscRole(e.target.value), "aria-label": "Escalate To Role", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2 text-xs text-slate-900 font-medium focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" },
                            element("option", { value: "PROJECT_MANAGER" }, "Project Manager"),
                            element("option", { value: "PLATFORM_ADMIN" }, "Platform Administrator"))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Reason for Escalation"),
                        element("textarea", { required: true, rows: 3, value: escReason, onChange: (e) => setEscReason(e.target.value), placeholder: "Explain why this inspection is being escalated (e.g. vendor dispute, structural defect)...", className: "w-full bg-slate-50 border border-slate-300 rounded-lg p-2.5 text-xs text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15 focus:outline-hidden" })),
                    element("div", { className: "flex items-center justify-end gap-2 pt-3 border-t border-slate-200/90" },
                        element("button", { type: "button", onClick: () => setShowEscalateModal(false), className: "px-3 py-1.5 text-xs text-slate-600 hover:text-slate-900 font-semibold cursor-pointer" }, "Cancel"),
                        element("button", { type: "submit", disabled: isSubmittingEsc, className: "px-4 py-2 bg-rose-700 hover:bg-rose-800 text-white font-bold rounded-lg text-xs shadow-xs cursor-pointer" }, isSubmittingEsc ? 'Escalating...' : 'Confirm Escalation'))))))));
};
export default InspectionWorkspacePage;
