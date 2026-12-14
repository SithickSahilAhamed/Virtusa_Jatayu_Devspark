import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";

import { X, Shield, CheckCircle2, AlertTriangle, QrCode, FileText, Award, UserCheck, Ban, RotateCcw, Phone, Mail, User, Clock, MapPin, Building2, AlertCircle } from "../../icons";
import { workertrustService } from '../../services/workertrustService';

export const WorkerDetailModal = ({ worker, onClose, onRefresh }) => {
    const { user } = authState();
    const [activeTab, setActiveTab] = localSignal('profile');
    const [loadingAction, setLoadingAction] = localSignal(false);
    const [errorMsg, setErrorMsg] = localSignal(null);
    const [successMsg, setSuccessMsg] = localSignal(null);
    // Approval modal state
    const [showApprovalModal, setShowApprovalModal] = localSignal(false);
    const [approvalDecision, setApprovalDecision] = localSignal('APPROVED');
    const [approvalReason, setApprovalReason] = localSignal('');
    // Suspension modal state
    const [showSuspendModal, setShowSuspendModal] = localSignal(false);
    const [suspendReason, setSuspendReason] = localSignal('');
    // Reactivate modal state
    const [showReactivateModal, setShowReactivateModal] = localSignal(false);
    const [reactivateNotes, setReactivateNotes] = localSignal('');
    const isProjectManagerOrAdmin = user?.role === 'PLATFORM_ADMIN' || user?.role === 'PROJECT_MANAGER';
    const isFinance = user?.role === 'FINANCE_OFFICER';
    const handleApprovalSubmit = async (e) => {
        e.preventDefault();
        if (!approvalReason.trim()) {
            setErrorMsg('A documented reason is mandatory for approval decisions.');
            return;
        }
        setLoadingAction(true);
        setErrorMsg(null);
        try {
            await workertrustService.approveWorker(worker.id, {
                decision: approvalDecision,
                reason: approvalReason,
            });
            setSuccessMsg(`Decision '${approvalDecision}' recorded successfully.`);
            setShowApprovalModal(false);
            onRefresh();
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to record approval decision.');
        }
        finally {
            setLoadingAction(false);
        }
    };
    const handleSuspendSubmit = async (e) => {
        e.preventDefault();
        if (!suspendReason.trim()) {
            setErrorMsg('A documented suspension justification is mandatory.');
            return;
        }
        setLoadingAction(true);
        setErrorMsg(null);
        try {
            await workertrustService.suspendWorker(worker.id, { reason: suspendReason });
            setSuccessMsg('Worker access has been suspended.');
            setShowSuspendModal(false);
            onRefresh();
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to suspend worker.');
        }
        finally {
            setLoadingAction(false);
        }
    };
    const handleReactivateSubmit = async (e) => {
        e.preventDefault();
        if (!reactivateNotes.trim()) {
            setErrorMsg('A documented reactivation justification is mandatory.');
            return;
        }
        setLoadingAction(true);
        setErrorMsg(null);
        try {
            await workertrustService.reactivateWorker(worker.id, { resolutionNotes: reactivateNotes });
            setSuccessMsg('Worker has been reactivated and restored to active pool.');
            setShowReactivateModal(false);
            onRefresh();
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to reactivate worker.');
        }
        finally {
            setLoadingAction(false);
        }
    };
    const getStatusBadge = (status) => {
        switch (status) {
            case 'APPROVED':
                return element("span", { className: "px-2.5 py-1 text-xs font-semibold rounded-full bg-emerald-50 text-emerald-700 border border-emerald-200" }, "APPROVED");
            case 'ACTIVE_ON_SITE':
                return element("span", { className: "px-2.5 py-1 text-xs font-semibold rounded-full bg-blue-50 text-blue-700 border border-blue-200 animate-pulse" }, "ON SITE");
            case 'ASSIGNED':
                return element("span", { className: "px-2.5 py-1 text-xs font-semibold rounded-full bg-cyan-50 text-cyan-700 border border-cyan-200" }, "ASSIGNED");
            case 'PENDING_REVIEW':
                return element("span", { className: "px-2.5 py-1 text-xs font-semibold rounded-full bg-amber-50 text-amber-700 border border-amber-200" }, "PENDING REVIEW");
            case 'REQUIRES_CORRECTION':
                return element("span", { className: "px-2.5 py-1 text-xs font-semibold rounded-full bg-orange-50 text-orange-700 border border-orange-200" }, "CORRECTION REQUIRED");
            case 'SUSPENDED':
                return element("span", { className: "px-2.5 py-1 text-xs font-semibold rounded-full bg-red-50 text-red-700 border border-red-200" }, "SUSPENDED");
            case 'REJECTED':
                return element("span", { className: "px-2.5 py-1 text-xs font-semibold rounded-full bg-slate-100 text-slate-700 border border-slate-300" }, "REJECTED");
            default:
                return element("span", { className: "px-2.5 py-1 text-xs font-semibold rounded-full bg-slate-50 text-slate-600" }, status);
        }
    };
    return (element("div", { className: "fixed inset-0 z-50 overflow-y-auto bg-slate-900/60 backdrop-blur-sm flex items-center justify-center p-3 sm:p-4" },
        element("div", { className: "relative bg-white rounded-2xl shadow-2xl max-w-4xl w-full max-h-[92vh] flex flex-col overflow-hidden border border-slate-200" },
            element("div", { className: "px-6 py-4 bg-gradient-to-r from-slate-900 to-indigo-950 text-white flex items-center justify-between" },
                element("div", { className: "flex items-center gap-3" },
                    element("div", { className: "w-11 h-11 rounded-xl bg-indigo-600/40 border border-indigo-400/30 flex items-center justify-center text-indigo-300 font-bold text-lg" }, worker.fullName.charAt(0)),
                    element("div", null,
                        element("div", { className: "flex items-center gap-2" },
                            element("h2", { className: "text-lg font-bold text-white" }, worker.fullName),
                            getStatusBadge(worker.currentStatus)),
                        element("p", { className: "text-xs text-indigo-200/80 font-mono flex items-center gap-2 mt-0.5" },
                            element("span", null, worker.workerCode),
                            element("span", null, "\u2022"),
                            element("span", null, worker.jobRole.replace('_', ' ')),
                            element("span", null, "\u2022"),
                            element("span", null, worker.vendorName)))),
                element("button", { onClick: onClose, className: "p-2 rounded-lg text-slate-400 hover:text-white hover:bg-white/10 transition-colors" },
                    element(X, { className: "w-5 h-5" }))),
            errorMsg && (element("div", { className: "mx-6 mt-4 p-3 rounded-lg bg-red-50 border border-red-200 flex items-center gap-2 text-sm text-red-800" },
                element(AlertCircle, { className: "w-4 h-4 flex-shrink-0" }),
                element("span", null, errorMsg))),
            successMsg && (element("div", { className: "mx-6 mt-4 p-3 rounded-lg bg-emerald-50 border border-emerald-200 flex items-center gap-2 text-sm text-emerald-800" },
                element(CheckCircle2, { className: "w-4 h-4 flex-shrink-0" }),
                element("span", null, successMsg))),
            element("div", { className: "flex border-b border-slate-200 px-6 bg-slate-50/50 overflow-x-auto" },
                element("button", { onClick: () => setActiveTab('profile'), className: `py-3 px-4 font-medium text-sm border-b-2 flex items-center gap-2 whitespace-nowrap transition-colors ${activeTab === 'profile'
                        ? 'border-indigo-600 text-indigo-600'
                        : 'border-transparent text-slate-500 hover:text-slate-800'}` },
                    element(User, { className: "w-4 h-4" }),
                    "Profile & Identity"),
                !isFinance && (element("button", { onClick: () => setActiveTab('documents'), className: `py-3 px-4 font-medium text-sm border-b-2 flex items-center gap-2 whitespace-nowrap transition-colors ${activeTab === 'documents'
                        ? 'border-indigo-600 text-indigo-600'
                        : 'border-transparent text-slate-500 hover:text-slate-800'}` },
                    element(FileText, { className: "w-4 h-4" }),
                    "Documents (",
                    worker.documents?.length || 0,
                    ")")),
                element("button", { onClick: () => setActiveTab('certifications'), className: `py-3 px-4 font-medium text-sm border-b-2 flex items-center gap-2 whitespace-nowrap transition-colors ${activeTab === 'certifications'
                        ? 'border-indigo-600 text-indigo-600'
                        : 'border-transparent text-slate-500 hover:text-slate-800'}` },
                    element(Award, { className: "w-4 h-4" }),
                    "Certifications (",
                    worker.certifications?.length || 0,
                    ")"),
                !isFinance && (element("button", { onClick: () => setActiveTab('badge'), className: `py-3 px-4 font-medium text-sm border-b-2 flex items-center gap-2 whitespace-nowrap transition-colors ${activeTab === 'badge'
                        ? 'border-indigo-600 text-indigo-600'
                        : 'border-transparent text-slate-500 hover:text-slate-800'}` },
                    element(QrCode, { className: "w-4 h-4" }),
                    "QR Digital Badge")),
                element("button", { onClick: () => setActiveTab('history'), className: `py-3 px-4 font-medium text-sm border-b-2 flex items-center gap-2 whitespace-nowrap transition-colors ${activeTab === 'history'
                        ? 'border-indigo-600 text-indigo-600'
                        : 'border-transparent text-slate-500 hover:text-slate-800'}` },
                    element(Clock, { className: "w-4 h-4" }),
                    "Site Access & Incidents")),
            element("div", { className: "flex-1 overflow-y-auto p-6 space-y-6" },
                activeTab === 'profile' && (element("div", { className: "space-y-6" },
                    element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-4" },
                        element("div", { className: "p-4 rounded-xl border border-slate-200 bg-slate-50/50" },
                            element("span", { className: "text-xs font-semibold text-slate-500 uppercase tracking-wider" }, "Mobile Contact"),
                            element("p", { className: "text-sm font-medium text-slate-900 mt-1 flex items-center gap-2" },
                                element(Phone, { className: "w-4 h-4 text-slate-400" }),
                                worker.mobileNumber)),
                        element("div", { className: "p-4 rounded-xl border border-slate-200 bg-slate-50/50" },
                            element("span", { className: "text-xs font-semibold text-slate-500 uppercase tracking-wider" }, "Email"),
                            element("p", { className: "text-sm font-medium text-slate-900 mt-1 flex items-center gap-2" },
                                element(Mail, { className: "w-4 h-4 text-slate-400" }),
                                worker.email || 'Not provided')),
                        element("div", { className: "p-4 rounded-xl border border-slate-200 bg-slate-50/50" },
                            element("span", { className: "text-xs font-semibold text-slate-500 uppercase tracking-wider" }, "Contractor / Vendor"),
                            element("p", { className: "text-sm font-medium text-slate-900 mt-1 flex items-center gap-2" },
                                element(Building2, { className: "w-4 h-4 text-slate-400" }),
                                worker.vendorName,
                                " ",
                                worker.vendorCode && `(${worker.vendorCode})`)),
                        element("div", { className: "p-4 rounded-xl border border-slate-200 bg-slate-50/50" },
                            element("span", { className: "text-xs font-semibold text-slate-500 uppercase tracking-wider" }, "Active Work Zone"),
                            element("p", { className: "text-sm font-medium text-slate-900 mt-1 flex items-center gap-2" },
                                element(MapPin, { className: "w-4 h-4 text-slate-400" }),
                                worker.activeWorkZoneName ? `${worker.activeWorkZoneName} (${worker.activeProjectName})` : 'No active project allocation'))),
                    element("div", { className: "p-4 rounded-xl border border-slate-200 bg-white" },
                        element("span", { className: "text-xs font-semibold text-slate-500 uppercase tracking-wider" }, "Skills & Construction Experience"),
                        element("p", { className: "text-sm text-slate-700 mt-2 leading-relaxed" }, worker.skillsExperience || 'General infrastructure site construction and trenching operations.')),
                    element("div", { className: "p-4 rounded-xl border border-slate-200 bg-amber-50/40" },
                        element("span", { className: "text-xs font-semibold text-amber-800 uppercase tracking-wider flex items-center gap-1.5" },
                            element(AlertTriangle, { className: "w-3.5 h-3.5 text-amber-600" }),
                            "Designated Emergency Contact"),
                        element("div", { className: "mt-2 text-sm text-slate-800 flex flex-wrap gap-4" },
                            element("span", null,
                                element("strong", null, "Name:"),
                                " ",
                                worker.emergencyContactName || 'On-site Supervisor'),
                            element("span", null,
                                element("strong", null, "Phone:"),
                                " ",
                                worker.emergencyContactPhone || worker.mobileNumber))),
                    !isFinance && (element("div", { className: "p-4 rounded-xl border border-slate-200 bg-slate-50" },
                        element("span", { className: "text-xs font-semibold text-slate-600 uppercase tracking-wider flex items-center gap-2" },
                            element(Shield, { className: "w-4 h-4 text-indigo-600" }),
                            "Identity Verification Status (Privacy Compliant)"),
                        element("div", { className: "mt-3 space-y-2" }, worker.verifications?.length > 0 ? (worker.verifications.map((v) => (element("div", { key: v.id, className: "p-3 bg-white rounded-lg border border-slate-200 flex items-center justify-between text-sm" },
                            element("div", null,
                                element("span", { className: "font-medium text-slate-800" }, v.verificationMethod.replace(/_/g, ' ')),
                                element("span", { className: "text-xs text-slate-500 font-mono ml-2" },
                                    "Ref: ",
                                    v.verificationReference || 'Masked'),
                                v.reviewNotes && element("p", { className: "text-xs text-slate-600 mt-1" }, v.reviewNotes)),
                            element("span", { className: `px-2 py-0.5 text-xs font-semibold rounded ${v.verificationStatus === 'VERIFIED' ? 'bg-emerald-100 text-emerald-800' :
                                    v.verificationStatus === 'PENDING' ? 'bg-amber-100 text-amber-800' :
                                        v.verificationStatus === 'REQUIRES_CORRECTION' ? 'bg-orange-100 text-orange-800' :
                                            'bg-slate-100 text-slate-700'}` }, v.verificationStatus))))) : (element("p", { className: "text-xs text-slate-500 italic" }, "No formal identity verification records submitted yet."))))))),
                activeTab === 'documents' && !isFinance && (element("div", { className: "space-y-4" },
                    element("div", { className: "flex items-center justify-between" },
                        element("h3", { className: "text-sm font-semibold text-slate-800" }, "Submitted Verification Documents"),
                        element("span", { className: "text-xs text-slate-500" }, "Stored in encrypted infrastructure vault")),
                    element("div", { className: "space-y-3" }, worker.documents?.length > 0 ? (worker.documents.map((doc) => (element("div", { key: doc.id, className: "p-4 bg-white rounded-xl border border-slate-200 flex items-center justify-between hover:shadow-sm transition-shadow" },
                        element("div", { className: "flex items-center gap-3" },
                            element("div", { className: "w-10 h-10 rounded-lg bg-indigo-50 border border-indigo-100 flex items-center justify-center text-indigo-600" },
                                element(FileText, { className: "w-5 h-5" })),
                            element("div", null,
                                element("p", { className: "text-sm font-medium text-slate-900" }, doc.originalFilename),
                                element("p", { className: "text-xs text-slate-500" },
                                    doc.documentType.replace(/_/g, ' '),
                                    " \u2022 ",
                                    (doc.fileSize / 1024).toFixed(1),
                                    " KB \u2022 ",
                                    new Date(doc.uploadedAt).toLocaleDateString()),
                                doc.reviewNotes && (element("p", { className: "text-xs text-slate-600 mt-1 italic" },
                                    "Notes: ",
                                    doc.reviewNotes)))),
                        element("span", { className: `px-2.5 py-1 text-xs font-semibold rounded-full ${doc.documentStatus === 'VERIFIED' ? 'bg-emerald-50 text-emerald-700 border border-emerald-200' :
                                doc.documentStatus === 'PENDING' ? 'bg-amber-50 text-amber-700 border border-amber-200' :
                                    doc.documentStatus === 'REQUIRES_CORRECTION' ? 'bg-orange-50 text-orange-700 border border-orange-200' :
                                        'bg-red-50 text-red-700 border border-red-200'}` }, doc.documentStatus))))) : (element("div", { className: "text-center py-8 text-slate-400 bg-slate-50 rounded-xl border border-dashed border-slate-200" },
                        element(FileText, { className: "w-8 h-8 mx-auto mb-2 opacity-60" }),
                        element("p", { className: "text-sm" }, "No documents uploaded for this worker yet.")))))),
                activeTab === 'certifications' && (element("div", { className: "space-y-4" },
                    element("div", { className: "flex items-center justify-between" },
                        element("h3", { className: "text-sm font-semibold text-slate-800" }, "Worker Safety & Skill Certifications"),
                        element("span", { className: "text-xs text-slate-500" }, "Validated against regulatory standards")),
                    element("div", { className: "grid grid-cols-1 md:grid-cols-2 gap-4" }, worker.certifications?.length > 0 ? (worker.certifications.map((cert) => (element("div", { key: cert.id, className: "p-4 bg-white rounded-xl border border-slate-200 shadow-sm relative overflow-hidden" },
                        cert.isExpired && (element("div", { className: "absolute top-0 right-0 bg-red-600 text-white text-[10px] font-bold px-2 py-0.5 rounded-bl" }, "EXPIRED")),
                        element("div", { className: "flex items-start gap-3" },
                            element("div", { className: "p-2.5 rounded-lg bg-amber-50 text-amber-700 border border-amber-200 mt-0.5" },
                                element(Award, { className: "w-5 h-5" })),
                            element("div", { className: "flex-1 min-w-0" },
                                element("h4", { className: "text-sm font-bold text-slate-900 truncate" }, cert.certificationType.replace(/_/g, ' ')),
                                element("p", { className: "text-xs text-slate-500 mt-0.5" }, cert.issuingAuthority),
                                cert.certificateNumber && (element("p", { className: "text-xs font-mono text-slate-600 mt-1" },
                                    "No: ",
                                    cert.certificateNumber)),
                                element("div", { className: "mt-3 pt-2 border-t border-slate-100 flex items-center justify-between text-xs" },
                                    element("span", { className: "text-slate-500" },
                                        "Expires: ",
                                        cert.expiryDate ? new Date(cert.expiryDate).toLocaleDateString() : 'Permanent'),
                                    element("span", { className: `px-2 py-0.5 font-semibold rounded ${cert.verificationStatus === 'VERIFIED' ? 'bg-emerald-100 text-emerald-800' :
                                            cert.verificationStatus === 'PENDING' ? 'bg-amber-100 text-amber-800' :
                                                'bg-red-100 text-red-800'}` }, cert.verificationStatus)))))))) : (element("div", { className: "col-span-2 text-center py-8 text-slate-400 bg-slate-50 rounded-xl border border-dashed border-slate-200" },
                        element(Award, { className: "w-8 h-8 mx-auto mb-2 opacity-60" }),
                        element("p", { className: "text-sm" }, "No certifications registered.")))))),
                activeTab === 'badge' && !isFinance && (element("div", { className: "flex flex-col items-center justify-center py-4" }, worker.qrBadge && worker.qrBadge.isValid ? (element("div", { className: "w-full max-w-sm bg-gradient-to-b from-slate-900 to-indigo-950 text-white p-6 rounded-2xl shadow-xl border border-indigo-400/30 text-center relative overflow-hidden" },
                    element("div", { className: "absolute top-3 left-4 text-[10px] font-mono tracking-widest text-indigo-300 uppercase" }, "INFRAPULSE WORKERTRUST ID"),
                    element("div", { className: "mt-6 flex flex-col items-center" },
                        element("div", { className: "w-16 h-16 rounded-full bg-indigo-600/30 border-2 border-indigo-400/50 flex items-center justify-center text-xl font-bold text-white shadow-inner mb-3" }, worker.fullName.charAt(0)),
                        element("h3", { className: "text-lg font-bold text-white" }, worker.fullName),
                        element("p", { className: "text-xs text-indigo-200 font-mono mt-0.5" }, worker.workerCode),
                        element("span", { className: "mt-2 px-2.5 py-0.5 bg-indigo-500/20 text-indigo-200 border border-indigo-400/30 text-[11px] font-semibold rounded-full" }, worker.jobRole.replace(/_/g, ' '))),
                    element("div", { className: "mt-5 p-4 bg-white rounded-xl shadow-md inline-block" },
                        element("div", { className: "w-36 h-36 bg-slate-100 border border-slate-200 rounded-lg flex flex-col items-center justify-center text-slate-800 p-2" },
                            element(QrCode, { className: "w-24 h-24 text-slate-900" }),
                            element("span", { className: "text-[9px] font-mono mt-1 text-slate-500 truncate max-w-[130px]" }, worker.workerCode))),
                    element("div", { className: "mt-5 pt-4 border-t border-indigo-800/60 text-xs text-indigo-200/80 space-y-1" },
                        element("p", null,
                            element("strong", null, "Vendor:"),
                            " ",
                            worker.vendorName),
                        worker.activeProjectName && (element("p", null,
                            element("strong", null, "Active Project:"),
                            " ",
                            worker.activeProjectName)),
                        element("p", { className: "text-[10px] text-indigo-300/60 font-mono" },
                            "Badge Valid Until: ",
                            new Date(worker.qrBadge.expiresAt).toLocaleDateString())))) : (element("div", { className: "text-center py-12 text-slate-500 max-w-md" },
                    element(Shield, { className: "w-12 h-12 mx-auto text-slate-400 mb-3" }),
                    element("h4", { className: "text-base font-bold text-slate-800" }, "QR Badge Not Active"),
                    element("p", { className: "text-sm text-slate-600 mt-1" }, "QR badge credentials are generated automatically once a worker is APPROVED by a Project Manager and has no active safety suspensions."))))),
                activeTab === 'history' && (element("div", { className: "space-y-6" },
                    element("div", null,
                        element("h4", { className: "text-sm font-semibold text-slate-800 mb-3" }, "Recent Worksites & Gate Access"),
                        element("div", { className: "space-y-2" }, worker.recentSiteAccess?.length > 0 ? (worker.recentSiteAccess.map((sa) => (element("div", { key: sa.id, className: "p-3 bg-white rounded-lg border border-slate-200 text-xs flex items-center justify-between" },
                            element("div", null,
                                element("span", { className: "font-semibold text-slate-800" }, sa.projectName || 'Project Site'),
                                element("span", { className: "text-slate-500 ml-2" },
                                    "Zone: ",
                                    sa.workZoneName || 'General'),
                                element("p", { className: "text-slate-500 mt-0.5" },
                                    "In: ",
                                    new Date(sa.entryTime).toLocaleString(),
                                    " ",
                                    sa.exitTime && `• Out: ${new Date(sa.exitTime).toLocaleString()}`)),
                            element("span", { className: `px-2 py-0.5 font-bold rounded ${sa.accessStatus === 'ALLOW_ENTRY' ? 'bg-emerald-100 text-emerald-800' : 'bg-red-100 text-red-800'}` }, sa.accessStatus))))) : (element("p", { className: "text-xs text-slate-500 italic" }, "No recorded site gate access entries.")))),
                    !isFinance && (element("div", null,
                        element("h4", { className: "text-sm font-semibold text-slate-800 mb-3" }, "Recorded Safety Incidents"),
                        element("div", { className: "space-y-2" }, worker.incidents?.length > 0 ? (worker.incidents.map((inc) => (element("div", { key: inc.id, className: "p-3 bg-red-50/50 rounded-lg border border-red-200 text-xs flex items-start justify-between gap-3" },
                            element("div", null,
                                element("span", { className: "font-bold text-red-900" }, inc.incidentReference),
                                element("span", { className: "ml-2 font-medium text-slate-700" }, inc.incidentType.replace(/_/g, ' ')),
                                element("p", { className: "text-slate-600 mt-1" }, inc.description),
                                inc.resolution && element("p", { className: "text-emerald-700 mt-1" },
                                    "Resolution: ",
                                    inc.resolution)),
                            element("span", { className: "px-2 py-0.5 bg-red-100 text-red-800 font-bold rounded flex-shrink-0" }, inc.severity))))) : (element("p", { className: "text-xs text-slate-500 italic" }, "Zero safety violations or incidents recorded.")))))))),
            element("div", { className: "p-4 bg-slate-50 border-t border-slate-200 flex flex-wrap items-center justify-between gap-3" },
                element("div", { className: "text-xs text-slate-500" },
                    "Registered: ",
                    new Date(worker.createdAt).toLocaleDateString()),
                element("div", { className: "flex items-center gap-2" },
                    isProjectManagerOrAdmin && worker.currentStatus === 'PENDING_REVIEW' && (element("button", { onClick: () => setShowApprovalModal(true), className: "px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-lg shadow-sm transition-colors flex items-center gap-1.5" },
                        element(UserCheck, { className: "w-4 h-4" }),
                        "Review & Decide")),
                    isProjectManagerOrAdmin && worker.currentStatus !== 'SUSPENDED' && (element("button", { onClick: () => setShowSuspendModal(true), className: "px-3.5 py-2 bg-red-50 hover:bg-red-100 text-red-700 border border-red-200 text-xs font-semibold rounded-lg transition-colors flex items-center gap-1.5" },
                        element(Ban, { className: "w-4 h-4" }),
                        "Suspend Access")),
                    isProjectManagerOrAdmin && worker.currentStatus === 'SUSPENDED' && (element("button", { onClick: () => setShowReactivateModal(true), className: "px-4 py-2 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-semibold rounded-lg shadow-sm transition-colors flex items-center gap-1.5" },
                        element(RotateCcw, { className: "w-4 h-4" }),
                        "Reactivate Worker")),
                    element("button", { onClick: onClose, className: "px-4 py-2 bg-white hover:bg-slate-100 text-slate-700 border border-slate-300 text-xs font-semibold rounded-lg transition-colors" }, "Close"))),
            showApprovalModal && (element("div", { className: "fixed inset-0 z-60 bg-black/50 flex items-center justify-center p-4" },
                element("div", { className: "bg-white rounded-xl shadow-xl max-w-md w-full p-6 border border-slate-200" },
                    element("h3", { className: "text-base font-bold text-slate-900 mb-1" }, "Worker Review & Approval Decision"),
                    element("p", { className: "text-xs text-slate-500 mb-4" }, "Mandatory documented justification required by audit policy."),
                    element("form", { onSubmit: handleApprovalSubmit, className: "space-y-4" },
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-slate-700 mb-1" }, "Decision"),
                            element("select", { value: approvalDecision, onChange: (e) => setApprovalDecision(e.target.value), className: "w-full text-sm rounded-lg border-slate-300 focus:border-indigo-500 focus:ring-indigo-500" },
                                element("option", { value: "APPROVED" }, "APPROVE \u2014 Clear for site assignment"),
                                element("option", { value: "CORRECTION_REQUESTED" }, "REQUEST CORRECTION \u2014 Ask vendor to update"),
                                element("option", { value: "REJECTED" }, "REJECT \u2014 Deny site access"))),
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-slate-700 mb-1" }, "Review Notes & Reason *"),
                            element("textarea", { required: true, rows: 3, value: approvalReason, onChange: (e) => setApprovalReason(e.target.value), placeholder: "Document identity checks, safety certifications inspected, or reasons for rejection...", className: "w-full text-sm rounded-lg border-slate-300 focus:border-indigo-500 focus:ring-indigo-500" })),
                        element("div", { className: "flex justify-end gap-2 pt-2" },
                            element("button", { type: "button", onClick: () => setShowApprovalModal(false), className: "px-3 py-1.5 text-xs text-slate-600 hover:bg-slate-100 rounded-lg" }, "Cancel"),
                            element("button", { type: "submit", disabled: loadingAction, className: "px-4 py-1.5 bg-indigo-600 text-white text-xs font-bold rounded-lg hover:bg-indigo-700 disabled:opacity-50" }, loadingAction ? 'Recording...' : 'Submit Decision')))))),
            showSuspendModal && (element("div", { className: "fixed inset-0 z-60 bg-black/50 flex items-center justify-center p-4" },
                element("div", { className: "bg-white rounded-xl shadow-xl max-w-md w-full p-6 border border-slate-200" },
                    element("h3", { className: "text-base font-bold text-red-600 mb-1" }, "Suspend Worker Access"),
                    element("p", { className: "text-xs text-slate-500 mb-4" }, "Worker will be immediately blocked from site entry and assignments."),
                    element("form", { onSubmit: handleSuspendSubmit, className: "space-y-4" },
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-slate-700 mb-1" }, "Mandatory Suspension Reason *"),
                            element("textarea", { required: true, rows: 3, value: suspendReason, onChange: (e) => setSuspendReason(e.target.value), placeholder: "Describe safety infraction, non-compliance, or investigation trigger...", className: "w-full text-sm rounded-lg border-slate-300 focus:border-red-500 focus:ring-red-500" })),
                        element("div", { className: "flex justify-end gap-2 pt-2" },
                            element("button", { type: "button", onClick: () => setShowSuspendModal(false), className: "px-3 py-1.5 text-xs text-slate-600 hover:bg-slate-100 rounded-lg" }, "Cancel"),
                            element("button", { type: "submit", disabled: loadingAction, className: "px-4 py-1.5 bg-red-600 text-white text-xs font-bold rounded-lg hover:bg-red-700 disabled:opacity-50" }, loadingAction ? 'Suspending...' : 'Confirm Suspension')))))),
            showReactivateModal && (element("div", { className: "fixed inset-0 z-60 bg-black/50 flex items-center justify-center p-4" },
                element("div", { className: "bg-white rounded-xl shadow-xl max-w-md w-full p-6 border border-slate-200" },
                    element("h3", { className: "text-base font-bold text-emerald-700 mb-1" }, "Reactivate Worker"),
                    element("p", { className: "text-xs text-slate-500 mb-4" }, "Lifts suspension and restores worker to approved status."),
                    element("form", { onSubmit: handleReactivateSubmit, className: "space-y-4" },
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-slate-700 mb-1" }, "Reactivation Justification Notes *"),
                            element("textarea", { required: true, rows: 3, value: reactivateNotes, onChange: (e) => setReactivateNotes(e.target.value), placeholder: "Document retraining completed, safety clearance provided, or investigation conclusion...", className: "w-full text-sm rounded-lg border-slate-300 focus:border-emerald-500 focus:ring-emerald-500" })),
                        element("div", { className: "flex justify-end gap-2 pt-2" },
                            element("button", { type: "button", onClick: () => setShowReactivateModal(false), className: "px-3 py-1.5 text-xs text-slate-600 hover:bg-slate-100 rounded-lg" }, "Cancel"),
                            element("button", { type: "submit", disabled: loadingAction, className: "px-4 py-1.5 bg-emerald-600 text-white text-xs font-bold rounded-lg hover:bg-emerald-700 disabled:opacity-50" }, loadingAction ? 'Reactivating...' : 'Confirm Reactivation')))))))));
};
