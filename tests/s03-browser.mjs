import fs from 'node:fs';
import assert from 'node:assert/strict';
import {credentials,factor} from './qa.mjs';
export async function verify(browser,origin){
    const key=process.env.S03_RUN,dir=process.env.S03_DIR+'/mobile',pages={},errors=[];
    const first=process.argv.includes('exercise');
    assert(/^q[0-9a-f]{8}$/.test(key));
    fs.mkdirSync(dir,{recursive:true});
    const filename=dir+'/evidence.csv';
    if(!first)fs.writeFileSync(filename,'route,role,viewport,scenario,document,overflow,action,result,evidence\n');
    async function pageFor(actor){
        if(pages[actor])return pages[actor];
        const p=await browser.newPage({viewport:{width:1280,height:850}});
        p.setDefaultTimeout(18000);
        await p.route('https://**/*',r=>r.abort());
        p.on('pageerror',e=>errors.push(e.name));
        if(actor!=='guest'){
            const name=key+actor;
            process.env['S01_'+name]=process.env.S03_PASS;
            const c=credentials(name);
            await p.goto(origin+'/login');
            await p.locator('#email').fill(c.email);
            await p.locator('#password').fill(c.password);
            await p.waitForSelector('button[type=submit]:enabled');
            await p.locator('#password').press('Enter');
            await p.waitForURL(u=>u.pathname!=='/login');
        }
        return pages[actor]=p;
    }
    const matrix=[
        ['operations/packages','managera','100001','Reload'],
        ['operations/packages','managerb','95000','Reload'],
        ['operations/notices','tendera',key.toUpperCase()+'-01 · v2','Search'],
        ['operations/extents','plannera','Map 2 · APPROVED','Check compatibility'],
        ['tenders','guest','Find tenders','Search'],
        ['projects','managera','Infrastructure Projects','Funding and packages'],
        ['projects/'+key+'a','managera','Back to Projects Registry','Funding and packages'],
        ['milestones','managera','Milestone & Payment','Funding and packages'],
        ['work-zones','managera','Geographical Work Zones','Boundary review'],
        ['work-allocation','managera','PIN-Code-Based','Boundary review']
    ];
    let count=0,failed=0;
    for(const [route,actor,needle,action] of (first?matrix.slice(0,4):matrix)){
        const page=await pageFor(actor);
        await page.goto(origin+'/'+route);
        try{
            await page.getByText(needle,{exact:false}).first().waitFor();
            assert.equal(new URL(page.url()).pathname,'/'+route);
            if(route==='operations/packages'){
                await page.getByText('P1',{exact:true}).first().waitFor();
                assert(!(await page.innerText('body')).includes(actor==='managera'?'private-b':'private-a'));
            }
            if(route==='operations/extents'){
                await page.getByText('Map 1 · REPLACED',{exact:true}).waitFor();
                await page.locator('.leaflet-container').first().waitFor();
                await page.getByText('HOLD',{exact:true}).waitFor();
            }
            if(route==='operations/notices')await page.getByText(key.toUpperCase()+'-01 · v1 · PUBLISHED',{exact:true}).waitFor();
            if(route.startsWith('operations/'))await page.locator('[lang=ta]').first().waitFor();
            for(const width of first?[1280]:[320,360,390,768,1280]){
                await page.setViewportSize({width,height:850});
                await page.waitForTimeout(150);
                const target=page.locator('button:visible,a:visible').filter({hasText:new RegExp('^'+action+'$')}).first();
                await target.scrollIntoViewIfNeeded();
                await target.focus();await page.keyboard.press('Tab');await page.keyboard.press('Shift+Tab');
                const [documentWidth,reachable,focus]=await target.evaluate(el=>{
                    const rect=el.getBoundingClientRect(),style=getComputedStyle(el);
                    return [document.documentElement.scrollWidth,rect.left>=-1&&rect.right<=innerWidth+1&&rect.height>0&&!el.disabled,
                        el===document.activeElement&&el.matches(':focus-visible')&&(style.outlineStyle!=='none'||style.boxShadow!=='none')];
                });
                const ok=reachable&&focus&&documentWidth<=width+1;
                const file=route.replaceAll('/','-').replace(key,'test')+'-'+actor+'-'+width+'.png';
                if(!first){
                    await page.screenshot({path:dir+'/'+file,mask:[page.locator('header,aside,input,textarea,.reg dl,pre')],maskColor:'#334155'});
                    fs.appendFileSync(filename,[route.replace(key+'a',':id'),actor,width,'content and keyboard focus',documentWidth,Math.max(0,documentWidth-width),action,ok?'PASS':'FAIL',file].join(',')+'\n');
                }
                if(!ok){failed++;console.log('FAIL viewport',route,width,documentWidth,reachable,focus)}
                count++;
            }
            console.log('Verified content',route,actor);
        }catch(e){
            console.error('Failed content',route,actor,new URL(page.url()).pathname,errors,await page.locator('h1,h2,[role=status]').allTextContents().then(items=>items.slice(0,4)));
            throw e;
        }
    }
    assert.equal(failed,0);assert.deepEqual(errors,[]);
    console.log('PASS S03 browser',first?'before restart':'reopen',count,'viewports');
    if(first)return;
    const denied=await pageFor('viewera');
    await denied.goto(origin+'/operations/packages');
    await denied.getByText(/Access denied. A scoped/).waitFor();
    const p=pages.guest;
    let resume;
    const pending=new Promise(resolve=>{resume=resolve});
    await p.route('**/api/v1/notices?*',async r=>{await pending;await r.abort()},{times:1});
    await p.reload();
    try{await p.getByText('Loading notices…').waitFor()}finally{resume()}
    await p.getByRole('button',{name:'Retry'}).click();
    await p.getByText(/results/).first().waitFor();
    const search=p.getByRole('button',{name:'Search',exact:true});
    await p.locator('input[name=issuer]').fill('Absent TEST issuer');await search.click();
    await p.getByText('No notices found.').waitFor();
    await p.locator('input[name=issuer]').fill('TEST '+key+'aorg');
    await p.locator('input[name=pin]').fill('040001');await search.click();
    assert(await p.locator('input[name=pin]').evaluate(e=>!e.validity.valid));
    await p.locator('input[name=pin]').fill('400001');await search.click();
    await p.getByText(/Stale source/).first().waitFor();
    await p.getByRole('button',{name:'Compare revisions'}).first().click();
    await p.getByText(key.toUpperCase()+'-01 · v1',{exact:false}).first().waitFor();
    const operator=pages.managera;
    await operator.goto(origin+'/operations/packages');
    await operator.getByText('Commit or reverse',{exact:true}).click();
    const form=operator.locator('form').filter({hasText:'Record movement'});
    const source='browser-'+Date.now();
    await form.locator('[name=source]').fill(source);
    await form.locator('[name=amount]').fill('20001');
    await form.locator('[name=reason]').fill('Synthetic browser hold');
    await form.locator('button').click();
    await operator.locator('dialog input').fill(factor(key+'managera'));
    await operator.locator('dialog button[value=verify]').click();
    await operator.getByText(source,{exact:true}).waitFor();
    await operator.getByText(/This commitment exceeds/).first().waitFor();
    await operator.reload();
    await operator.getByText(source,{exact:true}).waitFor();
    await operator.getByRole('link',{name:'Maps',exact:true}).first().click();
    await operator.getByText('Boundary and segment register',{exact:true}).waitFor();
    assert.equal(new URL(operator.url()).pathname,'/operations/extents');
    console.log('PASS browser navigation, loading, denied, failed, retry, empty, invalid PIN, stale warning, revision comparison and persisted verified hold');
}
