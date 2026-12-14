import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";

import { X } from "../../icons";
export const Modal = ({ isOpen, onClose, title, subtitle, children, footer, maxWidth = 'lg', }) => {
    observe(() => {
        const handleKeyDown = (e) => {
            if (e.key === 'Escape')
                onClose();
        };
        if (isOpen) {
            document.body.style.overflow = 'hidden';
            window.addEventListener('keydown', handleKeyDown);
        }
        return () => {
            document.body.style.overflow = 'unset';
            window.removeEventListener('keydown', handleKeyDown);
        };
    }, [isOpen, onClose]);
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
        element("div", { className: `w-full ${widthClasses} bg-white rounded-xl shadow-modal border border-surface-border overflow-hidden flex flex-col max-h-[90vh]`, onClick: (e) => e.stopPropagation() },
            element("div", { className: "flex items-start justify-between px-6 py-4 border-b border-surface-border" },
                element("div", null,
                    element("h3", { className: "text-lg font-bold text-ink-primary tracking-tight" }, title),
                    subtitle && (element("p", { className: "text-xs text-ink-secondary mt-0.5" }, subtitle))),
                element("button", { onClick: onClose, className: "p-1.5 rounded-lg text-ink-muted hover:text-ink-primary hover:bg-slate-100 transition-colors" },
                    element(X, { className: "w-4 h-4" }))),
            element("div", { className: "px-6 py-4 overflow-y-auto custom-scrollbar flex-1" }, children),
            footer && (element("div", { className: "px-6 py-3.5 bg-slate-50 border-t border-surface-border flex items-center justify-end gap-2.5" }, footer)))));
};
