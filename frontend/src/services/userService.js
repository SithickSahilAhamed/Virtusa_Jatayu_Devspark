import { backendClient } from './api';
export const userService = {
    getUsers: async () => {
        const response = await backendClient.get('/users');
        return response.data.data;
    },
    getUserById: async (id) => {
        const response = await backendClient.get(`/users/${id}`);
        return response.data.data;
    },
    createUser: async (payload) => {
        const response = await backendClient.post('/users', payload);
        return response.data.data;
    },
    updateUserStatus: async (id, payload) => {
        const response = await backendClient.patch(`/users/${id}/status`, payload);
        return response.data.data;
    },
    updateUserRole: async (id, payload) => {
        const response = await backendClient.patch(`/users/${id}/role`, payload);
        return response.data.data;
    },
};
