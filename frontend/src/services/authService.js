import { backendClient, setInMemoryToken } from './api';
export const rolePermissionsMap = {
    PLATFORM_ADMIN: [
        'VIEW_OVERVIEW', 'MANAGE_USERS', 'MANAGE_PROJECTS', 'VIEW_PROJECTS',
        'VIEW_WORK_ZONES', 'ALLOCATE_WORK', 'VIEW_ASSIGNED_WORK', 'SUBMIT_EVIDENCE',
        'REVIEW_EVIDENCE', 'APPROVE_QUALITY_REVIEW', 'VIEW_MILESTONES', 'AUTHORIZE_PAYMENTS', 'VIEW_AUDIT_TRAIL',
        'PROJECT_CREATE', 'PROJECT_UPDATE', 'PROJECT_STATUS_MANAGE', 'PROJECT_MANAGER_ASSIGN', 'PROJECT_VENDOR_ASSOCIATE',
        'VENDOR_VIEW', 'VENDOR_CREATE', 'VENDOR_UPDATE', 'VENDOR_STATUS_MANAGE', 'VENDOR_PROJECT_ASSOCIATE',
        'WORK_ZONE_VIEW', 'WORK_ZONE_CREATE', 'WORK_ZONE_UPDATE', 'WORK_ZONE_STATUS_MANAGE',
        'WORK_ASSIGNMENT_VIEW', 'WORK_ASSIGNMENT_CREATE', 'WORK_ASSIGNMENT_UPDATE', 'WORK_ASSIGNMENT_CANCEL', 'WORK_ASSIGNMENT_RELEASE',
        'DEPENDENCY_VIEW', 'DEPENDENCY_MANAGE', 'VIEW_ANALYTICS', 'EXPORT_REPORTS', 'VERIFY_AUDIT_INTEGRITY',
        'WORKER_VIEW', 'WORKER_REGISTER', 'WORKER_VERIFY', 'WORKER_APPROVE', 'WORKER_ASSIGN',
        'WORKER_SITE_ACCESS', 'WORKER_SAFETY', 'WORKER_HEADCOUNT', 'WORKER_ANALYTICS',
        'INTELLIGENCE_VIEW', 'CONTRACT_VIEW', 'CONTRACT_MANAGE', 'DEFECT_VIEW', 'DEFECT_MANAGE', 'RISK_VIEW', 'RISK_MANAGE'
    ],
    PROJECT_MANAGER: [
        'VIEW_OVERVIEW', 'MANAGE_PROJECTS', 'VIEW_PROJECTS', 'VIEW_WORK_ZONES',
        'ALLOCATE_WORK', 'VIEW_ASSIGNED_WORK', 'VIEW_MILESTONES', 'VIEW_AUDIT_TRAIL',
        'PROJECT_UPDATE', 'PROJECT_VENDOR_ASSOCIATE', 'VENDOR_VIEW', 'VENDOR_PROJECT_ASSOCIATE',
        'WORK_ZONE_VIEW', 'WORK_ASSIGNMENT_VIEW', 'WORK_ASSIGNMENT_CREATE', 'WORK_ASSIGNMENT_UPDATE', 'WORK_ASSIGNMENT_RELEASE',
        'DEPENDENCY_VIEW', 'DEPENDENCY_MANAGE', 'VIEW_ANALYTICS', 'EXPORT_REPORTS',
        'WORKER_VIEW', 'WORKER_APPROVE', 'WORKER_ASSIGN', 'WORKER_SITE_ACCESS', 'WORKER_HEADCOUNT', 'WORKER_ANALYTICS',
        'INTELLIGENCE_VIEW', 'CONTRACT_VIEW', 'CONTRACT_MANAGE', 'DEFECT_VIEW', 'RISK_VIEW'
    ],
    VENDOR: [
        'VIEW_ASSIGNED_WORK', 'SUBMIT_EVIDENCE', 'VIEW_MILESTONES', 'VIEW_PROJECTS',
        'VENDOR_VIEW', 'WORK_ASSIGNMENT_VIEW', 'WORK_ASSIGNMENT_ACCEPT', 'WORK_ASSIGNMENT_REJECT',
        'WORK_ASSIGNMENT_START', 'WORK_ASSIGNMENT_COMPLETE', 'WORKER_VIEW', 'WORKER_REGISTER'
    ],
    FIELD_ENGINEER: [
        'VIEW_OVERVIEW', 'VIEW_PROJECTS', 'VIEW_WORK_ZONES', 'VIEW_ASSIGNED_WORK',
        'REVIEW_EVIDENCE', 'APPROVE_QUALITY_REVIEW', 'VIEW_MILESTONES', 'VIEW_AUDIT_TRAIL',
        'VENDOR_VIEW', 'WORK_ZONE_VIEW', 'WORK_ASSIGNMENT_VIEW', 'WORK_ASSIGNMENT_RELEASE',
        'DEPENDENCY_VIEW', 'WORKER_VIEW', 'WORKER_SITE_ACCESS', 'WORKER_SAFETY', 'WORKER_HEADCOUNT',
        'INTELLIGENCE_VIEW', 'CONTRACT_VIEW', 'DEFECT_VIEW', 'DEFECT_MANAGE', 'RISK_VIEW'
    ],
    FINANCE_OFFICER: [
        'VIEW_OVERVIEW', 'VIEW_PROJECTS', 'VIEW_WORK_ZONES', 'VIEW_MILESTONES',
        'AUTHORIZE_PAYMENTS', 'VIEW_AUDIT_TRAIL', 'VENDOR_VIEW',
        'VIEW_ANALYTICS', 'EXPORT_REPORTS', 'WORKER_VIEW', 'WORKER_HEADCOUNT', 'WORKER_ANALYTICS',
        'INTELLIGENCE_VIEW', 'CONTRACT_VIEW', 'RISK_VIEW'
    ],
};
export const authService = {
    login: async (credentials) => {
            const response = await backendClient.post('/auth/login', credentials, {timeout:12000});
            const authData = response.data.data;
            setInMemoryToken(authData.accessToken);
            return authData;
    },
    refresh: async () => {
        const response = await backendClient.post('/auth/refresh', {}, {timeout:5000});
        const authData = response.data.data;
        setInMemoryToken(authData.accessToken);
        return authData;
    },
    logout: async () => {
        try {
            await backendClient.post('/auth/logout');
        }
        catch {
            // Ignore network errors on logout
        }
        finally {
            setInMemoryToken(null);
        }
    },
    getCurrentUser: async () => {
        const response = await backendClient.get('/auth/me');
        return response.data.data;
    },
    register: async (payload) => {
        const response = await backendClient.post('/auth/register', payload);
        return response.data.data;
    },
};
