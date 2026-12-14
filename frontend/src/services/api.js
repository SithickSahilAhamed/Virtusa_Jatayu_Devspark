import {firstValueFrom,timeout} from 'rxjs';
let client,accessToken=null,refresh;
export function bindClient(http){client=http}
export const getInMemoryToken=()=>accessToken;
export const setInMemoryToken=token=>{accessToken=token};
function api(base,auth){
 async function send(method,url,data,options={},retry=false){
  const headers={...options.headers},params={};
  if(auth&&accessToken)headers.Authorization='Bearer '+accessToken;
  if(data instanceof FormData)delete headers['Content-Type'];
  else if(!headers['Content-Type'])headers['Content-Type']='application/json';
  for(const [key,v] of Object.entries(options.params||{}))if(v!=null)params[key]=v;
  try{
   const res=await firstValueFrom(client.request(method,base+url,{params,headers,body:data,withCredentials:auth,observe:'response',responseType:options.responseType||'json'}).pipe(timeout(options.timeout||60000)));
   return {data:res.body,status:res.status,headers:Object.fromEntries(res.headers.keys().map(k=>[k,res.headers.get(k)]))};
  }catch(e){
   if(auth&&e.status===401&&!retry&&!/\/auth\/(login|refresh|register)/.test(url)){
    refresh??=send('POST','/auth/refresh',{}).then(r=>setInMemoryToken(r.data.data.accessToken)).catch(err=>{
     setInMemoryToken(null);window.dispatchEvent(new CustomEvent('auth:session-expired'));throw err
    }).finally(()=>refresh=null);
    await refresh;
    return send(method,url,data,options,true);
   }
   throw Object.assign(new Error(e.error?.message || e.message),e.status?{response:{status:e.status,data:e.error}}:{});
  }
 }
 return {get:(url,o)=>send('GET',url,null,o),delete:(url,o)=>send('DELETE',url,o?.data,o),post:(...args)=>send('POST',...args),put:(...args)=>send('PUT',...args),patch:(...args)=>send('PATCH',...args)};
}
export const backendClient=api('/api',true),aiServiceClient=api('/ai-api',false);
export const healthService={
 checkBackendHealth:()=>backendClient.get('/health').then(r=>r.data).catch(()=>({status:'DOWN',application:'InfraPulse AI'})),
 checkAiServiceHealth:()=>aiServiceClient.get('/health').then(r=>r.data).catch(()=>({status:'DOWN',service:'InfraPulse AI Vision Service'}))
};