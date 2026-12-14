using Microsoft.EntityFrameworkCore;
internal static partial class QaFixture
{
    public static async Task RollbackScenario(InfraDb db,AuditService audit){
        var key=Environment.GetEnvironmentVariable("S03_RUN")??"";
        if(!System.Text.RegularExpressions.Regex.IsMatch(key,"^q[0-9a-f]{8}$")||
            !await db.SystemMetadata.AnyAsync(a=>a.Key=="S01-v1"&&a.Value=="QA"))throw new InvalidOperationException();
        var manager=await db.Users.SingleAsync(u=>u.Id=="s01-"+key+"managera");
        var package=await db.Packages.SingleAsync(a=>a.ProjectId==key+"a"&&a.Code=="P1");
        var j=new BudgetEntry{ProjectId=package.ProjectId,PackageId=package.Id,ActorId=manager.Id,Source=Guid.NewGuid().ToString(),
            Status="HELD",Amount=1,Excess=1,FundingRevision=1,Reason="QA rollback"};
        await using(var tx=await db.Database.BeginTransactionAsync()){
            db.Journal.Add(j);
            await audit.Record(manager,new(){EventType="QA_ROLLBACK",EntityType="BudgetEntry",EntityId=j.Id,ProjectId=j.ProjectId,
                Summary="QA rollback",EventCategory="SYSTEM",SourceModule="ASSURANCE"});
            if(!await db.Journal.AnyAsync(x=>x.Id==j.Id)||!await db.AuditEvents.AnyAsync(x=>x.EntityId==j.Id))
                throw new InvalidOperationException();
            await tx.RollbackAsync();
        }
        db.ChangeTracker.Clear();
        if(await db.Journal.AnyAsync(x=>x.Id==j.Id)||await db.AuditEvents.AnyAsync(x=>x.EntityId==j.Id))
            throw new InvalidOperationException();
        Console.WriteLine("PASS S03-13 journal and audit both observed then rolled back");
    }

