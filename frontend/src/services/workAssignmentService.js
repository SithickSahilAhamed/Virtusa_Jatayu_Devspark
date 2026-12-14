import { backendClient } from './api';
export const workAssignmentService = {
    getAssignments: async (params) => {
        const cleanParams = {};
        if (params?.projectId && params.projectId !== 'ALL')
            cleanParams.projectId = params.projectId;
        if (params?.workZoneId)
            cleanParams.workZoneId = params.workZoneId;
        if (params?.pincode)
            cleanParams.pincode = params.pincode.trim();
        if (params?.vendorId && params.vendorId !== 'ALL')
            cleanParams.vendorId = params.vendorId;
        if (params?.workType && params.workType !== 'ALL')
            cleanParams.workType = params.workType;
        if (params?.status && params.status !== 'ALL')
            cleanParams.status = params.status;
        if (params?.priority && params.priority !== 'ALL')
            cleanParams.priority = params.priority;
        if (params?.startDateFrom)
            cleanParams.startDateFrom = params.startDateFrom;
        if (params?.startDateTo)
            cleanParams.startDateTo = params.startDateTo;
        if (params?.search)
            cleanParams.search = params.search;
        cleanParams.page = params?.page ?? 0;
        cleanParams.size = params?.size ?? 10;
        cleanParams.sort = params?.sort ?? 'createdAt,desc';
        const response = await backendClient.get('/v1/work-assignments', {
            params: cleanParams,
        });
        return response.data.data;
    },
    getAssignmentById: async (id) => {
        const response = await backendClient.get(`/v1/work-assignments/${id}`);
        return response.data.data;
    },
    createAssignment: async (payload) => {
        const response = await backendClient.post('/v1/work-assignments', payload);
        return response.data.data;
    },
    updateAssignment: async (id, payload) => {
        const response = await backendClient.put(`/v1/work-assignments/${id}`, payload);
        return response.data.data;
    },
    updateAssignmentStatus: async (id, payload) => {
        const response = await backendClient.patch(`/v1/work-assignments/${id}/status`, payload);
        return response.data.data;
    },
    cancelAssignment: async (id, payload) => {
        const response = await backendClient.post(`/v1/work-assignments/${id}/cancel`, payload);
        return response.data.data;
    },
    getVendorMyAssignments: async (params) => {
        const cleanParams = {
            page: params?.page ?? 0,
            size: params?.size ?? 10,
            sort: params?.sort ?? 'createdAt,desc',
        };
        const response = await backendClient.get('/v1/vendors/me/work-assignments', {
            params: cleanParams,
        });
        return response.data.data;
    },
    // Stage 6 Dependency & Conflict Engine Endpoints
    validateAssignment: async (payload) => {
        const response = await backendClient.post('/v1/work-assignments/validate', payload);
        return response.data.data;
    },
    releasePrerequisite: async (id, payload) => {
        const response = await backendClient.post(`/v1/work-assignments/${id}/release`, payload);
        return response.data.data;
    },
};
