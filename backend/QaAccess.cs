using Microsoft.EntityFrameworkCore;
internal static partial class QaFixture
{
    static async Task SeedAccess(InfraDb db, DateTimeOffset now)
    {
        db.Parties.Add(new(){Id="authority",Name="QA authority"});
        foreach (var side in new[]{"A","B"})
            db.Parties.Add(new(){Id=side,Name="Party "+side,VendorId="s01-vendor"+side});
        var users=await db.Users.ToDictionaryAsync(u=>u.Id);
        AccessGrant Add(string person,string action,string? project="shared",string party="authority",string? alternate=null)
        {
            var u=users["s01-"+person];
            var g=new AccessGrant{Id=$"{person}-{action}-{project}",UserId=u.Id,Role=u.Role,PartyId=party,
                Action=action,ProjectId=project==null?null:"s01-"+project,Scope=project==null?"PLATFORM":"PROJECT",
                IssuerId="s01-admin",ApprovalRef="S01-v1",ValidFrom=now.AddDays(-1),ValidTo=now.AddYears(1),AlternateId=alternate};
            db.Grants.Add(g);
            db.GrantEvents.Add(new(){GrantId=g.Id,ActorId=g.IssuerId,OperationId="seed-"+g.Id,Digest=IdentityService.Hash(g.Id),
                Revision=1,Kind="ISSUED",Reason="Synthetic fixture",Reference="S01-v1"});
            return g;
        }
        Add("admin","ADMIN",null);
        Add("officer","MANAGE");
        Add("finance","FINANCE");
        Add("submitter","SUBMIT");
        Add("submitter","REVIEW");
        Add("alternate","REVIEW");
        var reviewer=Add("reviewer","REVIEW",alternate:"s01-alternate");
        foreach(var side in new[]{"A","B"}){
            Add("vendor"+side,"SUBMIT","shared",side);
            Add("vendor"+side,"SUBMIT",side,side);
        }
        db.Tasks.Add(new(){Id="pending-A",EvidenceId="s01-media-A",GrantId=reviewer.Id,GrantRevision=1});
        db.Tasks.Add(new(){Id="earlier-B",EvidenceId="s01-media-B",GrantId=reviewer.Id,GrantRevision=1,
            SignedBy=reviewer.UserId,SignedAt=now.AddHours(-1),Status="APPROVED"});
        var previous=await db.WorkEvidence.SingleAsync(e=>e.Id=="s01-media-B");
        previous.ReviewedBy=reviewer.UserId;
        previous.ReviewedAt=now.AddHours(-1);
        previous.ReviewStatus="APPROVED";
        await db.SaveChangesAsync();
    }
}
