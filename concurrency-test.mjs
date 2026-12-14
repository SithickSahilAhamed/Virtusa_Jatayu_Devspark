import {call,login,ai,assert,log} from './qa-client.mjs';
import fs from 'node:fs';
await login();
const id=ai.assignmentId;
const a='/v1/work-assignments/'+id;
const source=await call(a);
const zone=await call('/v1/work-zones/'+source.workZoneId);
const existing=await call(a+'/evidence?size=100');
for(const type of ['BEFORE_WORK','AFTER_WORK']){
 if(existing.evidence.some(e=>e.evidenceCategory===type))continue;
 const form=new FormData();form.append('files',new Blob([fs.readFileSync(process.argv[2])],{type:'image/png'}),'01_login_page_desktop.png');
 form.append('category',type);form.append('latitude',zone.centerLatitude);form.append('longitude',zone.centerLongitude);
 await call(a+'/evidence',form,201);
}
const q=await call(a+'/quality-assessments',{});
assert.equal(q.evidenceCompletenessScore,100);
const qr='/v1/quality/assessments/'+q.id;
const review=await call(qr+'/review');
for(const f of q.findings.filter(f=>f.outcome==='REQUIRES_PHYSICAL_MEASUREMENT')){
 const m=await call(qr+'/measurements',{findingId:f.id,measurementType:'TRENCH_DEPTH',unit:'CENTIMETERS',measuredValue:25,specificationReference:'QA',minAcceptableValue:24},201);
 assert.equal(m.verificationStatus,'VERIFIED_PASS');
}
await call('/v1/human-reviews/'+review.id+'/decisions',{decisionType:'APPROVED',reason:'Local verification'},201);
await call(a+'/release',{decision:'RELEASED',notes:'QA release for workflow verification'});
const agreement={projectId:source.projectId,vendorId:source.vendorId,contractReference:'QA-'+Date.now(),contractValue:10000,startDate:'2025-01-01',endDate:'2030-01-01',currency:'INR',retentionPercentage:5,taxPercentage:10};
const g=await call('/v1/vendor-agreements',agreement,201);
const m=await call('/v1/milestones',{projectId:g.projectId,vendorId:g.vendorId,agreementId:g.id,name:'QA verification',milestoneValue:6000,currency:'INR',assignmentIds:[id]},201);
const mp='/v1/milestones/'+m.id;
const eligibility=await call(mp+'/eligibility');assert.ok(eligibility.eligible,eligibility.reason);
const submit='/v1/payment-requests/milestone/'+m.id;
const request={invoiceNumber:'QA-'+Date.now(),invoiceDate:'2026-01-01',requestedAmount:6000,currency:'INR',supportingDocuments:[{documentName:'QA',evidenceOrDocumentReference:ai.evidenceId}]};
await login('VENDOR');
await call(submit,{...request,currency:'USD'},400);
await call(submit,{...request,requestedAmount:5000},400);
const pr=await call(submit,request,201);
assert.equal(pr.documents.length,1);assert.equal(pr.calculationBreakdown.netPayableAmount,6300);
await call(submit,request,409);
const path='/v1/payment-requests/'+pr.id;
assert.equal((await call(path)).status,'SUBMITTED');
assert.ok((await call('/v1/payment-requests/vendor/me')).content.some(x=>x.id===pr.id));
const fp='/v1/finance/payment-requests/'+pr.id;
await call(fp,undefined,403);
await login('FINANCE_OFFICER');
assert.ok((await call('/v1/finance/review-queue')).content.some(x=>x.id===pr.id));
assert.ok((await call('/v1/payment-requests?projectId='+g.projectId)).content.some(x=>x.id===pr.id));
assert.equal((await call(fp)).humanInspectionDecisionType,'APPROVED');
const iv=await call(fp+'/verify-invoice',{verificationStatus:'VERIFIED',verificationReason:'QA'});
assert.equal(iv.invoiceVerification.status,'VERIFIED');
assert.equal((await call(fp+'/decisions',{decisionType:'REQUEST_CLARIFICATION',reason:'QA'})).status,'CLARIFICATION_REQUIRED');
await login('VENDOR');await call(path+'/clarification',{clarification:'QA clarification'});
await login('FINANCE_OFFICER');
await call(fp+'/decisions',{decisionType:'APPROVE',reason:'QA',approvedAmount:6001},400);
await call(fp+'/decisions',{decisionType:'APPROVE',reason:'QA'});
const history=await call(fp+'/decision-history');assert.equal(history[0].previousDecisionId,history[1].id);
const key={idempotencyKey:crypto.randomUUID()};
const authorizations=await Promise.all(Array.from({length:4},()=>call(fp+'/authorize',key)));
const auth=authorizations[0];
assert.ok(authorizations.every(item=>item.id===auth.id));
assert.equal(auth.status,'AUTHORIZED');assert.equal(auth.transactions.length,1);
assert.equal((await call(fp+'/authorize',key)).id,auth.id);
const pp='/v1/payments/'+auth.id;
assert.equal((await call(pp)).id,auth.id);
assert.equal((await call('/v1/payments/milestone/'+m.id)).length,1);
assert.ok((await call('/v1/payments')).totalElements>0);
const paid=await call(pp+'/simulate-settlement',{});
assert.equal(paid.transactions.length,2);assert.ok(paid.transactions.every(t=>t.simulationMode));
await call(pp+'/simulate-settlement',{},400);
assert.equal((await call(mp)).status,'PAID');
assert.ok((await call('/v1/finance/dashboard/summary')).simulatedSettledAmount>=6000);
await login();assert.equal((await call('/v1/audit-events/integrity')).status,'VALID');
const filter='/v1/audit-events?eventType=';
const categories={
 PAYMENT_AUTHORIZED_SIMULATED:'AUTHENTICATION',
 PAYMENT_SETTLED_SIMULATED:'FINANCIAL_WORKFLOW',
 PHYSICAL_MEASUREMENT_RECORDED:'HUMAN_REVIEW',
 QUALITY_ASSESSMENT_GENERATED:'SYSTEM',
 MILESTONE_CREATED:'FINANCIAL_WORKFLOW'
};
for(const [event,category] of Object.entries(categories)){
 const events=await call(filter+event);
 assert.ok(events.content.length,event+' absent');
 assert.equal(events.content[0].eventCategory,category,event);
}
console.log(log.length,'passed',paid.status);
