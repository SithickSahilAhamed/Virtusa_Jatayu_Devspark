import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";

import { routeLocation, routeNavigate } from '../../navigation';
import { Bell, Search, Menu, ChevronDown, User, ShieldCheck, LogOut, Check, Layers, Clock } from "../../icons";
import {projectService} from '../../services/projectService';
import {dashboardService} from '../../services/dashboardService';

import { BrandLogo } from '../common/BrandLogo';
import { ThemeSwitcher } from '../common/ThemeSwitcher';

const formatLiveTimestamp = (date) => {
    const day = String(date.getDate()).padStart(2, '0');
    const month = date.toLocaleString('en-US', { month: 'short' });
    const year = date.getFullYear();
    const time = date.toLocaleString('en-US', {
        hour: '2-digit',
        minute: '2-digit',
        hour12: true,
    });
    return `${day}-${month}-${year} ${time}`;
};
export const TopNavbar = ({ onOpenMobile }) => {
    const location = routeLocation();
    const navigate = routeNavigate();
    const { user, logout, hasPermission } = authState();
    const showProjects=hasPermission('VIEW_PROJECTS');
    const { resolvedTheme } = themeState();
    const [selectedProjectId,setSelectedProjectId]=localSignal('ALL');
    const [projects,setProjects]=localSignal([]);
    observe(()=>{if(!showProjects){setProjects([]);return;}let live=true; projectService.getProjects({size:100}).then(r=>{if(live)setProjects(r.content.map(p=>({id:p.id,code:p.projectCode,name:p.projectName,pinCode:p.primaryPincode}))) }).catch(()=>setProjects([]));return ()=>{live=false};},[user?.id,showProjects]);
    const [projectDropdownOpen, setProjectDropdownOpen] = localSignal(false);
    const [notificationOpen, setNotificationOpen] = localSignal(false);
    const [profileDropdownOpen, setProfileDropdownOpen] = localSignal(false);
    const [searchModalOpen, setSearchModalOpen] = localSignal(false);
    const [searchQuery, setSearchQuery] = localSignal('');
    const [events,setEvents]=localSignal([]);
    const [matches,setMatches]=localSignal([]);
    observe(()=>{
        let live=true;
        if(!showProjects){setEvents([]);return;}
        dashboardService.getRecentActivity(selectedProjectId,0,5).then(r=>{if(live)setEvents(r.events)}).catch(()=>setEvents([]));
        return ()=>{live=false};
    },[user?.id,selectedProjectId,notificationOpen,showProjects]);
    observe(()=>{
        let live=true;
        setMatches([]);
        if(showProjects && searchModalOpen && searchQuery.trim().length>=2){
            const timer=setTimeout(()=>dashboardService.globalSearch(searchQuery.trim()).then(r=>{if(live)setMatches(r.results)}).catch(()=>setMatches([])),220);
            return ()=>{live=false;clearTimeout(timer)};
        }
    },[searchModalOpen,searchQuery,showProjects]);
    const [now, setNow] = localSignal(() => new Date());
    const projectRef = reference(null);
    const notifRef = reference(null);
    const profileRef = reference(null);
    observe(() => {
        const timer = setInterval(() => setNow(new Date()), 30000);
        return () => clearInterval(timer);
    }, []);
    observe(() => {
        const handleKeyDown = (e) => {
            if ((e.metaKey || e.ctrlKey) && e.key.toLowerCase() === 'k') {
                e.preventDefault();
                setSearchModalOpen((prev) => !prev);
            }
            else if (e.key === 'Escape') {
                setSearchModalOpen(false);
            }
        };
        window.addEventListener('keydown', handleKeyDown);
        return () => window.removeEventListener('keydown', handleKeyDown);
    }, []);
    observe(() => {
        const handleClickOutside = (e) => {
            if (projectRef.current && !projectRef.current.contains(e.target)) {
                setProjectDropdownOpen(false);
            }
            if (notifRef.current && !notifRef.current.contains(e.target)) {
                setNotificationOpen(false);
            }
            if (profileRef.current && !profileRef.current.contains(e.target)) {
                setProfileDropdownOpen(false);
            }
        };
        document.addEventListener('mousedown', handleClickOutside);
        return () => document.removeEventListener('mousedown', handleClickOutside);
    }, []);
    const getPageTitle = (path) => {
        switch (path) {
            case '/overview': return 'Command Center';
            case '/projects': return 'Project Portfolio';
            case '/work-zones': return 'Geographical Work Zones';
            case '/work-allocation': return 'Vendor Work Allocation';
            case '/work-dependencies': return 'DAG Dependency Engine';
            case '/vendors': return 'Contractor Directory';
            case '/quality-inspection': return 'AI Quality Assurance';
            case '/human-review': return 'Quality Inspection & Human Review';
            case '/corrective-actions': return 'Corrective Action & Rework Ledger';
            case '/my-work': return 'My Assigned Work Orders';
            case '/my-corrective-actions': return 'Vendor Remediation Portal';
            case '/evidence': return 'Photo Evidence Vault';
            case '/milestones': return 'Milestones & Payments';
            case '/analytics': return 'Performance Analytics';
            case '/reports': return 'Enterprise Reports Export';
            case '/audit-trail': return 'Compliance Audit Trail';
            case '/intelligence': return 'Intelligence Suite & Quality Gates';
            case '/workertrust': return 'WorkerTrust Workforce & Site Safety';
            case '/users': return 'Platform User Management';
            case '/profile': return 'Operator Profile & Identity';
            default: return 'Operations Command Center';
        }
    };
    const selectedProjectName = selectedProjectId === 'ALL'
        ? 'All Active Projects'
        : projects.find(p => p.id === selectedProjectId)?.name || 'Project Scope';
    const handleSignOut = async () => {
        setProfileDropdownOpen(false);
        await logout();
        navigate('/login');
    };
    return (element("header", { className: "sticky top-0 z-40 w-full px-3 sm:px-5 lg:px-6 pt-3 bg-[#F4F6FA]/90 backdrop-blur-md" },
        element("div", { className: "w-full min-h-[76px] bg-white rounded-2xl border border-slate-200/90 shadow-[0_2px_12px_rgba(15,23,42,0.06)] px-3.5 sm:px-5 py-2 flex flex-wrap lg:flex-nowrap items-center justify-between gap-3 lg:gap-5" },
            element("div", { className: "flex items-center gap-2.5 shrink-0" },
                element("button", { type: "button", onClick: onOpenMobile, className: "p-2 rounded-xl text-slate-600 hover:text-slate-900 hover:bg-slate-100 border border-slate-200/80 lg:hidden transition-colors", "aria-label": "Open navigation menu" },
                    element(Menu, { className: "w-5 h-5" })),
                element("button", { type: "button", onClick: () => navigate('/overview'), className: "flex items-center text-left focus:outline-none group" },
                    element(BrandLogo, { size: "md", showText: true, showTagline: true, theme: resolvedTheme }))),
            element("div", { className: "hidden md:flex flex-1 min-w-0 justify-center" },
                element("div", { className: "w-full h-[54px] px-5 lg:px-8 rounded-xl bg-gradient-to-r from-[#1D5CE5] via-[#2563EB] to-[#3B82F6] shadow-[0_4px_14px_rgba(37,99,235,0.28)] border border-blue-400/35 flex flex-col items-center justify-center text-center" },
                    element("span", { className: "text-white font-bold text-sm lg:text-[16px] tracking-tight leading-tight truncate max-w-full" }, "InfraPulse Management System"),
                    element("span", { className: "text-[9.5px] font-semibold uppercase tracking-[0.14em] text-blue-100/95 mt-0.5 truncate max-w-full" },
                        getPageTitle(location.pathname),
                        " \u2022 Vendor & QA Coordination"))),
            element("div", { className: "flex flex-col items-end justify-center gap-1 shrink-0" },
                element("div", { className: "flex items-center gap-2" },
                    element("button", { type: "button", onClick: () => setSearchModalOpen(true), className: "hidden sm:inline-flex items-center gap-1.5 px-2 py-1 text-[11px] text-slate-600 hover:text-[#2563EB] bg-slate-50 hover:bg-blue-50/70 border border-slate-200 hover:border-blue-200 rounded-lg transition-colors", title: "Quick Search (Cmd+K)", "aria-label": "Open global search" },
                        element(Search, { className: "w-3.5 h-3.5 text-[#2563EB]" }),
                        element("kbd", { className: "hidden 2xl:inline-block px-1 py-0.5 text-[9.5px] font-mono bg-white border border-slate-200 rounded text-slate-500" }, "Cmd+K")),
                    element("div", { className: "relative hidden sm:block", ref: projectRef },
                        element("button", { type: "button", onClick: () => setProjectDropdownOpen(!projectDropdownOpen), className: "flex items-center gap-1.5 px-2 py-1 text-[11.5px] text-slate-700 bg-slate-50 hover:bg-blue-50/70 border border-slate-200 hover:border-blue-200 rounded-lg transition-colors max-w-[145px] xl:max-w-[175px]", title: "Filter by Project Scope" },
                            element(Layers, { className: "w-3.5 h-3.5 text-[#2563EB] shrink-0" }),
                            element("span", { className: "truncate font-medium" }, selectedProjectName),
                            element(ChevronDown, { className: "w-3 h-3 text-slate-400 shrink-0" })),
                        projectDropdownOpen && (element("div", { className: "absolute right-0 mt-1.5 w-64 bg-white rounded-xl shadow-xl border border-slate-200 py-1.5 z-50 text-xs" },
                            element("div", { className: "px-3 py-1.5 font-bold text-[10px] text-slate-400 uppercase tracking-wider border-b border-slate-100" }, "Select Project Scope"),
                            element("button", { type: "button", onClick: () => { setSelectedProjectId('ALL'); setProjectDropdownOpen(false); }, className: `w-full px-3 py-2 text-left flex items-center justify-between hover:bg-slate-50 transition-colors ${selectedProjectId === 'ALL' ? 'text-[#2563EB] font-semibold bg-blue-50/60' : 'text-slate-700'}` },
                                element("span", null, "All Active Projects"),
                                selectedProjectId === 'ALL' && element(Check, { className: "w-3.5 h-3.5 text-[#2563EB]" })),
                            projects.map((proj) => (element("button", { key: proj.id, type: "button", onClick: () => { setSelectedProjectId(proj.id); setProjectDropdownOpen(false); }, className: `w-full px-3 py-2 text-left flex items-center justify-between hover:bg-slate-50 transition-colors ${selectedProjectId === proj.id ? 'text-[#2563EB] font-semibold bg-blue-50/60' : 'text-slate-700'}` },
                                element("div", { className: "truncate" },
                                    element("p", { className: "truncate font-medium" }, proj.name),
                                    element("p", { className: "text-[10px] text-slate-400" },
                                        proj.pinCode,
                                        " \u2022 ",
                                        proj.code)),
                                selectedProjectId === proj.id && element(Check, { className: "w-3.5 h-3.5 text-[#2563EB] shrink-0" }))))))),
                    element(ThemeSwitcher, { variant: "pill" }),
                    element("div", { className: "relative", ref: notifRef },
                        element("button", { type: "button", onClick: () => setNotificationOpen(!notificationOpen), className: "relative p-1.5 rounded-lg text-slate-600 hover:text-[#2563EB] bg-slate-50 hover:bg-blue-50/70 border border-slate-200 hover:border-blue-200 transition-colors", "aria-label": "Operational Notifications" },
                            element(Bell, { className: "w-3.5 h-3.5" }),
                            element("span", { className: "absolute top-1 right-1 w-1.5 h-1.5 rounded-full bg-amber-500 ring-2 ring-white" })),
                        notificationOpen && (element("div", { className: "absolute right-0 mt-1.5 w-80 bg-white rounded-xl shadow-xl border border-slate-200 py-1.5 z-50 text-xs animate-fadeIn" },
                            element("div", { className: "px-4 py-2 border-b border-slate-100 flex items-center justify-between bg-slate-50/70" },
                                element("span", { className: "font-bold text-slate-900" }, "Operational Alerts"),
                                element("span", { className: "text-[10px] px-1.5 py-0.5 rounded bg-amber-50 text-amber-700 font-semibold border border-amber-200" }, events.length+' recent')),
                            element("div", { className: "divide-y divide-slate-100 max-h-64 overflow-y-auto" },
                            events.length?events.map(event=>element("div",{className:"p-3 hover:bg-slate-50"},
                                element("p",{className:"font-semibold text-blue-700 text-[11px]"},event.eventTitle),
                                element("p",{className:"text-slate-600 mt-0.5 text-[11px]"},event.summary),
                                element("span",{className:"text-[10px] text-slate-400 mt-1 block"},new Date(event.timestamp).toLocaleString()))):element("p",{className:"p-3"},"No recent activity"))))),
                    element("div", { className: "relative", ref: profileRef },
                        element("button", { type: "button", onClick: () => setProfileDropdownOpen(!profileDropdownOpen), className: "flex items-center gap-1.5 px-2 py-1 rounded-lg hover:bg-slate-50 transition-colors text-xs whitespace-nowrap", "aria-label": "Operator menu" },
                            element("span", { className: "hidden lg:inline text-slate-600" },
                                "Welcome!",
                                ' ',
                                element("strong", { className: "font-bold text-slate-900" }, user?.fullName || 'Platform Administrator')),
                            element("div", { className: "w-7 h-7 rounded-lg bg-gradient-to-tr from-[#2563EB] to-[#3B82F6] text-white font-bold text-xs flex items-center justify-center shadow-xs lg:hidden" }, user?.fullName?.charAt(0) || 'K'),
                            element(ChevronDown, { className: "w-3 h-3 text-slate-400 hidden lg:block" })),
                        profileDropdownOpen && (element("div", { className: "absolute right-0 mt-1.5 w-64 bg-white rounded-xl shadow-xl border border-slate-200 py-1.5 z-50 text-xs animate-fadeIn" },
                            element("div", { className: "px-4 py-3 border-b border-slate-100 bg-slate-50/70" },
                                element("div", { className: "flex items-center gap-2.5" },
                                    element("div", { className: "w-8 h-8 rounded-lg bg-gradient-to-tr from-[#2563EB] to-[#3B82F6] text-white font-bold text-xs flex items-center justify-center shadow-xs shrink-0" }, user?.fullName?.charAt(0) || 'K'),
                                    element("div", { className: "min-w-0 flex-1 text-left" },
                                        element("p", { className: "text-xs font-bold text-slate-900 truncate" }, user?.fullName || 'Platform User'),
                                        element("p", { className: "text-[11px] text-slate-500 truncate" }, user?.email || 'field@infrapulse.gov.in'))),
                                element("div", { className: "inline-flex items-center gap-1 mt-2 px-2 py-0.5 rounded text-[10px] font-semibold bg-blue-50 text-[#2563EB] border border-blue-200" },
                                    element(ShieldCheck, { className: "w-3 h-3 text-[#2563EB]" }),
                                    element("span", null, user?.role || 'PLATFORM_ADMIN'))),
                            element("div", { className: "py-1" },
                                element("button", { type: "button", onClick: () => {
                                        setProfileDropdownOpen(false);
                                        navigate('/profile');
                                    }, className: "w-full px-4 py-2 text-left text-xs text-slate-700 hover:text-[#2563EB] hover:bg-blue-50/50 flex items-center gap-2.5 transition-colors" },
                                    element(User, { className: "w-3.5 h-3.5 text-[#2563EB]" }),
                                    element("span", null, "My Operator Profile")),
                                element("button", { type: "button", onClick: handleSignOut, className: "w-full px-4 py-2 text-left text-xs text-rose-600 hover:bg-rose-50 flex items-center gap-2.5 transition-colors" },
                                    element(LogOut, { className: "w-4 h-4" }),
                                    element("span", null, "Log Out")))))),
                    element("button", { type: "button", onClick: handleSignOut, className: "inline-flex items-center gap-1.5 px-3.5 py-1.5 rounded-full bg-gradient-to-r from-[#EF4444] to-[#DC2626] hover:from-[#DC2626] hover:to-[#B91C1C] text-white text-xs font-bold shadow-[0_2px_8px_rgba(239,68,68,0.28)] transition-all active:scale-[0.98] whitespace-nowrap", title: "Sign out of active operator session" },
                        element(LogOut, { className: "w-3.5 h-3.5" }),
                        element("span", { className: "hidden sm:inline" }, "Log Out"))),
                element("div", { className: "hidden sm:flex items-center justify-end gap-2 text-[10.5px] text-slate-500 whitespace-nowrap pr-0.5" },
                    element("span", { className: "font-mono font-bold text-[#2563EB]" }, user?.role || 'PLATFORM_ADMIN'),
                    element("span", { className: "text-slate-300" }, "\u2022"),
                    element("span", { className: "inline-flex items-center gap-1 text-emerald-600 font-semibold" },
                        element("span", { className: "w-1.5 h-1.5 rounded-full bg-emerald-500" }),
                        "Session Active"),
                    element("span", { className: "text-slate-300" }, "\u2022"),
                    element("span", { className: "inline-flex items-center gap-1 font-medium text-slate-500" },
                        element(Clock, { className: "w-2.5 h-2.5 text-slate-400" }),
                        formatLiveTimestamp(now))))),
        searchModalOpen && (element("div", { className: "fixed inset-0 z-50 bg-slate-900/40 backdrop-blur-xs flex items-start justify-center pt-20 p-4" },
            element("div", { className: "w-full max-w-xl bg-white rounded-2xl shadow-2xl border border-slate-200 overflow-hidden text-slate-800" },
                element("div", { className: "p-3.5 border-b border-slate-100 flex items-center gap-2.5" },
                    element(Search, { className: "w-4 h-4 text-[#2563EB]" }),
                    element("input", { type: "text", value: searchQuery, onChange: (e) => setSearchQuery(e.target.value), placeholder: "Search PIN code (e.g. 560001), vendor name, or zone...", className: "w-full text-sm outline-none bg-transparent text-slate-900 placeholder-slate-400", autoFocus: true }),
                    element("button", { type: "button", onClick: () => setSearchModalOpen(false), className: "px-2 py-0.5 text-xs text-slate-500 hover:text-slate-900 bg-slate-100 border border-slate-200 rounded" }, "ESC")),
                element("div", { className: "p-3.5 text-xs text-slate-600 max-h-60 overflow-y-auto" },
                    element("p", { className: "text-[11px] font-bold text-slate-400 uppercase tracking-wider mb-2" }, "Quick Jump Targets"),
                    element("div", { className: "space-y-1" },
                        (searchQuery.trim().length>=2?matches:projects.map(p=>({link:'/projects/'+p.id,title:p.name,code:p.code}))).map(result=>
                            element("button",{type:"button",onClick:()=>{setSearchModalOpen(false);navigate(result.link)},className:"p-2.5 rounded-xl hover:bg-blue-50/70 flex w-full items-center justify-between"},
                                element("span",{className:"font-semibold text-slate-800"},result.title),
                                element("span",{className:"text-[10px] text-blue-700 font-semibold bg-blue-50 px-2 rounded-md"},result.code))))))))));
};
