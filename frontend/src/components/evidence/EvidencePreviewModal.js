import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
import {EvidenceImage,downloadEvidence} from '../EvidenceImage';

import { X, Download, Calendar, MapPin, Camera, HardHat, CheckCircle2, XCircle, FileCheck2, Shield, Loader2, AlertTriangle, } from "../../icons";
import { EvidenceIntegrityIndicator } from './EvidenceIntegrityIndicator';
import { evidenceService } from '../../services/evidenceService';
import { aiVisionService } from '../../services/aiVisionService';

import { Cpu, Eye, EyeOff } from "../../icons";
export const EvidencePreviewModal = ({ evidence, onClose, onEvidenceUpdated, }) => {
    const { user } = authState();
    const [currentEvidence, setCurrentEvidence] = localSignal(evidence);
    const [reviewing, setReviewing] = localSignal(false);
    const [reviewStatus, setReviewStatus] = localSignal(evidence.reviewStatus === 'NOT_REVIEWED' ? 'APPROVED' : evidence.reviewStatus);
    const [reviewNotes, setReviewNotes] = localSignal(evidence.reviewNotes || '');
    const [reviewSubmitting, setReviewSubmitting] = localSignal(false);
    const [reviewError, setReviewError] = localSignal(null);
    // AI Vision states
    const [aiAnalysis, setAiAnalysis] = localSignal(null);
    const [analyzingAi, setAnalyzingAi] = localSignal(false);
    const [showAiOverlay, setShowAiOverlay] = localSignal(true);
    const [aiLoaded, setAiLoaded] = localSignal(false);
    observe(() => {
        let isMounted = true;
        aiVisionService
            .getEvidenceAnalysis(currentEvidence.id)
            .then((analyses) => {
            if (isMounted && analyses && analyses.length > 0) {
                setAiAnalysis(analyses[0]);
                setAiLoaded(true);
            }
        })
            .catch(() => {
            // Ignored
        });
        return () => {
            isMounted = false;
        };
    }, [currentEvidence.id]);
    const handleRunAiAnalysis = async () => {
        try {
            setAnalyzingAi(true);
            const res = await aiVisionService.analyzeEvidence(currentEvidence.id);
            setAiAnalysis(res);
            setAiLoaded(true);
        }
        catch (err) {
            alert(err?.response?.data?.message || 'Failed to execute AI computer vision analysis.');
        }
        finally {
            setAnalyzingAi(false);
        }
    };
    const canReview = user?.role === 'PLATFORM_ADMIN' ||
        user?.role === 'PROJECT_MANAGER' ||
        user?.role === 'FIELD_ENGINEER';
    let parsedMetadata = {};
    if (currentEvidence.metadataJson) {
        try {
            parsedMetadata = JSON.parse(currentEvidence.metadataJson);
        }
        catch (e) {
            // Ignored
        }
    }
    const handleReviewSubmit = async (e) => {
        e.preventDefault();
        if (!reviewNotes.trim()) {
            setReviewError('A review note is required to record the decision.');
            return;
        }
        try {
            setReviewSubmitting(true);
            setReviewError(null);
            const updated = await evidenceService.reviewEvidence(currentEvidence.id, reviewStatus, reviewNotes.trim());
            setCurrentEvidence(updated);
            setReviewing(false);
            if (onEvidenceUpdated)
                onEvidenceUpdated(updated);
        }
        catch (err) {
            setReviewError(err?.response?.data?.message || 'Failed to submit review.');
        }
        finally {
            setReviewSubmitting(false);
        }
    };
    return (element("div", { className: "fixed inset-0 z-50 flex items-center justify-center p-4 bg-slate-950/80 backdrop-blur-sm animate-fadeIn" },
        element("div", { className: "relative w-full max-w-5xl max-h-[92vh] bg-navy-900 border border-navy-700/80 rounded-2xl shadow-2xl flex flex-col overflow-hidden text-slate-100" },
            element("div", { className: "flex items-center justify-between px-6 py-4 border-b border-navy-800 bg-navy-950/50" },
                element("div", { className: "flex items-center gap-3" },
                    element("span", { className: "font-mono text-sm font-bold text-blue-400 bg-blue-950/60 px-2.5 py-1 rounded border border-blue-500/30" }, currentEvidence.evidenceCode),
                    element("div", null,
                        element("h3", { className: "text-base font-bold text-white flex items-center gap-2" },
                            currentEvidence.evidenceCategoryDisplayName,
                            element("span", { className: `text-xs px-2 py-0.5 rounded-full font-semibold border ${currentEvidence.reviewStatus === 'APPROVED'
                                    ? 'bg-emerald-950/60 text-emerald-300 border-emerald-500/30'
                                    : currentEvidence.reviewStatus === 'REJECTED'
                                        ? 'bg-red-950/60 text-red-300 border-red-500/30'
                                        : 'bg-amber-950/60 text-amber-300 border-amber-500/30'}` }, currentEvidence.reviewStatusDisplayName)),
                        element("p", { className: "text-xs text-slate-400" },
                            "Assignment: ",
                            currentEvidence.assignmentCode,
                            " \u2022 ",
                            currentEvidence.workTypeDisplayName))),
                element("div", { className: "flex items-center gap-2" },
                    element("button", { type:"button",onClick:()=>downloadEvidence(currentEvidence), className: "p-2 rounded-lg bg-navy-800 hover:bg-navy-700 text-slate-300 hover:text-white transition-colors", title: "Download original image" },
                        element(Download, { className: "w-4 h-4" })),
                    element("button", { onClick: onClose, className: "p-2 rounded-lg bg-navy-800 hover:bg-navy-700 text-slate-400 hover:text-white transition-colors" },
                        element(X, { className: "w-5 h-5" })))),
            element("div", { className: "flex-1 overflow-y-auto grid grid-cols-1 lg:grid-cols-3" },
                element("div", { className: "lg:col-span-2 p-6 flex flex-col items-center justify-center bg-black/40 min-h-[350px]" },
                    element("div", { className: "relative inline-block max-h-[60vh] max-w-full" },
                        element(EvidenceImage, {id:currentEvidence.id,original:true, alt: currentEvidence.originalFileName, className: "max-h-[60vh] max-w-full object-contain rounded-lg border border-navy-800 shadow-lg block" }),
                        showAiOverlay && aiAnalysis && aiAnalysis.detections && aiAnalysis.detections.length > 0 && (element("div", { className: "absolute inset-0 pointer-events-none" }, aiAnalysis.detections.map((det, idx) => {
                            if (!det.boundingBox)
                                return null;
                            const top = `${det.boundingBox.ymin * 100}%`;
                            const left = `${det.boundingBox.xmin * 100}%`;
                            const width = `${(det.boundingBox.xmax - det.boundingBox.xmin) * 100}%`;
                            const height = `${(det.boundingBox.ymax - det.boundingBox.ymin) * 100}%`;
                            return (element("div", { key: det.id || idx, style: { top, left, width, height }, className: "absolute border-2 border-amber-400 bg-amber-400/20 rounded shadow-sm flex flex-col justify-between" },
                                element("span", { className: "self-start bg-amber-500 text-navy-950 font-bold font-mono text-[10px] px-1 py-0.5 rounded-br shadow" },
                                    det.classLabel,
                                    " (",
                                    (det.confidence * 100).toFixed(0),
                                    "%)")));
                        })))),
                    element("div", { className: "mt-4 flex flex-wrap items-center justify-center gap-3" },
                        aiLoaded && aiAnalysis && aiAnalysis.detections.length > 0 && (element("button", { type: "button", onClick: () => setShowAiOverlay(!showAiOverlay), className: `px-3 py-1.5 rounded-lg text-xs font-medium border flex items-center gap-1.5 transition-colors ${showAiOverlay
                                ? 'bg-amber-950/70 border-amber-500/50 text-amber-300'
                                : 'bg-navy-800 border-navy-700 text-slate-400'}` },
                            showAiOverlay ? element(Eye, { className: "w-3.5 h-3.5" }) : element(EyeOff, { className: "w-3.5 h-3.5" }),
                            showAiOverlay ? 'Hide AI Overlays' : 'Show AI Overlays')),
                        currentEvidence.description && (element("p", { className: "text-xs text-slate-300 italic text-center max-w-md" },
                            "\"",
                            currentEvidence.description,
                            "\"")))),
                element("div", { className: "p-6 bg-navy-900/60 border-t lg:border-t-0 lg:border-l border-navy-800 flex flex-col justify-between space-y-6 overflow-y-auto" },
                    element("div", { className: "space-y-5" },
                        element("div", null,
                            element("h4", { className: "text-xs font-bold text-blue-300 uppercase tracking-wider mb-2.5 flex items-center gap-1.5" },
                                element(Camera, { className: "w-3.5 h-3.5" }),
                                " Technical Properties"),
                            element("div", { className: "grid grid-cols-2 gap-2 text-xs" },
                                element("div", { className: "p-2 rounded bg-navy-800/60 border border-navy-700/60" },
                                    element("span", { className: "text-[10px] text-slate-400 block" }, "Resolution"),
                                    element("span", { className: "font-semibold text-slate-200" }, currentEvidence.imageWidth && currentEvidence.imageHeight
                                        ? `${currentEvidence.imageWidth} × ${currentEvidence.imageHeight} px`
                                        : 'Standard')),
                                element("div", { className: "p-2 rounded bg-navy-800/60 border border-navy-700/60" },
                                    element("span", { className: "text-[10px] text-slate-400 block" }, "File Size"),
                                    element("span", { className: "font-semibold text-slate-200" }, currentEvidence.fileSizeFormatted)),
                                element("div", { className: "p-2 rounded bg-navy-800/60 border border-navy-700/60" },
                                    element("span", { className: "text-[10px] text-slate-400 block" }, "Format"),
                                    element("span", { className: "font-semibold text-slate-200" }, currentEvidence.mimeType)),
                                element("div", { className: "p-2 rounded bg-navy-800/60 border border-navy-700/60" },
                                    element("span", { className: "text-[10px] text-slate-400 block" }, "Camera"),
                                    element("span", { className: "font-semibold text-slate-200 truncate block" }, parsedMetadata.cameraModel || parsedMetadata.cameraMake || 'Field Mobile')))),
                        element("div", null,
                            element("h4", { className: "text-xs font-bold text-blue-300 uppercase tracking-wider mb-2.5 flex items-center gap-1.5" },
                                element(MapPin, { className: "w-3.5 h-3.5" }),
                                " Temporal & Spatial Data"),
                            element("div", { className: "space-y-2 text-xs" },
                                element("div", { className: "flex items-center gap-2 text-slate-300" },
                                    element(Calendar, { className: "w-3.5 h-3.5 text-slate-400" }),
                                    element("span", null,
                                        "Uploaded: ",
                                        new Date(currentEvidence.uploadedAt).toLocaleString())),
                                currentEvidence.captureTimestamp && (element("div", { className: "flex items-center gap-2 text-slate-300" },
                                    element(Camera, { className: "w-3.5 h-3.5 text-slate-400" }),
                                    element("span", null,
                                        "Captured: ",
                                        new Date(currentEvidence.captureTimestamp).toLocaleString()))),
                                currentEvidence.latitude && currentEvidence.longitude && (element("div", { className: "flex items-center gap-2 text-slate-300 font-mono text-[11px]" },
                                    element(MapPin, { className: "w-3.5 h-3.5 text-slate-400" }),
                                    element("span", null,
                                        "GPS: ",
                                        currentEvidence.latitude.toFixed(6),
                                        ", ",
                                        currentEvidence.longitude.toFixed(6)))),
                                element("div", { className: "flex items-center gap-2 text-slate-300" },
                                    element(HardHat, { className: "w-3.5 h-3.5 text-slate-400" }),
                                    element("span", null,
                                        "Vendor: ",
                                        currentEvidence.vendorName,
                                        " (",
                                        currentEvidence.vendorCode,
                                        ")")))),
                        element("div", null,
                            element("h4", { className: "text-xs font-bold text-blue-300 uppercase tracking-wider mb-2 flex items-center gap-1.5" },
                                element(Shield, { className: "w-3.5 h-3.5" }),
                                " Data Integrity Audit"),
                            element(EvidenceIntegrityIndicator, { evidenceId: currentEvidence.id, checksum: currentEvidence.checksumSha256 })),
                        element("div", { className: "p-3.5 rounded-xl bg-navy-950/70 border border-blue-500/30 text-xs space-y-2.5" },
                            element("div", { className: "flex items-center justify-between" },
                                element("h4", { className: "text-xs font-bold text-blue-300 uppercase tracking-wider flex items-center gap-1.5" },
                                    element(Cpu, { className: "w-3.5 h-3.5 text-blue-400" }),
                                    " AI Computer Vision"),
                                aiAnalysis && (element("span", { className: "font-mono text-[10px] text-blue-400 font-semibold bg-blue-950/80 px-2 py-0.5 rounded border border-blue-500/30" },
                                    aiAnalysis.modelId,
                                    " v",
                                    aiAnalysis.modelVersion))),
                            aiAnalysis ? (element("div", { className: "space-y-2" },
                                aiAnalysis.imageQuality && (element("div", { className: "flex items-center justify-between text-[11px] p-2 rounded bg-navy-900/80 border border-navy-800" },
                                    element("span", { className: "text-slate-400" }, "Quality Assessment:"),
                                    element("span", { className: `font-semibold px-2 py-0.5 rounded text-[10px] border ${aiAnalysis.imageQuality.qualityStatus === 'ACCEPTABLE'
                                            ? 'bg-emerald-950/60 text-emerald-300 border-emerald-500/30'
                                            : 'bg-amber-950/60 text-amber-300 border-amber-500/30'}` },
                                        aiAnalysis.imageQuality.qualityStatus,
                                        " (Blur: ",
                                        aiAnalysis.imageQuality.blurScore.toFixed(0),
                                        ")"))),
                                element("div", null,
                                    element("span", { className: "text-[10px] text-slate-400 block mb-1" },
                                        "Detections (",
                                        aiAnalysis.totalDetections,
                                        "):"),
                                    aiAnalysis.detections && aiAnalysis.detections.length > 0 ? (element("div", { className: "space-y-1 max-h-28 overflow-y-auto" }, aiAnalysis.detections.map((det, idx) => (element("div", { key: det.id || idx, className: "flex items-center justify-between p-1.5 rounded bg-navy-900 border border-navy-800 text-[11px]" },
                                        element("span", { className: "font-medium text-slate-200" }, det.classLabel),
                                        element("span", { className: "font-mono text-blue-300" },
                                            (det.confidence * 100).toFixed(0),
                                            "% conf")))))) : (element("p", { className: "text-[11px] text-slate-400 italic" }, "No defects or target anomalies detected."))),
                                aiAnalysis.unsupportedCategories && aiAnalysis.unsupportedCategories.length > 0 && (element("div", { className: "p-2 rounded bg-amber-950/40 border border-amber-600/30 text-[10px] text-amber-300 flex items-start gap-1.5" },
                                    element(AlertTriangle, { className: "w-3.5 h-3.5 shrink-0 mt-0.5 text-amber-400" }),
                                    element("span", null, "Notice: Physical depths and internal compaction require physical measurement verification (Stage 11)."))))) : (element("div", { className: "text-center py-2 space-y-2" },
                                element("p", { className: "text-[11px] text-slate-400" }, "No automated vision inference executed yet."),
                                element("button", { type: "button", onClick: handleRunAiAnalysis, disabled: analyzingAi, className: "w-full py-1.5 px-2 rounded-lg text-xs font-semibold bg-blue-600 hover:bg-blue-500 text-navy-950 transition-colors flex items-center justify-center gap-1.5" }, analyzingAi ? (element(Fragment, null,
                                    element(Loader2, { className: "w-3.5 h-3.5 animate-spin" }),
                                    " Analyzing Evidence...")) : (element(Fragment, null,
                                    element(Cpu, { className: "w-3.5 h-3.5" }),
                                    " Run AI Vision Analysis")))))),
                        element("div", { className: "p-3 rounded-xl bg-navy-950/60 border border-navy-800 text-xs space-y-1.5" },
                            element("span", { className: "text-[10px] text-slate-400 uppercase font-bold tracking-wider block" }, "Field Certification Status"),
                            element("p", { className: "font-medium text-slate-200" }, currentEvidence.reviewStatus === 'APPROVED' ? (element("span", { className: "text-emerald-400 flex items-center gap-1.5" },
                                element(CheckCircle2, { className: "w-3.5 h-3.5" }),
                                " Approved by ",
                                currentEvidence.reviewedByName || 'Field Engineer')) : currentEvidence.reviewStatus === 'REJECTED' ? (element("span", { className: "text-red-400 flex items-center gap-1.5" },
                                element(XCircle, { className: "w-3.5 h-3.5" }),
                                " Rejected by ",
                                currentEvidence.reviewedByName || 'Field Engineer')) : (element("span", { className: "text-amber-400 flex items-center gap-1.5" },
                                element(FileCheck2, { className: "w-3.5 h-3.5" }),
                                " Awaiting Field Engineer Review"))),
                            currentEvidence.reviewNotes && (element("p", { className: "text-[11px] text-slate-400 italic" },
                                "\"",
                                currentEvidence.reviewNotes,
                                "\"")))),
                    canReview && (element("div", { className: "pt-4 border-t border-navy-800" }, !reviewing ? (element("button", { onClick: () => setReviewing(true), className: "w-full py-2 px-3 rounded-lg text-xs font-semibold bg-blue-600 hover:bg-blue-500 text-navy-950 transition-colors flex items-center justify-center gap-2" },
                        element(FileCheck2, { className: "w-4 h-4" }),
                        " Certify or Review Evidence")) : (element("form", { onSubmit: handleReviewSubmit, className: "space-y-3" },
                        element("div", { className: "flex gap-2" },
                            element("button", { type: "button", onClick: () => setReviewStatus('APPROVED'), className: `flex-1 py-1.5 rounded-lg text-xs font-semibold border flex items-center justify-center gap-1.5 ${reviewStatus === 'APPROVED'
                                    ? 'bg-emerald-950 text-emerald-300 border-emerald-500'
                                    : 'bg-navy-800 text-slate-400 border-navy-700'}` },
                                element(CheckCircle2, { className: "w-3.5 h-3.5" }),
                                " Approve"),
                            element("button", { type: "button", onClick: () => setReviewStatus('REJECTED'), className: `flex-1 py-1.5 rounded-lg text-xs font-semibold border flex items-center justify-center gap-1.5 ${reviewStatus === 'REJECTED'
                                    ? 'bg-red-950 text-red-300 border-red-500'
                                    : 'bg-navy-800 text-slate-400 border-navy-700'}` },
                                element(XCircle, { className: "w-3.5 h-3.5" }),
                                " Reject")),
                        element("textarea", { value: reviewNotes, onChange: (e) => setReviewNotes(e.target.value), placeholder: "Enter certification findings or rejection rationale...", rows: 2, className: "w-full px-3 py-2 rounded-lg bg-navy-950 border border-navy-700 text-xs text-white placeholder-slate-500 focus:outline-none focus:border-blue-500" }),
                        reviewError && (element("p", { className: "text-[11px] text-red-400 flex items-center gap-1" },
                            element(AlertTriangle, { className: "w-3 h-3" }),
                            " ",
                            reviewError)),
                        element("div", { className: "flex gap-2" },
                            element("button", { type: "button", onClick: () => setReviewing(false), className: "flex-1 py-1.5 rounded-lg text-xs font-medium bg-navy-800 text-slate-300 hover:bg-navy-700" }, "Cancel"),
                            element("button", { type: "submit", disabled: reviewSubmitting, className: "flex-1 py-1.5 rounded-lg text-xs font-semibold bg-blue-600 hover:bg-blue-500 text-navy-950 flex items-center justify-center gap-1.5" }, reviewSubmitting ? element(Loader2, { className: "w-3.5 h-3.5 animate-spin" }) : 'Save Decision')))))))))));
};
