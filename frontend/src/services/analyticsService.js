import { backendClient } from './api';
export const analyticsService = {
    getOperationalDashboard: async (projectId) => {
        const params = {};
        if (projectId && projectId !== 'ALL')
            params.projectId = projectId;
        const res = await backendClient.get('/v1/analytics/dashboard/summary', { params });
        return res.data.data;
    },
    getVendorPerformance: async (vendorId, projectId, startDate, endDate) => {
        const params = {};
        if (projectId && projectId !== 'ALL')
            params.projectId = projectId;
        if (startDate)
            params.startDate = startDate;
        if (endDate)
            params.endDate = endDate;
        const res = await backendClient.get(`/v1/analytics/vendors/${vendorId}`, { params });
        return res.data.data;
    },
    getAllVendorsPerformance: async (projectId) => {
        const params = {};
        if (projectId && projectId !== 'ALL')
            params.projectId = projectId;
        const res = await backendClient.get('/v1/analytics/vendors', { params });
        return res.data.data;
    },
    getVendorRankings: async (projectId) => {
        const params = {};
        if (projectId && projectId !== 'ALL')
            params.projectId = projectId;
        const res = await backendClient.get('/v1/analytics/vendors/rankings', { params });
        return res.data.data;
    },
    compareVendors: async (vendorIds, projectId) => {
        const params = { vendorIds: vendorIds.join(',') };
        if (projectId && projectId !== 'ALL')
            params.projectId = projectId;
        const res = await backendClient.get('/v1/analytics/vendors/comparison', { params });
        return res.data.data;
    },
    getProjectPerformance: async (projectId) => {
        const res = await backendClient.get(`/v1/analytics/projects/${projectId}`);
        return res.data.data;
    },
    getAllProjectsPerformance: async () => {
        const res = await backendClient.get('/v1/analytics/projects');
        return res.data.data;
    },
    getScoringConfigurations: async () => {
        const res = await backendClient.get('/v1/analytics/scoring-configs');
        return res.data.data;
    },
    getActiveScoringConfiguration: async () => {
        const res = await backendClient.get('/v1/analytics/scoring-configs/active');
        return res.data.data;
    },
    createScoringConfiguration: async (payload) => {
        const res = await backendClient.post('/v1/analytics/scoring-configs', payload);
        return res.data.data;
    },
    activateScoringConfiguration: async (configId) => {
        const res = await backendClient.patch(`/v1/analytics/scoring-configs/${configId}/activate`);
        return res.data.data;
    },
    exportReport: async (req) => {
        const res = await backendClient.post('/v1/reports/export', req);
        return res.data.data;
    },
    getReportJobStatus: async (jobId) => {
        const res = await backendClient.get(`/v1/reports/jobs/${jobId}`);
        return res.data.data;
    },
    getReportJobs: async (page = 0, size = 10) => {
        const res = await backendClient.get('/v1/reports/jobs', { params: { page, size } });
        return res.data.data;
    },
    downloadReportContent: async (jobId) => {
        const res = await backendClient.get(`/v1/reports/jobs/${jobId}/download`, {
            responseType: 'blob',
        });
        return res.data;
    },
};
