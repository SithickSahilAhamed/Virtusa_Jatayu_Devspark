import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";

import { routeNavigate, routeLocation } from '../navigation';

import { Lock, Mail, Eye, EyeOff, ArrowRight, AlertCircle, Network, MapPin, Cpu, ShieldCheck, Building, HardHat, Landmark, ScanEye, Info, Check } from "../icons";
import { BrandLogo } from '../components/common/BrandLogo';
import { ThemeSwitcher } from '../components/common/ThemeSwitcher';

const DEMO_ROLES = [
    {
        id: 'PLATFORM_ADMIN',
        label: 'Platform Admin',
        shortTag: 'Full Command',
        email: 'admin@infrapulse.gov.in',
        password: window.infraDemo.admin,
        icon: ShieldCheck,
        iconTileClass: 'bg-blue-600 text-white',
        spanClass: 'flex-1 basis-[138px]',
    },
    {
        id: 'PROJECT_MANAGER',
        label: 'Project Manager',
        shortTag: 'Corridors & DAG',
        email: 'pm@infrapulse.gov.in',
        password: window.infraDemo.other,
        icon: Building,
        iconTileClass: 'bg-indigo-600 text-white',
        spanClass: 'flex-1 basis-[138px]',
    },
    {
        id: 'FINANCE_OFFICER',
        label: 'Finance Officer',
        shortTag: 'Milestones & Pay',
        email: 'finance@infrapulse.gov.in',
        password: window.infraDemo.other,
        icon: Landmark,
        iconTileClass: 'bg-emerald-600 text-white',
        spanClass: 'flex-1 basis-[138px]',
    },
    {
        id: 'FIELD_ENGINEER',
        label: 'Field QA Engineer',
        shortTag: 'Vision & Audit QA',
        email: 'field@infrapulse.gov.in',
        password: window.infraDemo.other,
        icon: ScanEye,
        iconTileClass: 'bg-sky-600 text-white',
        spanClass: 'flex-1 basis-[210px]',
    },
    {
        id: 'VENDOR',
        label: 'Vendor Contractor',
        shortTag: 'Field Work Orders',
        email: 'vendor@infrapulse.gov.in',
        password: window.infraDemo.other,
        icon: HardHat,
        iconTileClass: 'bg-amber-500 text-white',
        spanClass: 'flex-1 basis-[210px]',
    },
];
export const LoginPage = () => {
    const { login } = authState();
    const { resolvedTheme } = themeState();
    const navigate = routeNavigate();
    const location = routeLocation();
    const [email, setEmail] = localSignal(location.state?.email||'');
    const [password, setPassword] = localSignal('');
    const [showPassword, setShowPassword] = localSignal(false);
    const [loading, setLoading] = localSignal(false);
    const [errorMessage, setErrorMessage] = localSignal(null);
    const [recoveryNotice, setRecoveryNotice] = localSignal(false);
    const [selectedDemoRole, setSelectedDemoRole] = localSignal(null);
    const getRoleLandingRoute = (role) => {
        switch (role) {
            case 'PLATFORM_ADMIN': return '/overview';
            case 'PROJECT_MANAGER': return '/overview';
            case 'VENDOR': return '/my-work';
            case 'FIELD_ENGINEER': return '/quality-inspection';
            case 'FINANCE_OFFICER': return '/milestones';
            default: return '/overview';
        }
    };
    const handleSubmit = async (e) => {
        e.preventDefault();
        setErrorMessage(null);
        if (!email.trim() || !password) {
            setErrorMessage('Please provide both your registered email and password.');
            return;
        }
        setLoading(true);
        try {
            const authenticatedUser = await login({ email, password });
            const destination = location.state?.from?.pathname ||
                getRoleLandingRoute(authenticatedUser.role);
            navigate(destination, { replace: true });
        }
        catch (err) {
            if (err && typeof err === 'object' && 'response' in err) {
                const axiosError = err;
                setErrorMessage(axiosError.response?.data?.message || 'Authentication failed. Please verify credentials.');
            }
            else if (err instanceof Error) {
                setErrorMessage(err.message);
            }
            else {
                setErrorMessage('Authentication service temporarily unavailable. Please retry.');
            }
        }
        finally {
            setLoading(false);
        }
    };
    const handleQuickFill = (role) => {
        setEmail(role.email);
        setPassword(role.password);
        setSelectedDemoRole(role.id);
        setErrorMessage(null);
        setRecoveryNotice(false);
    };
    return (element("div", { className: "min-h-screen flex bg-[#F4F6FA] text-slate-900 overflow-hidden" },
        element("div", { className: "hidden lg:flex lg:w-[52%] bg-gradient-to-br from-[#0A1938] via-[#1542B5] to-[#2563EB] flex-col justify-between p-10 xl:p-14 relative overflow-hidden text-white border-r border-blue-800/60" },
            element("div", { className: "absolute inset-0 blueprint-grid-dark opacity-30 pointer-events-none" }),
            element("div", { className: "absolute -top-24 -left-24 w-[420px] h-[420px] bg-sky-400/20 rounded-full blur-3xl pointer-events-none" }),
            element("div", { className: "absolute bottom-[-80px] -right-16 w-[460px] h-[460px] bg-indigo-400/20 rounded-full blur-3xl pointer-events-none" }),
            element("div", { className: "relative z-10 flex items-center justify-between gap-4" },
                element(BrandLogo, { size: "lg", showText: true, showTagline: true, theme: "dark" }),
                element("div", { className: "inline-flex items-center gap-1.5 px-3 py-1.5 rounded-full bg-white/10 border border-white/20 backdrop-blur-md text-[11px] font-mono font-semibold text-blue-100" },
                    element("span", { className: "w-2 h-2 rounded-full bg-emerald-400 animate-pulse" }),
                    element("span", null, "SHA-256 GOVERNANCE"))),
            element("div", { className: "relative z-10 space-y-7 max-w-xl my-auto py-8" },
                element("div", { className: "space-y-4" },
                    element("div", { className: "inline-flex items-center gap-2 px-3 py-1 rounded-full bg-white/12 border border-white/20 text-white text-xs font-semibold backdrop-blur-xs" },
                        element(Cpu, { className: "w-3.5 h-3.5 text-sky-200" }),
                        element("span", null, "AI-Driven Civil Infrastructure Governance")),
                    element("h1", { className: "text-4xl xl:text-[44px] font-extrabold tracking-tight text-white leading-[1.12]" },
                        "Intelligent Infrastructure. ",
                        element("br", null),
                        element("span", { className: "text-amber-300" }, "Connected Execution."),
                        " ",
                        element("br", null),
                        element("span", { className: "text-sky-200" }, "Verified Quality.")),
                    element("p", { className: "text-sm text-blue-100/90 leading-relaxed max-w-lg" }, "Centralized PIN-code contractor work allocation, sequential dependency enforcement, geotagged AI vision evidence inspection, and cryptographic milestone authorization.")),
                element("div", { className: "rounded-2xl bg-white/[0.08] border border-white/20 backdrop-blur-md p-5 shadow-[0_20px_50px_rgba(6,18,52,0.35)] space-y-3.5" },
                    element("div", { className: "flex items-center justify-between pb-2.5 border-b border-white/15 text-[11px] font-semibold uppercase tracking-wider text-blue-100" },
                        element("span", null, "Integrated Control Modules"),
                        element("span", { className: "font-mono text-sky-200" }, "3-Engine Suite")),
                    element("div", { className: "space-y-2.5" },
                        element("div", { className: "flex items-center gap-3.5 p-2.5 rounded-xl bg-white/[0.06] border border-white/10" },
                            element("div", { className: "w-9 h-9 rounded-lg bg-sky-400/20 border border-sky-300/30 flex items-center justify-center shrink-0" },
                                element(MapPin, { className: "w-4 h-4 text-sky-200" })),
                            element("div", { className: "min-w-0" },
                                element("p", { className: "text-xs font-bold text-white" }, "Geographic Work-Zone & PIN-Code Ledger"),
                                element("p", { className: "text-[11px] text-blue-100/80 truncate" }, "Live spatial corridors pinned across municipal sectors"))),
                        element("div", { className: "flex items-center gap-3.5 p-2.5 rounded-xl bg-white/[0.06] border border-white/10" },
                            element("div", { className: "w-9 h-9 rounded-lg bg-amber-400/20 border border-amber-300/30 flex items-center justify-center shrink-0" },
                                element(Network, { className: "w-4 h-4 text-amber-300" })),
                            element("div", { className: "min-w-0" },
                                element("p", { className: "text-xs font-bold text-white" }, "Sequential DAG Dependency Clearance"),
                                element("p", { className: "text-[11px] text-blue-100/80 truncate" }, "Trenching \u2192 Cable Laying \u2192 Surface Restoration gates"))),
                        element("div", { className: "flex items-center gap-3.5 p-2.5 rounded-xl bg-white/[0.06] border border-white/10" },
                            element("div", { className: "w-9 h-9 rounded-lg bg-emerald-400/20 border border-emerald-300/30 flex items-center justify-center shrink-0" },
                                element(ScanEye, { className: "w-4 h-4 text-emerald-300" })),
                            element("div", { className: "min-w-0" },
                                element("p", { className: "text-xs font-bold text-white" }, "Computer Vision QA & Barricade Audit"),
                                element("p", { className: "text-[11px] text-blue-100/80 truncate" }, "EXIF GPS verification, pHash tamper check & rework tracking")))),
                    element("div", { className: "grid grid-cols-3 gap-2.5 pt-2" },
                        element("div", { className: "rounded-xl bg-black/15 border border-white/10 px-3 py-2 text-center" },
                            element("p", { className: "text-base font-extrabold text-white font-mono" }, "8+"),
                            element("p", { className: "text-[10px] text-blue-100/80 uppercase tracking-wider font-semibold" }, "Corridors")),
                        element("div", { className: "rounded-xl bg-black/15 border border-white/10 px-3 py-2 text-center" },
                            element("p", { className: "text-base font-extrabold text-amber-300 font-mono" }, "17"),
                            element("p", { className: "text-[10px] text-blue-100/80 uppercase tracking-wider font-semibold" }, "Geo-Zones")),
                        element("div", { className: "rounded-xl bg-black/15 border border-white/10 px-3 py-2 text-center" },
                            element("p", { className: "text-base font-extrabold text-emerald-300 font-mono" }, "100%"),
                            element("p", { className: "text-[10px] text-blue-100/80 uppercase tracking-wider font-semibold" }, "Audited"))))),
            element("div", { className: "relative z-10 pt-5 border-t border-white/15 flex items-center justify-between text-[11px] text-blue-100/90" },
                element("span", null, "InfraPulse Management System \u2022 Civic Works Command"),
                element("span", { className: "font-mono px-2.5 py-0.5 rounded-full bg-white/10 border border-white/15 text-amber-300 font-semibold" }, "v1.1.0 Release"))),
        element("div", { className: "w-full lg:w-[48%] flex flex-col justify-between p-6 sm:p-10 relative blueprint-grid" },
            element("div", { className: "flex items-center justify-between gap-3 relative z-20" },
                element("div", { className: "lg:hidden" },
                    element(BrandLogo, { size: "sm", showText: true, showTagline: false, theme: resolvedTheme })),
                element("div", { className: "hidden lg:inline-flex items-center gap-2 px-3 py-1.5 rounded-full bg-white border border-slate-200/90 shadow-2xs text-[11px] font-semibold text-slate-600" },
                    element("span", { className: "w-2 h-2 rounded-full bg-emerald-500" }),
                    element("span", null, "Authorized Operator Access")),
                element(ThemeSwitcher, { variant: "pill" })),
            element("div", { className: "w-full max-w-[540px] mx-auto my-auto py-6 relative z-10" },
                element("div", { className: "bg-white rounded-2xl border border-slate-200/90 shadow-[0_14px_40px_-10px_rgba(15,23,42,0.12)] overflow-hidden" },
                    element("div", { className: "h-1.5 w-full bg-gradient-to-r from-[#1D5CE5] via-[#2563EB] to-[#38BDF8]" }),
                    element("div", { className: "p-6 sm:p-8" },
                        element("div", { className: "flex items-start justify-between gap-3" },
                            element("div", null,
                                element("span", { className: "inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-[10px] font-bold uppercase tracking-wider bg-blue-50 text-[#1D4ED8] border border-blue-200 mb-2" },
                                    element(ShieldCheck, { className: "w-3 h-3" }),
                                    "Operations Gateway"),
                                element("h2", { className: "text-2xl font-extrabold text-slate-900 tracking-tight" }, "Sign In to InfraPulse"),
                                element("p", { className: "text-xs text-slate-500 mt-1 leading-relaxed" }, "Enter your departmental or contractor credentials to access infrastructure command workflows."))),
                        errorMessage && (element("div", { className: "mt-4 p-3.5 rounded-xl bg-rose-50 border border-rose-200 text-rose-700 text-xs flex items-start gap-2.5 animate-fadeIn" },
                            element(AlertCircle, { className: "w-4 h-4 shrink-0 mt-0.5" }),
                            element("div", null,
                                element("p", { className: "font-semibold" }, "Authentication Denied"),
                                element("p", { className: "mt-0.5 opacity-90" }, errorMessage)))),
                        recoveryNotice && (element("div", { className: "mt-4 p-3.5 rounded-xl bg-blue-50 border border-blue-200 text-blue-800 text-xs flex items-start justify-between gap-2 animate-fadeIn" },
                            element("div", { className: "flex items-start gap-2" },
                                element(Info, { className: "w-4 h-4 shrink-0 mt-0.5 text-[#2563EB]" }),
                                element("p", { className: "leading-relaxed" },
                                    "Credential recovery is managed by your departmental ",
                                    element("strong", null, "Platform Administrator"),
                                    ", or pick any demo role below.")),
                            element("button", { type: "button", onClick: () => setRecoveryNotice(false), className: "text-[11px] font-bold underline shrink-0" }, "Dismiss"))),
                        element("form", { onSubmit: handleSubmit, className: "space-y-4 mt-6" },
                            element("div", null,
                                element("label", { htmlFor: "email", className: "block text-[11px] font-bold uppercase tracking-wider text-slate-600 mb-1.5" }, "Official Email Address"),
                                element("div", { className: "relative" },
                                    element(Mail, { className: "w-4 h-4 text-slate-400 absolute left-3.5 top-1/2 -translate-y-1/2 pointer-events-none" }),
                                    element("input", { id: "email", name: "email", type: "email", autoComplete: "username", spellCheck: false, enterKeyHint: "next", value: email, onChange: (e) => setEmail(e.target.value), placeholder: "admin@infrapulse.gov.in", required: true, className: "w-full pl-10 pr-3.5 py-2.5 text-xs bg-slate-50 border border-slate-200 rounded-xl text-slate-900 placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500/20 focus:border-[#2563EB] transition-colors font-medium" }))),
                            element("div", null,
                                element("div", { className: "flex items-center justify-between mb-1.5" },
                                    element("label", { htmlFor: "password", className: "block text-[11px] font-bold uppercase tracking-wider text-slate-600" }, "Password"),
                                    element("button", { type: "button", onClick: () => setRecoveryNotice((prev) => !prev), className: "text-[11px] text-[#2563EB] hover:underline font-semibold" }, "Forgot password?")),
                                element("div", { className: "relative" },
                                    element(Lock, { className: "w-4 h-4 text-slate-400 absolute left-3.5 top-1/2 -translate-y-1/2 pointer-events-none" }),
                                    element("input", { id: "password", name: "password", type: showPassword ? 'text' : 'password', autoComplete: "current-password", enterKeyHint: "done", value: password, onChange: (e) => setPassword(e.target.value), placeholder: "\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022", required: true, className: "w-full pl-10 pr-10 py-2.5 text-xs bg-slate-50 border border-slate-200 rounded-xl text-slate-900 placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500/20 focus:border-[#2563EB] transition-colors font-medium" }),
                                    element("button", { type: "button", onClick: () => setShowPassword(!showPassword), className: "absolute right-3 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-700 p-1 rounded-md", "aria-label": showPassword ? 'Hide password' : 'Show password' }, showPassword ? element(EyeOff, { className: "w-4 h-4" }) : element(Eye, { className: "w-4 h-4" })))),
                            element("button", { type: "submit", disabled: loading, className: "w-full py-3 px-4 bg-gradient-to-r from-[#1D5CE5] via-[#2563EB] to-[#3B82F6] hover:brightness-105 text-white font-bold text-xs rounded-xl transition-all shadow-[0_6px_18px_rgba(37,99,235,0.32)] flex items-center justify-center gap-2 disabled:opacity-50 touch-target active:scale-[0.99]" }, loading ? (element(Fragment, null,
                                element("div", { className: "w-3.5 h-3.5 border-2 border-white/30 border-t-white rounded-full animate-spin" }),
                                element("span", null, "Verifying Credentials..."))) : (element(Fragment, null,
                                element("span", null, "Sign In to Platform"),
                                element(ArrowRight, { className: "w-4 h-4 text-blue-100" }))))),
                        element("div", { className: "pt-5 mt-6 border-t border-slate-200" },
                            element("div", { className: "flex items-center justify-between mb-3" },
                                element("span", { className: "text-[10.5px] font-bold text-slate-500 uppercase tracking-wider" }, "Quick Role Demo Selector"),
                                element("span", { className: "text-[10px] font-semibold px-2 py-0.5 rounded-full bg-blue-50 text-[#2563EB] border border-blue-200" }, "1-Click Auto-Fill")),
                            element("div", { className: "flex flex-wrap gap-2" }, DEMO_ROLES.map((role) => {
                                const RoleIcon = role.icon;
                                const isPicked = selectedDemoRole === role.id;
                                return (element("button", { key: role.id, type: "button", onClick: () => handleQuickFill(role), className: `${role.spanClass} px-2.5 py-2 text-left rounded-xl border transition-all group flex items-center gap-2 ${isPicked
                                        ? 'bg-blue-50/80 border-[#2563EB] ring-2 ring-blue-500/20 shadow-xs'
                                        : 'bg-slate-50 hover:bg-blue-50/50 border-slate-200 hover:border-blue-300'}` },
                                    element("span", { className: `w-6 h-6 rounded-lg ${role.iconTileClass} flex items-center justify-center shrink-0 shadow-xs` },
                                        element(RoleIcon, { className: "w-3.5 h-3.5" })),
                                    element("div", { className: "min-w-0 flex-1" },
                                        element("div", { className: "flex items-center justify-between gap-1" },
                                            element("p", { className: "text-[11px] font-bold text-slate-800 whitespace-nowrap group-hover:text-[#2563EB]" }, role.label),
                                            isPicked && element(Check, { className: "w-3 h-3 text-[#2563EB] shrink-0" })),
                                        element("p", { className: "text-[10px] text-slate-500 whitespace-nowrap" }, role.shortTag))));
                            })))))),
            element("div", { className: "text-center text-[11px] text-slate-400 relative z-10" }, "Stateless JWT Session \u2022 Encrypted RBAC Portal"))));
};
