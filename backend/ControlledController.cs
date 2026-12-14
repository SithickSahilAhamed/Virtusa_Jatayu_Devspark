using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController,Authorize]
public abstract class ControlledController(InfraDb context,AuditService writer):ControllerBase
{
    protected readonly InfraDb Db=context;
    protected AccessGrant G=>DecisionGuard.Grant(HttpContext);
    protected string Project=>G.ProjectId!;
    protected string Actor=>Db.Actor!;
    protected static readonly JsonSerializerOptions JsonWeb=new(JsonSerializerDefaults.Web){DefaultIgnoreCondition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull};
    protected static ApiFailure Error(string field,string message,int code=422)=>new(message,code,new Dictionary<string,string>{{field,message}});
    protected static string Text(string? s,string field,int max=300)=>!string.IsNullOrWhiteSpace(s)&&s.Trim().Length<=max?s.Trim():throw Error(field,"Check "+field+" and try again.");
    protected static string Pin(string? s)=>Regex.IsMatch(s?.Trim()??"","^[1-9][0-9]{5}$")?s!.Trim():throw Error("pin","Enter six digits starting with 1–9.");
    protected static decimal Money(decimal a)=>a>0 && a<1000000000000000m && decimal.Round(a,4)==a?a:throw Error("amount","Enter a positive amount with up to four decimal places.");
    protected void Version(int value){
        if(DecisionGuard.Revision(HttpContext)!=Math.Max(1,value)) throw Error("revision","Record changed. Reload before retrying.",409);
    }
    protected void Duty(params string[] allowed){
        if(G.AuditOnly||G.Duty==null||!allowed.Contains(G.Duty)||G.PartyId!=Db.PartyKey)
            throw Error("grant","Select the authorised project delegation.",403);
    }
    protected IQueryable<AccessGrant> Mine()=>ScopePolicy.Live(Db,DateTimeOffset.UtcNow)
        .Where(g=>g.UserId==Actor && !g.AuditOnly && g.PartyId==Db.PartyKey && g.ProjectId!=null && Db.ProjectKeys.Contains(g.ProjectId));
    protected async Task ReadAccess(string project,params string[] duties){
        if(!await Mine().AnyAsync(g=>g.ProjectId==project && duties.Contains(g.Duty!)))
            throw Error("projectId","Project unavailable.",404);
    }
    protected async Task<Programme> Active(){
        var p=await Db.Programmes.SingleOrDefaultAsync(p=>p.ProjectId==Project && p.Status=="ACTIVE");
        if(p==null) throw Error("projectId","Activate an approved programme first.");
        return p;
    }
    protected async Task<Envelope> Finish(CapitalRow row,int before,string reason,object result,object? snapshot=null){
        var kind=GetType().Name.Replace("Controller","")+"."+ControllerContext.ActionDescriptor.ActionName;
        var op=Request.Headers["X-Operation-Id"].ToString();
        var log=new CommandReceipt{ActorId=Actor,GrantId=G.Id,GrantVersion=G.Revision,ProjectId=Project,Target=row.Id,
            Kind=kind,Prior=before,Revision=row.Revision,Reason=Text(reason,"reason",500),Operation=op,
            Result=JsonSerializer.Serialize(result,JsonWeb),Snapshot=JsonSerializer.Serialize(snapshot??row,JsonWeb)};
        Db.Receipts.Add(log);
        DecisionGuard.Record(HttpContext,G,kind,log.Reason);
        await writer.Record((await Db.Users.FindAsync(Actor))!,new(){EventType=kind,EntityType=row.GetType().Name,EntityId=row.Id,
            ProjectId=Project,VendorId=Db.VendorKey,Summary=kind,EventCategory="SYSTEM",Reason=log.Reason,
            BeforeState=before.ToString(),AfterState=row.Revision.ToString(),SourceModule="ASSURANCE"});
        return Envelope.Ok(result);
    }
}
