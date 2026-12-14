import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
import { Shovel, Cable, Layers, Truck, CheckSquare } from "../../icons";
const categories = [
    {
        category: 'Trenching',
        totalLength: '18.4 km',
        completedPercent: 72,
        activeZones: 5,
        blockedZones: 0,
        icon: Shovel,
        color: '#0D9488', // Teal
    },
    {
        category: 'Underground Cable Installation',
        totalLength: '14.2 km',
        completedPercent: 58,
        activeZones: 4,
        blockedZones: 1,
        icon: Cable,
        color: '#2563EB', // Blue
    },
    {
        category: 'Backfilling',
        totalLength: '11.8 km',
        completedPercent: 44,
        activeZones: 3,
        blockedZones: 1,
        icon: Layers,
        color: '#D97706', // Amber
    },
    {
        category: 'Road Resurfacing',
        totalLength: '9.6 km',
        completedPercent: 28,
        activeZones: 2,
        blockedZones: 2,
        icon: Truck,
        color: '#DC2626', // Danger/Blocked
    },
    {
        category: 'Final Inspection',
        totalLength: '8.1 km',
        completedPercent: 85,
        activeZones: 3,
        blockedZones: 0,
        icon: CheckSquare,
        color: '#16A34A', // Emerald
    },
];
export const InfrastructureOverview = () => {
    return (element("div", { className: "bg-white rounded-xl p-5 border border-surface-border shadow-card" },
        element("div", { className: "flex items-center justify-between mb-4 pb-3 border-b border-surface-border" },
            element("div", null,
                element("h3", { className: "font-bold text-sm text-ink-primary" }, "Infrastructure Execution Pipeline"),
                element("p", { className: "text-xs text-ink-secondary" }, "Sequential stages across active PIN-code corridors")),
            element("span", { className: "text-xs text-ink-muted" }, "Active Corridor Scope: 42.1 km")),
        element("div", { className: "space-y-4" }, categories.map((cat) => {
            const Icon = cat.icon;
            return (element("div", { key: cat.category, className: "space-y-1.5" },
                element("div", { className: "flex items-center justify-between text-xs" },
                    element("div", { className: "flex items-center gap-2" },
                        element("div", { className: "p-1.5 rounded-md", style: { backgroundColor: `${cat.color}15`, color: cat.color } },
                            element(Icon, { className: "w-3.5 h-3.5" })),
                        element("span", { className: "font-semibold text-ink-primary" }, cat.category),
                        element("span", { className: "text-ink-muted text-[11px]" },
                            "(",
                            cat.totalLength,
                            ")")),
                    element("div", { className: "flex items-center gap-3" },
                        cat.blockedZones > 0 && (element("span", { className: "px-1.5 py-0.5 rounded text-[10px] font-semibold bg-rose-50 text-rose-600 border border-rose-200" },
                            cat.blockedZones,
                            " Blocked")),
                        element("span", { className: "font-bold text-ink-primary" },
                            cat.completedPercent,
                            "%"))),
                element("div", { className: "w-full bg-slate-100 rounded-full h-2 overflow-hidden flex" },
                    element("div", { className: "h-full rounded-full transition-all duration-500", style: {
                            width: `${cat.completedPercent}%`,
                            backgroundColor: cat.color,
                        } }))));
        }))));
};
