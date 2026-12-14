import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../view";
import { authService } from '../services/authService';
import { setInMemoryToken } from '../services/api';
import {routeNavigate} from '../navigation';
export function buildAuth(){
    const goToLogin=routeNavigate();
    const [user, setUser] = localSignal(null);
    const [permissions, setPermissions] = localSignal([]);
    const [isLoading, setIsLoading] = localSignal(true);
    const restoreSession = stable(async () => {
        try {
            const authData = await authService.refresh();
            setUser(authData.user);
            setPermissions(authData.permissions || []);
            return true;
        }
        catch {
            setUser(null);setPermissions([]);setInMemoryToken(null);return false;
        }
        finally {
            setIsLoading(false);
        }
    }, []);
    observe(() => {
        restoreSession();
        const handleSessionExpired = () => {
            setUser(null);
            setPermissions([]);
            setInMemoryToken(null);
        };
        const changed = e=>{setUser(e.detail.user);setPermissions(e.detail.permissions||[]);};
        const lost=()=>{setPermissions([]);goToLogin('/profile',{replace:true});};
        window.addEventListener('auth:delegation-ended',lost);
        window.addEventListener('auth:updated',changed);
        window.addEventListener('auth:session-expired', handleSessionExpired);
        return () => {
            window.removeEventListener('auth:session-expired', handleSessionExpired);
            window.removeEventListener('auth:updated',changed);
            window.removeEventListener('auth:delegation-ended',lost);
        };
    }, [restoreSession]);
    const login = async (credentials) => {
        setIsLoading(true);
        try {
            const authData = await authService.login(credentials);
            setUser(authData.user);
            setPermissions(authData.permissions);
            return {...authData.user,permissions:authData.permissions};
        }
        finally {
            setIsLoading(false);
        }
    };
    const logout = async () => {
        setIsLoading(true);
        try {
            await authService.logout();
        }
        catch {
            // offline logout
        }
        finally {
            setUser(null);
            setPermissions([]);
            setInMemoryToken(null);
            setIsLoading(false);
            window.location.replace("/login");
        }
    };
    const updateUser=stable((row)=>setUser(row),[]);
    const switchRole=async(role,name,email)=>{
        await logout();
        await goToLogin('/login',{replace:true,state:{email}});
    };
    const hasPermission = stable((permission) => {
        return permissions.includes(permission);
    }, [permissions, user?.role]);
    return {
        user,
        permissions,
        isAuthenticated: !!user,
        isLoading,
        login,
        logout,
        refreshSession: restoreSession,
        hasPermission,
        updateUser,
        switchRole,
    };
}
