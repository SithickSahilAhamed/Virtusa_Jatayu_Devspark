import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
import { NavLink } from '../../navigation';
import { LayoutDashboard, FolderKanban, HardHat, ShieldCheck, User } from "../../icons";

export const MobileBottomNav = () => {
    const { user, hasPermission } = authState();
    // Dynamic route depending on role for primary work management
    const workRoute = user?.role === 'VENDOR' ? '/my-work' : '/work-allocation';
    const inspectionRoute = (user?.role === 'FIELD_ENGINEER' || user?.role === 'PLATFORM_ADMIN')
        ? '/human-review'
        : '/quality-inspection';
    const navItems = [
        { label: 'Overview', path: '/overview', icon: LayoutDashboard },
        { label: 'Projects', path: '/projects', icon: FolderKanban },
        { label: 'Work', path: workRoute, icon: HardHat },
        { label: 'Quality', path: inspectionRoute, icon: ShieldCheck },
        { label: 'Profile', path: '/profile', icon: User },
    ].filter(item=>item.label==='Profile'||hasPermission({
        Overview:'VIEW_OVERVIEW',Projects:'VIEW_PROJECTS',Work:'WORK_ASSIGNMENT_VIEW',Quality:'REVIEW_EVIDENCE'
    }[item.label]));
    return (element("nav", { "aria-label": "Mobile Bottom Navigation", className: "fixed bottom-0 left-0 right-0 z-30 lg:hidden bg-white/95 backdrop-blur-md border-t border-[#DCE3E8] shadow-[0_-4px_16px_rgba(16,36,58,0.06)]" },
        element("div", { className: "flex items-center justify-around h-16 px-2 max-w-lg mx-auto" }, navItems.map((item) => {
            const Icon = item.icon;
            return (element(NavLink, { key: item.label, to: item.path, className: ({ isActive }) => `
                flex flex-col items-center justify-center flex-1 py-1 px-1 rounded-xl transition-all duration-150 touch-target
                ${isActive
                    ? 'text-[#2563EB] font-bold scale-105'
                    : 'text-slate-500 hover:text-slate-800 font-medium'}
              ` }, ({ isActive }) => (element(Fragment, null,
                element("div", { className: `p-1.5 rounded-lg transition-colors ${isActive
                        ? 'bg-[#2563EB] text-white shadow-[0_2px_8px_rgba(37,99,235,0.3)]'
                        : 'text-slate-500'}` },
                    element(Icon, { className: "w-5 h-5" })),
                element("span", { className: `text-[10px] tracking-tight mt-0.5 ${isActive ? 'font-bold text-[#2563EB]' : 'font-medium text-slate-500'}` }, item.label)))));
        }))));
};
