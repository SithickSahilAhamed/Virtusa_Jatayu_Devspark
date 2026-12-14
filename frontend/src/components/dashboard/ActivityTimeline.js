import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
import { AlertTriangle, ShieldAlert, UploadCloud, UserCheck, CreditCard } from "../../icons";
import {dashboardService} from '../../services/dashboardService';
export const ActivityTimeline = () => {
    const [activities,setActivities]=localSignal([]);
    observe(()=>{dashboardService.getRecentActivity(null,0,5).then(r=>setActivities(r.events.map(e=>({
        id:e.id,type:e.eventType,title:e.eventTitle,desc:e.summary,time:new Date(e.timestamp).toLocaleString()
    })))).catch(()=>setActivities([]))},[]);
    const getIcon = (type) => {
        switch (type) {
            case 'CONFLICT':
                return element(ShieldAlert, { className: "w-4 h-4 text-rose-600" });
            case 'EVIDENCE':
                return element(UploadCloud, { className: "w-4 h-4 text-blue-600" });
            case 'INSPECTION':
                return element(AlertTriangle, { className: "w-4 h-4 text-amber-600" });
            case 'PAYMENT':
                return element(CreditCard, { className: "w-4 h-4 text-emerald-600" });
            case 'ALLOCATION':
            default:
                return element(UserCheck, { className: "w-4 h-4 text-blue-600" });
        }
    };
    const getBg = (type) => {
        switch (type) {
            case 'CONFLICT':
                return 'bg-rose-50 border-rose-200';
            case 'EVIDENCE':
                return 'bg-blue-50 border-blue-200';
            case 'INSPECTION':
                return 'bg-amber-50 border-amber-200';
            case 'PAYMENT':
                return 'bg-emerald-50 border-emerald-200';
            case 'ALLOCATION':
            default:
                return 'bg-blue-50 border-blue-200';
        }
    };
    return (element("div", { className: "bg-white rounded-xl p-5 border border-surface-border shadow-card" },
        element("div", { className: "flex items-center justify-between mb-4 pb-3 border-b border-surface-border" },
            element("div", null,
                element("h3", { className: "font-bold text-sm text-ink-primary" }, "Live Operational Activity"),
                element("p", { className: "text-xs text-ink-secondary" }, "Continuous sequence tracking and audit triggers")),
            element("span", { className: "text-[11px] font-semibold text-blue-700 bg-blue-50 px-2 py-0.5 rounded-full border border-blue-200" }, "Sample Log")),
        element("div", { className: "relative pl-6 space-y-4 before:absolute before:left-2.5 before:top-2 before:bottom-2 before:w-0.5 before:bg-slate-200" }, activities.map((act) => (element("div", { key: act.id, className: "relative group" },
            element("div", { className: `absolute -left-6 top-0.5 w-5 h-5 rounded-full border flex items-center justify-center bg-white ${getBg(act.type)}` }, getIcon(act.type)),
            element("div", null,
                element("div", { className: "flex items-center justify-between" },
                    element("h4", { className: "text-xs font-semibold text-ink-primary group-hover:text-blue-600 transition-colors" }, act.title),
                    element("span", { className: "text-[10px] text-ink-muted" }, act.time)),
                element("p", { className: "text-xs text-ink-secondary mt-0.5 leading-relaxed" }, act.desc))))))));
};
