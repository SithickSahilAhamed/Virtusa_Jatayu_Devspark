import {element,stable,derive,observe} from './view';
let router,snapshot;
export function bindRouter(r,s){router=r;snapshot=s}
function go(to,options={}){
 if(typeof to==='number'){history.go(to);return}
 return router.navigateByUrl(to,{replaceUrl:options.replace,state:options.state});
}
export const routeNavigate=()=>go;
export const routeParams=()=>snapshot.params;
export const routeLocation=()=>derive(()=>({pathname:location.pathname,search:location.search,hash:location.hash,state:history.state}),[location.href,history.state?.navigationId]);
export function routeSearchParams(){
 const query=derive(()=>new URLSearchParams(location.search),[location.search]);
 return [query,stable((q,opts)=>go(location.pathname+'?'+new URLSearchParams(typeof q==='function'?q(query):q),opts),[query])];
}
export function Link({to,replace,state,onClick,...props}){
 return element('a',{...props,href:to,onClick:e=>{
  onClick?.(e);
  if(e.defaultPrevented||e.button!==0||e.ctrlKey||e.metaKey||e.altKey||e.shiftKey||props.target)return;
  e.preventDefault();go(to,{replace,state});
 }});
}
export function NavLink({end,to,children,className,...props}){
 const isActive=location.pathname===to||(!end&&location.pathname.startsWith(to+'/'));
 const bind=v=>typeof v==='function'?v({isActive,isPending:false}):v;
 return Link({...props,to,children:bind(children),className:bind(className),'aria-current':isActive?'page':undefined});
}
export function Navigate({to,replace,state}){observe(()=>{go(to,{replace,state})},[to]);return null}
export function Outlet(){return snapshot.content}