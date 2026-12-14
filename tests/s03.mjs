import assert from 'node:assert/strict';
import fs from 'node:fs';
import {login,proof,request} from './qa.mjs';
const key=process.env.S03_RUN,A=key+'a',B=key+'b',path=process.env.S03_DIR+'/session.json';
assert(/^q[0-9a-f]{8}$/.test(key)&&process.env.S02_MOBILE_PORT==='8182');
const setup=(await request(null,'/health/setup')).data;assert(setup.qa&&setup.code==='READY');
const sessions={};
async function who(name){
    if(!name)return null;
    if(!sessions[name]){
        process.env['S01_'+key+name]=process.env.S03_PASS;
        sessions[name]=await login(key+name);
    }
    return sessions[name];
}
const get=async(name,url,status)=> (await request(await who(name),'/v1/'+url,null,status)).data;
const pack=(name,id)=>get(name,'packages?projectId='+id);
const maps=()=>get('plannera','extents?projectId='+A);
const reg=()=>get('tendera','notices/register?projectId='+A);
async function post(name,url,body,revision=1,expected=200,retry=false){
    const s=await who(name),route='/v1/'+url;
    const h=await proof(s,key+name,route,body,revision);
    const result=await request(s,route,body,expected,h);
    if(retry){
        const repeat=await request(s,route,body,expected,h);
        assert.deepEqual(result.data,repeat.data);
        await request(s,route,{...body,reason:'changed'},409,h);
    }
    return result.data;
}
const reason='Synthetic decision',stamp=seconds=>new Date(Date.now()+seconds*1000).toISOString(),date=offset=>stamp(offset*86400).slice(0,10);
const ma='managera',mb='managerb',ta='tendera',pl='plannera',sp='sponsora';
const readback=async()=>({
    a:(await pack(ma,A)).packages,b:(await pack(mb,B)).packages,
    notices:(await reg()).notices,maps:(await maps()).maps,alerts:(await get('vendora','notices/alerts')).alerts
});
if(process.argv[2]==='reopen'){
    assert.deepEqual(await readback(),JSON.parse(fs.readFileSync(path,'utf8')));
    console.log('PASS S03-14 exact API records across process restart');process.exit(0);
}
const funding={corridor:'TEST-'+key,objective:'Private objective A',sanction:'internal-A',currency:'INR',amount:100000,start:date(0),end:date(180),submit:true};
const split={code:'P1',category:'TRENCHING',measure:'80 m',start:date(1),end:date(120),amount:100000,dependencies:[],stages:[{activity:'Excavate',measure:'80 m',amount:100000,due:date(90)}]};
const manage=(suffix,op,body,v,status,retry)=>post('manager'+suffix,'packages/'+op,body,v,status,retry);
const sponsor=(suffix,op,body,v,status)=>post('sponsor'+suffix,'packages/'+op,{reason,...body},v,status);
await request(await who(ma),'/v1/packages/sanction',funding,403);
await manage('a','sanction',{...funding,sanction:''},1,422);
await manage('a','sanction',{...funding,currency:'USD'},1,422);
await manage('a','sanction',{...funding,start:date(181)},1,422);
await manage('a','sanction',{submit:false},1);
const packages={};
for(const side of ['a','b']){
    const own={...funding,objective:'Private objective '+side,sanction:'private-'+side,partnerId:side==='a'?B+'org':undefined};
    const sent=await manage(side,'sanction',own,1);
    await sponsor(side,'approve',{...own,decisionType:'APPROVE'},sent.revision);
    const active=await manage(side,'approve',{reason,decisionType:'ACTIVATE'},sent.revision+1);
    assert.equal(active.status,'ACTIVE');
    const obj={...split,ownerId:'s01-'+key+'manager'+side};
    packages[side]=await manage(side,'split',obj);
    await manage(side,'split',obj,1,409);
    await manage(side,'split',{...obj,code:'invalid',stages:[{...split.stages[0],due:date(200)}]},1,422);
    const saved=await pack('manager'+side,key+side);
    assert.equal(saved.packages.length,1);assert.equal(saved.packages[0].stages.length,1);
}
const a=await pack(ma,A),b=await pack(mb,B);
const legacy=await get('viewera','projects/'+A,[200,403]);
assert(!('budget' in legacy));
assert.deepEqual(a.corridor,b.corridor);assert(!JSON.stringify(b).includes('private-a'));
await get(mb,'packages?projectId='+A,404);await get('viewera','packages?projectId='+A,404);
assert.deepEqual((await get(mb,'packages/access')).map(x=>x.projectId),[B]);
console.log('PASS S03-01 S03-02 scope, proof, shared dates, private fields, duplicate code and invalid stage rollback');
for(const side of ['a','b']){
    const entry={packageId:packages[side].id,amount:80000,source:'base',reason};
    await manage(side,'commit',entry,1,200,true);
    if(side==='a'){
        const held=await manage(side,'commit',{...entry,amount:20001,source:'exception'});
        assert.equal(held.entry.excess,1);assert.equal(held.entry.status,'HELD');
        const review={id:held.entry.id,decisionType:'POST'};
        await sponsor(side,'review',review,1,422);
        await sponsor(side,'approve',{decisionType:'INCREASE',amount:110000,currency:'INR',sanction:'new'},a.programme.revision);
        await manage(side,'split',{...split,id:packages.a.id,ownerId:packages.a.ownerId,amount:110000,stages:[{...split.stages[0],amount:110000}]});
        await sponsor(side,'review',review,1);
        await manage('a','commit',{packageId:packages.a.id,source:'extra',reason,amount:1},2);
        const extra=(await pack(ma,A)).journal.find(x=>x.source==='extra');
        await manage('a','commit',{packageId:packages.a.id,source:'reverse',reason,amount:1,adjustmentOf:extra.id},2);
        await manage('a','commit',{packageId:packages.a.id,source:'over-reverse',reason,amount:1,adjustmentOf:extra.id},2,422);
        const posted=await pack(ma,A);
        assert.equal(posted.committed,100001);assert.equal(posted.available,9999);
        for(const field of ['certified','paid','retained'])assert.equal(posted[field],'Unavailable');
    }else{
        const race=await Promise.all(['one','two'].map(source=>manage(side,'commit',{...entry,source,amount:15000})));
        assert.deepEqual(race.map(x=>x.entry.status).sort(),['HELD','POSTED']);
        const held=race.find(x=>x.entry.status==='HELD').entry;
        await sponsor('b','review',{id:held.id,decisionType:'REJECT'},1);
        assert.equal((await pack(mb,B)).committed,95000);
    }
}
console.log('PASS S03-03 replay once, 1 excess, authorised increase, shared 15000 race POSTED/HELD, 95000 net');
const close={decisionType:'ARCHIVE'};
const cancelled=await sponsor('b','archive',{decisionType:'CANCEL'},b.programme.revision);
await sponsor('b','archive',close,cancelled.revision,422);
const w=b.obligations[0];
await sponsor('b','transfer',{assignmentId:w.id,scope:w.assignmentCode,sourceVersion:w.version,receiverId:A+'org',effectiveAt:stamp(0)},cancelled.revision);
await sponsor('b','archive',close,cancelled.revision);
const archived=await pack(mb,B);
assert.equal(archived.programme.cancellation,reason);assert.equal(archived.transfers.length,1);
console.log('PASS S03-04 blocked archive then signed transfer, preserved cancellation and balances');
const tender=(op,data,version=1,status=200,replay=false)=>post(ta,'notices/'+op,data,version,status,replay);
const publication={reference:key+'-01',title:'TEST '+key,category:'TRENCHING',eligibility:'Registered prime',packageId:packages.a.id,packageVersion:2,
    open:stamp(-7200),close:stamp(3600),due:stamp(86400),source:'https://example.invalid/test',pins:['400001',' 400002 ','400001'],latitude:18.93,longitude:72.83,reason};