    public static async Task CorridorScenario(InfraDb db){
        var key=Environment.GetEnvironmentVariable("S03_RUN")??"";
        if(!System.Text.RegularExpressions.Regex.IsMatch(key,"^q[0-9a-f]{8}$")||
            !await db.SystemMetadata.AnyAsync(a=>a.Key=="S01-v1"&&a.Value=="QA"))throw new InvalidOperationException();
        string U(string name)=>"s01-"+key+name;
        var password=Environment.GetEnvironmentVariable("S03_PASS")??throw new InvalidOperationException();
        var now=DateTimeOffset.UtcNow;var day=DateOnly.FromDateTime(now.UtcDateTime);
        await using var tx=await db.Database.BeginTransactionAsync();
        var projects=new List<ProjectsRow>();var delegations=new List<AccessGrant>();
        var hash=BCrypt.Net.BCrypt.HashPassword(password,12);
        foreach(var suffix in new[]{"a","b"}){
            var project=key+suffix;var authority=project+"org";var manager=U("manager"+suffix);
            projects.Add(new(){Id=project,ProjectCode=project,ProjectName="TEST "+project,ProjectType="UTILITY",ClientName="TEST",
                Region="QA",District="QA",State="QA",PrimaryPincode="400001",StartDate=day.AddDays(-5),TargetEndDate=day.AddDays(500),
                Budget=100000,Status="PLANNED",ProjectManagerId=manager,CreatedBy="s01-admin",CreatedAt=now,UpdatedAt=now});
            foreach(var role in new[]{"manager","sponsor","planner","road","utility","tender","viewer","reserve","vendor"}){
                var name=role+suffix;var user=U(name);
                var task=role switch{"manager"=>"MANAGE","sponsor"=>"FINANCE","vendor"=>"SUBMIT",_=>"REVIEW"};
                var title=task switch{"MANAGE"=>"PROJECT_MANAGER","FINANCE"=>"FINANCE_OFFICER","SUBMIT"=>"VENDOR",_=>"FIELD_ENGINEER"};
                db.Users.Add(new(){Id=user,FullName="TEST "+name,Email=key+name+"@example.invalid",Role=title,Status="ACTIVE",PasswordHash=hash,CreatedAt=now,UpdatedAt=now});
                delegations.Add(new(){Id=key+name,UserId=user,ProjectId=role=="vendor"?key+"a":project,PartyId=role=="vendor"?project+"prime":authority,
                    Role=title,Action=task,Duty=role switch{"vendor" or "viewer"=>null,"reserve"=>"ROAD",_=>role.ToUpperInvariant()},
                    IssuerId="s01-admin",ValidFrom=now.AddHours(-1),ValidTo=now.AddDays(10),ApprovalRef="TEST "+name});
            }
        }
        await db.SaveChangesAsync();db.Projects.AddRange(projects);await db.SaveChangesAsync();
        foreach(var suffix in new[]{"a","b"}){
            var project=key+suffix;var authority=project+"org";var manager=U("manager"+suffix);
            db.Parties.Add(new(){Id=authority,Name="TEST "+authority,Kind="DEPARTMENT",Issuer="QA",LegalReference=authority});
            var v=project+"v";var contractor=U("vendor"+suffix);
            db.Vendors.Add(new(){Id=v,UserId=contractor,VendorCode=project,CompanyName="TEST "+v,ContactPerson="QA",Email=v+"@example.invalid",
                PhoneNumber=(Convert.ToUInt32(key[1..],16)%1000000000).ToString("D9")+(suffix=="a"?"1":"2"),Pincode="400001",Status="ACTIVE",CreatedBy="s01-admin",CreatedAt=now,UpdatedAt=now});
            db.Parties.Add(new(){Id=project+"prime",VendorId=v,Kind="PRIME",Name="TEST "+v,Issuer="QA",LegalReference=v});
            foreach(var link in new[]{key+"a",project}.Distinct()){
                db.ProjectVendors.Add(new(){Id=v+link,VendorId=v,ProjectId=link,AssociationStatus="ACTIVE",AssociatedBy=U("managera"),AssociatedAt=now});
                var q=new Qualification{PartyId=project+"prime",ProjectId=link,OfficerId=U("managera"),VerifierId=U("tendera"),RepresentativeId=contractor,
                    RepresentationProof="QA",Status="VERIFIED",Pins="400001,400002",Categories="TRENCHING",ValidFrom=now.AddDays(-1),ValidTo=now.AddDays(7),Revision=1};
                db.Qualifications.Add(q);db.Memberships.Add(new(){QualificationId=q.Id,UserId=contractor,ProofHash=IdentityService.Hash(q.Id),AcceptedAt=now,ExpiresAt=now.AddDays(1)});
            }
            foreach(var zone in suffix=="a"?new[]{"A1","A2","Next","Street"}:new[]{"B1"}){
                db.WorkZones.Add(new(){Id=key+zone,ZoneCode=key+zone,ZoneName="TEST "+zone,ProjectId=project,Locality="QA",District="QA",State="QA",
                    Pincode=zone=="Next"?"400002":"400001",CenterLatitude=18.93m,CenterLongitude=72.83m,Status="ACTIVE",CreatedBy=manager,CreatedAt=now,UpdatedAt=now,GeofenceRadiusMeters=50});
            }
            foreach(var state in suffix=="a"?new[]{"ACCEPTED","IN_PROGRESS"}:new[]{"IN_PROGRESS"}){
                var work=project+(state=="ACCEPTED"?"planned":"live");
                db.WorkAssignments.Add(new(){Id=work,AssignmentCode=work,ProjectId=project,WorkZoneId=key+suffix.ToUpperInvariant()+"1",VendorId=v,
                    WorkType="TRENCHING",Title="TEST "+state,PlannedStartDate=day,TargetEndDate=day.AddDays(7),Priority="HIGH",Status=state,CreatedBy=manager,
                    ReleaseStatus="PENDING_RELEASE",CreatedAt=now,UpdatedAt=now});
            }
        }
        try{await db.SaveChangesAsync();db.Grants.AddRange(delegations);await db.SaveChangesAsync();await tx.CommitAsync();}
        catch(DbUpdateException e) when(e.InnerException is Microsoft.Data.SqlClient.SqlException sql){
            var name=System.Text.RegularExpressions.Regex.Match(sql.Message,@"(chk|CK|FK|IX|UQ|PK)_[A-Za-z0-9_]+");
            Console.Error.WriteLine($"Fixture persistence failed {sql.Number} {name.Value} {e.Entries.FirstOrDefault()?.Metadata.Name}");
            throw;
        }
        Console.WriteLine("PASS synthetic two-authority fixture "+key);
    }
}
