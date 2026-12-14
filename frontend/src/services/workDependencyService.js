import { backendClient } from './api';
export const workDependencyService = {
    getAllRules: async (params) => {
        const cleanParams = {};
        if (params?.projectId && params.projectId !== 'ALL')
            cleanParams.projectId = params.projectId;
        if (params?.isActive !== undefined)
            cleanParams.isActive = params.isActive;
        cleanParams.page = params?.page ?? 0;
        cleanParams.size = params?.size ?? 20;
        cleanParams.sort = params?.sort ?? 'priority,asc';
        const response = await backendClient.get('/v1/work-dependencies', { params: cleanParams });
        return response.data.data;
    },
    getApplicableRules: async (workType, projectId) => {
        const cleanParams = {};
        if (projectId && projectId !== 'ALL')
            cleanParams.projectId = projectId;
        const response = await backendClient.get(`/v1/work-dependencies/work-type/${workType}`, { params: cleanParams });
        return response.data.data;
    },
    createRule: async (payload) => {
        const response = await backendClient.post('/v1/work-dependencies', payload);
        return response.data.data;
    },
    updateRule: async (id, payload) => {
        const response = await backendClient.put(`/v1/work-dependencies/${id}`, payload);
        return response.data.data;
    },
    toggleStatus: async (id, isActive) => {
        const response = await backendClient.patch(`/v1/work-dependencies/${id}/status`, { isActive });
        return response.data.data;
    },
};
