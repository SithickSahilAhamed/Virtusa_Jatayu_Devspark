using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

public partial class Party
{
    [MaxLength(64)] public string? Issuer {get;set;}
    [MaxLength(80)] public string? LegalReference {get;set;}
    [MaxLength(20)] public string? Kind {get;set;}
    public string? ParentId {get;set;}
}
public class Qualification
{
    [MaxLength(36)] public string Id {get;set;}=Guid.NewGuid().ToString();
    public string PartyId {get;set;}=null!;
    public string ProjectId {get;set;}=null!;
    public string OfficerId {get;set;}=null!;
    public string? RepresentativeId {get;set;}
    public string? VerifierId {get;set;}
    public string? RepresentationProof {get;set;}
    public string Contact {get;set;}="";
    public string Categories {get;set;}="";
    public string Pins {get;set;}="";
    public string Evidence {get;set;}="";
    public DateTimeOffset ValidFrom {get;set;}
    public DateTimeOffset ValidTo {get;set;}
    [MaxLength(24)] public string Status {get;set;}="AWAITING_PROOF";
    [ConcurrencyCheck] public int Revision {get;set;}
}
public class Membership
{
    [MaxLength(36)] public string Id {get;set;}=Guid.NewGuid().ToString();
    public string QualificationId {get;set;}=null!;
    public string UserId {get;set;}=null!;
    [MaxLength(64)] public string ProofHash {get;set;}=null!;
    public DateTimeOffset ExpiresAt {get;set;}
    public DateTimeOffset? AcceptedAt {get;set;}
    [ConcurrencyCheck] public bool Invalidated {get;set;}
}
public class Continuity
{
    [MaxLength(36)] public string Id {get;set;}=Guid.NewGuid().ToString();
    public string QualificationId {get;set;}=null!;
    public string AssignmentId {get;set;}=null!;
    public string OwnerId {get;set;}=null!;
    public string NextAction {get;set;}="Review remaining obligations and document a responsible successor or safe resumption.";
    public string? Resolution {get;set;}
    public DateTimeOffset? ClosedAt {get;set;}
}
public class PartyDecision
{
    public long Id {get;set;}
    public string QualificationId {get;set;}=null!;
    public string ActorId {get;set;}=null!;
    public string Action {get;set;}=null!;
    public string Reason {get;set;}=null!;
    public string? Proposal {get;set;}
    public DateTimeOffset At {get;set;}=DateTimeOffset.UtcNow;
    public int Revision {get;set;}
}
public sealed partial class InfraDb
{
    public DbSet<Qualification> Qualifications=>Set<Qualification>();
    public DbSet<Membership> Memberships=>Set<Membership>();
    public DbSet<Continuity> Cases=>Set<Continuity>();
    public DbSet<PartyDecision> Decisions=>Set<PartyDecision>();
    void PartyModel(ModelBuilder b)
    {
        var p=b.Entity<Party>();
        p.HasIndex(x=>new{x.Issuer,x.LegalReference}).IsUnique();
        p.HasOne<Party>().WithMany().HasForeignKey(x=>x.ParentId).OnDelete(DeleteBehavior.Restrict);
        var q=b.Entity<Qualification>().ToTable("party_qualifications",t=>t.HasCheckConstraint("CK_party_validity","ValidFrom < ValidTo AND Revision > 0"));
        q.HasIndex(x=>new{x.PartyId,x.ProjectId}).IsUnique();
        q.HasIndex(x=>new{x.Status,x.ValidTo});
        q.HasOne<Party>().WithMany().HasForeignKey(x=>x.PartyId).OnDelete(DeleteBehavior.Restrict);
        q.HasOne<ProjectsRow>().WithMany().HasForeignKey(x=>x.ProjectId).OnDelete(DeleteBehavior.Restrict);
        q.HasOne<UsersRow>().WithMany().HasForeignKey(x=>x.OfficerId).OnDelete(DeleteBehavior.Restrict);
        q.HasOne<UsersRow>().WithMany().HasForeignKey(x=>x.RepresentativeId);
        q.HasOne<UsersRow>().WithMany().HasForeignKey(x=>x.VerifierId);
        var m=b.Entity<Membership>().ToTable("party_memberships");
        m.HasIndex(x=>x.ProofHash).IsUnique();
        m.HasOne<Qualification>().WithMany().HasForeignKey(x=>x.QualificationId).OnDelete(DeleteBehavior.Restrict);
        m.HasOne<UsersRow>().WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
        var c=b.Entity<Continuity>().ToTable("continuity_cases");
        c.HasIndex(x=>x.AssignmentId).IsUnique().HasFilter("[ClosedAt] IS NULL");
        c.HasOne<Qualification>().WithMany().HasForeignKey(x=>x.QualificationId).OnDelete(DeleteBehavior.Restrict);
        c.HasOne<WorkAssignmentsRow>().WithMany().HasForeignKey(x=>x.AssignmentId).OnDelete(DeleteBehavior.Restrict);
        c.HasOne<UsersRow>().WithMany().HasForeignKey(x=>x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        var d=b.Entity<PartyDecision>().ToTable("party_decisions",t=>t.UseSqlOutputClause(false));
        d.HasIndex(x=>new{x.QualificationId,x.Revision}).IsUnique();
        d.HasOne<Qualification>().WithMany().HasForeignKey(x=>x.QualificationId).OnDelete(DeleteBehavior.Restrict);
        d.HasOne<UsersRow>().WithMany().HasForeignKey(x=>x.ActorId).OnDelete(DeleteBehavior.Restrict);
    }
}
