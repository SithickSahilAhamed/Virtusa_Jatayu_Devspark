import {chromium} from 'playwright';
import {readFileSync,writeFileSync} from 'node:fs';
import {assert,call,log} from './qa-client.mjs';
const fixture=readFileSync('payments-test.mjs','utf8').split('const key=')[0]+'\nexport {m,pr};';
assert.ok(fixture.includes("decisionType:'APPROVE'"));
writeFileSync('finance-fixture.local.mjs',fixture);
const {m,pr}=await import('./finance-fixture.local.mjs');
const browser=await chromium.launch({args:['--disable-gpu']});
try{
 const page=await browser.newPage();
 const qa='http://127.0.0.1:8084';
 const [,email,password]=readFileSync('reference/src/pages/LoginPage.tsx','utf8').split("id: 'FINANCE_OFFICER'")[1].match(/email: '([^']+)',\s*password: '([^']+)'/);
 await page.route('**/api/**',route=>{const u=new URL(route.request().url());return route.continue({url:qa+u.pathname+u.search})});
 const auth=await page.request.post(qa+'/api/auth/login',{data:{email,password}});
 assert.ok(auth.ok());
 page.on('pageerror',e=>console.error(e.message));
 page.on('response',r=>{if(!r.ok()&&r.url().includes('/api/'))console.error(new URL(r.url()).pathname,r.status())});
 await page.goto('http://127.0.0.1:3000/milestones');
 const row=page.getByRole('row').filter({hasText:m.milestoneCode});
 await row.getByRole('button',{name:'Authorize Release'}).click();
 const [approved,paid]=await Promise.all([
  page.waitForResponse(r=>r.url().endsWith('/'+pr.id+'/authorize')),
  page.waitForResponse(r=>r.url().endsWith('/simulate-settlement')),
  page.getByRole('button',{name:/Confirm simulated settlement/}).click()
 ]);
 assert.ok(approved.ok());
 const data=(await paid.json()).data;
 assert.equal(data.status,'SETTLED_SIMULATED');
 assert.ok(data.transactions.every(t=>t.simulationMode));
 await page.reload();
 await row.getByText('Settled (simulated)',{exact:true}).waitFor();
 assert.equal((await call('/v1/milestones/'+m.id)).status,'PAID');
 console.log(log.length,'QA API calls plus Angular finance authorization and simulated settlement persisted after refresh',m.milestoneCode);
}finally{await browser.close()}