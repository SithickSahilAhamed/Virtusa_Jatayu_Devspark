import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";

import { Shield, Users, UserCheck, UserPlus, QrCode, Award, AlertTriangle, Activity, Search, Filter, CheckCircle2, XCircle, Clock, ChevronRight, RefreshCw, Printer, AlertCircle, Building2, MapPin, LogOut, LogIn } from "../../icons";
import { workertrustService } from '../../services/workertrustService';
import { projectService } from '../../services/projectService';
import { workZoneService } from '../../services/workZoneService';
import { vendorService } from '../../services/vendorService';

import { WorkerDetailModal } from './WorkerDetailModal';
export const WorkerTrustDashboardPage = () => {
    const { user } = authState();
    const [activeTab, setActiveTab] = localSignal('overview');
    const [loading, setLoading] = localSignal(false);
    const [errorMsg, setErrorMsg] = localSignal(null);
    const [successMsg, setSuccessMsg] = localSignal(null);
    // Analytics Data
    const [analytics, setAnalytics] = localSignal(null);
    // Worker Directory Data
    const [workers, setWorkers] = localSignal([]);
    const [searchQuery, setSearchQuery] = localSignal('');
    const [statusFilter, setStatusFilter] = localSignal('ALL');
    // Selected Worker Detail for Modal
    const [selectedWorkerDetail, setSelectedWorkerDetail] = localSignal(null);
    // Master Data for Dropdowns
    const [projects, setProjects] = localSignal([]);
    const [workZones, setWorkZones] = localSignal([]);
    const [vendors, setVendors] = localSignal([]);
    // Registration Form State
    const [regFullName, setRegFullName] = localSignal('');
    const [regMobile, setRegMobile] = localSignal('');
    const [regEmail, setRegEmail] = localSignal('');
    const [regDob, setRegDob] = localSignal('');
    const [regRole, setRegRole] = localSignal('GENERAL_WORKER');
    const [regSkills, setRegSkills] = localSignal('');
    const [regEmergencyName, setRegEmergencyName] = localSignal('');
    const [regEmergencyPhone, setRegEmergencyPhone] = localSignal('');
    const [regVendorId, setRegVendorId] = localSignal('');
    const [regConsent, setRegConsent] = localSignal(true);
    const [regVerifMethod, setRegVerifMethod] = localSignal('OFFLINE_UIDAI_XML_CONSENT');
    const [regVerifRef, setRegVerifRef] = localSignal('');
    const [submittingReg, setSubmittingReg] = localSignal(false);
    // Gate Scanner State
    const [scannerInput, setScannerInput] = localSignal('');
    const [selectedScanProject, setSelectedScanProject] = localSignal('');
    const [selectedScanZone, setSelectedScanZone] = localSignal('');
    const [scanResult, setScanResult] = localSignal(null);
    const [scanning, setScanning] = localSignal(false);
    // Emergency Headcount State
    const [headcount, setHeadcount] = localSignal(null);
    const [headcountFilterProject] = localSignal('');
    // Incidents State
    const [incidents, setIncidents] = localSignal([]);
    const [newIncidentProj, setNewIncidentProj] = localSignal('');
    const [newIncidentType, setNewIncidentType] = localSignal('SAFETY_VIOLATION');
    const [newIncidentSeverity, setNewIncidentSeverity] = localSignal('MEDIUM');
    const [newIncidentDesc, setNewIncidentDesc] = localSignal('');
    const [newIncidentAction, setNewIncidentAction] = localSignal('');
    const [submittingIncident, setSubmittingIncident] = localSignal(false);
    // Certifications State
    const [newCertWorkerId, setNewCertWorkerId] = localSignal('');
    const [newCertType, setNewCertType] = localSignal('GENERAL_CONSTRUCTION_SAFETY');
    const [newCertAuthority, setNewCertAuthority] = localSignal('');
    const [newCertNumber, setNewCertNumber] = localSignal('');
    const [newCertIssueDate, setNewCertIssueDate] = localSignal('');
    const [newCertExpiryDate, setNewCertExpiryDate] = localSignal('');
    const [submittingCert, setSubmittingCert] = localSignal(false);
    // Work Assignment State
    const [assignWorkerId, setAssignWorkerId] = localSignal('');
    const [assignProjId, setAssignProjId] = localSignal('');
    const [assignZoneId, setAssignZoneId] = localSignal('');
    const [assignStartDate, setAssignStartDate] = localSignal('');
    const [assignEndDate, setAssignEndDate] = localSignal('');
    const [assignRole] = localSignal('');
    const [submittingAssign, setSubmittingAssign] = localSignal(false);
    // Attendance History State
    const [attendanceLogs, setAttendanceLogs] = localSignal([]);
    const isVendor = user?.role === 'VENDOR';
    const isPM = user?.role === 'PROJECT_MANAGER';
    const isAdmin = user?.role === 'PLATFORM_ADMIN';
    const isField = user?.role === 'FIELD_ENGINEER';
    // Role-appropriate default tab selection
    observe(() => {
        if (user?.role === 'VENDOR') {
            setActiveTab((prev) => (prev === 'overview' ? 'directory' : prev));
        }
        else if (user?.role === 'FIELD_ENGINEER') {
            setActiveTab((prev) => (prev === 'overview' ? 'site-access' : prev));
        }
    }, [user?.role]);
    // Load Initial Master Data
    observe(() => {
        const loadMasterData = async () => {
            try {
                const [projRes, vendorRes] = await Promise.all([
                    projectService.getProjects({ size: 50 }),
                    vendorService.getVendors({ size: 50 }),
                ]);
                setProjects(projRes.content || []);
                setVendors(vendorRes.content || []);
                if (projRes.content?.length > 0) {
                    const firstProjId = projRes.content[0].id;
                    setSelectedScanProject(firstProjId);
                    setAssignProjId(firstProjId);
                    setNewIncidentProj(firstProjId);
                    loadZonesForProject(firstProjId);
                }
            }
            catch (e) {
                console.error('Failed to load initial master data:', e);
            }
        };
        loadMasterData();
    }, []);
    const loadZonesForProject = async (projectId) => {
        try {
            const res = await workZoneService.getWorkZones({ projectId, size: 50 });
            setWorkZones(res.content || []);
            if (res.content && res.content.length > 0) {
                setSelectedScanZone(res.content[0].id);
                setAssignZoneId(res.content[0].id);
            }
        }
        catch (e) {
            console.error('Failed to load zones for project:', e);
        }
    };
    // Main data fetching based on activeTab
    const refreshData = stable(async () => {
        setLoading(true);
        setErrorMsg(null);
        try {
            if (activeTab === 'overview') {
                const data = await workertrustService.getAnalytics();
                setAnalytics(data);
            }
            else if (activeTab === 'directory' || activeTab === 'verification') {
                const st = activeTab === 'verification' ? 'PENDING_REVIEW' : statusFilter;
                const res = await workertrustService.listWorkers({
                    status: st,
                    search: searchQuery,
                    size: 50,
                });
                setWorkers(res.content || []);
            }
            else if (activeTab === 'site-access') {
                const data = await workertrustService.getEmergencyHeadcount(selectedScanProject);
                setHeadcount(data);
            }
            else if (activeTab === 'emergency-headcount') {
                const data = await workertrustService.getEmergencyHeadcount(headcountFilterProject || undefined);
                setHeadcount(data);
            }
            else if (activeTab === 'safety') {
                const res = await workertrustService.listIncidents({ size: 30 });
                setIncidents(res.content || []);
            }
            else if (activeTab === 'attendance') {
                const res = await workertrustService.getAttendanceHistory(undefined, 0, 50);
                setAttendanceLogs(res.content || []);
            }
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to fetch WorkerTrust data.');
        }
        finally {
            setLoading(false);
        }
    }, [activeTab, statusFilter, searchQuery, selectedScanProject, headcountFilterProject]);
    observe(() => {
        refreshData();
    }, [refreshData]);
    const handleOpenWorkerModal = async (workerId) => {
        try {
            const detail = await workertrustService.getWorkerDetail(workerId);
            setSelectedWorkerDetail(detail);
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to load worker profile.');
        }
    };
    // Handle Registration Submit
    const handleRegisterWorker = async (e) => {
        e.preventDefault();
        setSubmittingReg(true);
        setErrorMsg(null);
        setSuccessMsg(null);
        try {
            const res = await workertrustService.registerWorker({
                fullName: regFullName,
                mobileNumber: regMobile,
                email: regEmail || undefined,
                dateOfBirth: regDob || undefined,
                jobRole: regRole,
                skillsExperience: regSkills,
                emergencyContactName: regEmergencyName,
                emergencyContactPhone: regEmergencyPhone,
                vendorId: regVendorId || undefined,
                consentGranted: regConsent,
                verificationMethod: regVerifMethod,
                verificationReference: regVerifRef || undefined,
            });
            setSuccessMsg(`Worker registered successfully with Unique Code: ${res.workerCode}! Queued for verification.`);
            setRegFullName('');
            setRegMobile('');
            setRegEmail('');
            setRegDob('');
            setRegSkills('');
            setRegEmergencyName('');
            setRegEmergencyPhone('');
            setRegVerifRef('');
            setActiveTab('directory');
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to register worker.');
        }
        finally {
            setSubmittingReg(false);
        }
    };
    // Handle Site Gate Check-In Scan
    const handleGateScan = async (e) => {
        e.preventDefault();
        if (!scannerInput.trim())
            return;
        setScanning(true);
        setErrorMsg(null);
        try {
            const result = await workertrustService.checkIn({
                tokenOrWorkerCode: scannerInput.trim(),
                projectId: selectedScanProject,
                workZoneId: selectedScanZone || undefined,
                deviceReference: 'GATE-DESKTOP-TERMINAL-01',
            });
            setScanResult(result);
            if (result.allowed) {
                setSuccessMsg(`Access Granted: ${result.fullName} (${result.workerCode}) checked in on site.`);
            }
            else {
                setErrorMsg(`Access Blocked: ${result.humanReadableReason}`);
            }
            refreshData();
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Scan verification failed.');
        }
        finally {
            setScanning(false);
        }
    };
    // Handle Gate Check-Out
    const handleCheckOut = async (identifier) => {
        try {
            await workertrustService.checkOut(identifier);
            setSuccessMsg('Worker site check-out recorded successfully.');
            refreshData();
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to record check-out.');
        }
    };
    // Handle Safety Incident Report
    const handleReportIncident = async (e) => {
        e.preventDefault();
        setSubmittingIncident(true);
        setErrorMsg(null);
        try {
            const inc = await workertrustService.reportIncident({
                projectId: newIncidentProj || undefined,
                incidentType: newIncidentType,
                severity: newIncidentSeverity,
                description: newIncidentDesc,
                immediateActionTaken: newIncidentAction || undefined,
            });
            setSuccessMsg(`Safety incident ${inc.incidentReference} logged and routed to Project Manager.`);
            setNewIncidentDesc('');
            setNewIncidentAction('');
            refreshData();
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to report incident.');
        }
        finally {
            setSubmittingIncident(false);
        }
    };
    // Handle Worker Assignment Submit
    const handleAssignWorker = async (e) => {
        e.preventDefault();
        if (!assignWorkerId || !assignProjId || !assignZoneId || !assignStartDate || !assignEndDate) {
            setErrorMsg('All fields are mandatory for zone assignment.');
            return;
        }
        setSubmittingAssign(true);
        setErrorMsg(null);
        try {
            await workertrustService.assignWorker(assignWorkerId, {
                projectId: assignProjId,
                workZoneId: assignZoneId,
                startDate: assignStartDate,
                endDate: assignEndDate,
                requiredRole: assignRole || undefined,
            });
            setSuccessMsg('Worker assigned to project work zone successfully.');
            refreshData();
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to assign worker.');
        }
        finally {
            setSubmittingAssign(false);
        }
    };
    // Handle Add Certification Submit
    const handleAddCertification = async (e) => {
        e.preventDefault();
        if (!newCertWorkerId || !newCertAuthority || !newCertIssueDate) {
            setErrorMsg('Worker, issuing authority, and issue date are required.');
            return;
        }
        setSubmittingCert(true);
        setErrorMsg(null);
        try {
            await workertrustService.addCertification(newCertWorkerId, {
                certificationType: newCertType,
                issuingAuthority: newCertAuthority,
                certificateNumber: newCertNumber || undefined,
                issueDate: newCertIssueDate,
                expiryDate: newCertExpiryDate || undefined,
            });
            setSuccessMsg('Safety certification recorded successfully.');
            setNewCertAuthority('');
            setNewCertNumber('');
            setNewCertIssueDate('');
            setNewCertExpiryDate('');
            refreshData();
        }
        catch (err) {
            const e = err;
            setErrorMsg(e.response?.data?.message || 'Failed to record certification.');
        }
        finally {
            setSubmittingCert(false);
        }
    };
    return (element("div", { className: "space-y-6 w-full" },
        element("div", { className: "bg-gradient-to-r from-[#1E40AF] via-[#2563EB] to-[#3B82F6] rounded-2xl shadow-[0_6px_20px_rgba(37,99,235,0.22)] p-6 sm:p-7 text-white relative overflow-hidden border border-blue-400/30" },
            element("div", { className: "absolute right-0 top-0 bottom-0 w-1/3 bg-radial-gradient opacity-15 pointer-events-none" }),
            element("div", { className: "relative z-10 flex flex-col md:flex-row md:items-center justify-between gap-4" },
                element("div", null,
                    element("div", { className: "flex items-center gap-3" },
                        element("div", { className: "p-2.5 rounded-xl bg-white/15 border border-white/25 text-white shadow-xs" },
                            element(Shield, { className: "w-6 h-6" })),
                        element("div", null,
                            element("span", { className: "text-[10.5px] font-mono uppercase tracking-[0.14em] text-blue-100 font-bold" }, "InfraPulse Site Security & Safety Gate"),
                            element("h1", { className: "text-2xl sm:text-3xl font-extrabold tracking-tight text-white" }, "WorkerTrust\u2122 Workforce Management"))),
                    element("p", { className: "mt-2 text-sm text-blue-100/90 max-w-3xl leading-relaxed" }, "Centralized identity verification, skills certification compliance, QR access badges, and real-time gate entry control for municipal infrastructure worksites.")),
                element("div", { className: "flex items-center gap-2.5 shrink-0" },
                    element("button", { onClick: () => refreshData(), disabled: loading, className: "px-3.5 py-2 rounded-xl bg-white/15 hover:bg-white/25 border border-white/25 text-xs font-semibold text-white flex items-center gap-2 transition-all disabled:opacity-50 whitespace-nowrap" },
                        element(RefreshCw, { className: `w-3.5 h-3.5 ${loading ? 'animate-spin' : ''}` }),
                        "Refresh Feed"),
                    (isAdmin || isPM || isVendor) && (element("button", { onClick: () => setActiveTab('register'), className: "px-4 py-2 rounded-xl bg-white hover:bg-blue-50 text-xs font-bold text-[#1D4ED8] shadow-sm flex items-center gap-2 transition-all whitespace-nowrap" },
                        element(UserPlus, { className: "w-4 h-4" }),
                        "Register Worker")))),
            errorMsg && (element("div", { className: "mt-4 p-3 rounded-xl bg-red-500/20 border border-red-500/40 flex items-center gap-2.5 text-xs text-red-200" },
                element(AlertCircle, { className: "w-4 h-4 flex-shrink-0 text-red-400" }),
                element("span", null, errorMsg))),
            successMsg && (element("div", { className: "mt-4 p-3 rounded-xl bg-emerald-500/20 border border-emerald-500/40 flex items-center gap-2.5 text-xs text-emerald-200" },
                element(CheckCircle2, { className: "w-4 h-4 flex-shrink-0 text-emerald-400" }),
                element("span", null, successMsg)))),
        element("div", { className: "bg-white rounded-xl shadow-sm border border-slate-200 p-1.5 flex flex-wrap gap-1 overflow-x-auto" },
            element("button", { onClick: () => setActiveTab('overview'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'overview'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(Activity, { className: "w-4 h-4" }),
                "Intelligence & Analytics"),
            element("button", { onClick: () => setActiveTab('directory'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'directory'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(Users, { className: "w-4 h-4" }),
                "Worker Directory"),
            (isAdmin || isPM || isVendor) && (element("button", { onClick: () => setActiveTab('register'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'register'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(UserPlus, { className: "w-4 h-4" }),
                "Register Worker")),
            (isAdmin || isPM) && (element("button", { onClick: () => setActiveTab('verification'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'verification'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(UserCheck, { className: "w-4 h-4" }),
                "Verification Queue")),
            element("button", { onClick: () => setActiveTab('certifications'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'certifications'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(Award, { className: "w-4 h-4" }),
                "Safety Certifications"),
            (isAdmin || isPM) && (element("button", { onClick: () => setActiveTab('assignments'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'assignments'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(MapPin, { className: "w-4 h-4" }),
                "Zone Allocations")),
            (isAdmin || isPM || isField) && (element("button", { onClick: () => setActiveTab('site-access'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'site-access'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(QrCode, { className: "w-4 h-4" }),
                "Gate Terminal")),
            (isAdmin || isPM || isField) && (element("button", { onClick: () => setActiveTab('emergency-headcount'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'emergency-headcount'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(AlertTriangle, { className: "w-4 h-4" }),
                "Emergency Headcount")),
            element("button", { onClick: () => setActiveTab('safety'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'safety'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(AlertCircle, { className: "w-4 h-4" }),
                "Incidents & Safety"),
            element("button", { onClick: () => setActiveTab('attendance'), className: `px-3.5 py-2 rounded-lg text-xs font-bold flex items-center gap-2 whitespace-nowrap transition-all ${activeTab === 'attendance'
                    ? 'bg-indigo-600 text-white shadow-sm'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100'}` },
                element(Clock, { className: "w-4 h-4" }),
                "Attendance History")),
        activeTab === 'overview' && analytics && (element("div", { className: "space-y-6" },
            element("div", { className: "grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3 sm:gap-4" },
                element("div", { className: "bg-white p-4 rounded-xl border border-slate-200 shadow-sm" },
                    element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Total Registered"),
                    element("div", { className: "mt-2 flex items-baseline justify-between" },
                        element("span", { className: "text-2xl font-black text-slate-900" }, analytics.totalRegisteredWorkers),
                        element(Users, { className: "w-4 h-4 text-indigo-500" }))),
                element("div", { className: "bg-white p-4 rounded-xl border border-slate-200 shadow-sm" },
                    element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Approved Workers"),
                    element("div", { className: "mt-2 flex items-baseline justify-between" },
                        element("span", { className: "text-2xl font-black text-emerald-600" }, analytics.approvedWorkers),
                        element(CheckCircle2, { className: "w-4 h-4 text-emerald-500" }))),
                element("div", { className: "bg-white p-4 rounded-xl border border-slate-200 shadow-sm" },
                    element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Pending Review"),
                    element("div", { className: "mt-2 flex items-baseline justify-between" },
                        element("span", { className: "text-2xl font-black text-amber-600" }, analytics.pendingVerification),
                        element(Clock, { className: "w-4 h-4 text-amber-500" }))),
                element("div", { className: "bg-white p-4 rounded-xl border border-slate-200 shadow-sm" },
                    element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Active On Site"),
                    element("div", { className: "mt-2 flex items-baseline justify-between" },
                        element("span", { className: "text-2xl font-black text-blue-600" }, analytics.activeOnSiteWorkers),
                        element(Activity, { className: "w-4 h-4 text-blue-500" }))),
                element("div", { className: "bg-white p-4 rounded-xl border border-slate-200 shadow-sm" },
                    element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Suspended"),
                    element("div", { className: "mt-2 flex items-baseline justify-between" },
                        element("span", { className: "text-2xl font-black text-red-600" }, analytics.suspendedWorkers),
                        element(XCircle, { className: "w-4 h-4 text-red-500" }))),
                element("div", { className: "bg-white p-4 rounded-xl border border-slate-200 shadow-sm" },
                    element("span", { className: "text-[11px] font-bold text-slate-500 uppercase tracking-wider" }, "Cert Compliance"),
                    element("div", { className: "mt-2 flex items-baseline justify-between" },
                        element("span", { className: "text-2xl font-black text-indigo-600" },
                            analytics.certificationComplianceRate,
                            "%"),
                        element(Award, { className: "w-4 h-4 text-indigo-500" })))),
            element("div", { className: "grid grid-cols-1 lg:grid-cols-3 gap-6" },
                element("div", { className: "bg-white p-5 rounded-2xl border border-slate-200 shadow-sm" },
                    element("h3", { className: "text-sm font-bold text-slate-900 mb-4 flex items-center gap-2" },
                        element(Shield, { className: "w-4 h-4 text-indigo-600" }),
                        "Workforce Lifecycle Status"),
                    element("div", { className: "space-y-3" }, Object.entries(analytics.workersByStatus || {}).map(([st, count]) => {
                        const pct = analytics.totalRegisteredWorkers > 0 ? Math.round((count / analytics.totalRegisteredWorkers) * 100) : 0;
                        return (element("div", { key: st },
                            element("div", { className: "flex justify-between text-xs font-semibold text-slate-700 mb-1" },
                                element("span", null, st.replace(/_/g, ' ')),
                                element("span", null,
                                    count,
                                    " (",
                                    pct,
                                    "%)")),
                            element("div", { className: "w-full bg-slate-100 rounded-full h-2 overflow-hidden" },
                                element("div", { className: `h-full rounded-full ${st === 'APPROVED' ? 'bg-emerald-500' :
                                        st === 'ACTIVE_ON_SITE' ? 'bg-blue-500' :
                                            st === 'ASSIGNED' ? 'bg-cyan-500' :
                                                st === 'PENDING_REVIEW' ? 'bg-amber-500' :
                                                    st === 'SUSPENDED' ? 'bg-red-500' : 'bg-slate-400'}`, style: { width: `${pct}%` } }))));
                    }))),
                element("div", { className: "bg-white p-5 rounded-2xl border border-slate-200 shadow-sm" },
                    element("h3", { className: "text-sm font-bold text-slate-900 mb-4 flex items-center gap-2" },
                        element(Building2, { className: "w-4 h-4 text-indigo-600" }),
                        "Workforce by Contractor"),
                    element("div", { className: "space-y-3" },
                        Object.entries(analytics.workersByVendor || {}).map(([vName, count]) => (element("div", { key: vName, className: "p-3 bg-slate-50 rounded-xl flex items-center justify-between text-xs" },
                            element("span", { className: "font-semibold text-slate-800" }, vName),
                            element("span", { className: "px-2 py-0.5 bg-indigo-100 text-indigo-800 font-bold rounded-full" },
                                count,
                                " workers")))),
                        Object.keys(analytics.workersByVendor || {}).length === 0 && (element("p", { className: "text-xs text-slate-400 italic text-center py-6" }, "No contractor associations registered.")))),
                element("div", { className: "bg-white p-5 rounded-2xl border border-slate-200 shadow-sm" },
                    element("h3", { className: "text-sm font-bold text-slate-900 mb-4 flex items-center gap-2" },
                        element(Clock, { className: "w-4 h-4 text-indigo-600" }),
                        "7-Day Site Attendance Trend"),
                    element("div", { className: "h-44 flex items-end justify-between gap-2 pt-6" }, (analytics.dailyAttendanceTrend || []).map((day) => {
                        const maxCount = Math.max(...analytics.dailyAttendanceTrend.map(d => d.count), 5);
                        const heightPct = Math.max(Math.round((day.count / maxCount) * 100), 12);
                        return (element("div", { key: day.date, className: "flex-1 flex flex-col items-center gap-1.5 h-full justify-end" },
                            element("span", { className: "text-[10px] font-bold text-slate-600" }, day.count),
                            element("div", { className: "w-full bg-indigo-500 hover:bg-indigo-600 rounded-t-lg transition-all", style: { height: `${heightPct}%` }, title: `${day.date}: ${day.count} check-ins` }),
                            element("span", { className: "text-[9px] font-mono text-slate-400 truncate w-full text-center" }, day.date.substring(5))));
                    })))))),
        activeTab === 'directory' && (element("div", { className: "space-y-4" },
            element("div", { className: "bg-white p-4 rounded-xl border border-slate-200 shadow-sm flex flex-col sm:flex-row items-center justify-between gap-3" },
                element("div", { className: "relative w-full sm:w-80" },
                    element(Search, { className: "w-4 h-4 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2" }),
                    element("input", { type: "text", value: searchQuery, onChange: (e) => setSearchQuery(e.target.value), placeholder: "Search by worker name, code, or phone...", className: "w-full pl-9 pr-3 py-2 text-xs rounded-lg border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500" })),
                element("div", { className: "flex items-center gap-2 w-full sm:w-auto" },
                    element(Filter, { className: "w-3.5 h-3.5 text-slate-500" }),
                    element("select", { value: statusFilter, onChange: (e) => setStatusFilter(e.target.value), className: "text-xs rounded-lg border border-slate-300 py-1.5 px-3 focus:outline-none focus:ring-2 focus:ring-indigo-500" },
                        element("option", { value: "ALL" }, "All Statuses"),
                        element("option", { value: "APPROVED" }, "Approved"),
                        element("option", { value: "ACTIVE_ON_SITE" }, "Active On Site"),
                        element("option", { value: "ASSIGNED" }, "Assigned"),
                        element("option", { value: "PENDING_REVIEW" }, "Pending Review"),
                        element("option", { value: "REQUIRES_CORRECTION" }, "Correction Required"),
                        element("option", { value: "SUSPENDED" }, "Suspended"),
                        element("option", { value: "REJECTED" }, "Rejected")))),
            element("div", { className: "bg-white rounded-xl border border-slate-200 shadow-sm overflow-hidden" },
                element("div", { className: "overflow-x-auto" },
                    element("table", { className: "w-full text-left text-xs" },
                        element("thead", { className: "bg-slate-50 border-b border-slate-200 text-slate-600 font-semibold uppercase tracking-wider" },
                            element("tr", null,
                                element("th", { className: "py-3.5 px-4" }, "Worker Code & Name"),
                                element("th", { className: "py-3.5 px-4" }, "Role & Contractor"),
                                element("th", { className: "py-3.5 px-4" }, "Active Allocation"),
                                element("th", { className: "py-3.5 px-4" }, "Safety Certs"),
                                element("th", { className: "py-3.5 px-4" }, "Status"),
                                element("th", { className: "py-3.5 px-4 text-right" }, "Actions"))),
                        element("tbody", { className: "divide-y divide-slate-100" },
                            workers.map((w) => (element("tr", { key: w.id, className: "hover:bg-slate-50/70 transition-colors" },
                                element("td", { className: "py-3.5 px-4" },
                                    element("div", { className: "flex items-center gap-3" },
                                        element("div", { className: "w-8 h-8 rounded-lg bg-indigo-50 text-indigo-700 font-bold flex items-center justify-center border border-indigo-200 text-xs flex-shrink-0" }, w.fullName.charAt(0)),
                                        element("div", null,
                                            element("p", { className: "font-bold text-slate-900" }, w.fullName),
                                            element("p", { className: "font-mono text-[11px] text-slate-500" }, w.workerCode)))),
                                element("td", { className: "py-3.5 px-4" },
                                    element("p", { className: "font-medium text-slate-800" }, w.jobRole.replace(/_/g, ' ')),
                                    element("p", { className: "text-[11px] text-slate-500" }, w.vendorName)),
                                element("td", { className: "py-3.5 px-4" }, w.activeWorkZoneName ? (element("div", null,
                                    element("p", { className: "font-medium text-slate-800" }, w.activeWorkZoneName),
                                    element("p", { className: "text-[11px] text-slate-500" }, w.activeProjectName))) : (element("span", { className: "text-slate-400 italic" }, "Unassigned"))),
                                element("td", { className: "py-3.5 px-4" },
                                    element("div", { className: "flex items-center gap-1.5" },
                                        element("span", { className: "px-2 py-0.5 bg-emerald-50 text-emerald-700 border border-emerald-200 rounded font-bold" },
                                            w.activeCertificationsCount,
                                            " Valid"),
                                        w.expiredCertificationsCount > 0 && (element("span", { className: "px-2 py-0.5 bg-red-50 text-red-700 border border-red-200 rounded font-bold" },
                                            w.expiredCertificationsCount,
                                            " Expired")))),
                                element("td", { className: "py-3.5 px-4" },
                                    element("span", { className: `px-2.5 py-1 rounded-full font-bold text-[10px] uppercase ${w.currentStatus === 'APPROVED' ? 'bg-emerald-100 text-emerald-800' :
                                            w.currentStatus === 'ACTIVE_ON_SITE' ? 'bg-blue-100 text-blue-800 animate-pulse' :
                                                w.currentStatus === 'ASSIGNED' ? 'bg-cyan-100 text-cyan-800' :
                                                    w.currentStatus === 'PENDING_REVIEW' ? 'bg-amber-100 text-amber-800' :
                                                        w.currentStatus === 'SUSPENDED' ? 'bg-red-100 text-red-800' : 'bg-slate-100 text-slate-700'}` }, w.currentStatus.replace(/_/g, ' '))),
                                element("td", { className: "py-3.5 px-4 text-right" },
                                    element("button", { onClick: () => handleOpenWorkerModal(w.id), className: "px-3 py-1.5 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-lg text-xs font-semibold transition-colors inline-flex items-center gap-1" },
                                        "View Profile",
                                        element(ChevronRight, { className: "w-3.5 h-3.5" })))))),
                            workers.length === 0 && (element("tr", null,
                                element("td", { colSpan: 6, className: "py-8 text-center text-slate-400" }, "No workers found matching the search criteria."))))))))),
        activeTab === 'register' && (element("div", { className: "max-w-2xl mx-auto bg-white p-6 sm:p-8 rounded-2xl border border-slate-200 shadow-sm" },
            element("div", { className: "border-b border-slate-200 pb-4 mb-6" },
                element("h2", { className: "text-lg font-bold text-slate-900 flex items-center gap-2" },
                    element(UserPlus, { className: "w-5 h-5 text-indigo-600" }),
                    "Infrastructure Worker Registration"),
                element("p", { className: "text-xs text-slate-500 mt-1" }, "Submit identity particulars, skills, and DPDP consent. System will assign an immutable Worker ID (INF-WRK-2026-XXXXXX).")),
            element("form", { onSubmit: handleRegisterWorker, className: "space-y-4" },
                element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-4" },
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Full Legal Name *"),
                        element("input", { type: "text", required: true, value: regFullName, onChange: (e) => setRegFullName(e.target.value), placeholder: "e.g. Ramesh Kumar", className: "w-full text-xs rounded-lg border border-slate-300 p-2.5 focus:ring-2 focus:ring-indigo-500" })),
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Primary Mobile Number *"),
                        element("input", { type: "text", required: true, value: regMobile, onChange: (e) => setRegMobile(e.target.value), placeholder: "+91 98450 XXXXX", className: "w-full text-xs rounded-lg border border-slate-300 p-2.5 focus:ring-2 focus:ring-indigo-500" }))),
                element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-4" },
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Email Address (Optional)"),
                        element("input", { type: "email", value: regEmail, onChange: (e) => setRegEmail(e.target.value), placeholder: "worker@contractor.in", className: "w-full text-xs rounded-lg border border-slate-300 p-2.5 focus:ring-2 focus:ring-indigo-500" })),
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Date of Birth"),
                        element("input", { type: "date", value: regDob, onChange: (e) => setRegDob(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2.5 focus:ring-2 focus:ring-indigo-500" }))),
                element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-4" },
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Primary Construction Job Role *"),
                        element("select", { value: regRole, onChange: (e) => setRegRole(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2.5 focus:ring-2 focus:ring-indigo-500" },
                            element("option", { value: "GENERAL_WORKER" }, "General Construction Worker"),
                            element("option", { value: "MASON" }, "Mason & Paving Specialist"),
                            element("option", { value: "ELECTRICIAN" }, "Certified Electrician"),
                            element("option", { value: "EXCAVATOR_OPERATOR" }, "Excavator / Trenching Operator"),
                            element("option", { value: "HEAVY_EQUIPMENT_DRIVER" }, "Heavy Equipment Driver"),
                            element("option", { value: "WELDER" }, "Structural Welder"),
                            element("option", { value: "SAFETY_MARSHAL" }, "Site Safety Marshal"),
                            element("option", { value: "FOREMAN" }, "Site Foreman"))),
                    !isVendor && (element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Contractor / Vendor Organization"),
                        element("select", { value: regVendorId, onChange: (e) => setRegVendorId(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2.5 focus:ring-2 focus:ring-indigo-500" },
                            element("option", { value: "" }, "Select Vendor..."),
                            vendors.map((v) => (element("option", { key: v.id, value: v.id },
                                v.companyName,
                                " (",
                                v.vendorCode,
                                ")"))))))),
                element("div", { className: "p-4 rounded-xl border border-indigo-100 bg-indigo-50/40 space-y-3" },
                    element("span", { className: "text-xs font-bold text-indigo-900 uppercase tracking-wider flex items-center gap-1.5" },
                        element(Shield, { className: "w-4 h-4 text-indigo-600" }),
                        "Consent-Based Identity Verification (UIDAI / Privacy Safe)"),
                    element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-3" },
                        element("div", null,
                            element("label", { className: "block text-[11px] font-semibold text-slate-700 mb-1" }, "Verification Method"),
                            element("select", { value: regVerifMethod, onChange: (e) => setRegVerifMethod(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2 bg-white" },
                                element("option", { value: "OFFLINE_UIDAI_XML_CONSENT" }, "Aadhaar Offline Paperless XML (Consent)"),
                                element("option", { value: "MANUAL_REVIEW" }, "Manual Photo ID Inspection (Voter/DL/Passport)"))),
                        element("div", null,
                            element("label", { className: "block text-[11px] font-semibold text-slate-700 mb-1" }, "Masked Identity Ref / Number"),
                            element("input", { type: "text", value: regVerifRef, onChange: (e) => setRegVerifRef(e.target.value), placeholder: "e.g. DL-KA01-2021004", className: "w-full text-xs rounded-lg border border-slate-300 p-2 bg-white" })))),
                element("div", null,
                    element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Skills & Trenching / Civil Experience"),
                    element("textarea", { rows: 2, value: regSkills, onChange: (e) => setRegSkills(e.target.value), placeholder: "Mention past project experience, micro-trenching certifications, HDPE pipe pulling...", className: "w-full text-xs rounded-lg border border-slate-300 p-2.5 focus:ring-2 focus:ring-indigo-500" })),
                element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-4" },
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Emergency Contact Person"),
                        element("input", { type: "text", value: regEmergencyName, onChange: (e) => setRegEmergencyName(e.target.value), placeholder: "Spouse / Parent / Next of Kin", className: "w-full text-xs rounded-lg border border-slate-300 p-2.5 focus:ring-2 focus:ring-indigo-500" })),
                    element("div", null,
                        element("label", { className: "block text-xs font-bold text-slate-700 mb-1" }, "Emergency Contact Mobile"),
                        element("input", { type: "text", value: regEmergencyPhone, onChange: (e) => setRegEmergencyPhone(e.target.value), placeholder: "+91 98450 XXXXX", className: "w-full text-xs rounded-lg border border-slate-300 p-2.5 focus:ring-2 focus:ring-indigo-500" }))),
                element("div", { className: "p-3 bg-slate-50 rounded-xl border border-slate-200 flex items-start gap-3" },
                    element("input", { type: "checkbox", id: "consentCheck", checked: regConsent, onChange: (e) => setRegConsent(e.target.checked), className: "mt-0.5 rounded text-indigo-600 focus:ring-indigo-500" }),
                    element("label", { htmlFor: "consentCheck", className: "text-xs text-slate-600 leading-normal" }, "I hereby record explicit worker consent for purpose-limited worksite safety management, certification tracking, and site access control in compliance with applicable Digital Personal Data Protection (DPDP) standards.")),
                element("div", { className: "pt-2" },
                    element("button", { type: "submit", disabled: submittingReg || !regConsent, className: "w-full py-3 bg-indigo-600 hover:bg-indigo-700 text-white font-bold text-xs rounded-xl shadow-md transition-all disabled:opacity-50 flex items-center justify-center gap-2" }, submittingReg ? 'Registering Worker...' : 'Submit Registration to Verification Queue'))))),
        activeTab === 'verification' && (element("div", { className: "space-y-4" },
            element("div", { className: "bg-amber-50/70 border border-amber-200 p-4 rounded-xl flex items-center justify-between" },
                element("div", { className: "flex items-center gap-3" },
                    element("div", { className: "p-2 bg-amber-100 rounded-lg text-amber-800" },
                        element(UserCheck, { className: "w-5 h-5" })),
                    element("div", null,
                        element("h3", { className: "text-sm font-bold text-amber-900" }, "Project Manager Verification & Approval Center"),
                        element("p", { className: "text-xs text-amber-700" }, "Workers awaiting review before QR badge issuance and site allocation."))),
                element("span", { className: "px-3 py-1 bg-amber-200 text-amber-900 font-bold text-xs rounded-full" },
                    workers.length,
                    " Pending")),
            element("div", { className: "grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4" },
                workers.map((w) => (element("div", { key: w.id, className: "bg-white rounded-xl border border-slate-200 p-5 shadow-sm space-y-4" },
                    element("div", { className: "flex items-start justify-between" },
                        element("div", null,
                            element("h4", { className: "text-sm font-bold text-slate-900" }, w.fullName),
                            element("p", { className: "text-xs font-mono text-slate-500" }, w.workerCode)),
                        element("span", { className: "px-2 py-0.5 bg-amber-100 text-amber-800 text-[10px] font-bold rounded" }, "PENDING REVIEW")),
                    element("div", { className: "text-xs text-slate-600 space-y-1" },
                        element("p", null,
                            element("strong", null, "Contractor:"),
                            " ",
                            w.vendorName),
                        element("p", null,
                            element("strong", null, "Role:"),
                            " ",
                            w.jobRole.replace(/_/g, ' ')),
                        element("p", null,
                            element("strong", null, "Phone:"),
                            " ",
                            w.mobileNumber)),
                    element("div", { className: "pt-2 border-t border-slate-100 flex items-center justify-between" },
                        element("button", { onClick: () => handleOpenWorkerModal(w.id), className: "w-full py-2 bg-indigo-600 hover:bg-indigo-700 text-white font-bold text-xs rounded-lg transition-colors flex items-center justify-center gap-1.5" },
                            "Inspect & Decide",
                            element(ChevronRight, { className: "w-3.5 h-3.5" })))))),
                workers.length === 0 && (element("div", { className: "col-span-full py-12 text-center text-slate-400 bg-white rounded-2xl border border-dashed border-slate-200" },
                    element(CheckCircle2, { className: "w-8 h-8 mx-auto mb-2 text-emerald-500" }),
                    element("p", { className: "text-sm font-bold text-slate-700" }, "Verification Queue Clear"),
                    element("p", { className: "text-xs text-slate-500" }, "All registered workers have been reviewed by the Project Manager.")))))),
        activeTab === 'certifications' && (element("div", { className: "grid grid-cols-1 lg:grid-cols-3 gap-6" },
            element("div", { className: "lg:col-span-1 bg-white p-6 rounded-2xl border border-slate-200 shadow-sm space-y-4" },
                element("h3", { className: "text-sm font-bold text-slate-900 flex items-center gap-2" },
                    element(Award, { className: "w-4 h-4 text-indigo-600" }),
                    "Register Safety Certification"),
                element("p", { className: "text-xs text-slate-500" }, "Record regulatory certificates (NSC, CPRI, DGMS, First Aid) to clear workers for specialized operations."),
                element("form", { onSubmit: handleAddCertification, className: "space-y-3 pt-2" },
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Target Worker *"),
                        element("select", { required: true, value: newCertWorkerId, onChange: (e) => setNewCertWorkerId(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" },
                            element("option", { value: "" }, "Select Worker..."),
                            workers.map((w) => (element("option", { key: w.id, value: w.id },
                                w.fullName,
                                " (",
                                w.workerCode,
                                ")"))))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Certification Type *"),
                        element("select", { value: newCertType, onChange: (e) => setNewCertType(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" },
                            element("option", { value: "GENERAL_CONSTRUCTION_SAFETY" }, "General Construction Safety"),
                            element("option", { value: "EXCAVATION_SAFETY" }, "Excavation & Trenching Safety"),
                            element("option", { value: "ELECTRICAL_SAFETY" }, "Electrical Safety & High Voltage"),
                            element("option", { value: "WORKING_AT_HEIGHT" }, "Working at Height & Scaffolding"),
                            element("option", { value: "PPE_TRAINING" }, "PPE Mandatory Training"),
                            element("option", { value: "FIRST_AID" }, "First Aid & Emergency Response"),
                            element("option", { value: "HEAVY_EQUIPMENT_OPERATION" }, "Heavy Equipment Operation"))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Issuing Authority *"),
                        element("input", { type: "text", required: true, value: newCertAuthority, onChange: (e) => setNewCertAuthority(e.target.value), placeholder: "e.g. National Safety Council", className: "w-full text-xs rounded-lg border border-slate-300 p-2" })),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Certificate Number"),
                        element("input", { type: "text", value: newCertNumber, onChange: (e) => setNewCertNumber(e.target.value), placeholder: "e.g. NSC-EXC-2026-90", className: "w-full text-xs rounded-lg border border-slate-300 p-2" })),
                    element("div", { className: "grid grid-cols-2 gap-2" },
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Issue Date *"),
                            element("input", { type: "date", required: true, value: newCertIssueDate, onChange: (e) => setNewCertIssueDate(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" })),
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Expiry Date"),
                            element("input", { type: "date", value: newCertExpiryDate, onChange: (e) => setNewCertExpiryDate(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" }))),
                    element("button", { type: "submit", disabled: submittingCert, className: "w-full mt-2 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white font-bold text-xs rounded-lg shadow transition-all disabled:opacity-50" }, submittingCert ? 'Recording...' : 'Add Certification Record'))),
            element("div", { className: "lg:col-span-2 bg-white p-6 rounded-2xl border border-slate-200 shadow-sm space-y-4" },
                element("h3", { className: "text-sm font-bold text-slate-900 flex items-center justify-between" },
                    element("span", null, "Certification Compliance Overview"),
                    element("span", { className: "text-xs text-slate-500 font-normal" }, "Active workers with validated credentials")),
                element("div", { className: "space-y-3" }, workers.map((w) => (element("div", { key: w.id, className: "p-3.5 bg-slate-50 rounded-xl border border-slate-200 flex items-center justify-between" },
                    element("div", null,
                        element("p", { className: "font-bold text-slate-900 text-xs" },
                            w.fullName,
                            " (",
                            w.workerCode,
                            ")"),
                        element("p", { className: "text-[11px] text-slate-500" },
                            w.jobRole.replace(/_/g, ' '),
                            " \u2022 ",
                            w.vendorName)),
                    element("div", { className: "flex items-center gap-2" },
                        element("span", { className: "px-2.5 py-1 bg-emerald-100 text-emerald-800 text-xs font-bold rounded" },
                            w.activeCertificationsCount,
                            " Valid Certs"),
                        w.expiredCertificationsCount > 0 && (element("span", { className: "px-2.5 py-1 bg-red-100 text-red-800 text-xs font-bold rounded animate-pulse" },
                            w.expiredCertificationsCount,
                            " Expired")),
                        element("button", { onClick: () => handleOpenWorkerModal(w.id), className: "px-2.5 py-1 bg-white border border-slate-300 hover:bg-slate-100 text-slate-700 rounded text-xs font-semibold" }, "Inspect"))))))))),
        activeTab === 'assignments' && (element("div", { className: "grid grid-cols-1 lg:grid-cols-3 gap-6" },
            element("div", { className: "lg:col-span-1 bg-white p-6 rounded-2xl border border-slate-200 shadow-sm space-y-4" },
                element("h3", { className: "text-sm font-bold text-slate-900 flex items-center gap-2" },
                    element(MapPin, { className: "w-4 h-4 text-indigo-600" }),
                    "Assign Worker to Work Zone"),
                element("p", { className: "text-xs text-slate-500" }, "Allocates approved workers to authorized project work packages."),
                element("form", { onSubmit: handleAssignWorker, className: "space-y-3 pt-2" },
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Approved Worker *"),
                        element("select", { required: true, value: assignWorkerId, onChange: (e) => setAssignWorkerId(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" },
                            element("option", { value: "" }, "Select Worker..."),
                            workers.filter(w => w.currentStatus === 'APPROVED' || w.currentStatus === 'ASSIGNED').map((w) => (element("option", { key: w.id, value: w.id },
                                w.fullName,
                                " (",
                                w.workerCode,
                                ") - ",
                                w.jobRole))))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Project *"),
                        element("select", { required: true, value: assignProjId, onChange: (e) => {
                                setAssignProjId(e.target.value);
                                loadZonesForProject(e.target.value);
                            }, className: "w-full text-xs rounded-lg border border-slate-300 p-2" },
                            element("option", { value: "" }, "Select Project..."),
                            projects.map((p) => (element("option", { key: p.id, value: p.id },
                                p.projectName,
                                " (",
                                p.projectCode,
                                ")"))))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Work Zone *"),
                        element("select", { required: true, value: assignZoneId, onChange: (e) => setAssignZoneId(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" },
                            element("option", { value: "" }, "Select Work Zone..."),
                            workZones.map((z) => (element("option", { key: z.id, value: z.id },
                                z.zoneName,
                                " (",
                                z.zoneCode,
                                ")"))))),
                    element("div", { className: "grid grid-cols-2 gap-2" },
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Start Date *"),
                            element("input", { type: "date", required: true, value: assignStartDate, onChange: (e) => setAssignStartDate(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" })),
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "End Date *"),
                            element("input", { type: "date", required: true, value: assignEndDate, onChange: (e) => setAssignEndDate(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" }))),
                    element("button", { type: "submit", disabled: submittingAssign, className: "w-full mt-2 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white font-bold text-xs rounded-lg shadow transition-all disabled:opacity-50" }, submittingAssign ? 'Assigning...' : 'Confirm Zone Assignment'))),
            element("div", { className: "lg:col-span-2 bg-white p-6 rounded-2xl border border-slate-200 shadow-sm space-y-4" },
                element("h3", { className: "text-sm font-bold text-slate-900" }, "Active Zone Assignments"),
                element("div", { className: "space-y-3" },
                    workers.filter(w => w.activeWorkZoneName).map((w) => (element("div", { key: w.id, className: "p-4 bg-slate-50 rounded-xl border border-slate-200 flex items-center justify-between text-xs" },
                        element("div", null,
                            element("h4", { className: "font-bold text-slate-900" },
                                w.fullName,
                                " (",
                                w.workerCode,
                                ")"),
                            element("p", { className: "text-slate-600 mt-0.5" },
                                element("strong", null, "Zone:"),
                                " ",
                                w.activeWorkZoneName,
                                " \u2022 ",
                                element("strong", null, "Project:"),
                                " ",
                                w.activeProjectName),
                            element("p", { className: "text-slate-500 font-mono text-[11px] mt-0.5" },
                                "Contractor: ",
                                w.vendorName)),
                        element("span", { className: "px-2.5 py-1 bg-cyan-100 text-cyan-800 font-bold rounded-full" }, "ACTIVE ALLOCATION")))),
                    workers.filter(w => w.activeWorkZoneName).length === 0 && (element("p", { className: "text-xs text-slate-400 italic text-center py-8" }, "No workers currently allocated to active work zones.")))))),
        activeTab === 'site-access' && (element("div", { className: "grid grid-cols-1 lg:grid-cols-3 gap-6" },
            element("div", { className: "lg:col-span-1 bg-white p-6 rounded-2xl border border-slate-200 shadow-sm space-y-4" },
                element("h3", { className: "text-sm font-bold text-slate-900 flex items-center gap-2" },
                    element(QrCode, { className: "w-5 h-5 text-indigo-600" }),
                    "Gate Terminal Access Scanner"),
                element("p", { className: "text-xs text-slate-500" }, "Scan worker QR code or enter Worker ID (e.g. INF-WRK-2026-000001) to verify approval, assignment, and certifications."),
                element("form", { onSubmit: handleGateScan, className: "space-y-3 pt-2" },
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Target Project Site *"),
                        element("select", { required: true, value: selectedScanProject, onChange: (e) => {
                                setSelectedScanProject(e.target.value);
                                loadZonesForProject(e.target.value);
                            }, className: "w-full text-xs rounded-lg border border-slate-300 p-2" }, projects.map((p) => (element("option", { key: p.id, value: p.id },
                            p.projectName,
                            " (",
                            p.projectCode,
                            ")"))))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Work Zone (Optional)"),
                        element("select", { value: selectedScanZone, onChange: (e) => setSelectedScanZone(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" },
                            element("option", { value: "" }, "Any authorized zone on project"),
                            workZones.map((z) => (element("option", { key: z.id, value: z.id },
                                z.zoneName,
                                " (",
                                z.zoneCode,
                                ")"))))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "QR Code Data / Worker ID *"),
                        element("div", { className: "relative" },
                            element("input", { type: "text", required: true, value: scannerInput, onChange: (e) => setScannerInput(e.target.value), placeholder: "Scan QR or enter INF-WRK-2026-XXXXXX", className: "w-full text-xs font-mono rounded-lg border border-slate-300 p-2.5 pr-8 focus:ring-2 focus:ring-indigo-500" }),
                            element(QrCode, { className: "w-4 h-4 text-slate-400 absolute right-2.5 top-1/2 -translate-y-1/2" }))),
                    element("button", { type: "submit", disabled: scanning, className: "w-full mt-2 py-3 bg-indigo-600 hover:bg-indigo-700 text-white font-bold text-xs rounded-xl shadow-md transition-all flex items-center justify-center gap-2" },
                        element(LogIn, { className: "w-4 h-4" }),
                        scanning ? 'Verifying Credentials...' : 'Verify & Record Site Entry')),
                scanResult && (element("div", { className: `mt-4 p-4 rounded-xl border text-xs leading-relaxed ${scanResult.allowed
                        ? 'bg-emerald-50 border-emerald-300 text-emerald-900'
                        : 'bg-red-50 border-red-300 text-red-900'}` },
                    element("div", { className: "flex items-center gap-2 font-bold text-sm mb-1" }, scanResult.allowed ? (element(Fragment, null,
                        element(CheckCircle2, { className: "w-5 h-5 text-emerald-600" }),
                        element("span", null, "ENTRY ALLOWED"))) : (element(Fragment, null,
                        element(XCircle, { className: "w-5 h-5 text-red-600" }),
                        element("span", null, "ENTRY BLOCKED")))),
                    element("p", { className: "font-medium" }, scanResult.humanReadableReason),
                    element("div", { className: "mt-2 pt-2 border-t border-slate-200/60 font-mono text-[11px] space-y-0.5" },
                        element("p", null,
                            "Worker: ",
                            scanResult.fullName,
                            " (",
                            scanResult.workerCode,
                            ")"),
                        element("p", null,
                            "Contractor: ",
                            scanResult.vendorName),
                        scanResult.projectName && element("p", null,
                            "Project: ",
                            scanResult.projectName))))),
            element("div", { className: "lg:col-span-2 bg-white p-6 rounded-2xl border border-slate-200 shadow-sm space-y-4" },
                element("div", { className: "flex items-center justify-between border-b border-slate-200 pb-3" },
                    element("div", null,
                        element("h3", { className: "text-sm font-bold text-slate-900" }, "Currently On-Site Workers"),
                        element("p", { className: "text-xs text-slate-500" }, "Live active sessions awaiting gate exit")),
                    element("span", { className: "px-3 py-1 bg-blue-100 text-blue-800 font-bold text-xs rounded-full" },
                        headcount?.totalCheckedIn || 0,
                        " On-Site")),
                element("div", { className: "space-y-3" },
                    (headcount?.activePersonnel || []).map((p) => (element("div", { key: p.id, className: "p-4 bg-slate-50 rounded-xl border border-slate-200 flex items-center justify-between text-xs hover:shadow-sm transition-all" },
                        element("div", { className: "flex items-center gap-3" },
                            element("div", { className: "w-9 h-9 rounded-lg bg-blue-100 text-blue-800 font-bold flex items-center justify-center text-xs flex-shrink-0" }, p.workerName.charAt(0)),
                            element("div", null,
                                element("h4", { className: "font-bold text-slate-900" }, p.workerName),
                                element("p", { className: "text-[11px] text-slate-500 font-mono" },
                                    p.workerCode,
                                    " \u2022 ",
                                    p.workerRole,
                                    " \u2022 ",
                                    p.vendorName),
                                element("p", { className: "text-[11px] text-blue-700 mt-0.5" },
                                    "Checked In: ",
                                    new Date(p.entryTime).toLocaleTimeString(),
                                    " (",
                                    p.workZoneName || 'General Zone',
                                    ")"))),
                        element("button", { onClick: () => handleCheckOut(p.id), className: "px-3.5 py-1.5 bg-white border border-slate-300 hover:bg-slate-100 text-slate-800 text-xs font-bold rounded-lg shadow-sm flex items-center gap-1.5 transition-colors" },
                            element(LogOut, { className: "w-3.5 h-3.5 text-slate-500" }),
                            "Record Exit")))),
                    (!headcount || headcount.activePersonnel?.length === 0) && (element("div", { className: "py-12 text-center text-slate-400" },
                        element(Activity, { className: "w-8 h-8 mx-auto mb-2 opacity-50" }),
                        element("p", { className: "text-sm" }, "No workers currently checked in on this site."))))))),
        activeTab === 'emergency-headcount' && (element("div", { className: "space-y-6" },
            element("div", { className: "bg-red-500 text-white p-6 rounded-2xl shadow-lg flex flex-col sm:flex-row items-center justify-between gap-4" },
                element("div", { className: "flex items-center gap-3" },
                    element("div", { className: "p-3 bg-white/20 rounded-xl" },
                        element(AlertTriangle, { className: "w-8 h-8 text-white" })),
                    element("div", null,
                        element("span", { className: "text-xs font-mono uppercase tracking-widest text-red-200" }, "Emergency Protocol Active"),
                        element("h2", { className: "text-2xl font-black" }, "Live Emergency Workforce Headcount"),
                        element("p", { className: "text-xs text-red-100 mt-1" }, "Real-time roll-call verified against server timestamps and confirmed site entry records."))),
                element("div", { className: "flex items-center gap-3" },
                    element("button", { onClick: () => window.print(), className: "px-4 py-2 bg-white text-red-700 font-bold text-xs rounded-xl shadow hover:bg-red-50 flex items-center gap-2 transition-all" },
                        element(Printer, { className: "w-4 h-4" }),
                        "Print Emergency Roll-Call"))),
            element("div", { className: "grid grid-cols-1 md:grid-cols-3 gap-4" },
                element("div", { className: "bg-white p-5 rounded-xl border border-slate-200 shadow-sm" },
                    element("span", { className: "text-xs font-bold text-slate-500 uppercase" }, "Total Personnel Present"),
                    element("p", { className: "text-3xl font-black text-slate-900 mt-1" }, headcount?.totalCheckedIn || 0)),
                element("div", { className: "bg-white p-5 rounded-xl border border-slate-200 shadow-sm" },
                    element("span", { className: "text-xs font-bold text-slate-500 uppercase" }, "Active Work Zones"),
                    element("p", { className: "text-3xl font-black text-indigo-600 mt-1" }, Object.keys(headcount?.workersByWorkZone || {}).length)),
                element("div", { className: "bg-white p-5 rounded-xl border border-slate-200 shadow-sm" },
                    element("span", { className: "text-xs font-bold text-slate-500 uppercase" }, "Active Contractors Present"),
                    element("p", { className: "text-3xl font-black text-emerald-600 mt-1" }, Object.keys(headcount?.workersByVendor || {}).length))),
            element("div", { className: "bg-white rounded-2xl border border-slate-200 shadow-sm overflow-hidden" },
                element("div", { className: "p-4 bg-slate-50 border-b border-slate-200 flex items-center justify-between" },
                    element("h3", { className: "text-sm font-bold text-slate-900" }, "Personnel Roster on Site"),
                    element("span", { className: "text-xs font-mono text-slate-500" },
                        "As of: ",
                        new Date().toLocaleTimeString())),
                element("div", { className: "overflow-x-auto" },
                    element("table", { className: "w-full text-left text-xs" },
                        element("thead", { className: "bg-slate-100/60 text-slate-600 font-bold uppercase" },
                            element("tr", null,
                                element("th", { className: "py-3 px-4" }, "Worker Code & Name"),
                                element("th", { className: "py-3 px-4" }, "Role"),
                                element("th", { className: "py-3 px-4" }, "Contractor"),
                                element("th", { className: "py-3 px-4" }, "Work Zone"),
                                element("th", { className: "py-3 px-4" }, "Entry Time"),
                                element("th", { className: "py-3 px-4 text-right" }, "Emergency Status"))),
                        element("tbody", { className: "divide-y divide-slate-100" },
                            (headcount?.activePersonnel || []).map((p) => (element("tr", { key: p.id, className: "hover:bg-slate-50" },
                                element("td", { className: "py-3 px-4 font-bold text-slate-900" },
                                    p.workerName,
                                    " (",
                                    p.workerCode,
                                    ")"),
                                element("td", { className: "py-3 px-4" }, p.workerRole),
                                element("td", { className: "py-3 px-4" }, p.vendorName),
                                element("td", { className: "py-3 px-4" }, p.workZoneName || 'General Site'),
                                element("td", { className: "py-3 px-4 font-mono" }, new Date(p.entryTime).toLocaleTimeString()),
                                element("td", { className: "py-3 px-4 text-right" },
                                    element("span", { className: "px-2.5 py-1 bg-red-100 text-red-800 font-bold rounded-full text-[10px]" }, "ON SITE"))))),
                            (!headcount || headcount.activePersonnel?.length === 0) && (element("tr", null,
                                element("td", { colSpan: 6, className: "py-8 text-center text-slate-400" }, "Zero personnel recorded on site."))))))))),
        activeTab === 'safety' && (element("div", { className: "grid grid-cols-1 lg:grid-cols-3 gap-6" },
            element("div", { className: "lg:col-span-1 bg-white p-6 rounded-2xl border border-slate-200 shadow-sm space-y-4" },
                element("h3", { className: "text-sm font-bold text-slate-900 flex items-center gap-2" },
                    element(AlertCircle, { className: "w-4 h-4 text-red-600" }),
                    "Report Site Safety Event"),
                element("p", { className: "text-xs text-slate-500" }, "Log PPE violations, equipment misuse, near-misses, or accidents."),
                element("form", { onSubmit: handleReportIncident, className: "space-y-3 pt-2" },
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Project Site *"),
                        element("select", { required: true, value: newIncidentProj, onChange: (e) => setNewIncidentProj(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" }, projects.map((p) => (element("option", { key: p.id, value: p.id },
                            p.projectName,
                            " (",
                            p.projectCode,
                            ")"))))),
                    element("div", { className: "grid grid-cols-2 gap-2" },
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Incident Type *"),
                            element("select", { value: newIncidentType, onChange: (e) => setNewIncidentType(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" },
                                element("option", { value: "SAFETY_VIOLATION" }, "Safety Violation"),
                                element("option", { value: "MISSING_PPE" }, "Missing Mandatory PPE"),
                                element("option", { value: "UNAUTHORIZED_ACCESS" }, "Unauthorized Site Access"),
                                element("option", { value: "EQUIPMENT_MISUSE" }, "Equipment Misuse"),
                                element("option", { value: "NEAR_MISS" }, "Near Miss Event"),
                                element("option", { value: "ACCIDENT" }, "Accident / Injury"))),
                        element("div", null,
                            element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Severity *"),
                            element("select", { value: newIncidentSeverity, onChange: (e) => setNewIncidentSeverity(e.target.value), className: "w-full text-xs rounded-lg border border-slate-300 p-2" },
                                element("option", { value: "LOW" }, "Low"),
                                element("option", { value: "MEDIUM" }, "Medium"),
                                element("option", { value: "HIGH" }, "High"),
                                element("option", { value: "CRITICAL" }, "Critical")))),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Description *"),
                        element("textarea", { required: true, rows: 3, value: newIncidentDesc, onChange: (e) => setNewIncidentDesc(e.target.value), placeholder: "Describe location, unsafe action, equipment involved, and risk factors...", className: "w-full text-xs rounded-lg border border-slate-300 p-2" })),
                    element("div", null,
                        element("label", { className: "block text-[11px] font-bold text-slate-700 mb-1" }, "Immediate Action Taken"),
                        element("input", { type: "text", value: newIncidentAction, onChange: (e) => setNewIncidentAction(e.target.value), placeholder: "e.g. Work stopped, PPE re-issued, worker escorted out...", className: "w-full text-xs rounded-lg border border-slate-300 p-2" })),
                    element("button", { type: "submit", disabled: submittingIncident, className: "w-full mt-2 py-2.5 bg-red-600 hover:bg-red-700 text-white font-bold text-xs rounded-lg shadow transition-all disabled:opacity-50" }, submittingIncident ? 'Logging Incident...' : 'Submit Incident Report'))),
            element("div", { className: "lg:col-span-2 bg-white p-6 rounded-2xl border border-slate-200 shadow-sm space-y-4" },
                element("h3", { className: "text-sm font-bold text-slate-900" }, "Recorded Incident Log"),
                element("div", { className: "space-y-3" },
                    incidents.map((inc) => (element("div", { key: inc.id, className: "p-4 bg-slate-50 rounded-xl border border-slate-200 space-y-2 text-xs" },
                        element("div", { className: "flex items-start justify-between" },
                            element("div", null,
                                element("span", { className: "font-bold text-red-900 font-mono text-sm" }, inc.incidentReference),
                                element("span", { className: "ml-2 font-semibold text-slate-800" }, inc.incidentType.replace(/_/g, ' ')),
                                element("p", { className: "text-slate-500 text-[11px]" },
                                    "Project: ",
                                    inc.projectName || 'Site',
                                    " \u2022 Reported by: ",
                                    inc.reportedByName,
                                    " \u2022 ",
                                    new Date(inc.reportedAt).toLocaleDateString())),
                            element("span", { className: `px-2 py-0.5 font-bold rounded ${inc.severity === 'CRITICAL' ? 'bg-red-200 text-red-900' :
                                    inc.severity === 'HIGH' ? 'bg-orange-100 text-orange-900' :
                                        inc.severity === 'MEDIUM' ? 'bg-amber-100 text-amber-900' : 'bg-slate-200 text-slate-800'}` }, inc.severity)),
                        element("p", { className: "text-slate-700" }, inc.description),
                        inc.immediateActionTaken && (element("p", { className: "text-indigo-900 bg-indigo-50/70 p-2 rounded-lg text-[11px]" },
                            element("strong", null, "Action:"),
                            " ",
                            inc.immediateActionTaken)),
                        inc.resolution && (element("p", { className: "text-emerald-900 bg-emerald-50/70 p-2 rounded-lg text-[11px]" },
                            element("strong", null, "Resolution:"),
                            " ",
                            inc.resolution))))),
                    incidents.length === 0 && (element("p", { className: "text-xs text-slate-400 italic text-center py-8" }, "Zero safety incidents reported.")))))),
        activeTab === 'attendance' && (element("div", { className: "bg-white rounded-2xl border border-slate-200 shadow-sm overflow-hidden" },
            element("div", { className: "p-4 bg-slate-50 border-b border-slate-200 flex items-center justify-between" },
                element("h3", { className: "text-sm font-bold text-slate-900" }, "Historical Gate Attendance Log"),
                element("span", { className: "text-xs text-slate-500" }, "Entry/exit timestamps with recording officer attribution")),
            element("div", { className: "overflow-x-auto" },
                element("table", { className: "w-full text-left text-xs" },
                    element("thead", { className: "bg-slate-100/60 text-slate-600 font-bold uppercase" },
                        element("tr", null,
                            element("th", { className: "py-3 px-4" }, "Worker Code & Name"),
                            element("th", { className: "py-3 px-4" }, "Contractor"),
                            element("th", { className: "py-3 px-4" }, "Project & Zone"),
                            element("th", { className: "py-3 px-4" }, "Entry Time"),
                            element("th", { className: "py-3 px-4" }, "Exit Time"),
                            element("th", { className: "py-3 px-4" }, "Gate Decision"),
                            element("th", { className: "py-3 px-4" }, "Recording Officer"))),
                    element("tbody", { className: "divide-y divide-slate-100" },
                        attendanceLogs.map((log) => (element("tr", { key: log.id, className: "hover:bg-slate-50" },
                            element("td", { className: "py-3 px-4 font-bold text-slate-900" },
                                log.workerName,
                                " (",
                                log.workerCode,
                                ")"),
                            element("td", { className: "py-3 px-4" }, log.vendorName),
                            element("td", { className: "py-3 px-4" },
                                log.projectName || 'Site',
                                " (",
                                log.workZoneName || 'General',
                                ")"),
                            element("td", { className: "py-3 px-4 font-mono" }, new Date(log.entryTime).toLocaleString()),
                            element("td", { className: "py-3 px-4 font-mono" }, log.exitTime ? new Date(log.exitTime).toLocaleString() : element("span", { className: "text-blue-600 font-bold" }, "On Site")),
                            element("td", { className: "py-3 px-4" },
                                element("span", { className: `px-2 py-0.5 rounded font-bold text-[10px] ${log.accessStatus === 'ALLOW_ENTRY' ? 'bg-emerald-100 text-emerald-800' : 'bg-red-100 text-red-800'}` }, log.accessStatus)),
                            element("td", { className: "py-3 px-4 text-slate-500" }, log.recordingOfficerName)))),
                        attendanceLogs.length === 0 && (element("tr", null,
                            element("td", { colSpan: 7, className: "py-8 text-center text-slate-400" }, "No attendance log records available.")))))))),
        selectedWorkerDetail && (element(WorkerDetailModal, { worker: selectedWorkerDetail, onClose: () => setSelectedWorkerDetail(null), onRefresh: () => {
                refreshData();
                handleOpenWorkerModal(selectedWorkerDetail.id);
            } }))));
};
