import {element,localSignal,observe} from '../view';
import {backendClient} from '../services/api';

async function fetchImage(id,kind){
    const response=await backendClient.get('/v1/evidence/'+encodeURIComponent(id)+'/'+kind,{responseType:'blob',timeout:30000});
    return URL.createObjectURL(response.data);
}
export function EvidenceImage({id,original,alt,...props}) {
    const [image,setImage]=localSignal(null);
    observe(()=>{
        let mounted=true,url;
        fetchImage(id,original?'file':'preview').then(src=>{
            url=src;
            if(mounted)setImage({id,src});else URL.revokeObjectURL(src);
        }).catch(()=>{if(mounted)setImage({id,error:true})});
        return ()=>{mounted=false;if(url)URL.revokeObjectURL(url)};
    },[id,original]);
    return element('img',{...props,alt:image?.error?'Image unavailable':alt,src:image?.id===id?image.src:undefined});
}
export async function downloadEvidence(item) {
    try{
        const url=await fetchImage(item.id,'file');
        const link=document.createElement('a');
        link.href=url;
        link.download=item.originalFileName;
        link.click();
        setTimeout(()=>URL.revokeObjectURL(url),30000);
    }catch(err){window.alert(err.message)}
}