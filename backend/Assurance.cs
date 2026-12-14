using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public static class CommandDigest
{
    // Proofs bind the original bytes. For retries, also bind an order-independent JSON representation.
    public static string Of(string content)
    {
        if(content.Length==0) return IdentityService.Hash("");
        using var doc=JsonDocument.Parse(content);
        string Canonical(JsonElement node)
        {
            if(node.ValueKind==JsonValueKind.Object){
                var pairs=node.EnumerateObject().OrderBy(p=>p.Name,StringComparer.Ordinal).ToArray();
                if(pairs.DistinctBy(p=>p.Name,StringComparer.OrdinalIgnoreCase).Count()!=pairs.Length)
                    throw new ApiFailure("Duplicate command field");
                return "{"+string.Join(",",pairs.Select(p=>JsonSerializer.Serialize(p.Name)+":"+Canonical(p.Value)))+"}";
            }
            if(node.ValueKind==JsonValueKind.Array)return "["+string.Join(",",node.EnumerateArray().Select(Canonical))+"]";
            if(node.ValueKind==JsonValueKind.String)return JsonSerializer.Serialize(node.GetString());
            return node.GetRawText();
        }
        return IdentityService.Hash(Canonical(doc.RootElement));
    }
}

[ApiController,Authorize(Policy="VIEW_AUDIT_TRAIL"),Route("api/v1/assurance")]
public class AssuranceController(InfraDb db,IHostEnvironment env):ControllerBase
{
    [HttpGet]
    public async Task<Envelope> Overview()=>Envelope.Ok(new{
        environment=env.IsEnvironment("QA")?"Isolated QA":env.IsProduction()?"Production":"Non-production",
        holds=await db.Holds.OrderByDescending(h=>h.EffectiveAt).Take(100).ToListAsync(),
        history=await db.AuditEvents.OrderByDescending(e=>e.SequenceNumber).Take(100)
            .Select(e=>new{e.EventCode,e.ProjectId,e.EntityId,e.EventType,e.EntityType,e.ActorId,e.CreatedAt,e.Outcome,
                before=e.SourceModule=="ASSURANCE"?e.BeforeState:null,after=e.SourceModule=="ASSURANCE"?e.AfterState:null}).ToListAsync()
    });
    public record Preserve(string ProjectId,string Reason,string? EvidenceId=null);
    static string Reason(string value)=>!string.IsNullOrWhiteSpace(value)&&value.Length<=320?value.Trim():
        throw new ApiFailure("Document the reason",422,new{reason="Use 1 to 320 characters."});
    [HttpPost("preserve"),Authorize(Policy="ManageDelegations")]
    public async Task<Envelope> PreserveRecord(Preserve x)
    {
        if(!db.ProjectKeys.Contains(x.ProjectId)) throw new ApiFailure("Check the project scope",403);
        if(DecisionGuard.Revision(HttpContext)!=1) throw new ApiFailure("Invalid initial version",409);
        if(x.EvidenceId!=null && !await db.WorkEvidence.AnyAsync(e=>e.Id==x.EvidenceId && e.ProjectId==x.ProjectId && !e.IsDeleted))
            throw new ApiFailure("Check the evidence scope",404);
        var h=new RecordHold{ProjectId=x.ProjectId,EvidenceId=x.EvidenceId,ActorId=db.Actor!,Reason=Reason(x.Reason)};
        db.Holds.Add(h);
        return Envelope.Ok(h);
    }
    public record Release(string Id,string Reason);
    [HttpPost("release"),Authorize(Policy="ManageDelegations")]
    public async Task<Envelope> ReleaseRecord(Release x)
    {
        var h=await db.Holds.SingleOrDefaultAsync(h=>h.Id==x.Id)??throw new ApiFailure("Hold unavailable",404);
        if(h.ActorId!=db.Actor) throw new ApiFailure("Only the issuing records officer can release this hold",403);
        if(h.ReleasedAt!=null || h.Revision!=DecisionGuard.Revision(HttpContext)) throw new ApiFailure("Refresh this hold",409);
        h.ReleaseReason=Reason(x.Reason);h.ReleasedBy=db.Actor;h.ReleasedAt=DateTimeOffset.UtcNow;h.Revision++;
        return Envelope.Ok(h);
    }
}
