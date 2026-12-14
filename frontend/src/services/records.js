import {backendClient} from './api';

export async function allPages(path,key='content') {
    const rows=[];
    for(let page=0;;page++){
        const {data:{data}}=await backendClient.get(path,{params:{page,size:50},timeout:60000});
        if(Array.isArray(data))return data;
        rows.push(...data[key]);
        if(page+1>=data.totalPages || !data[key].length) return rows;
    }
}

export async function preview(id) {
    const {data}=await backendClient.get('/v1/evidence/'+id+'/preview',{responseType:'blob'});
    return URL.createObjectURL(data);
}