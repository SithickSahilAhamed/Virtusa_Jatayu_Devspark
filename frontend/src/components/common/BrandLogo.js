import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
export const BrandLogo = ({ size = 'md', showText = true, showTagline = false, theme = 'dark', className = '', }) => {
    const iconDimensions = {
        xs: 'w-6 h-6',
        sm: 'w-8 h-8',
        md: 'w-10 h-10',
        lg: 'w-12 h-12',
        xl: 'w-16 h-16',
    }[size];
    const titleSizes = {
        xs: 'text-xs',
        sm: 'text-sm',
        md: 'text-base',
        lg: 'text-xl',
        xl: 'text-2xl',
    }[size];
    const isDark = theme === 'dark';
    return (element("div", { className: `inline-flex items-center gap-3 ${className}` },
        element("div", { className: `${iconDimensions} relative shrink-0 flex items-center justify-center` },
            element("svg", { viewBox: "0 0 48 48", fill: "none", xmlns: "http://www.w3.org/2000/svg", className: "w-full h-full drop-shadow-sm transition-transform duration-200 hover:scale-105" },
                element("polygon", { points: "24,3 43,13.5 43,34.5 24,45 5,34.5 5,13.5", fill: isDark ? '#10243A' : '#FFFFFF', stroke: isDark ? '#24445F' : '#DCE3E8', strokeWidth: "2.5", strokeLinejoin: "round" }),
                element("line", { x1: "5", y1: "24", x2: "43", y2: "24", stroke: isDark ? '#24445F' : '#E2E8F0', strokeWidth: "1", strokeDasharray: "2 2" }),
                element("line", { x1: "24", y1: "3", x2: "24", y2: "45", stroke: isDark ? '#24445F' : '#E2E8F0', strokeWidth: "1", strokeDasharray: "2 2" }),
                element("path", { d: "M12 30 L24 24 L36 30", stroke: "#2563EB", strokeWidth: "2.5", strokeLinecap: "round", strokeLinejoin: "round" }),
                element("path", { d: "M24 10 L24 24", stroke: "#F5A623", strokeWidth: "3", strokeLinecap: "round" }),
                element("circle", { cx: "12", cy: "30", r: "3", fill: "#2563EB" }),
                element("circle", { cx: "36", cy: "30", r: "3", fill: "#2563EB" }),
                element("circle", { cx: "24", cy: "10", r: "2.5", fill: "#F5A623" }),
                element("circle", { cx: "24", cy: "24", r: "5.5", fill: "#F5A623" }),
                element("circle", { cx: "24", cy: "24", r: "2.5", fill: "#FFFFFF" }),
                element("circle", { cx: "24", cy: "24", r: "7.5", stroke: "#2563EB", strokeWidth: "1.5", strokeDasharray: "3 2" }))),
        showText && (element("div", { className: "flex flex-col justify-center leading-tight" },
            element("div", { className: "flex items-center gap-1.5" },
                element("span", { className: `font-black tracking-tight ${titleSizes} ${isDark ? 'text-white' : 'text-[#10243A]'}` }, "InfraPulse"),
                element("span", { className: `font-extrabold text-[10px] tracking-wider px-1.5 py-0.5 rounded-md font-mono border ${isDark
                        ? 'bg-gradient-to-r from-blue-500/20 to-emerald-500/20 text-blue-300 border-blue-500/30 shadow-[0_0_8px_rgba(20,184,166,0.25)]'
                        : 'bg-blue-50 text-[#2563EB] border-blue-200/90 shadow-2xs'}` }, "AI")),
            showTagline && (element("span", { className: `text-[9.5px] font-semibold tracking-wider uppercase mt-0.5 ${isDark ? 'text-slate-400' : 'text-slate-500'}` }, "Infrastructure Operations"))))));
};
