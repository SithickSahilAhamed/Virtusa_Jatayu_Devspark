import {login,proof,request} from './qa.mjs';
import {randomUUID} from 'node:crypto';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
assert.equal((await request(null,'/health/setup')).data.qa,true);
const officer=await login('officer'), a=await login('vendorA'), b=await login('vendorB');
const now=(sec=0)=>new Date(Date.now()+sec*1000).toISOString();
const base='/v1/parties';
const view=async(who=officer)=>(await request(who,base)).data;
const mine=async()=> (await view()).find(x=>x.partyId==='A');
async function send(action,body,revision=1,status=200,who=officer) {
    const url=base+'/'+action;
    const headers=await proof(who,who===officer?'officer-MANAGE-shared':who===a?'vendorA-SUBMIT-shared':'s02-contract',url,body,revision);
    return request(who,url,body,status,headers);
}
const form={issuer:'QA test',legalReference:'qa-prime-a',name:'QA Prime A',kind:'PRIME',vendorId:'s01-vendorA',
    contact:'QA contact',categories:'TRENCHING',pins:'400001',evidence:'QA-document',validFrom:now(-600),validTo:now(86400)};
const unique={...form,vendorId:null,legalReference:randomUUID()};
const race=await Promise.all([unique,{...unique,issuer:'qa-test',legalReference:unique.legalReference.toUpperCase().replaceAll('-','')}].map(x=>send('qualify',x,1,[200,409])));
assert.deepEqual(race.map(x=>x.status).sort(),[200,409]);
await send('qualify',{...unique,legalReference:randomUUID(),pins:'023456'},1,422);
await send('qualify',{...unique,legalReference:randomUUID(),validTo:now(-5)},1,422);
console.log('PASS normalised concurrent duplicate, invalid PIN and expired qualification');
let row=await mine();
async function resolve(){
    for(const c of row.cases.filter(c=>!c.closedAt)){
        await send('resolve',{id:row.id,caseId:c.id,reason:'Reviewed outstanding QA obligation'},row.revision);
        row=await mine();
    }
}
if(row)await resolve();
const register=async()=>{await send('qualify',{...form,partyId:row?.partyId},row?.revision);row=await mine();};
await register();
assert(!(await view(b)).some(x=>x.id===row.id));
await send('verify',{id:row.id,reason:'missing member'},row.revision,422);
const allocate=()=>request(officer,'/v1/work-assignments',{projectId:'s01-shared',workZoneId:'s01-zone-A',vendorId:'s01-vendorA',
    workType:'TRENCHING',title:'QA blocked work',plannedStartDate:now(86400).slice(0,10),targetEndDate:now(172800).slice(0,10)},422);
async function invite(sec){
    const result=await send('invite',{id:row.id,email:'vendora@example.invalid',expiresAt:now(sec)},row.revision);
    row=await mine();
    const file=path.join(process.env.LOCALAPPDATA,'InfraPulse QA Inbox','s01-vendorA',result.data.id+'.json');
    const message=JSON.parse(fs.readFileSync(file,'utf8'));
    fs.unlinkSync(file);
    return message;
}
const expired=await invite(5);
await new Promise(r=>setTimeout(r,5100));
const accept=(who,msg,status)=>request(who,base+'/accept',msg,status);
await accept(a,expired,403);
const message=await invite(900);
await accept(b,message,403);await accept(a,{...message,partyId:'B'},403);
await accept(a,message,200);await accept(a,message,403);
row=await mine();assert.equal(row.status,'AWAITING_PROOF');
await allocate();
await send('verify',{id:row.id,reason:' '},row.revision,422);
await send('verify',{id:row.id,reason:'QA verified reference'},row.revision);
console.log('PASS scoped membership, expiry, wrong party and recipient, replay, proof and allocation gate');
row=await mine();assert.equal(row.status,'VERIFIED');
if(process.env.S01_contract){
    const manager=await login('contract');
    const previous=(await view()).find(r=>r.partyId==='B');
    const specialist=await send('qualify',{...form,partyId:previous?.partyId,kind:'SPECIALIST',name:'QA Specialist B',parentId:'A',vendorId:'s01-vendorB',legalReference:'qa-spec-b'},previous?.revision);
    const id=specialist.data.id;
    const invitation=await send('invite',{id,email:'vendorb@example.invalid',expiresAt:now(900)},specialist.data.revision);
    const file=path.join(process.env.LOCALAPPDATA,'InfraPulse QA Inbox','s01-vendorB',invitation.data.id+'.json');
    const member=await accept(b,JSON.parse(fs.readFileSync(file,'utf8')),200);
    fs.unlinkSync(file);
    await send('verify',{id,reason:'QA specialist proof'},member.data.revision);
    const scope={parent:'A',child:'B',buyer:'QA',work:'TRENCHING',extent:'400001',amount:10.05,start:now(),end:now(100)};
    const proposal=await send('delegate',{id:row.id,scope},row.revision,200,a);
    assert.equal(proposal.data.status,'PENDING');
    const review={id:row.id,reason:'QA independent review'};
    await send('review',review,proposal.data.revision,403);
    const decision=await send('review',review,proposal.data.revision,200,manager);
    assert.equal(decision.data.status,'PENDING');
    console.log('PASS specialist proposal, verifier cannot approve, independent review remains closed without BR-06');
    row=await mine();
}
await send('suspend',{id:row.id,reason:'QA hold'},row.revision-1,409);
for(let i=0;i<2;i++){
    await send('suspend',{id:row.id,reason:'QA hold'},row.revision);
    row=await mine();
    assert.equal(row.cases.filter(c=>c.assignmentId==='s01-work-A'&&!c.closedAt).length,1);
}
await allocate();
await send('qualify',{...form,partyId:'A'},row.revision,409);
await resolve();await register();
assert.equal(row.status,'AWAITING_PROOF');
console.log('PASS stale version, repeated suspension, unique case, blocked direct allocation, resolution and requalification');