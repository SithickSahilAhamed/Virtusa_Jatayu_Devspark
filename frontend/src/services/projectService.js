import { backendClient } from './api';
export const projectService = {
    getProjects: async (params) => {
        const cleanParams = {};
        if (params?.search)
            cleanParams.search = params.search;
        if (params?.status && params.status !== 'ALL')
            cleanParams.status = params.status;
        if (params?.projectType && params.projectType !== 'ALL')
            cleanParams.projectType = params.projectType;
        if (params?.region && params.region !== 'ALL')
            cleanParams.region = params.region;
        cleanParams.page = params?.page ?? 0;
        cleanParams.size = params?.size ?? 10;
        cleanParams.sort = params?.sort ?? 'createdAt,desc';
        const response = await backendClient.get('/v1/projects', {
            params: cleanParams,
        });
        return response.data.data;
    },
    getProjectById: async (id) => {
        const response = await backendClient.get(`/v1/projects/${id}`);
        return response.data.data;
    },
    createProject: async (payload) => {
        const response = await backendClient.post('/v1/projects', payload);
        return response.data.data;
    },
    updateProject: async (id, payload) => {
        const response = await backendClient.put(`/v1/projects/${id}`, payload);
        return response.data.data;
    },
    updateProjectStatus: async (id, payload) => {
        const response = await backendClient.patch(`/v1/projects/${id}/status`, payload);
        return response.data.data;
    },
    assignManager: async (id, payload) => {
        const response = await backendClient.put(`/v1/projects/${id}/manager`, payload);
        return response.data.data;
    },
    associateVendor: async (projectId, payload) => {
        const response = await backendClient.post(`/v1/projects/${projectId}/vendors`, payload);
        return response.data.data;
    },
    removeVendorAssociation: async (projectId, vendorId) => {
        await backendClient.delete(`/v1/projects/${projectId}/vendors/${vendorId}`);
    },
};
