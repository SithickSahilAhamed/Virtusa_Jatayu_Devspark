using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

public class RecordHold
{
    [MaxLength(36)] public string Id {get;set;}=Guid.NewGuid().ToString();
    public string ProjectId {get;set;}=null!;
    public string? EvidenceId {get;set;}
    public string ActorId {get;set;}=null!;
    public string Reason {get;set;}=null!;
    public DateTimeOffset EffectiveAt {get;set;}=DateTimeOffset.UtcNow;
    public DateTimeOffset? ReleasedAt {get;set;}
    public string? ReleasedBy {get;set;}
    public string? ReleaseReason {get;set;}
    [ConcurrencyCheck] public int Revision {get;set;}=1;
}
public sealed partial class InfraDb
{
    public DbSet<RecordHold> Holds=>Set<RecordHold>();
    void AssuranceModel(ModelBuilder b)
    {
        var h=b.Entity<RecordHold>().ToTable("record_holds");
        h.HasIndex(x=>new{x.ProjectId,x.EvidenceId,x.ReleasedAt});
        h.HasOne<UsersRow>().WithMany().HasForeignKey(x=>x.ActorId).OnDelete(DeleteBehavior.Restrict);
        h.HasOne<UsersRow>().WithMany().HasForeignKey(x=>x.ReleasedBy);
        h.HasOne<ProjectsRow>().WithMany().HasForeignKey(x=>x.ProjectId).OnDelete(DeleteBehavior.Restrict);
        h.HasOne<WorkEvidenceRow>().WithMany().HasForeignKey(x=>x.EvidenceId).OnDelete(DeleteBehavior.Restrict);
        h.HasQueryFilter(x=>!Scoped || VendorKey==null && ProjectKeys.Contains(x.ProjectId));
        b.Entity<AccessGrant>().Property(x=>x.AuditOnly).HasDefaultValue(false);
        var a=b.Entity<AuditEventsRow>().ToTable("audit_events",t=>t.UseSqlOutputClause(false));
        a.HasIndex(x=>new{x.ChainScope,x.SequenceNumber},"UX_chain_sequence").IsUnique().HasFilter("[sequence_number] IS NOT NULL AND [chain_scope] IS NOT NULL");
    }
}