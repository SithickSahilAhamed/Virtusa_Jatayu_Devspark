using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

public class TenderRevision:CapitalRow
{
    public string ProjectId {get;set;}=null!;
    public string IssuerId {get;set;}=null!;
    public string PackageId {get;set;}=null!;
    public int PackageVersion {get;set;}
    [MaxLength(36)] public string Root {get;set;}=null!;
    public string? PreviousId {get;set;}
    public string? RetenderId {get;set;}
    public string Issuer {get;set;}=null!;
    [MaxLength(90)] public string Reference {get;set;}=null!;
    public string Title {get;set;}=null!;
    public string Category {get;set;}=null!;
    public string Eligibility {get;set;}=null!;
    public string Source {get;set;}=null!;
    public string Status {get;set;}=null!;
    public DateTimeOffset Open {get;set;}
    public DateTimeOffset Close {get;set;}
    public DateTimeOffset Verified {get;set;}
    public DateTimeOffset Due {get;set;}
    public bool Outage {get;set;}
    [Precision(19,6)] public decimal Latitude {get;set;}
    [Precision(19,6)] public decimal Longitude {get;set;}
}
public class TenderPin:CapitalRow
{
    public string TenderId {get;set;}=null!;
    [MaxLength(6)] public string Pin {get;set;}=null!;
}
public class NoticeWatch:CapitalRow
{
    [MaxLength(36)] public string Root {get;set;}=null!;
    public string UserId {get;set;}=null!;
    public bool Enabled {get;set;}
}
public class NoticeAlert:CapitalRow
{
    public string WatchId {get;set;}=null!;
    public string TenderId {get;set;}=null!;
}
public class BidReference:CapitalRow
{
    public string TenderId {get;set;}=null!;
    public string ActorId {get;set;}=null!;
    [MaxLength(90)] public string Reference {get;set;}=null!;
}
public class AwardRecord:CapitalRow
{
    public string TenderId {get;set;}=null!;
    public string PackageId {get;set;}=null!;
    public string VendorId {get;set;}=null!;
    public string IssuerId {get;set;}=null!;
    [MaxLength(90)] public string Reference {get;set;}=null!;
    public string Scope {get;set;}=null!;
    [Precision(19,4)] public decimal Amount {get;set;}
    public string Currency {get;set;}=null!;
    public DateTimeOffset Decision {get;set;}
    public string Evidence {get;set;}=null!;
    public string SignerId {get;set;}=null!;
    public string GrantId {get;set;}=null!;
    public int GrantVersion {get;set;}
    public string? OfficerId {get;set;}
    public string? ApprovalId {get;set;}
    public int ApprovalVersion {get;set;}
    public string Status {get;set;}=null!;
}
public class ExtentRevision:CapitalRow
{
    public string ProjectId {get;set;}=null!;
    public string ZoneId {get;set;}=null!;
    public string CorridorId {get;set;}=null!;
    public string AuthorityId {get;set;}=null!;
    public string PlannerId {get;set;}=null!;
    public string? PreviousId {get;set;}
    public int Edition {get;set;}
    public string Status {get;set;}=null!;
    public string Mode {get;set;}=null!;
    public string Side {get;set;}=null!;
    public string Pins {get;set;}=null!;
    [Precision(19,6)] public decimal Start {get;set;}
    [Precision(19,6)] public decimal End {get;set;}
    [Precision(19,6)] public decimal Buffer {get;set;}
    public string Endpoints {get;set;}=null!;
    public string Access {get;set;}=null!;
    public string Geometry {get;set;}=null!;
    [JsonIgnore] public Polygon Shape {get;set;}=null!;
}
public class ExtentSegment:CapitalRow
{
    public string ExtentId {get;set;}=null!;
    [MaxLength(64)] public string Name {get;set;}=null!;
    [Precision(19,6)] public decimal Start {get;set;}
    [Precision(19,6)] public decimal End {get;set;}
    public string Geometry {get;set;}=null!;
    [JsonIgnore] public Polygon Shape {get;set;}=null!;
}
public class ConflictFeature:CapitalRow
{
    public string ExtentId {get;set;}=null!;
    public string Kind {get;set;}=null!;
    [MaxLength(64)] public string Name {get;set;}=null!;
    [Precision(19,6)] public decimal Latitude {get;set;}
    [Precision(19,6)] public decimal Longitude {get;set;}
    [Precision(19,6)] public decimal Radius {get;set;}
    [JsonIgnore] public Point Shape {get;set;}=null!;
}
public class MapSignature:CapitalRow
{
    public string ExtentId {get;set;}=null!;
    public string ActorId {get;set;}=null!;
    public string GrantId {get;set;}=null!;
    public int GrantVersion {get;set;}
    [MaxLength(20)] public string Duty {get;set;}=null!;
    public string Decision {get;set;}=null!;
}
public class ExtentImpact:CapitalRow
{
    public string PreviousId {get;set;}=null!;
    public string ExtentId {get;set;}=null!;
    public string AssignmentId {get;set;}=null!;
    public string Action {get;set;}=null!;
    public string AuthorityId {get;set;}=null!;
}
public sealed partial class InfraDb
{
    public DbSet<TenderRevision> Notices=>Set<TenderRevision>();
    public DbSet<TenderPin> TenderPins=>Set<TenderPin>();
    public DbSet<NoticeWatch> Watches=>Set<NoticeWatch>();
    public DbSet<NoticeAlert> NoticeAlerts=>Set<NoticeAlert>();
    public DbSet<BidReference> Bids=>Set<BidReference>();
    public DbSet<AwardRecord> Awards=>Set<AwardRecord>();
    public DbSet<ExtentRevision> Extents=>Set<ExtentRevision>();
    public DbSet<ExtentSegment> Segments=>Set<ExtentSegment>();
    public DbSet<ConflictFeature> Features=>Set<ConflictFeature>();
    public DbSet<MapSignature> Signatures=>Set<MapSignature>();
    public DbSet<ExtentImpact> Impacts=>Set<ExtentImpact>();
    void RegisterModel(ModelBuilder b){
        b.Entity<TenderRevision>().ToTable("tender_revisions",t=>t.HasCheckConstraint("CK_tender_revisions","[Close]>[Open] AND Due>Verified")).HasIndex(x=>new{x.IssuerId,x.Reference,x.Revision}).IsUnique();
        Link<TenderRevision,ProjectsRow>(b,"ProjectId");
        Link<TenderRevision,Party>(b,"IssuerId");
        Link<TenderRevision,ProjectPackage>(b,"PackageId");
        Link<TenderRevision,TenderRevision>(b,"PreviousId");
        Link<TenderRevision,TenderRevision>(b,"RetenderId");
        b.Entity<TenderPin>().ToTable("tender_pins",t=>t.HasCheckConstraint("CK_tender_pins","Pin LIKE '[1-9][0-9][0-9][0-9][0-9][0-9]'")).HasIndex(x=>new{x.TenderId,x.Pin}).IsUnique();
        Link<TenderPin,TenderRevision>(b,"TenderId");
        b.Entity<NoticeWatch>().ToTable("notice_watch").HasIndex(x=>new{x.Root,x.UserId}).IsUnique();
        Link<NoticeWatch,UsersRow>(b,"UserId");
        b.Entity<NoticeAlert>().ToTable("notice_alerts").HasIndex(x=>new{x.WatchId,x.TenderId}).IsUnique();
        Link<NoticeAlert,NoticeWatch>(b,"WatchId");
        Link<NoticeAlert,TenderRevision>(b,"TenderId");
        b.Entity<BidReference>().ToTable("bid_references").HasIndex(x=>new{x.TenderId,x.ActorId,x.Reference}).IsUnique();
        Link<BidReference,TenderRevision>(b,"TenderId");
        Link<BidReference,UsersRow>(b,"ActorId");
        b.Entity<AwardRecord>().ToTable("award_records",t=>t.HasCheckConstraint("CK_award_records","Amount>0")).HasIndex(x=>new{x.TenderId}).IsUnique();
        Link<AwardRecord,TenderRevision>(b,"TenderId");
        Link<AwardRecord,ProjectPackage>(b,"PackageId");
        Link<AwardRecord,VendorsRow>(b,"VendorId");
        Link<AwardRecord,Party>(b,"IssuerId");
        Link<AwardRecord,UsersRow>(b,"SignerId");
        Link<AwardRecord,AccessGrant>(b,"GrantId");
        Link<AwardRecord,UsersRow>(b,"OfficerId");
        Link<AwardRecord,AccessGrant>(b,"ApprovalId");
        b.Entity<ExtentRevision>().ToTable("extent_revisions",t=>t.HasCheckConstraint("CK_extent_revisions","[Start]>=0 AND [End]>[Start] AND Buffer>=0 AND Shape.STSrid=4326 AND Shape.STIsValid()=1 AND Shape.STIsEmpty()=0")).HasIndex(x=>new{x.ZoneId,x.Edition}).IsUnique();
        Link<ExtentRevision,ProjectsRow>(b,"ProjectId");
        Link<ExtentRevision,WorkZonesRow>(b,"ZoneId");
        Link<ExtentRevision,Corridor>(b,"CorridorId");
        Link<ExtentRevision,Party>(b,"AuthorityId");
        Link<ExtentRevision,UsersRow>(b,"PlannerId");
        Link<ExtentRevision,ExtentRevision>(b,"PreviousId");
        b.Entity<ExtentRevision>().Property(x=>x.Shape).HasColumnType("geography");
        b.Entity<ExtentSegment>().ToTable("extent_segments",t=>t.HasCheckConstraint("CK_extent_segments","[Start]>=0 AND [End]>[Start]")).HasIndex(x=>new{x.ExtentId,x.Name}).IsUnique();
        Link<ExtentSegment,ExtentRevision>(b,"ExtentId");
        b.Entity<ExtentSegment>().Property(x=>x.Shape).HasColumnType("geography");
        b.Entity<ConflictFeature>().ToTable("conflict_features",t=>t.HasCheckConstraint("CK_conflict_features","Radius>=0")).HasIndex(x=>new{x.ExtentId,x.Name}).IsUnique();
        Link<ConflictFeature,ExtentRevision>(b,"ExtentId");
        b.Entity<ConflictFeature>().Property(x=>x.Shape).HasColumnType("geography");
        b.Entity<MapSignature>().ToTable("map_signatures").HasIndex(x=>new{x.ExtentId,x.Duty}).IsUnique();
        Link<MapSignature,ExtentRevision>(b,"ExtentId");
        Link<MapSignature,UsersRow>(b,"ActorId");
        Link<MapSignature,AccessGrant>(b,"GrantId");
        b.Entity<ExtentImpact>().ToTable("extent_impacts").HasIndex(x=>new{x.ExtentId,x.AssignmentId}).IsUnique();
        Link<ExtentImpact,ExtentRevision>(b,"PreviousId");
        Link<ExtentImpact,ExtentRevision>(b,"ExtentId");
        Link<ExtentImpact,WorkAssignmentsRow>(b,"AssignmentId");
        Link<ExtentImpact,Party>(b,"AuthorityId");
        b.Entity<TenderRevision>().HasIndex(x=>new{x.Root,x.Revision}).IsUnique();
        b.Entity<ExtentRevision>().HasIndex(x=>x.ZoneId).HasFilter("[Status]='APPROVED'").IsUnique();
        b.Entity<ExtentRevision>().Property(x=>x.Status).HasMaxLength(20);
    }
}
