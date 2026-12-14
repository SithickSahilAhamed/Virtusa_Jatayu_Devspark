import assert from 'node:assert/strict';
import {factor, credentials,login,request} from './qa.mjs';
export async function handoff(browser,origin){
    const id=process.env.S01_RUN.slice(0,10)+'sign';
    process.env['S01_'+id]=process.env.S01_reviewer;
    async function workspace(name){
        const page=await browser.newPage();
        await page.route('https://**/*',r=>r.abort());
        await page.goto(origin+'/login');
        const identity=credentials(name);
        await page.locator('#email').fill(identity.email);
        await page.locator('#password').fill(identity.password);
        await page.waitForSelector('button[type=submit]:enabled');
        await page.locator('#password').press('Enter');
        await page.waitForURL(u=>u.pathname!=='/login');
        await page.goto(origin+'/profile');
        await page.getByRole('heading',{name:'Delegations',exact:true}).waitFor();
        return page;
    }
    const task=page=>page.locator('article').filter({hasText:id+' PENDING'});
    const verify=async (page,name)=>{
        await page.locator('dialog input').fill(factor(name));
        await page.locator('dialog button[value=verify]').click();
    };
    const reviewer=await workspace(id);
    await task(reviewer).getByRole('button',{name:'Approve'}).click();
    await reviewer.locator('dialog input').waitFor();
    const officer=await workspace('officer');
    await officer.getByLabel('Change reason').fill('Independent browser reassignment');
    await officer.locator('article').filter({hasText:'s01-'+id+' / REVIEW'}).getByRole('button',{name:'Revoke'}).click();
    await verify(officer,'officer');
    await officer.getByText('Delegation updated.',{exact:true}).waitFor();
    await verify(reviewer,id);
    await reviewer.getByText('Your delegation is no longer valid. Ask the organisation officer to reassign this task.',{exact:true}).first().waitFor();
    const read=async()=> (await request(await login('officer'),'/v1/delegations')).data.tasks.filter(t=>t.id===id);
    const pending=await read();
    assert(pending.length===1 && pending[0].grantId==='alternate-REVIEW-shared' && !pending[0].signedBy);
    const alt=await workspace('alternate');
    await task(alt).getByRole('button',{name:'Approve'}).click();
    await verify(alt,'alternate');
    await alt.getByText('Decision recorded.',{exact:true}).waitFor();
    const signed=await read();
    assert(signed.length===1 && signed[0].signedBy==='s01-alternate' && signed[0].revision===3);
    console.log('PASS three independent browser sessions, revoke, stale signature denial, handoff and stored decision');
}
