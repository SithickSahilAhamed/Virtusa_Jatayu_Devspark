const validPin=p=>/^[1-9][0-9]{5}$/.test(p);
function ring(shape){
    const points=shape?.coordinates?.[0];
    if(shape?.type!=='Polygon'||shape.coordinates?.length!==1||!Array.isArray(points)||points.length<4||
        points.some(pair=>!Array.isArray(pair)||pair.length!==2||!pair.every(Number.isFinite)||Math.abs(pair[0])>180||Math.abs(pair[1])>90)||
        points[0][0]!==points.at(-1)[0]||points[0][1]!==points.at(-1)[1])
        throw Error('Geometry requires one closed polygon ring with longitude, latitude pairs.');
    const area=points.slice(1).reduce((sum,[x,y],i)=>sum+points[i][0]*y-points[i][1]*x,0);
    if(area<=0)throw Error('Use a nonempty counterclockwise polygon.');
}
export function validateRegister(body){
    if(body.pins?.some(p=>!validPin(p))||body.pin&&!validPin(body.pin))throw Error('Each PIN must contain six digits and start with 1–9.');
    if(body.end!=null&&body.start!=null&&(body.end<body.start||body.geometry&&body.end===body.start))throw Error('Check start and end limits.');
    if(body.close&&body.close<=body.open)throw Error('Closing must follow opening.');
    if(body.currency&&body.currency!=='INR')throw Error('This register requires INR.');
    if(body.due&&Date.parse(body.due)<=Date.now())throw Error('Use a future verification time.');
    if(body.open){
        let url;
        try{url=new URL(body.source)}catch{throw Error('Enter a valid public source URL.')}
        if(url.protocol!=='https:'||url.search||url.hash||url.username||url.password)throw Error('Use a public HTTPS source without parameters or credentials.');
        if(Math.abs(body.latitude)>90||Math.abs(body.longitude)>180)throw Error('Check the public location coordinates.');
    }
    const {west,south,east,north}=body;
    if([west,south,east,north].some(v=>v!=null)&&!(west>=-180&&east<=180&&west<east&&south>=-90&&north<=90&&south<north))
        throw Error('Provide all four ordered map limits.');
    if(body.stages){
        const seen=new Set();
        for(const s of body.stages){
            const activity=s?.activity?.trim().toUpperCase();
            if(!activity||seen.has(activity)||!s.measure?.trim()||!s.due||s.due<body.start||s.due>body.end||
                !Number.isFinite(s.amount)||s.amount<=0)throw Error('Use unique milestone activities, valid measures, dates and positive amounts.');
            seen.add(activity);
        }
        if(!seen.size||body.stages.reduce((sum,s)=>sum+Math.round(s.amount*10000),0)!==Math.round(body.amount*10000))
            throw Error('Milestone amounts must total the package value.');
    }
    if(body.geometry){
        ring(body.geometry);
        for(const s of body.segments){
            if(!s?.name||!(s.start>=body.start&&s.start<s.end&&s.end<=body.end))throw Error('Keep named segments inside the parent limits.');
            ring(s.geometry);
        }
        for(const f of body.features)if(!f?.name||!['EXCLUSION','JUNCTION','STAGING','ACCESS'].includes(f.kind)||
            !(Math.abs(f.longitude)<=180&&Math.abs(f.latitude)<=90&&f.radius>=0))throw Error('Check feature name, kind, radius and coordinates.');
    }
}
