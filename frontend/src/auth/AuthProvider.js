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
        window.addEventListener('auth:session-expired', handleSessionExpired);
        return () => {
            window.removeEventListener('auth:session-expired', handleSessionExpired);
        };
    }, [restoreSession]);
    const login = async (credentials) => {
        setIsLoading(true);
        try {
            const authData = await authService.login(credentials);
            setUser(authData.user);
            setPermissions(authData.permissions);
            return authData.user;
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
        }
    };
    const updateUser=stable((row)=>setUser(row),[]);
    const switchRole=async(role,name,email)=>{
        await logout();
        await goToLogin('/login',{replace:true,state:{email}});
    };
    const hasPermission = stable((permission) => {
        if (user?.role === 'PLATFORM_ADMIN')
            return true;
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
