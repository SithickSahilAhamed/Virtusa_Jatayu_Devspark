import { backendClient } from './api';
export const evidenceService = {
    uploadEvidence: async (assignmentId, files, category, description, captureTimestamp, latitude, longitude) => {
        const formData = new FormData();
        files.forEach((file) => {
            formData.append('files', file);
        });
        formData.append('category', category);
        if (description)
            formData.append('description', description);
        if (captureTimestamp)
            formData.append('captureTimestamp', captureTimestamp);
        if (latitude !== undefined)
            formData.append('latitude', latitude.toString());
        if (longitude !== undefined)
            formData.append('longitude', longitude.toString());
        const response = await backendClient.post(`/v1/work-assignments/${assignmentId}/evidence`, formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
        return response.data.data;
    },
    getAssignmentEvidence: async (assignmentId, category, page = 0, size = 20) => {
        const params = { page, size };
        if (category && category !== 'ALL') {
            params.category = category;
        }
        const response = await backendClient.get(`/v1/work-assignments/${assignmentId}/evidence`, { params });
        return response.data.data;
    },
    getEvidenceDetails: async (evidenceId) => {
        const response = await backendClient.get(`/v1/evidence/${evidenceId}`);
        return response.data.data;
    },
    verifyIntegrity: async (evidenceId) => {
        const response = await backendClient.get(`/v1/evidence/${evidenceId}/integrity`);
        return response.data.data;
    },
    reviewEvidence: async (evidenceId, reviewStatus, reviewNotes) => {
        const response = await backendClient.post(`/v1/evidence/${evidenceId}/review`, { reviewStatus, reviewNotes });
        return response.data.data;
    },
    deleteEvidence: async (evidenceId, reason) => {
        await backendClient.delete(`/v1/evidence/${evidenceId}`, {
            params: { reason },
        });
    },
    getFileUrl: (evidenceId) => {
        return `/api/v1/evidence/${evidenceId}/file`;
    },
    getPreviewUrl: (evidenceId) => {
        return `/api/v1/evidence/${evidenceId}/preview`;
    },
};
