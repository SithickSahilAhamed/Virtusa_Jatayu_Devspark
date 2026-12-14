using Microsoft.EntityFrameworkCore;

// Compiled with the app to exercise the exact policy/model. Only the guarded QA CLI calls this.
internal static class PolicyChecks
{
    static void Require(bool value)
    {
        if(!value) throw new InvalidOperationException("Policy assertion failed");
    }
    public static async Task Assurance(InfraDb db,AuditService audit)
    {
        var now=DateTimeOffset.UtcNow;
        var actor=await db.Users.SingleAsync(u=>u.Id=="s01-officer");
        var id=Guid.NewGuid().ToString();
        await using(var tx=await db.Database.BeginTransactionAsync()){
            db.Holds.Add(new(){Id=id,ProjectId="s01-shared",Reason="QA rollback",ActorId=actor.Id});
            var e=new AuditEventsRow{EventType="QA_ROLLBACK",Summary="Test",EntityType="HOLD",EntityId=id};
            await audit.Record(actor,e);
            Require(await db.Holds.AnyAsync(h=>h.Id==id) && await db.AuditEvents.AnyAsync(a=>a.EntityId==id));
            var signature=e.EventHash;
            e.EntityId="altered";
            Require(signature!=AuditService.Hash(e));
            await tx.RollbackAsync();
        }
        db.ChangeTracker.Clear();
        Require(!await db.Holds.AnyAsync(h=>h.Id==id) && !await db.AuditEvents.AnyAsync(a=>a.EntityId==id));
        Console.WriteLine("PASS transaction rollback and synthetic content tamper detection");
        var test=await db.Users.SingleOrDefaultAsync(u=>u.Id=="s01-auditor");
        if(test==null){
            test=new(){Id="s01-auditor",FullName="QA auditor",Email="auditor@example.invalid",Role="FIELD_ENGINEER",Status="ACTIVE",CreatedAt=now};
            db.Users.Add(test);
            db.Grants.Add(new(){Id="s02-audit",UserId=test.Id,PartyId="authority",Role=test.Role,Action="REVIEW",AuditOnly=true,
                ProjectId="s01-shared",ValidFrom=now.AddDays(-1),ValidTo=now.AddYears(1),IssuerId=actor.Id,ApprovalRef="QA read only"});
        }
        test.PasswordHash=BCrypt.Net.BCrypt.HashPassword(Environment.GetEnvironmentVariable("S01_auditor")??throw new InvalidOperationException(),12);
        var manager=await db.Users.SingleOrDefaultAsync(u=>u.Id=="s01-contract");
        if(manager==null){
            manager=new(){Id="s01-contract",FullName="QA contract manager",Email="contract@example.invalid",Role="PROJECT_MANAGER",Status="ACTIVE",CreatedAt=now};
            db.Users.Add(manager);
            db.Grants.Add(new(){Id="s02-contract",UserId=manager.Id,PartyId="authority",Role=manager.Role,Action="MANAGE",
                ProjectId="s01-shared",ValidFrom=now.AddDays(-1),ValidTo=now.AddYears(1),IssuerId=actor.Id,ApprovalRef="QA independent review"});
        }
        manager.PasswordHash=BCrypt.Net.BCrypt.HashPassword(Environment.GetEnvironmentVariable("S01_contract")??throw new InvalidOperationException(),12);
        if(!await db.HumanInspectionReviews.AnyAsync(r=>r.Id=="s02-review")){
            db.QualityAssessments.Add(new(){Id="s02-quality",AssessmentCode="QA-S02",AssignmentId="s01-work-A",TemplateId="tmpl-trench-001",
                TemplateVersion="1.0.0",Status="PENDING_REVIEW",CreatedBy=actor.Id,CreatedAt=now,UpdatedAt=now,RevisionNumber=1});
            db.HumanInspectionReviews.Add(new(){Id="s02-review",ReviewCode="QA-S02",AssessmentId="s02-quality",AssignmentId="s01-work-A",
                ReviewStatus="PENDING",Priority="MEDIUM",CreatedAt=now,UpdatedAt=now});
        }
        await db.SaveChangesAsync();
        Console.WriteLine("PASS isolated read-only and inspection fixtures");
        var party=await db.Qualifications.FirstOrDefaultAsync(q=>q.PartyId=="A");
        if(party!=null){
            await using var expiration=await db.Database.BeginTransactionAsync();
            await Reconciliation.Lock(db);
            party.ValidFrom=now.AddDays(-1);party.ValidTo=now.AddSeconds(-1);
            party.Status="VERIFIED";
            await db.SaveChangesAsync();
            try{
                await PartyEligibility.Allocation(db,"s01-shared","s01-vendorA","400001","TRENCHING");
                Require(false);
            }catch(ApiFailure ex)when(ex.Status==422){}
            await PartyEligibility.Expire(db,now);
            await db.SaveChangesAsync();
            await PartyEligibility.Expire(db,now);
            await db.SaveChangesAsync();
            Require(party.Status=="EXPIRED" && await db.Cases.CountAsync(c=>c.AssignmentId=="s01-work-A" && c.ClosedAt==null)==1);
            await expiration.RollbackAsync();
            Console.WriteLine("PASS expiry and repeated continuity reconciliation in a rolled-back SQL transaction");
        }
    }
    public static async Task Run(InfraDb db,string run,bool verify)
    {
        var date=DateTimeOffset.UtcNow;
        var order=new ApprovedOrder("prime","buyer",["ROAD"],["pin"],date,date.AddDays(7),10.10m);
        var proposal=new SpecialistScope("prime","child","buyer","ROAD","pin",date,date.AddDays(7),4.10m);
        Require(PartyEligibility.Refusal(proposal,order,6m)==null);
        Require(PartyEligibility.Refusal(proposal,null,0)!=null);
        Require(PartyEligibility.Refusal(proposal,order,6.01m)!=null);
        foreach(var invalid in new[]{proposal with{Buyer="foreign"},proposal with{Child="prime"},proposal with{Parent="wrong"},
            proposal with{Work="unrelated"},proposal with{Extent="other"},proposal with{End=date.AddDays(8)},proposal with{Amount=1.001m}})
            Require(PartyEligibility.Refusal(invalid,order,0)!=null);
        Console.WriteLine("PASS closed activation, parent, cycle, buyer, work, extent, day overrun, precision and cumulative boundary");
        Require(Guid.TryParseExact(run,"N",out _));
        var prefix=run[..10];
        var now=DateTimeOffset.UtcNow;
        await using var tx=await db.Database.BeginTransactionAsync();
        await Reconciliation.Lock(db);
        var original=await db.Tasks.AsNoTracking().SingleAsync(t=>t.Id=="earlier-B");
        Require(original.SignedBy=="s01-reviewer" && original.GrantRevision==1 && original.Status=="APPROVED");
        var fixture=await db.WorkEvidence.AsNoTracking().SingleAsync(e=>e.Id=="s01-media-A");
        Require(fixture.ChecksumSha256==EvidenceImages.Checksum(fixture.FileContent!));
        var baseGrant=await db.Grants.AsNoTracking().SingleAsync(g=>g.Id=="alternate-REVIEW-shared");
        Require(await ScopePolicy.Live(db,baseGrant.ValidFrom).AnyAsync(g=>g.Id==baseGrant.Id));
        Require(!await ScopePolicy.Live(db,baseGrant.ValidTo).AnyAsync(g=>g.Id==baseGrant.Id));
        if(verify)
        {
            await Reconciliation.Sweep(db);
            await Reconciliation.Sweep(db);
            var tasks=await db.Tasks.Where(t=>t.Id.StartsWith(prefix)).ToDictionaryAsync(t=>t.Id);
            Require(tasks.Count==6);
            var sign=tasks[prefix+"sign"];
            Require(sign.SignedBy=="s01-alternate" && sign.Revision==3);
            Require(tasks[prefix+"disable"].GrantId==baseGrant.Id && tasks[prefix+"disable"].Revision==2);
            Require(tasks[prefix+"hold"].Status=="HOLD" && tasks[prefix+"hold"].Revision==2);
            Require(tasks[prefix+"expiry"].Status=="HOLD" && tasks[prefix+"expiry"].Revision==2);
            Require(tasks[prefix+"role"].Status=="HOLD");
            var race=tasks[prefix+"race"];
            Require(race.Revision==2 && (race.Status=="APPROVED" && race.SignedBy=="s01-"+prefix+"race" ||
                race.Status=="PENDING" && race.GrantId==baseGrant.Id && race.SignedBy==null));
            Require(await db.GrantEvents.CountAsync(e=>e.GrantId==prefix+"expiry" && e.Kind=="EXPIRED")==1);
            Require(await db.GrantEvents.CountAsync(e=>e.GrantId==prefix+"sign" && e.Kind=="REVOKED")==1);
            Console.WriteLine("PASS persisted transitions, double sweep, signatures, digest and race invariant");
        }
        else
        {
            var pass=Environment.GetEnvironmentVariable("S01_reviewer") ?? throw new InvalidOperationException();
            foreach(var label in new[]{"sign","disable","hold","race","expiry","role"})
            {
                string id=prefix+label;
                var actor="s01-"+id;
                db.Users.Add(new(){Id=actor,FullName="Synthetic "+label,Email=id+"@example.invalid",
                    Role="FIELD_ENGINEER",Status="ACTIVE",PasswordHash=BCrypt.Net.BCrypt.HashPassword(pass,12),CreatedAt=now});
                db.Grants.Add(new(){Id=id,UserId=actor,PartyId="authority",Role="FIELD_ENGINEER",Action="REVIEW",
                    ProjectId="s01-shared",ValidFrom=now.AddMinutes(-5),ValidTo=label=="expiry"?now.AddSeconds(-1):now.AddHours(1),
                    AlternateId=label is "sign" or "disable" or "race"?"s01-alternate":null,IssuerId="s01-officer",ApprovalRef=run});
                var media=await db.WorkEvidence.AsNoTracking().SingleAsync(e=>e.Id=="s01-media-A");
                media.Id=id;media.EvidenceCode=id;media.StorageKey=id;
                db.WorkEvidence.Add(media);
                db.Tasks.Add(new(){Id=id,EvidenceId=id,GrantId=id,GrantRevision=1});
            }
            await db.SaveChangesAsync();
            Console.WriteLine("PASS SQL half-open grant interval, fixture and scenario setup");
        }
        await tx.CommitAsync();
    }
}
