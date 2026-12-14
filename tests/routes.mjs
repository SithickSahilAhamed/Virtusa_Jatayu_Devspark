import {execFileSync} from 'node:child_process';
import assert from 'node:assert/strict';
import {request} from './qa.mjs';

const setup=(await request(null,'/health/setup')).data;
assert(setup.qa===true && setup.code==='READY');
const lines=execFileSync('dotnet',['backend/bin/S01/net10.0/InfraPulse.dll','--inventory'],{encoding:'utf8'})
    .split(/\r?\n/).filter(l=>l.startsWith('ROUTE|'));
const publicPaths=new Set(['/api/v1/notices','/api/health','/api/health/setup','/api/auth/register','/api/auth/login','/api/auth/logout','/api/auth/refresh']);
const protectedPaths=lines.map(l=>l.split('|')).filter(([,method,path])=>!publicPaths.has(path));
assert.equal(protectedPaths.length,311);
for(const [,method,path] of protectedPaths){
    const url=path.replace(/\{[^}]+\}/g,'s01-out-of-scope');
    const res=await fetch('http://127.0.0.1:8181'+url,{method,redirect:'error',signal:AbortSignal.timeout(15000)});
    assert.equal(res.status,401,method+' '+path);
    assert(!('data' in await res.json()));
}
console.log('PASS 311 protected method/path probes rejected anonymous access without data');
