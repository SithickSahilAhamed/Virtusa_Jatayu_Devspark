import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
import { Sun, Moon, Monitor, Check } from "../../icons";

const MODES = [
    {
        id: 'light',
        label: 'Light Mode',
        shortLabel: 'Light',
        icon: Sun,
        description: 'Crisp high-contrast daylight workspace for bright field conditions.',
    },
    {
        id: 'dark',
        label: 'Dark Mode',
        shortLabel: 'Dark',
        icon: Moon,
        description: 'Low-glare midnight engineering canvas with luminous Royal Blue accents.',
    },
    {
        id: 'system',
        label: 'System Preference',
        shortLabel: 'Auto',
        icon: Monitor,
        description: 'Automatically adapts in real time to your operating system appearance.',
    },
];
export const ThemeSwitcher = ({ variant = 'pill', className = '', }) => {
    const { preference, resolvedTheme, systemTheme, setTheme, toggleTheme } = themeState();
    if (variant === 'cards') {
        return (element("div", { className: `grid grid-cols-1 sm:grid-cols-3 gap-3.5 ${className}`, role: "radiogroup", "aria-label": "Appearance Theme Preference" }, MODES.map((mode) => {
            const Icon = mode.icon;
            const isSelected = preference === mode.id;
            const isSystem = mode.id === 'system';
            return (element("button", { key: mode.id, type: "button", role: "radio", "aria-checked": isSelected, onClick: () => setTheme(mode.id), className: `group text-left rounded-xl p-3.5 border transition-all duration-200 focus:outline-none focus-visible:ring-2 focus-visible:ring-[#2563EB] ${isSelected
                    ? 'border-[#2563EB] bg-blue-50/70 ring-2 ring-blue-500/20 shadow-sm'
                    : 'border-slate-200/90 bg-slate-50/50 hover:border-blue-300 hover:bg-slate-50'}` },
                element("div", { className: "mb-3 rounded-lg overflow-hidden border border-slate-200/90 h-20 relative" },
                    mode.id === 'light' && (element("div", { className: "w-full h-full p-2 flex flex-col gap-1.5", style: { backgroundColor: '#F4F6FA' } },
                        element("div", { className: "h-3.5 rounded px-1.5 flex items-center justify-between", style: { backgroundColor: '#FFFFFF', border: '1px solid #E2E8F0' } },
                            element("span", { className: "w-4 h-1.5 rounded-full", style: { backgroundColor: '#CBD5E1' } }),
                            element("span", { className: "w-10 h-2 rounded", style: { backgroundColor: '#2563EB' } }),
                            element("span", { className: "w-3 h-1.5 rounded-full", style: { backgroundColor: '#EF4444' } })),
                        element("div", { className: "flex-1 flex gap-1.5" },
                            element("div", { className: "w-7 rounded p-1 space-y-1", style: { backgroundColor: '#FFFFFF', border: '1px solid #E2E8F0' } },
                                element("span", { className: "block h-1.5 rounded", style: { backgroundColor: '#2563EB' } }),
                                element("span", { className: "block h-1 rounded", style: { backgroundColor: '#E2E8F0' } }),
                                element("span", { className: "block h-1 rounded", style: { backgroundColor: '#E2E8F0' } })),
                            element("div", { className: "flex-1 grid grid-cols-2 gap-1" },
                                element("div", { className: "rounded p-1", style: { backgroundColor: '#FFFFFF', border: '1px solid #E2E8F0' } },
                                    element("span", { className: "block w-4 h-1 rounded mb-1", style: { backgroundColor: '#CBD5E1' } }),
                                    element("span", { className: "block w-6 h-2 rounded", style: { backgroundColor: '#0F172A' } })),
                                element("div", { className: "rounded p-1", style: { backgroundColor: '#FFFFFF', border: '1px solid #E2E8F0' } },
                                    element("span", { className: "block w-4 h-1 rounded mb-1", style: { backgroundColor: '#CBD5E1' } }),
                                    element("span", { className: "block w-6 h-2 rounded", style: { backgroundColor: '#2563EB' } })))))),
                    mode.id === 'dark' && (element("div", { className: "w-full h-full p-2 flex flex-col gap-1.5", style: { backgroundColor: '#090E1A' } },
                        element("div", { className: "h-3.5 rounded px-1.5 flex items-center justify-between", style: { backgroundColor: '#111827', border: '1px solid #334155' } },
                            element("span", { className: "w-4 h-1.5 rounded-full", style: { backgroundColor: '#64748B' } }),
                            element("span", { className: "w-10 h-2 rounded", style: { backgroundColor: '#2563EB' } }),
                            element("span", { className: "w-3 h-1.5 rounded-full", style: { backgroundColor: '#EF4444' } })),
                        element("div", { className: "flex-1 flex gap-1.5" },
                            element("div", { className: "w-7 rounded p-1 space-y-1", style: { backgroundColor: '#111827', border: '1px solid #334155' } },
                                element("span", { className: "block h-1.5 rounded", style: { backgroundColor: '#3B82F6' } }),
                                element("span", { className: "block h-1 rounded", style: { backgroundColor: '#334155' } }),
                                element("span", { className: "block h-1 rounded", style: { backgroundColor: '#334155' } })),
                            element("div", { className: "flex-1 grid grid-cols-2 gap-1" },
                                element("div", { className: "rounded p-1", style: { backgroundColor: '#111827', border: '1px solid #334155' } },
                                    element("span", { className: "block w-4 h-1 rounded mb-1", style: { backgroundColor: '#64748B' } }),
                                    element("span", { className: "block w-6 h-2 rounded", style: { backgroundColor: '#F1F5F9' } })),
                                element("div", { className: "rounded p-1", style: { backgroundColor: '#111827', border: '1px solid #334155' } },
                                    element("span", { className: "block w-4 h-1 rounded mb-1", style: { backgroundColor: '#64748B' } }),
                                    element("span", { className: "block w-6 h-2 rounded", style: { backgroundColor: '#60A5FA' } })))))),
                    mode.id === 'system' && (element("div", { className: "w-full h-full flex" },
                        element("div", { className: "w-1/2 h-full p-1.5 flex flex-col gap-1", style: { backgroundColor: '#F4F6FA', borderRight: '1px solid #CBD5E1' } },
                            element("div", { className: "h-3 rounded px-1 flex items-center", style: { backgroundColor: '#FFFFFF', border: '1px solid #E2E8F0' } },
                                element("span", { className: "w-5 h-1.5 rounded", style: { backgroundColor: '#2563EB' } })),
                            element("div", { className: "flex-1 rounded p-1 space-y-1", style: { backgroundColor: '#FFFFFF', border: '1px solid #E2E8F0' } },
                                element("span", { className: "block w-6 h-1 rounded", style: { backgroundColor: '#CBD5E1' } }),
                                element("span", { className: "block w-8 h-1.5 rounded", style: { backgroundColor: '#0F172A' } }))),
                        element("div", { className: "w-1/2 h-full p-1.5 flex flex-col gap-1", style: { backgroundColor: '#090E1A' } },
                            element("div", { className: "h-3 rounded px-1 flex items-center justify-end", style: { backgroundColor: '#111827', border: '1px solid #334155' } },
                                element("span", { className: "w-5 h-1.5 rounded", style: { backgroundColor: '#3B82F6' } })),
                            element("div", { className: "flex-1 rounded p-1 space-y-1", style: { backgroundColor: '#111827', border: '1px solid #334155' } },
                                element("span", { className: "block w-6 h-1 rounded", style: { backgroundColor: '#64748B' } }),
                                element("span", { className: "block w-8 h-1.5 rounded", style: { backgroundColor: '#F1F5F9' } }))))),
                    isSelected && (element("span", { className: "absolute top-1.5 right-1.5 w-5 h-5 rounded-full bg-[#2563EB] text-white flex items-center justify-center shadow-sm" },
                        element(Check, { className: "w-3 h-3" })))),
                element("div", { className: "flex items-center justify-between gap-2" },
                    element("div", { className: "flex items-center gap-1.5 min-w-0" },
                        element(Icon, { className: `w-3.5 h-3.5 shrink-0 ${isSelected
                                ? 'text-[#2563EB]'
                                : mode.id === 'light'
                                    ? 'text-amber-500'
                                    : mode.id === 'dark'
                                        ? 'text-indigo-500'
                                        : 'text-slate-500'}` }),
                        element("span", { className: "text-xs font-bold text-slate-900 truncate" }, mode.label)),
                    isSystem && (element("span", { className: "text-[9.5px] font-mono font-semibold px-1.5 py-0.5 rounded bg-slate-100 text-slate-600 border border-slate-200 shrink-0" }, systemTheme === 'dark' ? 'OS Dark' : 'OS Light'))),
                element("p", { className: "text-[10.5px] text-slate-500 mt-1 leading-relaxed" }, mode.description)));
        })));
    }
    // Default: Compact Sleek Segmented Pill for TopNavbar
    return (element("div", { className: `inline-flex items-center ${className}` },
        element("button", { type: "button", onClick: toggleTheme, className: "sm:hidden p-1.5 rounded-lg text-slate-600 hover:text-[#2563EB] bg-slate-50 hover:bg-blue-50/70 border border-slate-200 hover:border-blue-200 transition-colors", "aria-label": `Switch to ${resolvedTheme === 'dark' ? 'light' : 'dark'} theme`, title: `Current: ${resolvedTheme === 'dark' ? 'Dark' : 'Light'} mode — tap to switch` }, resolvedTheme === 'dark' ? (element(Sun, { className: "w-3.5 h-3.5 text-amber-400" })) : (element(Moon, { className: "w-3.5 h-3.5 text-[#2563EB]" }))),
        element("div", { role: "group", "aria-label": "Theme preference switcher", className: "hidden sm:inline-flex items-center p-0.5 rounded-full bg-slate-100 dark:bg-slate-800/90 border border-slate-200/90 dark:border-slate-700/80 shadow-inner" }, MODES.map((mode) => {
            const Icon = mode.icon;
            const active = preference === mode.id;
            const titleText = mode.id === 'system'
                ? `System Preference (Currently ${systemTheme === 'dark' ? 'Dark' : 'Light'})`
                : mode.label;
            return (element("button", { key: mode.id, type: "button", onClick: () => setTheme(mode.id), "aria-pressed": active, "aria-label": titleText, title: titleText, className: `relative inline-flex items-center gap-1 px-2 py-1 rounded-full text-[10.5px] font-semibold transition-all duration-200 ${active
                    ? mode.id === 'dark'
                        ? 'bg-gradient-to-r from-[#1D5CE5] to-[#2563EB] text-white shadow-[0_2px_8px_rgba(37,99,235,0.45)]'
                        : mode.id === 'light'
                            ? 'bg-white dark:bg-slate-700 text-amber-600 dark:text-amber-300 shadow-xs ring-1 ring-slate-200/80 dark:ring-slate-600'
                            : 'bg-white dark:bg-slate-700 text-[#2563EB] dark:text-blue-300 shadow-xs ring-1 ring-slate-200/80 dark:ring-slate-600'
                    : 'text-slate-500 dark:text-slate-400 hover:text-slate-800 dark:hover:text-slate-200'}` },
                element(Icon, { className: `w-3 h-3 shrink-0 ${active && mode.id === 'light'
                        ? 'text-amber-500'
                        : active && mode.id === 'dark'
                            ? 'text-blue-100'
                            : active && mode.id === 'system'
                                ? 'text-[#2563EB]'
                                : ''}` }),
                element("span", { className: "hidden 2xl:inline" }, mode.shortLabel)));
        }))));
};
