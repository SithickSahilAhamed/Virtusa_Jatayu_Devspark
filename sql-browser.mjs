import {chromium} from 'playwright';
import fs from 'node:fs';
const browser=await chromium.launch({args:['--disable-gpu']});
const source=fs.readFileSync('reference/src/pages/LoginPage.tsx','utf8');
const paths=JSON.parse(fs.readFileSync('routes.json')).map(r=>r[0]);
const base='http://127.0.0.1:3000',qa='http://127.0.0.1:8084';
const results=[],ids={};
async function check(role){
 const [,email,password]=source.split("id: '"+role+"'")[1].match(/email: '([^']+)',\s*password: '([^']+)'/);
 const p=await browser.newPage({reducedMotion:'reduce'});
 let failures=[],api=[];
 p.on('pageerror',e=>failures.push(e.message.slice(0,130)));
 p.on('console',m=>{if(m.type()==='error'&&/ERROR|ReferenceError|TypeError/.test(m.text())) failures.push(m.text().slice(0,160))});
 p.on('response',r=>{const u=new URL(r.url());if(u.pathname.startsWith('/api/'))api.push([r.status(),u.pathname])});
 await p.route('**/api/**',route=>{const u=new URL(route.request().url());return route.continue({url:qa+u.pathname+u.search})});
 await p.goto(base+'/login');
 await p.locator('#email').fill(email,{timeout:12000});
 await p.locator('#password').fill(password);
 const [login]=await Promise.all([p.waitForResponse(r=>r.url().endsWith('/auth/login'),{timeout:10000}),p.locator('[type=submit]').click()]);
 const data=(await login.json()).data;
 if(data.user.role!==role)throw Error('Login role mismatch');
 await p.waitForTimeout(900);
 if(role==='PLATFORM_ADMIN'||role==='VENDOR'){
 for(const [key,path] of Object.entries({projects:'projects',vendors:'vendors','work-allocation':'work-assignments','human-review':'human-reviews'})){
 const res=await p.request.get(qa+'/api/v1/'+path+'?size=20',{headers:{Authorization:'Bearer '+data.accessToken}});
 if(res.ok())ids[key]=(await res.json()).data.content.find(x=>x.status!=='CANCELLED')?.id||ids[key];
 }
 ids['work-assignments']=ids['work-allocation'];ids['analytics/vendors']=ids.vendors;
 }
 if(role==='VENDOR'){
 const v=await p.request.get(qa+'/api/v1/analytics/vendors',{headers:{Authorization:'Bearer '+data.accessToken}});
 if(v.ok())ids['analytics/vendors']=(await v.json()).data[0].vendorId;
 }
 for(const path of paths.slice(1)){
  failures=[];api=[];
  const uri='/'+path.replace(/:id|:reviewId/,ids[path.split('/:')[0]]).replace('*','missing');
  await p.evaluate(url=>{history.pushState(null,'',url);dispatchEvent(new PopStateEvent('popstate'))},uri);
  await p.waitForTimeout(['analytics','analytics/vendor-comparison','quality-inspection','evidence','intelligence','milestones'].includes(path)?1600:540);
  const body=await p.locator('body').innerText();
  if(body.trim().length<8)failures.push('blank');
  const row={role,path,landed:new URL(p.url()).pathname,api,failures,alerts:await p.locator('[role=alert]').allTextContents(),textLength:body.length};
  results.push(row);
  if(failures.length||api.some(([s])=>s>=400))console.log(role,path,failures,api.filter(([s])=>s>=400).slice(0,6));
  fs.writeFileSync('sql-browser.json',JSON.stringify(results,null,1));
 }
 await p.close();
}
try {
 await check('PLATFORM_ADMIN');
 for(const roles of [['FIELD_ENGINEER','PROJECT_MANAGER'],['FINANCE_OFFICER','VENDOR']])await Promise.all(roles.map(check));
}finally{await browser.close()}