await tender('publish',{...publication,pins:['040001']},1,422);
const n=await tender('publish',publication);
await tender('publish',publication,1,409);
const search='notices?issuer='+encodeURIComponent(n.issuer)+'&category=TRENCHING&west=72&south=18&east=73&north=19&deadline='+encodeURIComponent(stamp(7200))+'&status=PUBLISHED&pin=';
for(const pin of ['400001','400002']){
    const data=await get(null,search+pin);assert.equal(data.total,1);const row=data.items[0];
    assert.equal(row.id,n.id);assert.equal(row.stale,false);assert.deepEqual(row.pins,['400001','400002']);
    for(const key of ['packageId','vendorId','issuerId','projectId','awards','amount','bids','watches'])assert(!(key in row));
}
console.log('PASS S03-05 two PINs, duplicate suppression and public field whitelist');
const fresh=await tender('publish',{...publication,reference:key+'-02',due:stamp(4)});
await new Promise(resolve=>setTimeout(resolve,4200));
const stale=(await get(null,search+'400001')).items.find(row=>row.id===fresh.id);
assert(stale.stale&&stale.source===publication.source);
await tender('outage',{id:fresh.id,reason});
console.log('PASS S03-06 live UTC expiry, combined map, deadline, issuer, PIN, status and category, retained outage');
await post('vendora','notices/watch',{id:n.id});
const eligibility=(id,status=422,v=A+'v')=>get(ma,'notices/eligibility?projectId='+A+'&id='+id+'&vendorId='+v,status);
await eligibility(n.id);
await post('vendora','notices/bid',{id:n.id,reference:'TEST-BID'});
await eligibility(n.id);
const amendment={...publication,id:n.id,close:stamp(-300)};
const amended=await tender('amend',amendment,1,200,true);
await tender('amend',amendment,1,409);
assert.equal((await get('vendora','notices/alerts')).alerts.length,1);
assert.equal((await get('vendorb','notices/alerts')).alerts.length,0);
assert.equal((await get(null,'notices?historyId='+amended.id)).total,2);
assert.equal((await get(null,search+'400001')).items.find(x=>x.id===amended.id).close.slice(0,19),amendment.close.slice(0,19));
const w0=await tender('publish',{...publication,reference:key+'-03'});
const withdrawn=await tender('withdraw',{id:w0.id,reason});
const reissued=await tender('publish',{...publication,reference:key+'-04',retenderId:withdrawn.id});
assert.equal(reissued.retenderId,withdrawn.id);
const cancelledNotice=await tender('cancel',{id:reissued.id,reason});
console.log('PASS S03-07 immutable deadline history, stale 409, one alert, withdrawal, re-tender and cancellation');
const source={id:amended.id,issuerId:A+'org',reference:key+'-A',packageId:packages.a.id,vendorId:A+'v',scope:'80 m',amount:90000,currency:'INR',decision:stamp(-20),evidence:'QA signed register'};
await tender('confirm-award',source,2,422);
for(const id of [withdrawn.id,cancelledNotice.id])await post(ma,'notices/award-source',{...source,id},2,422);
await post(ma,'notices/award-source',source,2);
await tender('confirm-award',{...source,amount:89999},2,422);
await tender('confirm-award',source,2);
await eligibility(amended.id,422,B+'v');
const check=await eligibility(amended.id,200);
assert(check.draftOnly&&!check.issuance&&!check.occupancy&&!check.payment);
assert.equal((await pack(ma,A)).obligations.length,2);
assert.equal((await reg()).bids[0].tenderId,n.id);
console.log('PASS S03-08 watch, bid, missing signature, withdrawn, cancelled, mismatch, independent award draft only');
const extent=(name,op,data,v=1,status=200,repeat=false)=>post(name,'extents/'+op,data,v,status,repeat);
const polygon=(lo,hi,y=18.93)=>({type:'Polygon',coordinates:[[[lo,y],[hi,y],[hi,y+.00005],[lo,y+.00005],[lo,y]]]});
const junction={name:'TEST node',kind:'JUNCTION',longitude:72.83076,latitude:18.93002,radius:3};
const sketch={zoneId:key+'A1',pins:['400001'],side:'LEFT',start:0,end:80,buffer:0,geometry:polygon(72.83,72.83076),segments:[],features:[junction],reason};
const propose=(x,status=200)=>extent(pl,'map',x,1,status);
await propose({...sketch,start:81},422);
await propose({...sketch,geometry:{type:'Polygon',coordinates:[[[0,0],[1,1],[0,1],[1,0],[0,0]]]}},422);
await propose({...sketch,geometry:polygon(18.93,18.9304,72.83)},422);
await propose({...sketch,segments:[{name:'outside',start:0,end:1,geometry:polygon(72.84,72.841)}]},422);
async function submit(m,mode='ZONE'){
    const change={id:m.id,reason};
    await extent(pl,'policy',{...change,mode,access:'SEPARATE',endpoints:'SHARED'});
    const pending=await extent(pl,'submit',change,2);
    assert.equal(pending.status,'SUBMITTED');
    return change;
}
async function approve(m,mode){
    const change=await submit(m,mode);
    await extent(pl,'approve-map',change,3,403);
    const one=await extent('roada','approve-map',change,3);
    assert.equal(one.status,'SUBMITTED');
    await extent('utilitya','approve-map',change,3,409);
    const result=await extent('utilitya','approve-map',change,4,200,true);
    assert.equal(result.status,'APPROVED');return result;
}
const one=await approve(await propose(sketch));
const reloaded=(await maps()).maps[0];
assert.deepEqual([reloaded.side,reloaded.pins,reloaded.start,reloaded.end,reloaded.edition],['LEFT','400001',0,80,1]);
console.log('PASS S03-09 geometry, range, reversed axis, segment containment and geography reload');
const two=await approve(await propose({...sketch,zoneId:key+'A2',start:80,end:120,geometry:polygon(72.83076,72.83114)}));
const compare=(left,right,more='',status=200)=>get(pl,'extents/compare?projectId='+A+'&left='+left+'&right='+right+more,status);
assert.equal((await compare(one.id,two.id)).decision,'REVIEW');
const near=await propose({...sketch,zoneId:key+'Next',pins:['400002'],geometry:polygon(72.83076,72.831,18.930055)});
assert.equal((await compare(one.id,near.id)).decision,'REVIEW');
assert.equal((await maps()).occupancy,false);
await approve(near);
assert((await compare(one.id,near.id)).conflicts.includes('JUNCTION'));
console.log('PASS S03-10 pending closed, shared 80 m endpoint, cross-PIN junction');
const independent={...sketch,zoneId:key+'Street',geometry:polygon(72.832,72.8328),features:[],segments:[
    {name:'S1',start:0,end:30,geometry:polygon(72.83202,72.83229,18.93)},
    {name:'S2',start:45,end:75,geometry:polygon(72.8325,72.83278,18.93)}]};
