import fs from 'node:fs';
import assert from 'node:assert/strict';
import {createHash} from 'node:crypto';
const base='http://127.0.0.1:8084/api';
let token,log=[];
async function call(path,body,expected=200,method=body?'POST':'GET',binary=false){
 const form=body instanceof FormData;
 const res=await fetch(base+path,{method,headers:{...form?{}:{'Content-Type':'application/json'},...token?{Authorization:'Bearer '+token}:{}},body:form?body:JSON.stringify(body)});
 log.push({path,method,expected,status:res.status,ok:res.status===expected});
 fs.writeFileSync(process.argv[1].split(/[/\\]/).pop().replace('-test.mjs','-results.json'),JSON.stringify(log,null,2));
 if(res.status!==expected)throw Error(path+': '+(await res.text()).slice(0,250));
 return binary?Buffer.from(await res.arrayBuffer()):(await res.json()).data;
}

const ai=JSON.parse(fs.readFileSync('vision-result.json')).ai;
async function login(role='PLATFORM_ADMIN'){
 const data=fs.readFileSync('reference/src/pages/LoginPage.tsx','utf8').split("id: '"+role+"'")[1];
 const [,email,password]=data.match(/email: '([^']+)',\s*password: '([^']+)'/);
 token=null;const auth=await call('/auth/login',{email,password});token=auth.accessToken;
 return auth.user;
}
export {call,login,ai,log,assert};
