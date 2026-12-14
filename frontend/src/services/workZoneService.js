import { backendClient } from './api';
export const workZoneService = {
    getWorkZones: async (params) => {
        const cleanParams = {};
        if (params?.projectId && params.projectId !== 'ALL')
            cleanParams.projectId = params.projectId;
        if (params?.pincode)
            cleanParams.pincode = params.pincode.trim();
        if (params?.status && params.status !== 'ALL')
            cleanParams.status = params.status;
        if (params?.locality)
            cleanParams.locality = params.locality;
        if (params?.search)
            cleanParams.search = params.search;
        cleanParams.page = params?.page ?? 0;
        cleanParams.size = params?.size ?? 10;
        cleanParams.sort = params?.sort ?? 'createdAt,desc';
        const response = await backendClient.get('/v1/work-zones', {
            params: cleanParams,
        });
        return response.data.data;
    },
    getWorkZoneById: async (id) => {
        const response = await backendClient.get(`/v1/work-zones/${id}`);
        return response.data.data;
    },
    createWorkZone: async (payload) => {
        const response = await backendClient.post('/v1/work-zones', payload);
        return response.data.data;
    },
    updateWorkZone: async (id, payload) => {
        const response = await backendClient.put(`/v1/work-zones/${id}`, payload);
        return response.data.data;
    },
    updateWorkZoneStatus: async (id, payload) => {
        const response = await backendClient.patch(`/v1/work-zones/${id}/status`, payload);
        return response.data.data;
    },
};
