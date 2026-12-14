import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";
import { Navigate, routeLocation, Outlet } from '../navigation';

import { ShieldCheck } from "../icons";
export const ProtectedRoute = ({ children }) => {
    const { isAuthenticated, isLoading } = authState();
    const location = routeLocation();
    if (isLoading) {
        return (element("div", { className: "min-h-screen bg-navy-950 flex flex-col items-center justify-center p-4" },
            element("div", { className: "w-12 h-12 rounded-xl bg-blue-600/20 border border-blue-500/30 flex items-center justify-center mb-4 animate-pulse" },
                element(ShieldCheck, { className: "w-6 h-6 text-blue-400" })),
            element("div", { className: "flex items-center gap-2 mb-2" },
                element("div", { className: "w-2 h-2 rounded-full bg-blue-400 animate-bounce", style: { animationDelay: '0ms' } }),
                element("div", { className: "w-2 h-2 rounded-full bg-blue-400 animate-bounce", style: { animationDelay: '150ms' } }),
                element("div", { className: "w-2 h-2 rounded-full bg-blue-400 animate-bounce", style: { animationDelay: '300ms' } })),
            element("p", { className: "text-xs text-slate-400 tracking-wider uppercase font-medium" }, "Verifying Infrastructure Credentials...")));
    }
    if (!isAuthenticated) {
        return element(Navigate, { to: "/login", state: { from: location }, replace: true });
    }
    return children ? element(Fragment, null, children) : element(Outlet, null);
};
