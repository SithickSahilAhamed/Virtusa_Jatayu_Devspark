import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";
import { Navigate, Outlet } from '../navigation';

export const RoleGuard = ({ allowedRoles, children }) => {
    const { user } = authState();
    if (!user || !allowedRoles.includes(user.role)) {
        return element(Navigate, { to: "/unauthorized", replace: true });
    }
    return children ? element(Fragment, null, children) : element(Outlet, null);
};
