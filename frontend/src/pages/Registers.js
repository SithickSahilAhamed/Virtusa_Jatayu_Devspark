import {element as h,observe,reference,localSignal,authState} from '../view';
import {backendClient as api} from '../services/api';
import L from 'leaflet';
import {validateRegister} from './registerValidation';

const button=(text,click,disabled=false)=>h('button',{type:'button',onClick:click,disabled},text);
const link=(href,name)=>h('a',{href},name);
const label=k=>({pin:'PIN / அஞ்சல் குறியீடு',id:'Record ID',packageId:'Package ID',partyId:'Authority',pins:'PINs · comma separated',due:'Next source verification',source:'Source reference',start:'Start',end:'End',amount:'Amount / தொகை',decisionType:'Decision / முடிவு',effectiveAt:'Effective at',sanction:'Sanction reference',adjustmentOf:'Reverse posted entry ID',map:'Boundary',open:'Opens',close:'Closes',geometry:'GeoJSON polygon · longitude first',reason:'Reason / காரணம்',segments:'Segments · JSON array of name, start, end, geometry',features:'Features · JSON array of kind, name, latitude, longitude, radius',stages:'Milestones · JSON array of activity, measure, due, amount',dependencies:'Predecessor IDs · comma separated'}[k]||k.replace(/([A-Z])/g,' $1').replace(/^./,s=>s.toUpperCase()));
const title=t=>h('h2',{},t);
const detail=(name,...body)=>h('details',{key:name},h('summary',{},name),...body);
function fields(record,keys){
    return h('dl',{},keys.split(' ').map(k=>h('div',{key:k},h('dt',{},label(k)),h('dd',{},String(record[k]??'Unavailable')))));
}
function rows(name,list,keys){
    return detail(name+' ('+list.length+')',list.length?list.map(row=>h('article',{key:row.id},fields(row,keys))):h('p',{},'No records.'));
}
const dateFields=['open','close','decision','due','effectiveAt','deadline'];
function localTime(input){
    const d=new Date(input);return new Date(d.getTime()-d.getTimezoneOffset()*60000).toISOString().slice(0,19);
}
function Form({caption,spec,initial={},send,busy}){
    const [error,tell]=localSignal('');
    const inputs=spec.split(' ').filter(Boolean).map(f=>{
        const [key,...choices]=f.replace('?','').split(':');
        const type=choices.length?'select':dateFields.includes(key)?'datetime-local':
            ['start','end'].includes(key)&&!spec.includes('geometry')?'date':
            ['start','end','buffer','amount','latitude','longitude','packageVersion','north','south','east','west'].includes(key)?'number':
            ['stages','features','segments','geometry'].includes(key)?'json':'text';
        return {key,choices,type,optional:f.includes('?')};
    });
    function submit(e){
        e.preventDefault();tell('');
        const raw=new FormData(e.target),body={};
        try{
            for(const {key,type} of inputs){
                const value=raw.get(key)?.trim();
                if(!value)continue;
                if(type==='json'){
                    try{body[key]=JSON.parse(value)}catch{throw Error(label(key)+' requires valid JSON.')}
                    if(key==='geometry'?body[key]?.type!=='Polygon'||!Array.isArray(body[key]?.coordinates):!Array.isArray(body[key]))throw Error('Check '+label(key));
                }else if(['pins','dependencies'].includes(key))body[key]=[...new Set(value.split(',').map(x=>x.trim()))];
                else body[key]=type==='number'?Number(value):type==='datetime-local'?new Date(value).toISOString():value;
            }
            validateRegister(body);
            void send(body);
        }catch(e){tell(e.message)}
    }
    return h('form',{onSubmit:submit},h('div',{className:'reg-inputs'},inputs.map(({key,type,choices,optional})=>{
        const value=initial[key],attrs={name:key,required:!optional};
        const text=type==='json'?JSON.stringify(value??(key==='geometry'?{type:'Polygon',coordinates:[]}:[]),null,2):
            type==='datetime-local'&&value?localTime(value):value??'';
        return h('label',{key},label(key)+(optional?' (optional)':''),
            type==='json'?h('textarea',{...attrs,rows:6,defaultValue:text,spellCheck:false}):
            type==='select'?h('select',attrs,choices.map(v=>h('option',{key:v,value:v,selected:v===value},v))):
            h('input',{...attrs,type,defaultValue:text,step:type==='number'?(key==='amount'?'0.0001':'0.000001'):type==='datetime-local'?1:undefined,
                min:key==='amount'?0.0001:['start','end','buffer'].includes(key)&&type==='number'?0:undefined,
                pattern:key==='pin'?'[1-9][0-9]{5}':undefined}));
    })),error&&h('p',{role:'alert'},error),h('button',{type:'submit',disabled:busy},caption));
}
const form=(caption,spec,initial,send,busy)=>h(Form,{key:caption,caption,spec,initial,send,busy});
function Funding({g,data:d,command}){
    const p=d.programme||{},manager=g.duty==='MANAGER',v=p.revision||1;
    const editor=a=>detail(a?'Edit '+a.package.code:'New package',
        command('Save schedule','split','code ownerId category measure start end amount dependencies? stages',
            a?{...a.package,amount:a.package.limit,stages:a.stages,dependencies:a.dependencies}:{ownerId:g.projectManagerId,start:p.start,end:p.end,stages:[{activity:'',measure:'',due:p.end,amount:0}]},
            a?.package.revision||1,{id:a?.package.id}));
    return h('section',{},title(g.projectName),fields(g,'projectType primaryPincode partyId projectManagerId'),
        !d.programme&&h('p',{},'Programme missing · review required.'),
        fields(p,'status revision objective sanction currency proposed start end sponsorId cancellation'),
        d.corridor&&fields(d.corridor,'code authorityId partnerId start end'),
        title('Budget position'),fields(d,'approved committed available certified paid retained'),
        h('p',{},'Available = approved funding less posted commitments, including reversals. No live payments.'),
        manager&&(!p.status||['DRAFT','RETURNED','REJECTED'].includes(p.status))&&detail('Programme',
            ...[false,true].map(submit=>command(submit?'Submit sanction':'Save draft','sanction',
                ['corridor','objective','sanction','amount','currency','start','end'].map(x=>x+(submit?'':'?')).join(' ')+' partnerId?',
                {...p,corridor:d.corridor?.code,partnerId:d.corridor?.partnerId,amount:p.proposed,currency:'INR'},v,{submit}))),
        !manager&&p.status==='SUBMITTED'&&command('Decide funding','approve','decisionType:APPROVE:RETURN:REJECT sanction currency amount reason',{...p,amount:p.proposed},v),
        manager&&p.status==='SANCTIONED'&&command('Activate programme','approve','reason',{},v,{decisionType:'ACTIVATE'}),
        !manager&&p.status==='ACTIVE'&&detail('Increase sanction',command('Approve increase','approve','sanction currency amount reason',{currency:'INR'},v,{decisionType:'INCREASE'})),
        title('Packages and schedules'),!d.packages.length&&h('p',{},'No packages.'),
        d.packages.map(a=>h('article',{key:a.package.id+'-'+a.package.revision},h('h3',{},a.package.code),
            fields(a.package,'id ownerId category measure start end limit revision'),fields(a,'dependencies'),
            rows('Measured milestones',a.stages,'activity due measure amount'),
            manager&&p.status==='ACTIVE'&&editor(a),
            manager&&p.status==='ACTIVE'&&detail('Commit or reverse',command('Record movement','commit','source amount adjustmentOf? reason',{},a.package.revision,{packageId:a.package.id})))),
        manager&&p.status==='ACTIVE'&&editor(),title('Commitment journal'),
        d.journal.map(j=>h('article',{key:j.id},fields(j,'source amount status excess reason packageId id revision adjustmentOf'),
            j.status==='HELD'&&h('p',{},'This commitment exceeds the available sanction. Send it to the budget owner.'),
            !manager&&j.status==='HELD'&&command('Review exception','review','decisionType:POST:REJECT reason',{},j.revision,{id:j.id}))),
        title('Open obligations'),d.obligations.map(w=>h('article',{key:w.id},fields(w,'assignmentCode status version'),
            !manager&&['ACTIVE','CANCELLATION_PENDING'].includes(p.status)&&command('Sign transfer','transfer','receiverId scope effectiveAt reason',
                {scope:w.assignmentCode,receiverId:d.corridor.partnerId===g.partyId?d.corridor.authorityId:d.corridor.partnerId},v,{assignmentId:w.id,sourceVersion:w.version}))),
        !manager&&['ACTIVE','CANCELLATION_PENDING','CLOSED'].includes(p.status)&&command('Record closure','archive','decisionType:CANCEL:CLOSE:ARCHIVE reason',{},v),
        rows('Transfers',d.transfers,'scope receiverId signerId effectiveAt sourceVersion'),rows('Decision history',d.history,'kind prior revision reason createdAt actorId grantId snapshot'));
}
function Search({command,alerts,vendor}){
    const [state,set]=localSignal({}),[filters,filter]=localSignal({}),[history,compare]=localSignal(null);
    const load=async(query={})=>{
        set({loading:true});filter(query);compare(null);
        try{
            const r=await fetch('/api/v1/notices?'+new URLSearchParams({...query,size:10}),{cache:'no-store'});
            const body=await r.json();if(!r.ok)throw Error(body.message);
            set(body.data);
        }catch(e){set({error:e.message})}
    };
    observe(()=>{void load()},[]);
    const summary=n=>h('article',{key:n.id},h('h3',{},n.title),h('strong',{},n.reference+' · v'+n.revision+' · '+n.status),
        n.stale&&h('p',{role:'alert'},'Stale source · last known data only. Availability unknown.'),
        fields(n,'issuer pins category eligibility open close verified due longitude latitude retenderId'),
        h('a',{href:n.source,rel:'noopener noreferrer',target:'_blank'},'Official source ↗'));
    return h('section',{},title('Find tenders'),h('p',{},'Manually verified public register. A notice does not authorise work.'),
        form('Search','pin? issuer? category? status? deadline? west? south? east? north?',{},x=>load(x),state.loading),
        state.loading?h('p',{role:'status'},'Loading notices…'):state.error?h('div',{role:'alert'},state.error,button('Retry',()=>load(filters))):
        h('div',{},h('p',{role:'status'},state.total?state.total+' results':'No notices found.'),
            state.items?.map(n=>h('section',{key:n.id},summary(n),
                button('Compare revisions',async()=>{
                    try{compare((await api.get('/v1/notices',{params:{historyId:n.id,size:100}})).data.data.items.sort((x,y)=>y.revision-x.revision))}
                    catch(e){set({error:e.message})}
                }),
                history?.[0]?.id===n.id&&history.map(summary),
                command&&command('Watch','watch','',{},n.revision,{id:n.id}),
                command&&command('Unwatch','unwatch','',{},n.revision,{id:n.id}),
                vendor&&command&&detail('External bid reference',command('Save bid reference','bid','reference',{},n.revision,{id:n.id})))),
            button('Previous',()=>load({...filters,page:filters.page-1}),!filters.page),
            button('Next',()=>load({...filters,page:state.page+1}),(state.page+1)*10>=state.total||!state.total)),
        alerts&&rows('My alerts',alerts.alerts,'title status revision close'),alerts&&fields(alerts,'watching'));
}
export function Discovery(){
    return h('main',{className:'reg public-register'},h('h1',{},'Public tender search'),link('/login','Operator login'),h(Search,{}));
}
function Notices({g,data:d,command,query}){
    const officer=g.duty==='TENDER';
    const edit='title reference source category eligibility pins open close due longitude latitude packageId packageVersion';
    const award='issuerId vendorId reference packageId scope amount currency decision evidence';
    return h('section',{},h(Search,{command,alerts:d.alerts,vendor:authState().user.role==='VENDOR'}),
        !d.notices?h('p',{},'Private register requires a project manager or delegated tender officer.'):
        h('div',{},title('Restricted register'),rows('Packages',d.packages,'code id category revision'),rows('Associated contractors',d.vendors,'companyName id'),
            officer&&detail('New publication',command('Publish','publish',edit+' retenderId? reason',{packageVersion:1})),
            d.notices.map(({notice:n,pins})=>{
                const active=n.status==='PUBLISHED'&&!d.notices.some(x=>x.notice.root===n.root&&x.notice.revision>n.revision);
                const signed=d.awards.find(a=>a.tenderId===n.id);
                return detail(n.reference+' · v'+n.revision+' · '+n.status,fields(n,'id title eligibility source close due previousId retenderId packageId packageVersion'),
                    officer&&active&&command('Amend notice','amend',edit+' reason',{...n,pins},n.revision,{id:n.id}),
                    officer&&active&&['verify','outage','withdraw','cancel'].map(op=>command(label(op),op,op==='verify'?'due reason':'reason',{},n.revision,{id:n.id})),
                    !officer&&active&&!signed&&command('Sign manual source','award-source',award,{packageId:n.packageId,issuerId:g.partyId,currency:'INR'},n.revision,{id:n.id}),
                    signed&&fields(signed,'status issuerId reference packageId vendorId amount scope currency evidence decision signerId officerId'),
                    officer&&active&&signed?.status==='SIGNED'&&command('Confirm award','confirm-award',award,signed,n.revision,{id:n.id}),
                    officer&&signed&&signed.status!=='REVOKED'&&command('Revoke award','revoke-award','reason',{},signed.revision,{id:signed.id}),
                    signed&&button('Check draft eligibility',()=>query('eligibility',{id:n.id,vendorId:signed.vendorId})));
            }),rows('Bid references',d.bids,'reference tenderId createdAt')));
}
function Footprint({maps}){
    const node=reference(null);
    observe(()=>{
        if(!maps.length)return;
        const map=L.map(node.current,{attributionControl:false,scrollWheelZoom:false});
        const group=L.featureGroup(maps.map(m=>L.geoJSON(JSON.parse(m.geometry),{style:{color:m.status==='APPROVED'?'#047857':'#1d4ed8',weight:2}}))).addTo(map);
        map.fitBounds(group.getBounds(),{padding:[12,12],maxZoom:19});
        return ()=>map.remove();
    },[maps.map(x=>x.id+x.status).join()]);
    return maps.length?h('div',{ref:node,style:{height:280,zIndex:0},'aria-label':'Boundary comparison. Coordinates listed below.'}):null;
}
function Maps({g,data:d,command,query,busy}){
    const planner=g.duty==='PLANNER',review=['ROAD','UTILITY'].includes(g.duty);
    const editor=(m={},zone)=>command(m.id?'Propose revision':'Save sketch',m.id?'revise':'map',
        'pins side:LEFT:RIGHT:BOTH start end buffer geometry segments features reason',
        {...m,pins:m.pins||zone?.pincode,buffer:m.buffer||0,geometry:m.geometry?JSON.parse(m.geometry):undefined,
            segments:d.segments.filter(s=>s.extentId===m.id).map(s=>({...s,geometry:JSON.parse(s.geometry)})),features:d.features.filter(f=>f.extentId===m.id)},
        m.revision||1,{id:m.id,zoneId:m.zoneId||zone.id});
    return h('section',{},title('Boundary and segment register'),
        h('p',{},'Green shows approved geometry. Blue shows other versions. Distances are metres. No reservation or permission to start.'),
        h(Footprint,{maps:[...d.maps,...d.shared]}),
        h('p',{},'Enter local GeoJSON polygons counterclockwise, longitude before latitude. Close each ring. Feature kinds include JUNCTION, ACCESS, STAGING and EXCLUSION.'),
        d.zones.map(z=>h('article',{key:z.id},h('h3',{},z.zoneName+' · '+z.pincode),z.reviewRequired&&h('p',{},'Review required'),
            planner&&!d.maps.some(m=>m.zoneId===z.id)&&detail('Map zone',editor({},z)),
            d.maps.filter(m=>m.zoneId===z.id).map((m,i)=>detail('Map '+m.edition+' · '+m.status,fields(m,'id pins side start end buffer mode endpoints access revision geometry'),
                rows('Segments',d.segments.filter(s=>s.extentId===m.id),'name id start end geometry'),
                rows('Conflict features',d.features.filter(s=>s.extentId===m.id),'kind name latitude longitude radius'),
                button('Compare impacts',()=>query('affected',{id:m.id})),
                planner&&i===0&&m.status!=='SUBMITTED'&&editor(m),
                planner&&i===0&&m.status==='SKETCH'&&command('Save policy','policy','mode:ZONE:SEGMENT:PIN endpoints:SHARED:EXCLUSIVE access:SEPARATE:SHARED reason',m,m.revision,{id:m.id}),
                planner&&i===0&&m.status==='SKETCH'&&command('Submit for approval','submit','reason',{},m.revision,{id:m.id}),
                review&&m.status==='SUBMITTED'&&command('Record map decision','approve-map','decision:APPROVE:RETURN:REJECT reason',{},m.revision,{id:m.id}))))),
        rows('Map signatures',d.approvals,'extentId actorId duty grantId createdAt decision'),
        rows('Shared boundaries',d.shared,'id pins edition mode geometry'),
        title('Affected work'),d.impacts.map(i=>fields(i,'assignmentId action previousId extentId')),
        form('Check compatibility','left right segmentA? segmentB?',{},body=>query('compare',body),busy));
}
function Register({name,caption,page}){
    const [list,grants]=localSignal(null),[g,pick]=localSignal(null),[data,update]=localSignal(null),[busy,lock]=localSignal(false),
        [message,tell]=localSignal(''),[result,show]=localSignal(null),[reload,refresh]=localSignal(0);
    const pending=reference(null),notice=reference(null);
    const load=async()=>{
        const choices=(await api.get('/v1/packages/access')).data.data;
        grants(choices);pick(choices.find(x=>x.projectId===new URLSearchParams(location.search).get('projectId'))||choices[0]);
    };
    observe(()=>{void load().catch(()=>tell('Access unavailable. Retry or contact your officer.'))},[]);
    observe(()=>{
        if(!g)return;
        let live=true;
        const read=async()=>{
            try{
                const params={projectId:g.projectId};
                const alerts=name==='notices'?(await api.get('/v1/notices/alerts')).data.data:null;
                const url='/v1/'+name+(alerts?'/register':'');
                const rows=alerts&&!['TENDER','MANAGER'].includes(g.duty)?{}:(await api.get(url,{params})).data.data;
                if(live)update({...rows,alerts});
            }catch(e){if(live){update(null);tell([403,404].includes(e.response?.status)?'Access denied. A scoped delegation is required.':e.message)}}
            finally{if(live)lock(false)}
        };
        void read();return ()=>{live=false};
    },[g,reload]);
    const retry=()=>{update(null);tell('');show(null);if(g)refresh(i=>i+1);else void load().catch(()=>tell('Access unavailable. Retry.'))};
    const announce=text=>{tell(text);setTimeout(()=>notice.current?.focus(),10)};
    const command=(text,spec,initial,send)=>form(text,spec,initial,send,busy);
    function submit(caption,action,spec,initial,v=1,extras={}){
        return command(caption,spec||'',initial,async values=>{
            if(busy)return;
            lock(true);tell('');show(null);
            const body={...values,...extras},url='/v1/'+name+'/'+action,signature=JSON.stringify([g.grantId,v,url,body]);
            if(pending.current?.signature!==signature)pending.current={signature,id:crypto.randomUUID()};
            try{
                const response=await api.post(url,body,{revision:v,grantId:g.grantId,operationId:pending.current.id});
                pending.current=null;
                announce(response.data.data.message||'Decision recorded.');refresh(i=>i+1);
            }catch(e){
                const status=e.response?.status;
                if(status===403||status===401)update(null);
                lock(false);announce((status===409?'Stale or duplicate. Reload before resubmitting. ':'')+e.message);
            }
        });
    }
    const query=async(action,params)=>{
        try{const r=await api.get('/v1/'+name+'/'+action,{params:{...params,projectId:g.projectId}});show(r.data.data);announce('Review result');}
        catch(e){show(null);announce(e.message)}
    };
    return h('div',{className:'reg'},h('h1',{},caption),
        h('nav',{},link('/operations/packages','Funding'),link('/operations/notices','Notices'),link('/operations/extents','Maps'),link('/tenders','Public search')),
        h('p',{lang:'ta'},'திட்டத்தைத் தேர்ந்தெடுக்கவும். ஒப்புதலுக்கு முன் விவரங்களைச் சரிபார்க்கவும்.'),
        g&&h('label',{},'Project / திட்டம்',h('select',{disabled:busy,onChange:e=>{update(null);show(null);tell('');pick(list.find(x=>x.grantId===e.target.value))}},
            list.map(x=>h('option',{key:x.grantId,value:x.grantId,selected:x===g},x.projectName+' · '+(x.duty||'Viewer'))))),
        button('Reload',retry,busy),h('p',{role:'status',tabIndex:-1,ref:notice},message||(busy?'Verifying…':list?.length===0?'No active projects.':!data?'Loading…':'')),
        result&&h('pre',{},JSON.stringify(result,null,2)),
        data&&g&&h(page,{key:g.grantId,g,data,busy,command:submit,query}));
}
export const FundingPage=()=>h(Register,{name:'packages',caption:'Funding and packages',page:Funding});
export const NoticePage=()=>h(Register,{name:'notices',caption:'Tender register',page:Notices});
export const MapPage=()=>h(Register,{name:'extents',caption:'Boundary review',page:Maps});
