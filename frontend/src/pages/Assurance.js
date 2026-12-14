import {element as h,localSignal,authState,observe} from '../view';
import {backendClient as api} from '../services/api';
import {command} from './Parties';

export function Assurance(){
    const {user,hasPermission}=authState();
    const manage=hasPermission('MANAGE_DELEGATIONS');
    const [data,show]=localSignal({holds:[],history:[]}),[message,tell]=localSignal(''),[busy,wait]=localSignal(false);
    const load=async()=>{
        try{show((await api.get('/v1/assurance')).data.data);}
        catch(e){show({holds:[],history:[]});tell(e.message);}
    };
    observe(()=>{void load();},[user.id]);
    const submit=async(action,body,revision=1)=>{
        wait(true);
        try{
            await api.post('/v1/assurance/'+action,body,{revision});
            await load();tell('Recorded. Disposal still requires an approved policy.');
        }catch(e){tell(e.message);}finally{wait(false);}
    };
    return h('section',{className:'space-y-4 mx-auto max-w-4xl p-3 break-words'},
        h('h1',{className:'text-2xl font-bold'},'Record assurance'),
        h('p',null,data.environment||'Checking environment…'),
        h('p',{role:'status'},message),
        manage&&command('Preserve records',['projectId','evidenceId','reason'],x=>submit('preserve',x),busy,
            {labels:{projectId:'Project ID',evidenceId:'Evidence ID (leave blank for the project)'}}),
        h('h2',{className:'font-semibold'},'Recent holds'),
        ...data.holds.map(r=>h('article',{key:r.id,className:'p-3 bg-white rounded text-slate-900'},
            h('p',null,[r.releasedAt?'Released':'Active',r.projectId,r.evidenceId,r.reason,r.actorId,new Date(r.effectiveAt).toLocaleString(),r.releaseReason].filter(Boolean).join(' · ')),
            !r.releasedAt&&manage&&r.actorId===user.id&&command('Release hold',['reason'],x=>submit('release',{id:r.id,...x},r.revision),busy))),
        h('h2',{className:'font-semibold'},'Recent scoped decisions'),
        ...data.history.map(r=>h('p',{key:r.eventCode},[r.eventCode,r.eventType,r.entityId,r.actorId,r.outcome,r.before!=null?'Version '+r.before+' → '+r.after:'',new Date(r.createdAt).toLocaleString()].filter(Boolean).join(' · '))));
}
