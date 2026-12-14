import { backendClient } from './api';
export const workertrustService = {
    listWorkers: async (params) => {
        const cleanParams = {};
        if (params?.status && params.status !== 'ALL')
            cleanParams.status = params.status;
        if (params?.search)
            cleanParams.search = params.search;
        if (params?.vendorId)
            cleanParams.vendorId = params.vendorId;
        cleanParams.page = params?.page ?? 0;
        cleanParams.size = params?.size ?? 15;
        const res = await backendClient.get('/v1/workertrust/workers', {
            params: cleanParams,
        });
        return res.data.data;
    },
    getWorkerDetail: async (workerId) => {
        const res = await backendClient.get(`/v1/workertrust/workers/${workerId}`);
        return res.data.data;
    },
    registerWorker: async (payload) => {
        const res = await backendClient.post('/v1/workertrust/workers', payload);
        return res.data.data;
    },
    uploadDocument: async (workerId, documentType, originalFilename, contentType, fileSize, secureStorageReference) => {
        const params = {
            documentType,
            originalFilename,
            contentType,
            fileSize,
            secureStorageReference,
        };
        const res = await backendClient.post(`/v1/workertrust/workers/${workerId}/documents`, null, {
            params,
        });
        return res.data.data;
    },
    reviewDocument: async (documentId, documentStatus, reviewNotes) => {
        const res = await backendClient.patch(`/v1/workertrust/documents/${documentId}/review`, {
            documentStatus,
            reviewNotes,
        });
        return res.data.data;
    },
    reviewVerification: async (verificationId, verificationStatus, reviewNotes) => {
        const res = await backendClient.patch(`/v1/workertrust/verifications/${verificationId}/review`, {
            verificationStatus,
            reviewNotes,
        });
        return res.data.data;
    },
    addCertification: async (workerId, payload) => {
        const res = await backendClient.post(`/v1/workertrust/workers/${workerId}/certifications`, payload);
        return res.data.data;
    },
    verifyCertification: async (certId, status) => {
        const res = await backendClient.patch(`/v1/workertrust/certifications/${certId}/verify`, null, {
            params: { status },
        });
        return res.data.data;
    },
    approveWorker: async (workerId, payload) => {
        const res = await backendClient.post(`/v1/workertrust/workers/${workerId}/approval`, payload);
        return res.data.data;
    },
    suspendWorker: async (workerId, payload) => {
        const res = await backendClient.post(`/v1/workertrust/workers/${workerId}/suspend`, payload);
        return res.data.data;
    },
    reactivateWorker: async (workerId, payload) => {
        const res = await backendClient.post(`/v1/workertrust/workers/${workerId}/reactivate`, payload);
        return res.data.data;
    },
    getQrBadge: async (workerId) => {
        const res = await backendClient.get(`/v1/workertrust/workers/${workerId}/qr-badge`);
        return res.data.data;
    },
    assignWorker: async (workerId, payload) => {
        const res = await backendClient.post(`/v1/workertrust/workers/${workerId}/assignments`, payload);
        return res.data.data;
    },
    cancelAssignment: async (assignmentId) => {
        const res = await backendClient.delete(`/v1/workertrust/assignments/${assignmentId}`);
        return res.data.data;
    },
    checkIn: async (payload) => {
        const res = await backendClient.post('/v1/workertrust/site-access/check-in', payload);
        return res.data.data;
    },
    checkOut: async (identifier) => {
        const res = await backendClient.post('/v1/workertrust/site-access/check-out', { identifier });
        return res.data.data;
    },
    getEmergencyHeadcount: async (projectId, workZoneId) => {
        const res = await backendClient.get('/v1/workertrust/site-access/emergency-headcount', {
            params: { projectId, workZoneId },
        });
        return res.data.data;
    },
    getAttendanceHistory: async (vendorId, page = 0, size = 20) => {
        const res = await backendClient.get('/v1/workertrust/site-access/attendance', {
            params: { vendorId, page, size },
        });
        return res.data.data;
    },
    reportIncident: async (payload) => {
        const res = await backendClient.post('/v1/workertrust/incidents', payload);
        return res.data.data;
    },
    listIncidents: async (params) => {
        const cleanParams = {};
        if (params?.status)
            cleanParams.status = params.status;
        if (params?.severity)
            cleanParams.severity = params.severity;
        if (params?.projectId)
            cleanParams.projectId = params.projectId;
        cleanParams.page = params?.page ?? 0;
        cleanParams.size = params?.size ?? 15;
        const res = await backendClient.get('/v1/workertrust/incidents', {
            params: cleanParams,
        });
        return res.data.data;
    },
    resolveIncident: async (incidentId, payload) => {
        const res = await backendClient.patch(`/v1/workertrust/incidents/${incidentId}/resolve`, payload);
        return res.data.data;
    },
    getAnalytics: async (projectId, vendorId) => {
        const res = await backendClient.get('/v1/workertrust/analytics', {
            params: { projectId, vendorId },
        });
        return res.data.data;
    },
};
