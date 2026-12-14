import { backendClient } from './api';
export const humanReviewService = {
    saveChecklist: (id,checks)=>backendClient.put('/v1/human-reviews/'+id+'/checklist',checks),
    // 1. Human Review Queue & Details
    getReviewQueue: async (params) => {
        const response = await backendClient.get('/v1/human-reviews', { params });
        return response.data.data;
    },
    getReviewDetail: async (reviewId) => {
        const response = await backendClient.get(`/v1/human-reviews/${reviewId}`);
        return response.data.data;
    },
    getReviewForAssessment: async (assessmentId) => {
        const response = await backendClient.get(`/v1/human-reviews/assessment/${assessmentId}`);
        return response.data.data;
    },
    assignReviewer: async (reviewId, reviewerId) => {
        const response = await backendClient.post(`/v1/human-reviews/${reviewId}/assign`, null, { params: { reviewerId } });
        return response.data.data;
    },
    recordDecision: async (reviewId, request) => {
        const response = await backendClient.post(`/v1/human-reviews/${reviewId}/decisions`, request);
        return response.data.data;
    },
    escalateReview: async (reviewId, request) => {
        const response = await backendClient.post(`/v1/human-reviews/${reviewId}/escalate`, request);
        return response.data.data;
    },
    // 2. Physical Measurements
    recordMeasurement: async (assessmentId, request) => {
        const response = await backendClient.post(`/v1/quality/assessments/${assessmentId}/measurements`, request);
        return response.data.data;
    },
    getMeasurements: async (assessmentId) => {
        const response = await backendClient.get(`/v1/quality/assessments/${assessmentId}/measurements`);
        return response.data.data;
    },
    verifyMeasurement: async (measurementId, request) => {
        const response = await backendClient.put(`/v1/measurements/${measurementId}/verify`, request);
        return response.data.data;
    },
    // 3. Corrective Actions
    createCorrectiveAction: async (assessmentId, request) => {
        const response = await backendClient.post(`/v1/quality/assessments/${assessmentId}/corrective-actions`, request);
        return response.data.data;
    },
    getActionsForAssessment: async (assessmentId) => {
        const response = await backendClient.get(`/v1/quality/assessments/${assessmentId}/corrective-actions`);
        return response.data.data;
    },
    getCorrectiveActions: async (params) => {
        const response = await backendClient.get('/v1/corrective-actions', { params });
        return response.data.data;
    },
    getActionById: async (actionId) => {
        const response = await backendClient.get(`/v1/corrective-actions/${actionId}`);
        return response.data.data;
    },
    submitReworkEvidence: async (actionId, request) => {
        const response = await backendClient.post(`/v1/corrective-actions/${actionId}/submit`, request);
        return response.data.data;
    },
    verifyCorrectiveAction: async (actionId, request) => {
        const response = await backendClient.put(`/v1/corrective-actions/${actionId}/verify`, request);
        return response.data.data;
    },
    getMyVendorCorrectiveActions: async () => {
        const response = await backendClient.get('/v1/corrective-actions/my-actions');
        return response.data.data;
    },
    // 4. Reassessment & Revisions
    reassessAssessment: async (assessmentId) => {
        const response = await backendClient.post(`/v1/quality/assessments/${assessmentId}/reassess`);
        return response.data.data;
    },
    getAssessmentRevisions: async (assessmentId) => {
        const response = await backendClient.get(`/v1/quality/assessments/${assessmentId}/revisions`);
        return response.data.data;
    },
};
