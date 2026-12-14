import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
import { Inbox } from "../../icons";
export const EmptyState = ({ icon: Icon = Inbox, title, description, action, }) => {
    return (element("div", { className: "flex flex-col items-center justify-center py-12 px-4 text-center bg-white rounded-xl border border-surface-border" },
        element("div", { className: "w-12 h-12 rounded-full bg-slate-50 border border-slate-200 flex items-center justify-center text-ink-muted mb-4" },
            element(Icon, { className: "w-6 h-6" })),
        element("h3", { className: "text-base font-semibold text-ink-primary mb-1" }, title),
        element("p", { className: "text-sm text-ink-secondary max-w-sm mb-6" }, description),
        action));
};
