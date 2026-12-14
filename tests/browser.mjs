import assert from 'node:assert/strict';
import {credentials} from './qa.mjs';

async function viewports(page,selector){
    await page.locator(selector).first().waitFor({timeout:20000});
    for(const width of [320,360,390,768]){
        await page.setViewportSize({width,height:800});
        await page.waitForTimeout(100);
        const overflow=await page.evaluate(()=>document.documentElement.scrollWidth-innerWidth);
        if(overflow>1)console.log(await page.evaluate(()=>[...document.querySelectorAll('body *')].filter(n=>n.getBoundingClientRect().right>innerWidth+1)
            .slice(0,6).map(n=>[n.tagName,String(n.className).substring(0,70),n.getBoundingClientRect().right])));
        assert(overflow<=1,selector+' page overflow '+overflow+' at '+width);
    }
}
async function signIn(page,name){
    const user=credentials(name);
    await page.locator('#email').fill(user.email);
    await page.locator('#password').fill(user.password);
    await page.waitForSelector('button[type=submit]:enabled');
    await page.locator('#password').press('Enter');
    await page.waitForURL(url=>url.pathname!=='/login',{timeout:20000});
}
export async function run(browser,page,origin){
    const errors=[];
    page.on('pageerror',e=>errors.push(e.name));
    await viewports(page,'#email');
    await page.route('**/api/health/setup',route=>route.abort());
    await page.reload();
    await viewports(page,'button:has-text("Retry")');
    assert(await page.locator('button[type=submit]').isDisabled());
    await page.unroute('**/api/health/setup');
    await page.getByText('Retry',{exact:true}).click();
    await page.getByText('QA environment',{exact:true}).waitFor();
    await page.locator('#email').fill('incorrect@example.invalid');
    await page.locator('#password').fill('incorrect');
    await page.locator('#password').press('Enter');
    await page.getByRole('alert').waitFor();
    assert.equal(await page.locator('#password').inputValue(),'');
    await signIn(page,'admin');
    await viewports(page,'text=Sign Out Session');
    await page.goto(origin+'/users');
    await viewports(page,'text=Platform User Management');
    await page.reload();
    await page.getByRole('heading',{name:'Platform User Management',exact:true}).waitFor();
    await page.getByText('QA officer',{exact:true}).first().waitFor();
    await page.goto(origin+'/profile');
    await page.getByText('Sign Out Session',{exact:true}).click();
    await page.waitForURL('**/login');
    await page.locator('#email').waitFor();
    await page.waitForSelector('button[type=submit]:enabled');
    await page.goto(origin+'/users');
    await page.locator('#email').waitFor();
    for(const name of ['officer','vendorA','vendorB','alternate']){
        const other=await browser.newPage();
        await other.route('https://**/*',r=>r.abort());
        other.on('pageerror',e=>errors.push(e.name));
        await other.goto(origin+'/login');
        await signIn(other,name);
        if(name==='officer'){
            await other.goto(origin+'/profile');
            await viewports(other,'text=Issue grant');
        } else {
            await other.goto(origin+'/projects');
            await other.getByText('QA corridor shared',{exact:true}).first().waitFor();
            if(name.startsWith('vendor')){
                const denied=name==='vendorA'?'B':'A';
                assert.equal(await other.getByText('QA corridor '+denied,{exact:true}).count(),0);
                await other.goto(origin+'/users');
                await other.waitForURL('**/unauthorized');
                assert.equal(await other.getByText('Platform User Management').count(),0);
            }else{
                await other.goto(origin+'/evidence');
                await other.waitForSelector('text=QA-E-A');
            }
        }
        await other.close();
    }
    assert.deepEqual(errors,[]);
    console.log('PASS production login, retry, reload, logout, 5 contexts, SQL project isolation, four widths');
}
