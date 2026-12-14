import {element as h,localSignal,reference,observe} from './view';

export const PieChart='pieChart',Pie='pie',Cell='cell',Tooltip='tooltip',BarChart='barChart',Bar='bar',
 XAxis='xAxis',YAxis='yAxis',CartesianGrid='grid',Legend='legend';
const array=x=>[x].flat(Infinity).filter(Boolean);

function useSize(ref){
 const [size,resize]=localSignal([0,0]);
 observe(()=>{
  if(!ref.current)return;
  const ro=new ResizeObserver(([{contentRect:r,target:{offsetHeight:entryHeight}}])=>resize([Math.round(r.width),Math.round(entryHeight)]));
  ro.observe(ref.current);
  return ()=>ro.disconnect();
 },[Boolean(ref.current)]);
 return size;
}
function tipContent(tip,tooltip){
 if(tooltip.content)return tooltip.content({active:true,payload:[{payload:tip.item}]});
 return h('div',{className:'recharts-default-tooltip',style:{
  margin:0,padding:10,backgroundColor:'#fff',border:'1px solid #ccc',whiteSpace:'nowrap',...tooltip.contentStyle
 }},h('p',{style:{margin:0}},tip.title),
 h('ul',{style:{padding:0,margin:0}},tip.rows.map(([key,value,color])=>{
  const [v,k]=tooltip.formatter?.(value,key)||[value,key];
  return h('li',{style:{display:'block',paddingTop:4,paddingBottom:4,color,...tooltip.itemStyle}},k,' : ',v);
 })));
}
function keyList(bars,legend,ref,w){
 return h('div',{ref,className:'recharts-legend-wrapper',style:{
  position:'absolute',width:w+10,height:'auto',left:-20,bottom:0,...legend.wrapperStyle
 }},h('ul',{className:'recharts-default-legend',style:{padding:0,margin:0,textAlign:'center'}},
 bars.map(bar=>h('li',{style:{display:'inline-block',marginRight:10}},
 h('svg',{width:14,height:14,viewBox:'0 0 32 32',style:{display:'inline-block',verticalAlign:'middle',marginRight:4}},
 h('path',{stroke:'none',fill:bar.fill,d:'M0,4h32v24h-32z'})),h('span',{style:{color:bar.fill}},bar.name)))));
}
function axisLabels(data,key,step){
 const ctx=document.createElement('canvas').getContext('2d');
 ctx.font='11px '+getComputedStyle(document.body).fontFamily;
 let last=Infinity;
 return data.map((d,i)=>({i,title:d[key]})).reverse().filter(({i,title})=>{
  const half=ctx.measureText(title).width/2;
  if(i*step+half+5>last)return false;
  last=i*step-half;return true;
 }).reverse();
}
export function ResponsiveContainer({children:chart,width,height}){
 const ref=reference(null),legendRef=reference(null),tipRef=reference(null);
 const [w,b]=useSize(ref),[,legendHeight]=useSize(legendRef),[tw,th]=useSize(tipRef);
 const [tip,show]=localSignal(null);
 const marks=array(chart.props.children),pick=t=>marks.find(m=>m.type===t)?.props;
 const tooltip=pick(Tooltip),parts=[],legend=pick(Legend),bars=marks.filter(m=>m.type===Bar).map(m=>m.props);
 if(chart.type===PieChart&&w&&b){
  const p=pick(Pie),cells=array(p.children),a=p.innerRadius,r=p.outerRadius,total=p.data.reduce((sum,d)=>sum+d[p.dataKey],0);
  const point=(angle,radius)=>[w/2+radius*Math.cos(angle),b/2-radius*Math.sin(angle)];
  let angle=0;
  p.data.forEach((d,i)=>{
   const pad=p.data.length>1?p.paddingAngle*Math.PI/180:0;
   const span=Math.min(Math.PI*2-0.00001,(2*Math.PI-pad*p.data.length)*d[p.dataKey]/total);
   if(!span)return;
   const end=angle+span,large=span>Math.PI?1:0,mid=(angle+end)/2;
   const path='M'+point(angle,r)+' A'+r+','+r+' 0 '+large+',0 '+point(end,r)+' L'+point(end,a)+' A'+a+','+a+' 0 '+large+',1 '+point(angle,a)+'Z';
   const color=cells[i]?.props.fill;
   const [x,y]=point(mid,(a+r)/2);
   parts.push(h('path',{d:path,stroke:'#fff',...cells[i]?.props,className:'recharts-sector '+(p.className||''),tabIndex:-1,role:'img',
    onClick:()=>p.onClick?.(d,i),onMouseEnter:()=>show({x,y,item:d,rows:[[d.name,d[p.dataKey],color]]}),onMouseLeave:()=>show(null)}));
   if(p.label){
    const [lx,ly]=point(mid,r+20);
    const join=coords=>coords.map(v=>Number(v.toFixed(3))).join(',');
    parts.push(h('path',{d:'M'+join(point(mid,r))+'L'+join([lx,ly]),stroke:color,fill:'none'}),
      h('text',{x:lx,y:ly,fill:color,stroke:'none',alignmentBaseline:'middle',className:'recharts-text recharts-pie-label-text',textAnchor:lx>w/2?'start':'end'},h('tspan',{x:lx,dy:'0em'},p.label(d))));
   }
   angle=end+pad;
  });
 }else if(w&&b){
  const data=chart.props.data,top=10,left=40,right=w-10,bottom=b-30-(legend?legendHeight:0),step=(right-left)/data.length;
  const max=pick(YAxis).domain?.[1]||Math.max(0,...data.flatMap(d=>bars.map(bar=>d[bar.dataKey])));
  const unit=10**Math.floor(Math.log10(max/4||1)),inc=max?Math.ceil(max/4/unit*10)/10*unit:1;
  const line=(x1,y1,x2,y2,style)=>h('line',{x1,y1,x2,y2,stroke:'#666',fill:'none',...style});
  const tick=(x,y,axis,text)=>h('text',{x,y,stroke:'none',textAnchor:axis===YAxis?'end':'middle',className:'recharts-text recharts-cartesian-axis-tick-value',...pick(axis).tick},h('tspan',{x,dy:axis===YAxis?'0.355em':'0.71em'},text));
  const grid=pick(CartesianGrid),xTicks=axisLabels(data,pick(XAxis).dataKey,step);
  const xAt=i=>left+step*(i+.5),yAt=i=>bottom-(bottom-top)*i/4;
  parts.push(h('g',{className:'recharts-cartesian-grid'},
    [0,1,2,3,4].map(i=>line(left,yAt(i),right,yAt(i),grid)),
    [...xTicks.map(({i})=>xAt(i)),left,right].map(x=>line(x,top,x,bottom,grid))));
  parts.push(line(left,bottom,right,bottom));
  for(const {i,title} of xTicks)parts.push(line(xAt(i),bottom+6,xAt(i),bottom),tick(xAt(i),bottom+8,XAxis,title));
  parts.push(line(left,top,left,bottom));
  for(let i=0;i<=4;i++)parts.push(line(left-6,yAt(i),left,yAt(i)),tick(left-8,yAt(i),YAxis,+(inc*i).toFixed(3)));
  data.forEach((d,i)=>{
   const x=xAt(i),title=d[pick(XAxis).dataKey],gap=step*.8<4*(bars.length-1)?0:4;
   const bw=Math.floor((step*.8+gap)/bars.length-gap);
   if(tip?.index===i)parts.push(h('rect',{x:x-step/2,y:top,width:step,height:bottom-top,fill:'#ccc'}));
   bars.forEach((bar,j)=>{
    const height=(bottom-top)*d[bar.dataKey]/(4*inc),px=x-step*.4+j*(bw+gap),py=bottom-height;
    if(!height||bw<=0)return;
    const radius=Math.min(4,bw/2,height/2);
    parts.push(h('path',{d:'M'+px+','+bottom+'V'+(py+radius)+'a'+radius+','+radius+' 0 0 1 '+radius+','+(-radius)+'h'+(bw-2*radius)+'a'+radius+','+radius+' 0 0 1 '+radius+','+radius+'V'+bottom+'Z',fill:bar.fill}));
   });
   parts.push(h('rect',{x:x-step/2,y:top,width:step,height:bottom-top,fill:'transparent',key:'hover'+i,
    onMouseMove:e=>show({x,y:e.clientY-ref.current.getBoundingClientRect().top,title,index:i,rows:bars.map(k=>[k.name||k.dataKey,d[k.dataKey],k.fill])}),onMouseLeave:()=>show(null)}));
  });
 }
 const pos=(c,size,limit)=>Math.max(0,c+size+10>limit?c-size-10:c+10);
 return h('div',{ref,className:'recharts-responsive-container',style:{width,height,minWidth:0}},
  h('div',{className:'recharts-wrapper',style:{position:'relative',cursor:'default',width:'100%',height:'100%',maxWidth:w,maxHeight:b}},
  h('svg',{width:w,height:b,viewBox:'0 0 '+w+' '+b,className:'recharts-surface',style:{width:'100%',height:'100%'}},parts),
  legend&&keyList(bars,legend,legendRef,w),
  h('div',{ref:tipRef,className:'recharts-tooltip-wrapper',style:{position:'absolute',pointerEvents:'none',top:0,left:0,visibility:tip?'visible':'hidden',transform:tip?'translate('+pos(tip.x,tw,w)+'px,'+pos(tip.y,th,b)+'px)':''}},tip&&tipContent(tip,tooltip))));
}