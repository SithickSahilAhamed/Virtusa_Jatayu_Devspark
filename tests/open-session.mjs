import {login,request,proof,credentials} from './qa.mjs';
import assert from 'node:assert/strict';
export async function roleChange(page,origin){
    const name=process.env.S01_RUN.slice(0,10)+'role';
    process.env['S01_'+name]=process.env.S01_reviewer;
    const identity=credentials(name);
    await page.locator('#email').fill(identity.email);
    await page.locator('#password').fill(identity.password);
    await page.waitForSelector('button[type=submit]:enabled');
    await page.locator('#password').press('Enter');
    await page.waitForURL(url=>url.pathname!=='/login');
    await page.goto(origin+'/profile');
    await page.getByText('Refresh delegations',{exact:true}).waitFor();
    const before=await login(name);
    const admin=await login('admin');
    const path='/users/s01-'+name;
    const revision=(await request(admin,path)).data.revision;
    const body={role:'VENDOR'};
    const headers=await proof(admin,'admin-ADMIN-',path+'/role',body,revision,'PATCH');
    await request(admin,path+'/role',body,200,headers,'PATCH');
    await request(before,'/v1/evidence/s01-media-A/file',null,401);
    await page.getByText('Refresh delegations',{exact:true}).click();
    await page.waitForURL('**/login');
    await page.locator('#email').waitFor();
    assert.equal(await page.getByText('Review tasks',{exact:true}).count(),0);
    console.log('PASS open browser loses protected profile and private file access after role change');
}
