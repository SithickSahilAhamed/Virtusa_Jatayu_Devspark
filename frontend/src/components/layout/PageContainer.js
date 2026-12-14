import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";
export const PageContainer = ({ children, className = '' }) => {
    return (element("div", { className: `w-full min-w-0 ${className}` }, children));
};
