import { backendClient } from './api';
export const aiVisionService = {
    analyzeEvidence: async (evidenceId) => {
        const response = await backendClient.post(`/v1/evidence/${evidenceId}/analyze`);
        return response.data.data;
    },
    getEvidenceAnalysis: async (evidenceId) => {
        const response = await backendClient.get(`/v1/evidence/${evidenceId}/analysis`);
        return response.data.data;
    },
    getInferenceById: async (inferenceId) => {
        const response = await backendClient.get(`/v1/ai/inferences/${inferenceId}`);
        return response.data.data;
    },
    getAvailableModels: async () => {
        const response = await backendClient.get('/v1/ai/models');
        return response.data.data;
    },
};
