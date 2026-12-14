import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";
import { NavLink } from '../navigation';
import { ShieldAlert, ArrowLeft } from "../icons";
import { PageContainer } from '../components/layout/PageContainer';
export const NotFoundPage = () => {
    return (element(PageContainer, null,
        element("div", { className: "min-h-[60vh] flex flex-col items-center justify-center text-center p-6" },
            element("div", { className: "w-16 h-16 rounded-full bg-rose-50 border border-rose-200 flex items-center justify-center text-rose-600 mb-4" },
                element(ShieldAlert, { className: "w-8 h-8" })),
            element("h1", { className: "text-3xl font-extrabold text-ink-primary tracking-tight mb-2" }, "Route Not Found (404)"),
            element("p", { className: "text-sm text-ink-secondary max-w-md mb-6" }, "The requested infrastructure route does not exist or has been relocated to another municipal zone."),
            element(NavLink, { to: "/overview", className: "inline-flex items-center gap-2 px-4 py-2 bg-[#2563EB] text-white shadow-[0_2px_8px_rgba(37,99,235,0.22)] rounded-lg text-xs font-semibold hover:bg-[#1D4ED8] transition-colors shadow-sm" },
                element(ArrowLeft, { className: "w-4 h-4" }),
                element("span", null, "Return to Command Center")))));
};
