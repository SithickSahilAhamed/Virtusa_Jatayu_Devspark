import fs from 'node:fs';
import assert from 'node:assert/strict';
const url='http://127.0.0.1:'+(process.argv[2]||8084)+'/api';
const log=[];
const demo=Array.from(fs.readFileSync('reference/src/pages/LoginPage.tsx','utf8').matchAll(/email: '([^']+)',\s*password: '([^']+)'/g));
let token;
async function call(path,expected=200,body,method=body?'POST':'GET'){
 const res=await fetch(url+path,{method,body:body?JSON.stringify(body):undefined,headers:{'Content-Type':'application/json',...token?{Authorization:'Bearer '+token}:{}}});
 const raw=await res.text();
 const data=raw?JSON.parse(raw):{};
 log.push({path,method,status:res.status,expected,ok:expected===res.status});
 fs.writeFileSync('portfolio-results.json',JSON.stringify(log,null,2));
 assert.equal(res.status,expected,path+' '+res.status+' '+data.message);
 return data.data;
}
for(const [,email,password] of demo){
 const login=await call('/auth/login',200,{email,password});
 token=login.accessToken;
 const role=login.user.role,admin=role==='PLATFORM_ADMIN',vendor=role==='VENDOR';
 const projects=await call('/v1/projects');
 const vendors=await call('/v1/vendors');
 const zones=await call('/v1/work-zones');
 console.log(role,projects.totalElements,vendors.totalElements,zones.totalElements);
 if(admin)assert.deepEqual([projects.totalElements,vendors.totalElements,zones.totalElements],[8,3,17]);
 if(vendor)assert.equal(vendors.totalElements,1);
 const p=await call('/projects/'+projects.content[0].projectCode);
 assert.ok(p.associatedVendors.length>0);
 await call('/vendors/'+vendors.content[0].id);
 await call('/v1/work-zones/'+zones.content[0].id);
 if(admin){
  await call('/v1/projects',400,{});
  await call('/v1/vendors',400,{});
  await call('/v1/work-zones',400,{});
  const q=await call('/v1/work-zones?pincode=600040');
  assert.ok(q.content.length>0&&q.content.every(z=>z.pincode==='600040'));
  const zone=q.content.find(z=>z.zoneCode==='WZ-600040-001');
  const req={projectId:zone.projectId,workZoneId:zone.id,workType:'TRENCHING'};
  const conflict=await call('/v1/work-assignments/validate',200,req);assert.equal(conflict.hasDuplicate,true);
  const blocked=await call('/v1/work-assignments/validate',200,{...req,workType:'FINAL_INSPECTION'});
  assert.equal(blocked.blockedDependencies.length,4);
  await call('/v1/work-zones/'+zone.id+'/status',409,{status:'INACTIVE'},'PATCH');
 }
 await call('/auth/logout',200,{});
}
console.log(log.length,'requests passed');