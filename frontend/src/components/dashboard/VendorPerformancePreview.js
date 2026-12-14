import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
import {analyticsService} from '../../services/analyticsService';
import {vendorService} from '../../services/vendorService';
import { Award, CheckCircle, AlertCircle } from "../../icons";
export const VendorPerformancePreview=()=>{
    const [vendors,setVendors]=localSignal([]);
    observe(()=>{Promise.all([vendorService.getVendors({size:100}),analyticsService.getAllVendorsPerformance()]).then(([list,scores])=>setVendors(list.content.map(v=>{
      const s=scores.find(r=>r.vendorId===v.id);
      return {...v,assignedZonesCount:v.assignedZonesCount??0,completionRate:s?.completionRate??0,qualityScore:s?.qualityPassRate??0};
    }))).catch(()=>setVendors([]));},[]);
    return (element("div", { className: "bg-white rounded-xl p-5 border border-surface-border shadow-card" },
        element("div", { className: "flex items-center justify-between mb-4 pb-3 border-b border-surface-border" },
            element("div", null,
                element("h3", { className: "font-bold text-sm text-ink-primary" }, "Contractor Execution & Quality Metrics"),
                element("p", { className: "text-xs text-ink-secondary" }, "Verified delivery indicators based on completed inspections")),
            element("span", { className: "text-[11px] text-ink-muted" },
                vendors.length,
                " Contracted Entities")),
        element("div", { className: "space-y-3.5" }, vendors.map((vendor) => (element("div", { key: vendor.id, className: "flex items-center justify-between p-3 rounded-lg border border-slate-100 hover:border-slate-200 hover:bg-slate-50/70 transition-all" },
            element("div", { className: "space-y-0.5" },
                element("div", { className: "flex items-center gap-2" },
                    element("span", { className: "text-xs font-bold text-ink-primary" }, vendor.companyName),
                    element("span", { className: `px-1.5 py-0.2 rounded text-[10px] font-semibold ${vendor.status === 'ACTIVE'
                            ? 'bg-emerald-50 text-emerald-700'
                            : 'bg-amber-50 text-amber-700'}` }, vendor.status)),
                element("p", { className: "text-[11px] text-ink-secondary" },
                    vendor.assignedZonesCount,
                    " assigned zones \u2022 ",
                    vendor.serviceCategories.slice(0, 2).join(', '))),
            element("div", { className: "flex items-center gap-6 text-right" },
                element("div", null,
                    element("p", { className: "text-[10px] uppercase tracking-wider text-ink-muted font-medium" }, "On-Time Rate"),
                    element("div", { className: "flex items-center justify-end gap-1 text-xs font-bold text-ink-primary" },
                        element(CheckCircle, { className: "w-3 h-3 text-emerald-600" }),
                        element("span", null,
                            vendor.completionRate,
                            "%"))),
                element("div", null,
                    element("p", { className: "text-[10px] uppercase tracking-wider text-ink-muted font-medium" }, "QA Pass Index"),
                    element("div", { className: "flex items-center justify-end gap-1 text-xs font-bold text-ink-primary" },
                        vendor.qualityScore >= 80 ? (element(Award, { className: "w-3 h-3 text-blue-600" })) : (element(AlertCircle, { className: "w-3 h-3 text-amber-600" })),
                        element("span", null,
                            vendor.qualityScore,
                            "/100"))))))))));
};
