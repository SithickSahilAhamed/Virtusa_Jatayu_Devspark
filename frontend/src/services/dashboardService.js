import { backendClient } from './api';
export const dashboardService = {
    getSummary: async (params) => {
        const cleanParams = {};
        if (params?.projectId && params.projectId !== 'ALL')
            cleanParams.projectId = params.projectId;
        if (params?.pincode)
            cleanParams.pincode = params.pincode.trim();
        if (params?.workZoneId && params.workZoneId !== 'ALL')
            cleanParams.workZoneId = params.workZoneId;
        if (params?.vendorId && params.vendorId !== 'ALL')
            cleanParams.vendorId = params.vendorId;
        if (params?.workType && params.workType !== 'ALL')
            cleanParams.workType = params.workType;
        if (params?.status && params.status !== 'ALL')
            cleanParams.status = params.status;
        if (params?.startDate)
            cleanParams.startDate = params.startDate;
        if (params?.endDate)
            cleanParams.endDate = params.endDate;
        const response = await backendClient.get('/v1/dashboard/summary', {
            params: cleanParams,
        });
        return response.data.data;
    },
    getAssignmentDistribution: async (params) => {
        const cleanParams = {};
        if (params?.projectId && params.projectId !== 'ALL')
            cleanParams.projectId = params.projectId;
        if (params?.pincode)
            cleanParams.pincode = params.pincode.trim();
        if (params?.workZoneId && params.workZoneId !== 'ALL')
            cleanParams.workZoneId = params.workZoneId;
        if (params?.vendorId && params.vendorId !== 'ALL')
            cleanParams.vendorId = params.vendorId;
        if (params?.workType && params.workType !== 'ALL')
            cleanParams.workType = params.workType;
        if (params?.startDate)
            cleanParams.startDate = params.startDate;
        if (params?.endDate)
            cleanParams.endDate = params.endDate;
        const response = await backendClient.get('/v1/dashboard/assignment-distribution', { params: cleanParams });
        return response.data.data;
    },
    getProjectProgress: async (projectId) => {
        const cleanParams = {};
        if (projectId && projectId !== 'ALL')
            cleanParams.projectId = projectId;
        const response = await backendClient.get('/v1/dashboard/project-progress', { params: cleanParams });
        return response.data.data;
    },
    getWorkZones: async (params) => {
        const cleanParams = {};
        if (params?.projectId && params.projectId !== 'ALL')
            cleanParams.projectId = params.projectId;
        if (params?.pincode)
            cleanParams.pincode = params.pincode.trim();
        if (params?.workZoneId && params.workZoneId !== 'ALL')
            cleanParams.workZoneId = params.workZoneId;
        if (params?.vendorId && params.vendorId !== 'ALL')
            cleanParams.vendorId = params.vendorId;
        if (params?.workType && params.workType !== 'ALL')
            cleanParams.workType = params.workType;
        if (params?.status && params.status !== 'ALL')
            cleanParams.status = params.status;
        cleanParams.page = params?.page ?? 0;
        cleanParams.size = params?.size ?? 20;
        if (params?.sort)
            cleanParams.sort = params.sort;
        const response = await backendClient.get('/v1/dashboard/work-zones', {
            params: cleanParams,
        });
        return response.data.data;
    },
    getDependencyMonitoring: async (projectId, workZoneId) => {
        const cleanParams = {};
        if (projectId && projectId !== 'ALL')
            cleanParams.projectId = projectId;
        if (workZoneId && workZoneId !== 'ALL')
            cleanParams.workZoneId = workZoneId;
        const response = await backendClient.get('/v1/dashboard/dependency-monitoring', { params: cleanParams });
        return response.data.data;
    },
    getVendorWorkload: async (projectId) => {
        const cleanParams = {};
        if (projectId && projectId !== 'ALL')
            cleanParams.projectId = projectId;
        const response = await backendClient.get('/v1/dashboard/vendor-workload', { params: cleanParams });
        return response.data.data;
    },
    getRecentActivity: async (projectId, page = 0, size = 10) => {
        const cleanParams = { page, size };
        if (projectId && projectId !== 'ALL')
            cleanParams.projectId = projectId;
        const response = await backendClient.get('/v1/dashboard/recent-activity', { params: cleanParams });
        return response.data.data;
    },
    globalSearch: async (query) => {
        const response = await backendClient.get('/v1/dashboard/search', {
            params: { q: query },
        });
        return response.data.data;
    },
};
