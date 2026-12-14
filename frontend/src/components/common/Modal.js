import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";

import { X } from "../../icons";
export const Modal = ({ isOpen, onClose, title, subtitle, children, footer, maxWidth = 'lg', }) => {
    const panel=reference(null);
    const close=reference(onClose);
    close.current=onClose;
    observe(()=>{
        if(!isOpen||!panel.current)return;
        const node=panel.current,prev=document.activeElement,old=document.body.style.overflow;
        const controls=()=>[...node.querySelectorAll('button:not(:disabled),input:not(:disabled),textarea,select,a[href],[tabindex="0"]')].filter(x=>x.getClientRects().length);
        const key=e=>{
            if(e.key==='Escape'){e.preventDefault();close.current();return;}
            if(e.key!=='Tab')return;
            const items=controls();
            if(!items.length){e.preventDefault();node.focus();return;}
            if(e.shiftKey&&document.activeElement===items[0]){e.preventDefault();items.at(-1).focus();}
            else if(!e.shiftKey&&document.activeElement===items.at(-1)){e.preventDefault();items[0].focus();}
        };
        document.body.style.overflow='hidden';
        node.addEventListener('keydown',key);
        (controls()[0]||node).focus();
        return ()=>{
            document.body.style.overflow=old;
            node.removeEventListener('keydown',key);
            if(prev?.isConnected)prev.focus();
        };
    },[isOpen]);
    if (!isOpen)
        return null;
    const widthClasses = {
        sm: 'max-w-sm',
        md: 'max-w-md',
        lg: 'max-w-lg',
        xl: 'max-w-xl',
        '2xl': 'max-w-2xl',
    }[maxWidth];
    return (element("div", { className: "fixed inset-0 z-50 flex items-center justify-center p-4 bg-navy-950/60 backdrop-blur-sm animate-in fade-in duration-200" },
        element("div", { ref:panel,role:"dialog","aria-label":typeof title==="string"?title:"Details","aria-modal":"true",tabIndex:-1,className: `min-w-0 w-full ${widthClasses} bg-white rounded-xl shadow-modal border border-surface-border overflow-hidden flex flex-col max-h-[90vh]`, onClick: (e) => e.stopPropagation() },
            element("div", { className: "flex items-start justify-between px-6 py-4 border-b border-surface-border" },
                element("div", null,
                    element("h3", { className: "text-lg font-bold text-ink-primary tracking-tight" }, title),
                    subtitle && (element("p", { className: "text-xs text-ink-secondary mt-0.5" }, subtitle))),
                element("button", { "aria-label":"Close dialog",type:"button",onClick: onClose, className: "p-1.5 rounded-lg text-ink-muted hover:text-ink-primary hover:bg-slate-100 transition-colors" },
                    element(X, { className: "w-4 h-4" }))),
            element("div", { className: "px-6 py-4 overflow-y-auto custom-scrollbar flex-1" }, children),
            footer && (element("div", { className: "px-6 py-3.5 bg-slate-50 border-t border-surface-border flex flex-wrap items-center justify-end gap-2.5" }, footer)))));
};
