import {login,credentials,request,hash} from './qa.mjs';
import assert from 'node:assert/strict';
import fs from 'node:fs';
const manifest=JSON.parse(fs.readFileSync('tests/fixtures/manifest.json'));
const setup=(await request(null,'/health/setup')).data;
assert(setup.qa===true && setup.code==='READY');
assert.deepEqual(Object.keys(setup).sort(),['code','next','qa','reference']);
await request(null,'/auth/me',null,401);
await request(null,'/auth/login',{...credentials('admin'),password:'incorrect'},400);
await request(null,'/auth/login',credentials('disabled'),400);
const a=await login('vendorA');
const refresh=()=>request(null,'/auth/refresh',{},[200,401],{cookie:a.cookie});
const race=await Promise.all([refresh(),refresh()]);
assert.equal(race.filter(x=>x.status===200).length,1);
const current=race.find(x=>x.status===200);
await request(a,'/auth/me',null,401);
a.token=current.data.accessToken;
await request(a,'/auth/me');
await request(a,'/auth/logout',{},200,{cookie:current.cookie});
await request(a,'/auth/me',null,401);
await request(null,'/auth/refresh',{},401,{cookie:current.cookie});
console.log('PASS setup, invalid/disabled, concurrent refresh, old access, logout and replay');
for(const suffix of ['A','B']){
    const other=suffix==='A'?'B':'A';
    const who=await login('vendor'+suffix);
    for(const path of ['/projects','/v1/projects','/v1/analytics/projects','/v1/vendors','/vendors','/v1/work-assignments','/v1/evidence']){
        const data=JSON.stringify((await request(who,path)).data);
        assert(!['s01-vendor','s01-media-','s01-work-','QA corridor '].some(s=>data.includes(s+other)),path+' exposed foreign data');
        assert(data.includes('s01-'+suffix)||data.includes('s01-vendor'+suffix)||data.includes('s01-work-'+suffix),path+' missing own data');
    }
    for(const path of ['/projects/s01-','/v1/projects/s01-','/v1/vendors/s01-vendor','/vendors/s01-vendor','/v1/work-assignments/s01-work-','/v1/evidence/s01-media-']){
        await request(who,path+suffix);
        await request(who,path+other,null,[400,403,404]);
    }
    for(const end of ['/file','/preview']){
        const res=await request(who,'/v1/evidence/s01-media-'+suffix+end);
        assert(hash(res.bytes)===manifest.persisted.sha256);
        await request(who,'/v1/evidence/s01-media-'+other+end,null,[400,403,404]);
    }
    await request(who,'/v1/evidence/s01-media-'+other+'/integrity',null,403);
    await request(who,'/v1/evidence/s01-media-'+other,null,[400,403,404],{},'DELETE');
    await request(who,'/users',null,403);
    await request(who,'/v1/reports/export',{reportType:'WORK_ASSIGNMENT'},403);
    console.log('PASS scoped lists, analytics, details, writes, files and preview for party '+suffix);
}
const admin=await login('admin');
await request(admin,'/users');
await request(admin,'/v1/evidence/s01-media-A/file',null,403);
await request(admin,'/v1/finance/review-queue',null,403);
const officer=await login('officer');
await request(officer,'/v1/delegations/history');
await request(officer,'/v1/delegations');
const finance=await login('finance');
await request(finance,'/v1/finance/review-queue');
await request(finance,'/v1/evidence/s01-media-A/review',{reviewStatus:'APPROVED'},403);
const engineer=await login('alternate');
await request(engineer,'/v1/evidence/s01-media-A/integrity');
const report=(await request(engineer,'/v1/reports/export',{reportType:'WORK_ASSIGNMENT'},[200,201])).data;
for(const prefix of ['/v1/reports/','/v1/reports/jobs/']){
    const path=prefix+report.id+'/download';
    assert((await request(engineer,path)).bytes.length>0);
    await request(officer,path,null,[403,404]);
}
console.log('PASS five roles, administrative separation, integrity and protected report aliases');
