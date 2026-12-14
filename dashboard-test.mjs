import fs from 'node:fs';
import assert from 'node:assert/strict';
const url='http://127.0.0.1:'+(process.argv[2]||8084)+'/api';
let log=[];
for(const [,email,password] of fs.readFileSync('reference/src/pages/LoginPage.tsx','utf8').matchAll(/email: '([^']+)',\s*password: '([^']+)'/g)){
 const login=await fetch(url+'/auth/login',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email,password})});
 const {data}=await login.json(),role=data.user.role;
 const req=async(path,expected=200,body,method='GET')=>{
  const res=await fetch(url+path,{method,headers:{Authorization:'Bearer '+data.accessToken,'Content-Type':'application/json'},body:body&&JSON.stringify(body)});
  const json=await res.json();log.push({role,method,path,status:res.status,expected,ok:res.status===expected});
  fs.writeFileSync('dashboard-results.json',JSON.stringify(log,null,2));
  assert.equal(res.status,expected,role+path+' '+json.message);return json.data;
 };
 const list=await req('/v1/work-assignments?size=100');
 assert.ok(list.totalElements>0);
 await req('/v1/work-assignments/'+list.content[0].id);
 await req('/v1/vendors/me/work-assignments',role==='VENDOR'?200:403);
 const results={};
 for(const path of ['summary','assignment-distribution','project-progress','work-zones','dependency-monitoring','vendor-workload','recent-activity','search?q=Chennai']){
   results[path]=await req('/v1/dashboard/'+path,path==='work-zones'&&role==='VENDOR'?403:200);
 }
 const stats=results.summary;
 assert.equal(stats.totalAssignments,list.totalElements);
 assert.equal(results['assignment-distribution'].distribution.reduce((n,d)=>n+d.count,0),stats.totalAssignments);
 assert.equal(stats.totalProjects,results['project-progress'].projects.length);
 assert.equal(stats.readyForNextStage,results['dependency-monitoring'].totalReady);
 if(role==='PLATFORM_ADMIN'){
  const a=list.content.find(a=>a.assignmentCode==='INF-WA-2026-001001');
  assert.equal(a.workType,'TRENCHING');
  await req('/v1/work-assignments',400,{...a},'POST');
  await req('/v1/work-assignments/'+a.id+'/status',400,{status:'ASSIGNED'},'PATCH');
  await req('/v1/work-assignments/'+a.id+'/release',400,{decision:'PENDING_RELEASE',notes:'Verification'},'POST');
 }
 console.log(role,stats.totalProjects,stats.totalAssignments,stats.dependencyBlocked);
 await fetch(url+'/auth/logout',{method:'POST',headers:{cookie:login.headers.get('set-cookie').split(';')[0]}});
}
console.log(log.length,'passed')