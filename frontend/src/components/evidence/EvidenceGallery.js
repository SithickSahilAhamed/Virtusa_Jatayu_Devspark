import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
import {EvidenceImage} from '../EvidenceImage';

import { Image as ImageIcon, RefreshCw, Search, ShieldCheck, Clock, HardHat, Calendar, AlertCircle, Eye, CheckCircle2, XCircle, } from "../../icons";
import { evidenceService } from '../../services/evidenceService';
import { EvidencePreviewModal } from './EvidencePreviewModal';
const CATEGORY_TABS = [
    { value: 'ALL', label: 'All Photos' },
    { value: 'BEFORE_WORK', label: 'Before Work' },
    { value: 'WORK_IN_PROGRESS', label: 'Work in Progress' },
    { value: 'AFTER_WORK', label: 'After Work' },
    { value: 'MATERIAL_EVIDENCE', label: 'Materials' },
    { value: 'SITE_CONDITION', label: 'Site Conditions' },
    { value: 'COMPLETION_EVIDENCE', label: 'Completion' },
    { value: 'SUPPORTING_DOCUMENT', label: 'Documents' },
];
export const EvidenceGallery = ({ assignmentId, refreshKey = 0, }) => {
    const [evidenceList, setEvidenceList] = localSignal([]);
    const [loading, setLoading] = localSignal(true);
    const [error, setError] = localSignal(null);
    const [selectedCategory, setSelectedCategory] = localSignal('ALL');
    const [searchQuery, setSearchQuery] = localSignal('');
    const [selectedEvidence, setSelectedEvidence] = localSignal(null);
    const fetchEvidence = stable(async () => {
        try {
            setLoading(true);
            setError(null);
            const catParam = selectedCategory === 'ALL' ? undefined : selectedCategory;
            const response = await evidenceService.getAssignmentEvidence(assignmentId, catParam, 0, 50);
            setEvidenceList(response.evidence || []);
        }
        catch {
            // Gracefully render empty gallery state when offline/fallback assignment has no backend media
            setEvidenceList([]);
        }
        finally {
            setLoading(false);
        }
    }, [assignmentId, selectedCategory]);
    observe(() => {
        fetchEvidence();
    }, [fetchEvidence, refreshKey]);
    const filteredEvidence = evidenceList.filter((item) => {
        if (!searchQuery)
            return true;
        const q = searchQuery.toLowerCase();
        return (item.evidenceCode.toLowerCase().includes(q) ||
            (item.description && item.description.toLowerCase().includes(q)) ||
            item.originalFileName.toLowerCase().includes(q) ||
            item.uploadedByName.toLowerCase().includes(q));
    });
    const getCategoryBadgeClass = (category) => {
        switch (category) {
            case 'BEFORE_WORK':
                return 'bg-blue-50 text-blue-700 border-blue-200';
            case 'WORK_IN_PROGRESS':
                return 'bg-amber-50 text-amber-700 border-amber-200';
            case 'AFTER_WORK':
            case 'COMPLETION_EVIDENCE':
                return 'bg-emerald-50 text-emerald-700 border-emerald-200';
            case 'MATERIAL_EVIDENCE':
                return 'bg-purple-50 text-purple-700 border-purple-200';
            default:
                return 'bg-slate-100 text-slate-700 border-slate-200';
        }
    };
    const getReviewBadge = (status) => {
        switch (status) {
            case 'APPROVED':
                return (element("span", { className: "flex items-center gap-1 text-[11px] font-medium px-2 py-0.5 rounded-full bg-emerald-50 text-emerald-700 border border-emerald-200" },
                    element(CheckCircle2, { className: "w-3 h-3 text-emerald-600" }),
                    "Approved"));
            case 'REJECTED':
                return (element("span", { className: "flex items-center gap-1 text-[11px] font-medium px-2 py-0.5 rounded-full bg-rose-50 text-rose-700 border border-rose-200" },
                    element(XCircle, { className: "w-3 h-3 text-rose-600" }),
                    "Rejected"));
            case 'PENDING_REVIEW':
                return (element("span", { className: "flex items-center gap-1 text-[11px] font-medium px-2 py-0.5 rounded-full bg-amber-50 text-amber-700 border border-amber-200" },
                    element(Clock, { className: "w-3 h-3 text-amber-600" }),
                    "Pending Review"));
            default:
                return (element("span", { className: "flex items-center gap-1 text-[11px] font-medium px-2 py-0.5 rounded-full bg-slate-100 text-slate-700 border border-slate-200" }, "Not Reviewed"));
        }
    };
    return (element("div", { className: "space-y-4", id: "evidence-gallery" },
        element("div", { className: "flex flex-col sm:flex-row items-center justify-between gap-3 bg-slate-50 border border-slate-200 rounded-xl p-3.5" },
            element("div", { className: "flex items-center gap-1.5 overflow-x-auto w-full sm:w-auto pb-2 sm:pb-0 scrollbar-none" }, CATEGORY_TABS.map((tab) => (element("button", { key: tab.value, type: "button", onClick: () => setSelectedCategory(tab.value), className: `px-3 py-1.5 text-xs font-semibold rounded-lg whitespace-nowrap transition-colors ${selectedCategory === tab.value
                    ? 'bg-[#2563EB] text-white shadow-xs'
                    : 'bg-white text-slate-600 border border-slate-200 hover:text-[#2563EB] hover:bg-blue-50/50'}` }, tab.label)))),
            element("div", { className: "flex items-center gap-2 w-full sm:w-auto" },
                element("div", { className: "relative flex-1 sm:w-56" },
                    element(Search, { className: "w-3.5 h-3.5 absolute left-3 top-1/2 -translate-y-1/2 text-slate-400" }),
                    element("input", { type: "text", placeholder: "Search code or notes...", value: searchQuery, onChange: (e) => setSearchQuery(e.target.value), className: "w-full pl-8 pr-3 py-1.5 bg-white border border-slate-200 rounded-lg text-xs text-slate-900 placeholder-slate-400 focus:outline-none focus:border-[#2563EB] focus:ring-2 focus:ring-blue-500/15" })),
                element("button", { type: "button", onClick: fetchEvidence, className: "p-2 rounded-lg bg-white hover:bg-slate-100 text-slate-600 hover:text-slate-900 border border-slate-200 transition-colors", title: "Refresh gallery" },
                    element(RefreshCw, { className: `w-3.5 h-3.5 ${loading ? 'animate-spin' : ''}` })))),
        error && (element("div", { className: "p-4 bg-rose-50 border border-rose-200 rounded-xl flex items-center gap-3 text-rose-700 text-xs" },
            element(AlertCircle, { className: "w-4 h-4 flex-shrink-0" }),
            element("span", null, error))),
        loading && (element("div", { className: "grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4 py-8" }, [1, 2, 3, 4].map((i) => (element("div", { key: i, className: "animate-pulse bg-slate-100 border border-slate-200 rounded-xl h-64" }))))),
        !loading && filteredEvidence.length === 0 && (element("div", { className: "p-10 text-center bg-slate-50/70 border border-dashed border-slate-200 rounded-xl" },
            element(ImageIcon, { className: "w-10 h-10 text-slate-400 mx-auto mb-2.5" }),
            element("h4", { className: "text-sm font-bold text-slate-800" }, "No Evidence Photographs Found"),
            element("p", { className: "text-xs text-slate-500 max-w-sm mx-auto mt-1 leading-relaxed" }, selectedCategory !== 'ALL'
                ? `No photographic evidence uploaded under category "${selectedCategory}".`
                : 'Vendors and field engineers can upload site photographs using the panel above.'))),
        !loading && filteredEvidence.length > 0 && (element("div", { className: "grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4" }, filteredEvidence.map((item) => (element("div", { key: item.id, onClick: () => setSelectedEvidence(item), className: "group bg-white border border-slate-200 hover:border-blue-400 rounded-xl overflow-hidden shadow-card transition-all duration-200 cursor-pointer flex flex-col", id: `evidence-card-${item.evidenceCode}` },
            element("div", { className: "relative aspect-video bg-slate-950 overflow-hidden" },
                    element(EvidenceImage,{id:item.id,alt:item.originalFileName,className:"w-full h-full object-cover group-hover:scale-105 transition-transform duration-300"}),
                element("div", { className: "absolute inset-0 bg-gradient-to-t from-slate-950/80 via-transparent to-transparent opacity-80" }),
                element("div", { className: "absolute top-2 left-2" },
                    element("span", { className: `text-[10px] uppercase font-bold tracking-wider px-2 py-0.5 rounded border shadow-sm ${getCategoryBadgeClass(item.evidenceCategory)}` }, item.evidenceCategoryDisplayName || item.evidenceCategory)),
                element("div", { className: "absolute top-2 right-2" }, getReviewBadge(item.reviewStatus)),
                element("div", { className: "absolute inset-0 bg-blue-950/40 opacity-0 group-hover:opacity-100 transition-opacity flex items-center justify-center" },
                    element("span", { className: "flex items-center gap-1.5 px-3 py-1.5 rounded-full bg-[#2563EB] text-white text-xs font-semibold shadow-lg" },
                        element(Eye, { className: "w-3.5 h-3.5" }),
                        "Inspect Evidence"))),
            element("div", { className: "p-3.5 flex-1 flex flex-col justify-between space-y-2" },
                element("div", null,
                    element("div", { className: "flex items-center justify-between text-xs" },
                        element("span", { className: "font-mono font-bold text-[#2563EB]" }, item.evidenceCode),
                        element("span", { className: "text-[11px] text-slate-500" }, item.fileSizeFormatted)),
                    item.description && (element("p", { className: "text-xs text-slate-700 line-clamp-2 mt-1" }, item.description))),
                element("div", { className: "pt-2 border-t border-slate-100 space-y-1 text-[11px] text-slate-500" },
                    element("div", { className: "flex items-center justify-between" },
                        element("span", { className: "flex items-center gap-1 truncate" },
                            element(HardHat, { className: "w-3 h-3 text-slate-400" }),
                            item.uploadedByName),
                        element("span", { className: "font-mono text-slate-500" }, item.imageWidth && item.imageHeight ? `${item.imageWidth}×${item.imageHeight}` : '')),
                    element("div", { className: "flex items-center justify-between" },
                        element("span", { className: "flex items-center gap-1 text-slate-500" },
                            element(Calendar, { className: "w-3 h-3" }),
                            new Date(item.uploadedAt).toLocaleDateString()),
                        element("span", { className: "flex items-center gap-1 text-emerald-600 text-[10px] font-mono font-semibold" },
                            element(ShieldCheck, { className: "w-3 h-3 text-emerald-600" }),
                            "SHA-256"))))))))),
        selectedEvidence && (element(EvidencePreviewModal, { evidence: selectedEvidence, onClose: () => setSelectedEvidence(null), onEvidenceUpdated: (updated) => {
                setSelectedEvidence(updated);
                setEvidenceList((prev) => prev.map((e) => (e.id === updated.id ? updated : e)));
            } }))));
};