for(const seg of independent.segments)seg.geometry.coordinates[0].forEach(c=>c[1]=18.93001+(c[1]-18.93)/2);
const street=await approve(await propose(independent),'SEGMENT');
await compare(one.id,'400001','',422);
assert.equal((await compare(one.id,one.id)).decision,'REVIEW');
const [s1,s2]=(await maps()).segments;
const pair=await compare(street.id,street.id,'&segmentA='+s1.id+'&segmentB='+s2.id);
assert(pair.distanceMetres>15&&pair.decision==='POTENTIALLY_COMPATIBLE'&&!pair.start&&!pair.reservation);
assert.equal((await compare(one.id,street.id)).decision,'POTENTIALLY_COMPATIBLE');
console.log('PASS S03-11 segment gap metres',pair.distanceMetres,'PIN-only denied, no booking');
const revised=await extent(pl,'revise',{...sketch,id:one.id,end:85,geometry:polygon(72.83,72.83081)},one.revision);
const impact=await get(pl,'extents/affected?projectId='+A+'&id='+revised.id);
assert.equal(impact.assignments.length,2);assert.equal(impact.pending.length,4);
await approve(revised);
const history=await maps();
assert.equal(history.maps.find(x=>x.id===one.id).geometry,one.geometry);
assert.deepEqual(history.impacts.map(i=>i.action).sort(),['HOLD','NOTIFY']);
const next='/v1/work-assignments/'+A+'planned/status',start={status:'IN_PROGRESS',reason};
const vendor=await who('vendora');
const denied=await request(vendor,next,start,422,await proof(vendor,key+'vendora',next,start,1,'PATCH'),'PATCH');
assert.match(denied.message,/Revalidate/);
console.log('PASS S03-12 prior footprint retained, HOLD future, NOTIFY active, PATCH start refused');
const later=await extent(pl,'revise',{...independent,id:street.id},street.revision);
const action=await submit(later,'SEGMENT');
await extent('reservea','approve-map',action,3);
await post(ma,'delegations/revoke',{grantId:key+'reservea',reason});
await extent('utilitya','approve-map',action,4,403);
assert.equal((await maps()).maps.find(x=>x.id===later.id).status,'SUBMITTED');
await extent('utilitya','approve-map',{...action,decision:'RETURN'},4);
const before=(await pack(ma,A)).history.length;
await manage('a','commit',{packageId:packages.a.id,source:'rollback',amount:1,reason:''},2,422);
assert.equal((await pack(ma,A)).history.length,before);
console.log('PASS S03-13 revoke during review, stale signature, retries and no false success');
fs.writeFileSync(path,JSON.stringify(await readback()));
