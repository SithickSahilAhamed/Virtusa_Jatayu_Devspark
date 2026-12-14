import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";
import { Navigate, Outlet } from '../navigation';

export const PermissionGuard = ({ requiredPermission, children }) => {
    const { hasPermission } = authState();
    if (!hasPermission(requiredPermission)) {
        return element(Navigate, { to: "/unauthorized", replace: true });
    }
    return children ? element(Fragment, null, children) : element(Outlet, null);
};
