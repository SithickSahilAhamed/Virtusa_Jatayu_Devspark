import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";

import { routeParams, routeNavigate, Link } from '../navigation';
import { ArrowLeft, Building2, ShieldCheck, History, RefreshCw, AlertCircle, Edit, FolderKanban, CheckCircle2, AlertTriangle } from "../icons";
import { PageContainer } from '../components/layout/PageContainer';
import { PageHeader } from '../components/common/PageHeader';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';
import { vendorService } from '../services/vendorService';

const ALL_CATEGORIES = [
    'TRENCHING',
    'UNDERGROUND_CABLE_INSTALLATION',
    'BACKFILLING',
    'ROAD_RESURFACING',
    'FINAL_INSPECTION',
    'OTHER',
];
export const VendorDetailPage = () => {
    const { id } = routeParams();
    const navigate = routeNavigate();
    const { user } = authState();
    const [vendor, setVendor] = localSignal(null);
    const [loading, setLoading] = localSignal(true);
    const [error, setError] = localSignal(null);
    // Status transition modal
    const [isStatusModalOpen, setIsStatusModalOpen] = localSignal(false);
    const [targetStatus, setTargetStatus] = localSignal('ACTIVE');
    const [statusReason, setStatusReason] = localSignal('');
    const [statusSubmitting, setStatusSubmitting] = localSignal(false);
    // Edit modal
    const [isEditModalOpen, setIsEditModalOpen] = localSignal(false);
    const [editForm, setEditForm] = localSignal({
        companyName: '',
        contactPerson: '',
        email: '',
        phoneNumber: '',
        alternatePhone: '',
        addressLine: '',
        city: '',
        district: '',
        state: '',
        pincode: '',
        gstNumber: '',
        registrationNumber: '',
        serviceCategories: [],
    });
    const [editSubmitting, setEditSubmitting] = localSignal(false);
    const applyVendorData = stable((data) => {
        setVendor(data);
        setEditForm({
            companyName: data.companyName,
            contactPerson: data.contactPerson,
            email: data.email,
            phoneNumber: data.phoneNumber,
            alternatePhone: data.alternatePhone || '',
            addressLine: data.addressLine || '',
            city: data.city || '',
            district: data.district || '',
            state: data.state || '',
            pincode: data.pincode,
            gstNumber: data.gstNumber || '',
            registrationNumber: data.registrationNumber || '',
            serviceCategories: data.serviceCategories,
        });
    }, []);
    const fetchVendorDetails = stable(async () => {
        if (!id)
            return;
        try {
            setLoading(true);
            setError(null);
            const data = await vendorService.getVendorById(id);
            applyVendorData(data);
        }
        catch (err) {
            const msg = err instanceof Error ? err.message : 'Failed to retrieve vendor profile';
            setError(msg);
        }
        finally {
            setLoading(false);
        }
    }, [id, applyVendorData]);
    observe(() => {
        fetchVendorDetails();
    }, [fetchVendorDetails]);
    const isAdmin = user?.role === 'PLATFORM_ADMIN';
    const isOwnVendor = user?.role === 'VENDOR' && vendor?.userId === user?.id;
    const canEdit = isAdmin || isOwnVendor;
    const handleOpenStatusModal = (status) => {
        setTargetStatus(status);
        setStatusReason('');
        setIsStatusModalOpen(true);
    };
    const handleStatusSubmit = async (e) => {
        e.preventDefault();
        if (!id)
            return;
        try {
            setStatusSubmitting(true);
            await vendorService.updateVendorStatus(id, {
                status: targetStatus,
                reason: statusReason,
            });
            setIsStatusModalOpen(false);
            setStatusReason('');
            await fetchVendorDetails();
        }
        catch (err) {
            alert(err instanceof Error ? err.message : 'Failed to change vendor status');
        }
        finally {
            setStatusSubmitting(false);
        }
    };
    const handleEditSubmit = async (e) => {
        e.preventDefault();
        if (!id)
            return;
        try {
            setEditSubmitting(true);
            await vendorService.updateVendor(id, editForm);
            setIsEditModalOpen(false);
            await fetchVendorDetails();
        }
        catch (err) {
            alert(err instanceof Error ? err.message : 'Failed to update vendor');
        }
        finally {
            setEditSubmitting(false);
        }
    };
    const toggleCategory = (cat) => {
        setEditForm((prev) => {
            const exists = prev.serviceCategories.includes(cat);
            if (exists) {
                return { ...prev, serviceCategories: prev.serviceCategories.filter((c) => c !== cat) };
            }
            else {
                return { ...prev, serviceCategories: [...prev.serviceCategories, cat] };
            }
        });
    };
    if (loading) {
        return (element(PageContainer, null,
            element("div", { className: "flex flex-col items-center justify-center py-20 text-ink-muted" },
                element(RefreshCw, { className: "w-8 h-8 animate-spin text-blue-600 mb-3" }),
                element("p", { className: "text-sm font-medium" }, "Loading vendor dossier..."))));
    }
    if (error || !vendor) {
        return (element(PageContainer, null,
            element("div", { className: "bg-red-50 border border-red-200 rounded-xl p-6 text-center max-w-lg mx-auto mt-10" },
                element(AlertCircle, { className: "w-10 h-10 text-red-500 mx-auto mb-3" }),
                element("h2", { className: "text-base font-bold text-red-900 mb-1" }, "Access Restricted"),
                element("p", { className: "text-xs text-red-700 mb-4" }, error || 'Vendor record not accessible under current session privileges.'),
                element("button", { onClick: () => navigate('/vendors'), className: "px-4 py-2 bg-[#2563EB] text-white shadow-[0_2px_8px_rgba(37,99,235,0.22)] rounded-lg text-xs font-semibold hover:bg-[#1D4ED8]" }, "Return to Vendors"))));
    }
    return (element(PageContainer, null,
        element("div", { className: "mb-4" },
            element(Link, { to: "/vendors", className: "inline-flex items-center gap-1.5 text-xs font-medium text-ink-muted hover:text-blue-600 transition-colors" },
                element(ArrowLeft, { className: "w-3.5 h-3.5" }),
                element("span", null, "Back to Certified Contractors"))),
        element(PageHeader, { title: vendor.companyName, subtitle: `Empanelled Infrastructure Contractor • Registered ${new Date(vendor.createdAt).toLocaleDateString()}`, badge: element("div", { className: "flex items-center gap-2" },
                element("span", { className: "px-2.5 py-1 text-xs font-mono font-bold bg-blue-50 text-blue-800 rounded-md border border-blue-200" }, vendor.vendorCode),
                element(StatusBadge, { status: vendor.status, size: "sm" })), actions: element("div", { className: "flex flex-wrap items-center gap-2" },
                canEdit && (element("button", { onClick: () => setIsEditModalOpen(true), className: "flex items-center gap-1.5 px-3 py-1.5 bg-white border border-slate-300 text-ink-primary rounded-lg text-xs font-semibold hover:bg-slate-50 transition-all shadow-sm" },
                    element(Edit, { className: "w-3.5 h-3.5 text-ink-muted" }),
                    element("span", null, "Edit Profile"))),
                isAdmin && vendor.status === 'PENDING_VERIFICATION' && (element("button", { onClick: () => handleOpenStatusModal('ACTIVE'), className: "flex items-center gap-1.5 px-3.5 py-1.5 bg-emerald-600 text-white rounded-lg text-xs font-semibold hover:bg-emerald-700 transition-all shadow-sm" },
                    element(CheckCircle2, { className: "w-3.5 h-3.5" }),
                    element("span", null, "Approve & Activate"))),
                isAdmin && vendor.status === 'ACTIVE' && (element("button", { onClick: () => handleOpenStatusModal('SUSPENDED'), className: "flex items-center gap-1.5 px-3 py-1.5 bg-amber-600 text-white rounded-lg text-xs font-semibold hover:bg-amber-700 transition-all shadow-sm" },
                    element(AlertTriangle, { className: "w-3.5 h-3.5" }),
                    element("span", null, "Suspend Vendor"))),
                isAdmin && vendor.status === 'SUSPENDED' && (element("button", { onClick: () => handleOpenStatusModal('ACTIVE'), className: "flex items-center gap-1.5 px-3.5 py-1.5 bg-emerald-600 text-white rounded-lg text-xs font-semibold hover:bg-emerald-700 transition-all shadow-sm" },
                    element(CheckCircle2, { className: "w-3.5 h-3.5" }),
                    element("span", null, "Re-activate Vendor")))) }),
        element("div", { className: "grid grid-cols-1 lg:grid-cols-3 gap-6 mb-8" },
            element("div", { className: "lg:col-span-2 space-y-6" },
                element("div", { className: "bg-white rounded-xl p-5 border border-surface-border shadow-card" },
                    element("h3", { className: "text-sm font-bold text-ink-primary mb-4 flex items-center gap-2" },
                        element(Building2, { className: "w-4 h-4 text-blue-600" }),
                        element("span", null, "Corporate & Registration Details")),
                    element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-4 text-xs" },
                        element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                            element("span", { className: "text-ink-muted block text-[11px]" }, "Primary Representative"),
                            element("span", { className: "font-bold text-ink-primary mt-0.5 block" }, vendor.contactPerson)),
                        element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                            element("span", { className: "text-ink-muted block text-[11px]" }, "Business Email"),
                            element("span", { className: "font-semibold text-ink-primary mt-0.5 block" }, vendor.email)),
                        element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                            element("span", { className: "text-ink-muted block text-[11px]" }, "Contact Phone"),
                            element("span", { className: "font-semibold text-ink-primary mt-0.5 block" },
                                vendor.phoneNumber,
                                " ",
                                vendor.alternatePhone && `• Alt: ${vendor.alternatePhone}`)),
                        element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                            element("span", { className: "text-ink-muted block text-[11px]" }, "Business PIN Code"),
                            element("span", { className: "font-mono font-bold text-blue-700 mt-0.5 block" }, vendor.pincode)),
                        element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                            element("span", { className: "text-ink-muted block text-[11px]" }, "GST Identification"),
                            element("span", { className: "font-mono font-semibold text-ink-primary mt-0.5 block" }, vendor.gstNumber || 'Not provided')),
                        element("div", { className: "p-3 bg-slate-50 rounded-lg" },
                            element("span", { className: "text-ink-muted block text-[11px]" }, "Registration / CIN"),
                            element("span", { className: "font-mono font-semibold text-ink-primary mt-0.5 block" }, vendor.registrationNumber || 'Not provided'))),
                    element("div", { className: "mt-4 p-3 bg-slate-50 rounded-lg text-xs" },
                        element("span", { className: "text-ink-muted block text-[11px]" }, "Registered Business Address"),
                        element("span", { className: "font-medium text-ink-primary mt-0.5 block" },
                            [vendor.addressLine, vendor.city, vendor.district, vendor.state].filter(Boolean).join(', '),
                            " - ",
                            vendor.pincode)),
                    element("div", { className: "mt-4 pt-4 border-t border-slate-100" },
                        element("span", { className: "text-xs font-semibold text-ink-primary block mb-2" }, "Qualified Service Categories"),
                        element("div", { className: "flex flex-wrap gap-1.5" }, vendor.serviceCategories.map((cat) => (element("span", { key: cat, className: "px-2.5 py-1 rounded-md text-xs font-semibold bg-blue-50 text-blue-800 border border-blue-200" }, cat.replace(/_/g, ' '))))))),
                element("div", { className: "bg-white rounded-xl p-5 border border-surface-border shadow-card" },
                    element("h3", { className: "text-sm font-bold text-ink-primary mb-3 flex items-center gap-2" },
                        element(FolderKanban, { className: "w-4 h-4 text-blue-600" }),
                        element("span", null,
                            "Active Project Associations (",
                            vendor.associatedProjects.length,
                            ")")),
                    vendor.associatedProjects.length === 0 ? (element("div", { className: "py-8 text-center bg-slate-50 rounded-lg border border-slate-200" },
                        element(FolderKanban, { className: "w-8 h-8 text-ink-muted mx-auto mb-2 opacity-50" }),
                        element("p", { className: "text-xs font-semibold text-ink-primary" }, "No Active Project Associations"),
                        element("p", { className: "text-[11px] text-ink-muted mt-0.5" }, "This contractor is not currently associated with any infrastructure corridor."))) : (element("div", { className: "divide-y divide-slate-100 border border-slate-200 rounded-lg overflow-hidden" }, vendor.associatedProjects.map((proj) => (element("div", { key: proj.associationId, className: "p-3.5 bg-white hover:bg-slate-50 transition-colors flex items-center justify-between gap-3" },
                        element("div", null,
                            element("div", { className: "flex items-center gap-2" },
                                element(Link, { to: `/projects/${proj.projectId}`, className: "font-bold text-sm text-ink-primary hover:text-blue-600 transition-colors" }, proj.projectName),
                                element("span", { className: "font-mono text-[10px] font-bold text-blue-700 bg-blue-50 px-1.5 py-0.5 rounded border border-blue-200" }, proj.projectCode),
                                element("span", { className: `px-2 py-0.5 rounded text-[10px] font-bold ${proj.associationStatus === 'ACTIVE'
                                        ? 'bg-emerald-50 text-emerald-700 border border-emerald-200'
                                        : 'bg-slate-100 text-slate-500 border border-slate-200'}` }, proj.associationStatus)),
                            element("p", { className: "text-[11px] text-ink-muted mt-0.5" },
                                "Region: ",
                                proj.region,
                                ", ",
                                proj.state,
                                " \u2022 Schedule: ",
                                proj.startDate,
                                " \u2192 ",
                                proj.targetEndDate),
                            proj.notes && (element("p", { className: "text-[11px] text-ink-secondary italic mt-1" },
                                "\"",
                                proj.notes,
                                "\""))),
                        element(Link, { to: `/projects/${proj.projectId}`, className: "px-2.5 py-1 text-xs font-semibold text-blue-700 bg-blue-50 border border-blue-200 rounded-lg hover:bg-blue-100 transition-colors" }, "View Corridor")))))))),
            element("div", { className: "space-y-6" },
                element("div", { className: "bg-white rounded-xl p-5 border border-surface-border shadow-card" },
                    element("h3", { className: "text-sm font-bold text-ink-primary mb-2 flex items-center gap-2" },
                        element(ShieldCheck, { className: "w-4 h-4 text-blue-600" }),
                        element("span", null, "Performance Analytics")),
                    element("div", { className: "p-3 bg-slate-50 rounded-lg border border-slate-200 text-xs space-y-2" },
                        element("div", { className: "flex justify-between" },
                            element("span", { className: "text-ink-secondary" }, "Verification Tier"),
                            element("span", { className: "font-bold text-ink-primary" }, vendor.status)),
                        element("div", { className: "flex justify-between" },
                            element("span", { className: "text-ink-secondary" }, "Corridors Assigned"),
                            element("span", { className: "font-bold text-ink-primary" }, vendor.activeProjectsCount)),
                        element("p", { className: "text-[11px] text-ink-muted leading-relaxed pt-2 border-t border-slate-200" },
                            "Detailed on-time completion scores, photographic inspection reviews, and quality ratings will calculate dynamically upon execution of physical work assignments in ",
                            element("strong", { className: "text-blue-700" }, "Stage 5 & Stage 6"),
                            "."))),
                element("div", { className: "bg-white rounded-xl p-5 border border-surface-border shadow-card" },
                    element("h3", { className: "text-sm font-bold text-ink-primary mb-3 flex items-center gap-2" },
                        element(History, { className: "w-4 h-4 text-blue-600" }),
                        element("span", null,
                            "Audit Trail (",
                            vendor.auditTrail.length,
                            ")")),
                    vendor.auditTrail.length === 0 ? (element("p", { className: "text-xs text-ink-muted" }, "No audit entries recorded yet.")) : (element("div", { className: "space-y-3 max-h-72 overflow-y-auto pr-1" }, vendor.auditTrail.map((event) => (element("div", { key: event.id, className: "text-xs p-2.5 bg-slate-50 rounded-lg border border-slate-200" },
                        element("div", { className: "flex items-center justify-between text-[11px]" },
                            element("span", { className: "font-mono font-bold text-blue-800" }, event.eventType),
                            element("span", { className: "text-ink-muted" }, new Date(event.createdAt).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }))),
                        element("p", { className: "text-ink-primary font-medium mt-1 text-[11px]" }, event.summary),
                        event.reason && (element("p", { className: "text-ink-muted italic text-[10px] mt-0.5" },
                            "Reason: ",
                            event.reason)))))))))),
        element(Modal, { isOpen: isStatusModalOpen, onClose: () => setIsStatusModalOpen(false), title: "Update Vendor Status", subtitle: `Target State: ${targetStatus}` },
            element("form", { onSubmit: handleStatusSubmit, className: "space-y-3 text-xs" },
                element("p", { className: "text-ink-secondary" },
                    "Transitioning vendor ",
                    element("strong", null, vendor.companyName),
                    " (",
                    vendor.vendorCode,
                    ") to ",
                    element("strong", null, targetStatus),
                    "."),
                element("div", null,
                    element("label", { className: "block font-semibold text-ink-primary mb-1" }, "Reason / Justification"),
                    element("textarea", { value: statusReason, onChange: (e) => setStatusReason(e.target.value), placeholder: "e.g. Documentation verified and technical credentials approved.", rows: 3, required: true, className: "w-full px-3 py-2 border border-surface-border rounded-lg" })),
                element("div", { className: "flex justify-end gap-2 pt-2" },
                    element("button", { type: "button", onClick: () => setIsStatusModalOpen(false), className: "px-3 py-1.5 text-ink-secondary hover:text-ink-primary" }, "Cancel"),
                    element("button", { type: "submit", disabled: statusSubmitting, className: "px-4 py-1.5 bg-[#2563EB] text-white shadow-[0_2px_8px_rgba(37,99,235,0.22)] rounded-lg font-semibold hover:bg-[#1D4ED8] disabled:opacity-50" }, statusSubmitting ? 'Updating...' : `Confirm ${targetStatus}`)))),
        element(Modal, { isOpen: isEditModalOpen, onClose: () => setIsEditModalOpen(false), title: "Edit Vendor Dossier", subtitle: `Updating ${vendor.vendorCode}` },
            element("form", { onSubmit: handleEditSubmit, className: "space-y-3 text-xs max-h-[70vh] overflow-y-auto pr-1" },
                isAdmin && (element("div", null,
                    element("label", { className: "block font-semibold text-ink-primary mb-1" }, "Company Name"),
                    element("input", { type: "text", value: editForm.companyName, onChange: (e) => setEditForm({ ...editForm, companyName: e.target.value }), required: true, className: "w-full px-3 py-2 border border-surface-border rounded-lg" }))),
                element("div", { className: "grid grid-cols-2 gap-3" },
                    element("div", null,
                        element("label", { className: "block font-semibold text-ink-primary mb-1" }, "Contact Officer"),
                        element("input", { type: "text", value: editForm.contactPerson, onChange: (e) => setEditForm({ ...editForm, contactPerson: e.target.value }), required: true, className: "w-full px-3 py-2 border border-surface-border rounded-lg" })),
                    element("div", null,
                        element("label", { className: "block font-semibold text-ink-primary mb-1" }, "Email Address"),
                        element("input", { type: "email", value: editForm.email, onChange: (e) => setEditForm({ ...editForm, email: e.target.value }), required: true, className: "w-full px-3 py-2 border border-surface-border rounded-lg" }))),
                element("div", { className: "grid grid-cols-2 gap-3" },
                    element("div", null,
                        element("label", { className: "block font-semibold text-ink-primary mb-1" }, "Phone Number"),
                        element("input", { type: "text", value: editForm.phoneNumber, onChange: (e) => setEditForm({ ...editForm, phoneNumber: e.target.value }), required: true, className: "w-full px-3 py-2 border border-surface-border rounded-lg" })),
                    element("div", null,
                        element("label", { className: "block font-semibold text-ink-primary mb-1" }, "Alternate Phone"),
                        element("input", { type: "text", value: editForm.alternatePhone, onChange: (e) => setEditForm({ ...editForm, alternatePhone: e.target.value }), className: "w-full px-3 py-2 border border-surface-border rounded-lg" }))),
                element("div", null,
                    element("label", { className: "block font-semibold text-ink-primary mb-1" }, "Business Address"),
                    element("input", { type: "text", value: editForm.addressLine, onChange: (e) => setEditForm({ ...editForm, addressLine: e.target.value }), className: "w-full px-3 py-2 border border-surface-border rounded-lg" })),
                element("div", { className: "grid grid-cols-3 gap-3" },
                    element("div", null,
                        element("label", { className: "block font-semibold text-ink-primary mb-1" }, "City"),
                        element("input", { type: "text", value: editForm.city, onChange: (e) => setEditForm({ ...editForm, city: e.target.value }), className: "w-full px-3 py-2 border border-surface-border rounded-lg" })),
                    element("div", null,
                        element("label", { className: "block font-semibold text-ink-primary mb-1" }, "District"),
                        element("input", { type: "text", value: editForm.district, onChange: (e) => setEditForm({ ...editForm, district: e.target.value }), className: "w-full px-3 py-2 border border-surface-border rounded-lg" })),
                    element("div", null,
                        element("label", { className: "block font-semibold text-ink-primary mb-1" }, "PIN Code"),
                        element("input", { type: "text", value: editForm.pincode, onChange: (e) => setEditForm({ ...editForm, pincode: e.target.value }), pattern: "^[1-9][0-9]{5}$", required: true, className: "w-full px-3 py-2 border border-surface-border rounded-lg" }))),
                isAdmin && (element("div", { className: "grid grid-cols-2 gap-3" },
                    element("div", null,
                        element("label", { className: "block font-semibold text-ink-primary mb-1" }, "GST Number"),
                        element("input", { type: "text", value: editForm.gstNumber, onChange: (e) => setEditForm({ ...editForm, gstNumber: e.target.value }), className: "w-full px-3 py-2 border border-surface-border rounded-lg" })),
                    element("div", null,
                        element("label", { className: "block font-semibold text-ink-primary mb-1" }, "Registration No"),
                        element("input", { type: "text", value: editForm.registrationNumber, onChange: (e) => setEditForm({ ...editForm, registrationNumber: e.target.value }), className: "w-full px-3 py-2 border border-surface-border rounded-lg" })))),
                isAdmin && (element("div", null,
                    element("label", { className: "block font-semibold text-ink-primary mb-1" }, "Service Categories"),
                    element("div", { className: "grid grid-cols-2 gap-1.5 p-2 bg-slate-50 rounded-lg border border-slate-200" }, ALL_CATEGORIES.map((cat) => (element("label", { key: cat, className: "flex items-center gap-2 cursor-pointer text-[11px]" },
                        element("input", { type: "checkbox", checked: editForm.serviceCategories.includes(cat), onChange: () => toggleCategory(cat), className: "rounded border-slate-300 text-blue-600 focus:ring-blue-500" }),
                        element("span", null, cat.replace(/_/g, ' ')))))))),
                element("div", { className: "flex justify-end gap-2 pt-2 border-t border-slate-200" },
                    element("button", { type: "button", onClick: () => setIsEditModalOpen(false), className: "px-3 py-1.5 text-ink-secondary hover:text-ink-primary" }, "Cancel"),
                    element("button", { type: "submit", disabled: editSubmitting, className: "px-4 py-1.5 bg-[#2563EB] text-white shadow-[0_2px_8px_rgba(37,99,235,0.22)] rounded-lg font-semibold hover:bg-[#1D4ED8] disabled:opacity-50" }, editSubmitting ? 'Saving...' : 'Save Profile Changes'))))));
};
