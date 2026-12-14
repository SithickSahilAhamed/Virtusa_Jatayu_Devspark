import fs from 'node:fs';
import assert from 'node:assert/strict';
const url='http://127.0.0.1:'+(process.argv[2]||8084)+'/api';
const log=[];
const demo=Array.from(fs.readFileSync('reference/src/pages/LoginPage.tsx','utf8').matchAll(/email: '([^']+)',\s*password: '([^']+)'/g));
async function request(path,expected=200,body,token,cookie,method){
 method??=body?'POST':'GET';
 const res=await fetch(url+path,{method,body:body?JSON.stringify(body):undefined,headers:{'Content-Type':'application/json',...token?{Authorization:'Bearer '+token}:{},...cookie?{cookie}:{}}});
 const raw=await res.text();
 const data=raw?JSON.parse(raw):{};
 const record={method,path,status:res.status,expected,ok:res.status===expected};
 log.push(record);fs.writeFileSync('api-results.json',JSON.stringify(log,null,2));
 assert.equal(res.status,expected,path+' '+res.status+' '+data.message);
 return {data:data.data??data,cookie:res.headers.get('set-cookie')?.split(';')[0]};
}
await request('/health');
await request('/auth/me',401);
await request('/auth/refresh',400,{});
await request('/auth/login',400,{email:'',password:''});
for(const [,email,password] of demo){
 const {data,cookie}=await request('/auth/login',200,{email,password});
 const token=data.accessToken,admin=data.user.role==='PLATFORM_ADMIN';
 assert.equal((await request('/auth/me',200,null,token)).data.role,data.user.role);
 console.log(data.user.role,data.permissions.length);
 const users=await request('/users',admin?200:403,null,token);
 if(admin){
  assert.ok(users.data.length>=5);
  await request('/users/'+data.user.id,200,null,token);
  await request('/users/'+data.user.id+'/role',400,{role:'VENDOR'},token,null,'PATCH');
  await request('/users/'+data.user.id+'/status',400,{status:'INACTIVE'},token,null,'PATCH');
  const models=(await request('/v1/ai/models',200,null,token)).data;
  assert.equal(models[0].modelId,'infrapulse-cv-v1');
  await request('/v1/evidence/missing/analysis',404,null,token);
  await request('/v1/evidence/missing/analyze',404,{},token);
  await request('/v1/ai/inferences/missing',404,null,token);
  const list=(await request('/v1/work-dependencies',200,null,token)).data;
  assert.equal(list.totalElements,4);
  await request('/v1/work-dependencies/'+list.content[0].id,200,null,token);
  await request('/v1/work-dependencies/work-type/FINAL_INSPECTION',200,null,token);
  await request('/v1/work-dependencies',409,{predecessorWorkType:'TRENCHING',successorWorkType:'UNDERGROUND_CABLE_INSTALLATION'},token);
  await request('/v1/work-assignments/validate',404,{projectId:'missing',workZoneId:'missing',workType:'TRENCHING'},token);
  await request('/v1/audit-events/integrity/verify',200,{},token);
  assert.equal((await request('/v1/audit-events/integrity',200,null,token)).data.status,'VALID');
  const events=(await request('/v1/audit-events',200,null,token)).data;
  await request('/v1/audit-events/'+events.content[0].id,200,null,token);
  assert.equal((await request('/v1/audit-events/integrity/'+events.content[0].id,200,null,token)).data,true);
 }
 const next=await request('/auth/refresh',200,{},null,cookie);
 assert.notEqual(next.cookie,cookie);
 await request('/auth/logout',200,{},null,next.cookie);
 await request('/auth/refresh',401,{},null,next.cookie);
}
console.log(log.length,'requests passed');