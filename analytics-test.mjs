import {call,login,ai,assert,log} from './qa-client.mjs';
await login();
const root='/v1/analytics';
const dash=root+'/dashboard/';
const summary=await call(dash+'summary');
for(const [field,path] of [['workStatusDistribution','work-status'],['qualityOutcomeDistribution','quality'],['correctiveActionStatusDistribution','corrective-actions']])assert.deepEqual(await call(dash+path),summary[field]);
assert.equal((await call(dash+'financial')).simulatedSettledTotal,summary.totalSimulatedSettledAmount);
const project=(await call(root+'/projects')).find(p=>p.projectId===ai.projectId);
for(const suffix of ['','/performance'])assert.deepEqual(await call(root+'/projects/'+project.projectId+suffix),project);
const paths=['/scoring-configs','/scoring-configurations'];
const config=await call(root+paths[0]+'/active');
for(const path of paths){
 const base=root+path;
 assert.ok((await call(base)).length>0);
 await call(base,{...config,qualityWeight:0},400);
 const c=await call(base,{...config,configurationName:'QA '+Date.now(),active:false},201);
 assert.ok((await call(base+'/'+c.id+'/activate',{},200,'PATCH')).active);
 assert.equal((await call(base+'/active')).id,c.id);
 assert.equal((await call(base+'/'+config.id+'/activate',{})).id,config.id);
}
const vendors=await call(root+'/vendors');
const v=vendors.find(x=>x.dataSufficiencyStatus==='SUFFICIENT_DATA');assert.ok(v);
for(const suffix of ['','/performance'])assert.deepEqual(await call(root+'/vendors/'+v.vendorId+suffix),v);
assert.equal((await call(root+'/vendors/rankings'))[0].rank,1);
assert.equal((await call(root+'/vendors/comparison?vendorIds='+vendors.map(v=>v.vendorId).join(','))).vendors.length,vendors.length);
let job;
for(const reportType of ['VENDOR_PERFORMANCE','PROJECT_PROGRESS','WORK_ASSIGNMENT','QUALITY_INSPECTION','CORRECTIVE_ACTION','AUDIT_EVENT','MILESTONE_FINANCIAL']){
 job=await call('/v1/reports/export',{reportType},201);
 assert.equal(job.status,'COMPLETED');
 for(const alias of ['/v1/reports/','/v1/reports/jobs/']){
  assert.equal((await call(alias+job.reportCode)).id,job.id);
  const csv=(await call(alias+job.id+'/download',undefined,200,'GET',true)).toString();
  assert.ok(csv.includes(','));
  assert.equal(csv.trimEnd().split('\n').length,job.recordCount+1);
 }
}
for(const path of ['/v1/reports','/v1/reports/jobs'])assert.ok((await call(path)).totalElements>=7);
await login('VENDOR');
await call(root+'/vendors/rankings',undefined,403);
const mine=await call(root+'/vendors');
assert.equal(mine.length,1);
assert.equal((await call(root+'/vendors/'+mine[0].vendorId)).vendorId,mine[0].vendorId);
await call(root+'/vendors/'+vendors.find(x=>x.vendorId!==mine[0].vendorId).vendorId,undefined,403);
await call('/v1/reports/'+job.id+'/download',undefined,403);
await call('/v1/reports/export',{reportType:'AUDIT_EVENT'},403);
await call(root+'/scoring-configs',config,403);
console.log(log.length,'passed',v.rankingTier);