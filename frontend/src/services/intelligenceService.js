import { backendClient } from './api';
export const intelligenceService = {
    // Unified Intelligence
    async getOverview(projectId) {
        const res = await backendClient.get(`/v1/intelligence/overview`, { params: { projectId } });
        return res.data.data;
    },
    // Module A — Contract Intelligence
    async listContracts(params) {
        const res = await backendClient.get(`/v1/intelligence/contracts`, { params });
        return res.data.data;
    },
    async getContract(id) {
        const res = await backendClient.get(`/v1/intelligence/contracts/${id}`);
        return res.data.data;
    },
    async createContract(data) {
        const res = await backendClient.post(`/v1/intelligence/contracts`, data);
        return res.data.data;
    },
    async uploadContractDocument(contractId, file, documentTitle) {
        const formData = new FormData();
        formData.append('file', file);
        if (documentTitle)
            formData.append('documentTitle', documentTitle);
        const res = await backendClient.post(`/v1/intelligence/contracts/${contractId}/documents`, formData, {
            headers: { 'Content-Type': 'multipart/form-data' },
        });
        return res.data.data;
    },
    async listRequirements(params) {
        const res = await backendClient.get(`/v1/intelligence/requirements`, { params });
        return res.data.data;
    },
    async getRequirement(id) {
        const res = await backendClient.get(`/v1/intelligence/requirements/${id}`);
        return res.data.data;
    },
    async approveRequirement(id, notes) {
        const res = await backendClient.patch(`/v1/intelligence/requirements/${id}/approve`, null, {
            params: { notes },
        });
        return res.data.data;
    },
    async rejectRequirement(id, notes) {
        const res = await backendClient.patch(`/v1/intelligence/requirements/${id}/reject`, null, {
            params: { notes },
        });
        return res.data.data;
    },
    async listRequirementEvidence(requirementId) {
        const res = await backendClient.get(`/v1/intelligence/requirements/${requirementId}/evidence`);
        return res.data.data;
    },
    async recordPhysicalMeasurement(requirementEvidenceId, data) {
        const res = await backendClient.post(`/v1/intelligence/requirements/evidence/${requirementEvidenceId}/measurement`, data);
        return res.data.data;
    },
    async requestWaiver(requirementEvidenceId, data) {
        const res = await backendClient.post(`/v1/intelligence/requirements/evidence/${requirementEvidenceId}/waive`, data);
        return res.data.data;
    },
    async getContractComplianceSummary(projectId) {
        const res = await backendClient.get(`/v1/intelligence/contracts/summary`, { params: { projectId } });
        return res.data.data;
    },
    // Module B — Defect Intelligence
    async searchDefects(params) {
        const res = await backendClient.get(`/v1/intelligence/defects`, { params });
        return res.data.data;
    },
    async getDefect(id) {
        const res = await backendClient.get(`/v1/intelligence/defects/${id}`);
        return res.data.data;
    },
    async createDefect(data) {
        const res = await backendClient.post(`/v1/intelligence/defects`, data);
        return res.data.data;
    },
    async updateDefectStatus(id, data) {
        const res = await backendClient.patch(`/v1/intelligence/defects/${id}/status`, data);
        return res.data.data;
    },
    async getRecurrenceCandidates(defectId) {
        const res = await backendClient.get(`/v1/intelligence/defects/${defectId}/recurrence-candidates`);
        return res.data.data;
    },
    async confirmRecurrence(candidateId, confirmed) {
        await backendClient.post(`/v1/intelligence/defects/recurrence/${candidateId}/confirm`, null, {
            params: { confirmed },
        });
    },
    async getDefectDashboardSummary(projectId) {
        const res = await backendClient.get(`/v1/intelligence/defects/summary`, { params: { projectId } });
        return res.data.data;
    },
    async getVendorDefectScorecard(vendorId) {
        const res = await backendClient.get(`/v1/intelligence/defects/vendor-scorecard/${vendorId}`);
        return res.data.data;
    },
    // Module C — Predictive Risk Intelligence
    async evaluateProjectRisk(projectId) {
        const res = await backendClient.post(`/v1/intelligence/risk/evaluate`, null, { params: { projectId } });
        return res.data.data;
    },
    async getLatestRiskAssessment(projectId) {
        const res = await backendClient.get(`/v1/intelligence/risk/assessments/latest`, { params: { projectId } });
        return res.data.data;
    },
    async searchRiskAlerts(params) {
        const res = await backendClient.get(`/v1/intelligence/risk/alerts`, { params });
        return res.data.data;
    },
    async getRiskAlert(id) {
        const res = await backendClient.get(`/v1/intelligence/risk/alerts/${id}`);
        return res.data.data;
    },
    async updateRiskAlertStatus(id, data) {
        const res = await backendClient.patch(`/v1/intelligence/risk/alerts/${id}/status`, data);
        return res.data.data;
    },
    async getRiskDashboardSummary(projectId) {
        const res = await backendClient.get(`/v1/intelligence/risk/dashboard`, { params: { projectId } });
        return res.data.data;
    },
};
