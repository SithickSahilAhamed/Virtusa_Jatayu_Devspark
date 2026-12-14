import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
export const FilterBar = ({ options, selected, onSelect, className = '', }) => {
    return (element("div", { className: `flex items-center gap-1.5 overflow-x-auto pb-1 ${className}` }, options.map((opt) => {
        const isSelected = selected === opt.value;
        return (element("button", { key: opt.value, onClick: () => onSelect(opt.value), className: `px-3 py-1.5 text-xs font-semibold rounded-xl transition-all whitespace-nowrap flex items-center gap-1.5 border ${isSelected
                ? 'bg-[#2563EB] text-white border-[#2563EB] shadow-[0_2px_8px_rgba(37,99,235,0.22)]'
                : 'bg-white text-slate-600 border-slate-200 hover:bg-blue-50/50 hover:border-blue-200 hover:text-slate-900'}` },
            element("span", null, opt.label),
            opt.count !== undefined && (element("span", { className: `px-1.5 py-0.5 rounded-full text-[10px] font-bold ${isSelected
                    ? 'bg-blue-700 text-white'
                    : 'bg-slate-100 text-slate-600'}` }, opt.count))));
    })));
};
