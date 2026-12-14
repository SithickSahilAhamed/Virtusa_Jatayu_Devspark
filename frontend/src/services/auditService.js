import { backendClient } from './api';
export const auditService = {
    getAuditEvents: async (params) => {
        const cleanParams = {};
        if (params?.search)
            cleanParams.search = params.search;
        if (params?.category && params.category !== 'ALL')
            cleanParams.category = params.category;
        if (params?.eventType)
            cleanParams.eventType = params.eventType;
        if (params?.actorId)
            cleanParams.actorId = params.actorId;
        if (params?.projectId && params.projectId !== 'ALL')
            cleanParams.projectId = params.projectId;
        if (params?.vendorId && params.vendorId !== 'ALL')
            cleanParams.vendorId = params.vendorId;
        if (params?.entityType)
            cleanParams.entityType = params.entityType;
        if (params?.outcome && params.outcome !== 'ALL')
            cleanParams.outcome = params.outcome;
        if (params?.startDate)
            cleanParams.startDate = params.startDate;
        if (params?.endDate)
            cleanParams.endDate = params.endDate;
        cleanParams.page = params?.page ?? 0;
        cleanParams.size = params?.size ?? 20;
            const res = await backendClient.get('/v1/audit-events', {
                params: cleanParams,
            });
        return res.data.data;
    },
    getAuditEventById:async id=>(await backendClient.get('/v1/audit-events/'+id)).data.data,
    getEntityActivity:async (type,id)=>(await backendClient.get('/v1/audit-events/entity/'+type+'/'+id)).data.data,
    getUserActivity:async (id,page=0,size=20)=>(await backendClient.get('/v1/audit-events/users/'+id,{params:{page,size}})).data.data,
    getProjectActivity:async (id,page=0,size=20)=>(await backendClient.get('/v1/projects/'+id+'/activity',{params:{page,size}})).data.data,
    getVendorActivity:async (id,page=0,size=20)=>(await backendClient.get('/v1/vendors/'+id+'/activity',{params:{page,size}})).data.data,
    verifyChainIntegrity:async (chainScope='GLOBAL')=>(await backendClient.post('/v1/audit-events/integrity/verify',null,{params:{chainScope}})).data.data,
    verifySingleEvent:async id=>(await backendClient.get('/v1/audit-events/integrity/'+id)).data.data
};
