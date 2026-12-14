import { backendClient } from './api';
export const vendorService = {
    getVendors: async (params) => {
        const cleanParams = {};
        if (params?.search)
            cleanParams.search = params.search;
        if (params?.status && params.status !== 'ALL')
            cleanParams.status = params.status;
        if (params?.category && params.category !== 'ALL')
            cleanParams.category = params.category;
        if (params?.city)
            cleanParams.city = params.city;
        if (params?.district)
            cleanParams.district = params.district;
        cleanParams.page = params?.page ?? 0;
        cleanParams.size = params?.size ?? 10;
        cleanParams.sort = params?.sort ?? 'createdAt,desc';
        const response = await backendClient.get('/v1/vendors', {
            params: cleanParams,
        });
        return response.data.data;
    },
    getVendorById: async (id) => {
        const response = await backendClient.get(`/v1/vendors/${id}`);
        return response.data.data;
    },
    createVendor: async (payload) => {
        const response = await backendClient.post('/v1/vendors', payload);
        return response.data.data;
    },
    updateVendor: async (id, payload) => {
        const response = await backendClient.put(`/v1/vendors/${id}`, payload);
        return response.data.data;
    },
    updateVendorStatus: async (id, payload) => {
        const response = await backendClient.patch(`/v1/vendors/${id}/status`, payload);
        return response.data.data;
    },
};
