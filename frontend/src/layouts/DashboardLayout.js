import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";

import { Outlet } from '../navigation';
import { AppSidebar } from '../components/layout/AppSidebar';
import { TopNavbar } from '../components/layout/TopNavbar';
import { MobileBottomNav } from '../components/layout/MobileBottomNav';
export const DashboardLayout = () => {
    const [collapsed, setCollapsed] = localSignal(false);
    const [mobileOpen, setMobileOpen] = localSignal(false);
    observe(()=>{
        if(!mobileOpen)return;
        const button=document.querySelector('[aria-label="Open navigation menu"]');
        const nav=document.getElementById('mobile-sidebar');
        nav?.querySelector('button')?.focus();
        const key=e=>{
            if(e.key==='Escape')setMobileOpen(false);
            if(e.key==='Tab'){
                const nodes=[...nav.querySelectorAll('a,button')].filter(n=>n.getClientRects().length);
                if(e.shiftKey&&document.activeElement===nodes[0]){e.preventDefault();nodes.at(-1)?.focus();}
                if(!e.shiftKey&&document.activeElement===nodes.at(-1)){e.preventDefault();nodes[0]?.focus();}
            }
        };
        window.addEventListener('keydown',key);
        return ()=>{window.removeEventListener('keydown',key);button?.focus();};
    },[mobileOpen]);
    return (element("div", { className: "min-h-screen bg-[#F4F6FA] text-[#202B36] flex flex-col antialiased selection:bg-[#2563EB] selection:text-white" },
        element(TopNavbar, { collapsed: collapsed, onOpenMobile: () => setMobileOpen(true) }),
        element("div", { className: "flex-1 flex items-start gap-5 w-full px-3 sm:px-5 lg:px-6 pt-4 pb-20 lg:pb-8" },
            element(AppSidebar, { collapsed: collapsed, onToggleCollapse: () => setCollapsed(!collapsed), mobileOpen: mobileOpen, onCloseMobile: () => setMobileOpen(false) }),
            element("main", { id:"workspace",className: "flex-1 min-w-0" },
                element(Outlet, null))),
        element(MobileBottomNav, null)));
};
