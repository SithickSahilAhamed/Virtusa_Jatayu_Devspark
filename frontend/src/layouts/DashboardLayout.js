import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";

import { Outlet } from '../navigation';
import { AppSidebar } from '../components/layout/AppSidebar';
import { TopNavbar } from '../components/layout/TopNavbar';
import { MobileBottomNav } from '../components/layout/MobileBottomNav';
export const DashboardLayout = () => {
    const [collapsed, setCollapsed] = localSignal(false);
    const [mobileOpen, setMobileOpen] = localSignal(false);
    return (element("div", { className: "min-h-screen bg-[#F4F6FA] text-[#202B36] flex flex-col antialiased selection:bg-[#2563EB] selection:text-white" },
        element(TopNavbar, { collapsed: collapsed, onOpenMobile: () => setMobileOpen(true) }),
        element("div", { className: "flex-1 flex items-start gap-5 w-full px-3 sm:px-5 lg:px-6 pt-4 pb-20 lg:pb-8" },
            element(AppSidebar, { collapsed: collapsed, onToggleCollapse: () => setCollapsed(!collapsed), mobileOpen: mobileOpen, onCloseMobile: () => setMobileOpen(false) }),
            element("main", { className: "flex-1 min-w-0" },
                element(Outlet, null))),
        element(MobileBottomNav, null)));
};
