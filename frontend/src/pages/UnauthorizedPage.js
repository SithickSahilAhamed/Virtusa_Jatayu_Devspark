import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";
import { routeNavigate } from '../navigation';

import { ShieldAlert, ArrowLeft, LogOut, Lock } from "../icons";
export const UnauthorizedPage = () => {
    const { user, logout } = authState();
    const navigate = routeNavigate();
    const getRoleLandingRoute = (role) => {
        switch (role) {
            case 'PLATFORM_ADMIN': return '/overview';
            case 'PROJECT_MANAGER': return '/overview';
            case 'VENDOR': return '/work-allocation';
            case 'FIELD_ENGINEER': return '/quality-inspection';
            case 'FINANCE_OFFICER': return '/milestones';
            default: return '/login';
        }
    };
    const handleReturn = () => {
        navigate(getRoleLandingRoute(user?.role), { replace: true });
    };
    return (element("div", { className: "min-h-screen bg-surface-canvas flex items-center justify-center p-6 text-ink-primary" },
        element("div", { className: "w-full max-w-lg bg-white rounded-2xl border border-surface-border p-8 shadow-card text-center space-y-6" },
            element("div", { className: "w-16 h-16 rounded-2xl bg-rose-50 border border-rose-200 text-rose-600 flex items-center justify-center mx-auto" },
                element(ShieldAlert, { className: "w-8 h-8" })),
            element("div", { className: "space-y-2" },
                element("div", { className: "inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-rose-50 border border-rose-200 text-rose-700 text-xs font-semibold" },
                    element(Lock, { className: "w-3.5 h-3.5" }),
                    element("span", null, "HTTP 403 \u2014 Access Restricted")),
                element("h1", { className: "text-2xl font-bold tracking-tight text-ink-primary" }, "Insufficient Role Permissions"),
                element("p", { className: "text-xs text-ink-secondary leading-relaxed max-w-md mx-auto" },
                    "Your current platform role is ",
                    element("span", { className: "font-bold text-navy-900" }, user?.role || 'UNAUTHENTICATED'),
                    ". This area requires elevated operational privileges that are not granted to your account profile.")),
            element("div", { className: "p-4 bg-slate-50 border border-surface-border rounded-xl text-left space-y-2 text-xs" },
                element("p", { className: "font-semibold text-ink-primary" }, "Account Details:"),
                element("div", { className: "flex justify-between text-ink-secondary" },
                    element("span", null, "Signed In As:"),
                    element("span", { className: "font-medium text-ink-primary" }, user?.fullName || 'Guest')),
                element("div", { className: "flex justify-between text-ink-secondary" },
                    element("span", null, "Official Email:"),
                    element("span", { className: "font-medium text-ink-primary" }, user?.email || 'N/A')),
                element("div", { className: "flex justify-between text-ink-secondary" },
                    element("span", null, "Assigned Role:"),
                    element("span", { className: "font-semibold text-blue-700" }, user?.role || 'NONE'))),
            element("div", { className: "flex flex-col sm:flex-row items-center justify-center gap-3 pt-2" },
                element("button", { onClick: handleReturn, className: "w-full sm:w-auto px-5 py-2.5 bg-[#2563EB] hover:bg-[#1D4ED8] text-white shadow-[0_2px_8px_rgba(37,99,235,0.22)] rounded-lg text-xs font-medium transition-colors flex items-center justify-center gap-2" },
                    element(ArrowLeft, { className: "w-4 h-4" }),
                    element("span", null, "Return to Assigned Workspace")),
                element("button", { onClick: logout, className: "w-full sm:w-auto px-5 py-2.5 bg-white hover:bg-slate-50 border border-surface-border text-rose-600 rounded-lg text-xs font-medium transition-colors flex items-center justify-center gap-2" },
                    element(LogOut, { className: "w-4 h-4" }),
                    element("span", null, "Sign Out"))))));
};
