using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace InfraPulse.Migrations
{
    /// <inheritdoc />
    public partial class CapitalNoticeExtents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Duty",
                table: "access_grants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "controlled_history",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProjectId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ActorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    GrantId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    GrantVersion = table.Column<int>(type: "int", nullable: false),
                    Operation = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Target = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prior = table.Column<int>(type: "int", nullable: false),
                    Result = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Snapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_controlled_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_controlled_history_access_grants_GrantId",
                        column: x => x.GrantId,
                        principalTable: "access_grants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_controlled_history_projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_controlled_history_users_ActorId",
                        column: x => x.ActorId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "corridors",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(90)", maxLength: 90, nullable: false),
                    AuthorityId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PartnerId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    Start = table.Column<DateOnly>(type: "date", nullable: false),
                    End = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_corridors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_corridors_access_parties_AuthorityId",
                        column: x => x.AuthorityId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_corridors_access_parties_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "notice_watch",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Root = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Enabled = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notice_watch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_notice_watch_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "obligation_transfers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    AssignmentId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ReceiverId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SourceVersion = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SignerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    EffectiveAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_obligation_transfers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_obligation_transfers_access_parties_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_obligation_transfers_users_SignerId",
                        column: x => x.SignerId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_obligation_transfers_work_assignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "work_assignments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "extent_revisions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProjectId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ZoneId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    CorridorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    AuthorityId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PlannerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PreviousId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    Edition = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Side = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pins = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Start = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    End = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    Buffer = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    Endpoints = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Access = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Geometry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Shape = table.Column<Polygon>(type: "geography", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_extent_revisions", x => x.Id);
                    table.CheckConstraint("CK_extent_revisions", "[Start]>=0 AND [End]>[Start] AND Buffer>=0 AND Shape.STSrid=4326 AND Shape.STIsValid()=1 AND Shape.STIsEmpty()=0");
                    table.ForeignKey(
                        name: "FK_extent_revisions_access_parties_AuthorityId",
                        column: x => x.AuthorityId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extent_revisions_corridors_CorridorId",
                        column: x => x.CorridorId,
                        principalTable: "corridors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extent_revisions_extent_revisions_PreviousId",
                        column: x => x.PreviousId,
                        principalTable: "extent_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extent_revisions_projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extent_revisions_users_PlannerId",
                        column: x => x.PlannerId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extent_revisions_work_zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "work_zones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "funding_programmes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProjectId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    AuthorityId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ManagerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    SponsorId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    CorridorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Objective = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sanction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Proposed = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Approved = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Cancellation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Start = table.Column<DateOnly>(type: "date", nullable: false),
                    End = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_funding_programmes", x => x.Id);
                    table.CheckConstraint("CK_capital", "Approved>=0 AND Proposed>=0");
                    table.ForeignKey(
                        name: "FK_funding_programmes_access_parties_AuthorityId",
                        column: x => x.AuthorityId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_funding_programmes_corridors_CorridorId",
                        column: x => x.CorridorId,
                        principalTable: "corridors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_funding_programmes_projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_funding_programmes_users_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_funding_programmes_users_SponsorId",
                        column: x => x.SponsorId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "project_packages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProjectId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    CorridorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    OwnerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Measure = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Start = table.Column<DateOnly>(type: "date", nullable: false),
                    End = table.Column<DateOnly>(type: "date", nullable: false),
                    Limit = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_packages", x => x.Id);
                    table.CheckConstraint("CK_package_dates", "[Start]<=[End] AND [Limit]>0");
                    table.ForeignKey(
                        name: "FK_project_packages_corridors_CorridorId",
                        column: x => x.CorridorId,
                        principalTable: "corridors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_project_packages_projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_project_packages_users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "conflict_features",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ExtentId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    Radius = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    Shape = table.Column<Point>(type: "geography", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conflict_features", x => x.Id);
                    table.CheckConstraint("CK_conflict_features", "Radius>=0");
                    table.ForeignKey(
                        name: "FK_conflict_features_extent_revisions_ExtentId",
                        column: x => x.ExtentId,
                        principalTable: "extent_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "extent_impacts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PreviousId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ExtentId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    AssignmentId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AuthorityId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_extent_impacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_extent_impacts_access_parties_AuthorityId",
                        column: x => x.AuthorityId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extent_impacts_extent_revisions_ExtentId",
                        column: x => x.ExtentId,
                        principalTable: "extent_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extent_impacts_extent_revisions_PreviousId",
                        column: x => x.PreviousId,
                        principalTable: "extent_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extent_impacts_work_assignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "work_assignments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "extent_segments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ExtentId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Start = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    End = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    Geometry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Shape = table.Column<Polygon>(type: "geography", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_extent_segments", x => x.Id);
                    table.CheckConstraint("CK_extent_segments", "[Start]>=0 AND [End]>[Start]");
                    table.ForeignKey(
                        name: "FK_extent_segments_extent_revisions_ExtentId",
                        column: x => x.ExtentId,
                        principalTable: "extent_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "map_signatures",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ExtentId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ActorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    GrantId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    GrantVersion = table.Column<int>(type: "int", nullable: false),
                    Duty = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Decision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_map_signatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_map_signatures_access_grants_GrantId",
                        column: x => x.GrantId,
                        principalTable: "access_grants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_map_signatures_extent_revisions_ExtentId",
                        column: x => x.ExtentId,
                        principalTable: "extent_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_map_signatures_users_ActorId",
                        column: x => x.ActorId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "budget_entries",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProjectId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PackageId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(96)", maxLength: 96, nullable: false),
                    ActorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    AdjustmentOf = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Excess = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    FundingRevision = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_budget_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_budget_entries_budget_entries_AdjustmentOf",
                        column: x => x.AdjustmentOf,
                        principalTable: "budget_entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_budget_entries_project_packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "project_packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_budget_entries_projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_budget_entries_users_ActorId",
                        column: x => x.ActorId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "measured_stages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PackageId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Edition = table.Column<int>(type: "int", nullable: false),
                    Activity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Measure = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Due = table.Column<DateOnly>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_measured_stages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_measured_stages_project_packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "project_packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "package_dependencies",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PackageId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Edition = table.Column<int>(type: "int", nullable: false),
                    PredecessorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_package_dependencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_package_dependencies_project_packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "project_packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_package_dependencies_project_packages_PredecessorId",
                        column: x => x.PredecessorId,
                        principalTable: "project_packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tender_revisions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProjectId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    IssuerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PackageId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PackageVersion = table.Column<int>(type: "int", nullable: false),
                    Root = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PreviousId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    RetenderId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    Issuer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(90)", maxLength: 90, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Eligibility = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Open = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Close = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Verified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Due = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Outage = table.Column<bool>(type: "bit", nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tender_revisions", x => x.Id);
                    table.CheckConstraint("CK_tender_revisions", "[Close]>[Open] AND Due>Verified");
                    table.ForeignKey(
                        name: "FK_tender_revisions_access_parties_IssuerId",
                        column: x => x.IssuerId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tender_revisions_project_packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "project_packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tender_revisions_projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tender_revisions_tender_revisions_PreviousId",
                        column: x => x.PreviousId,
                        principalTable: "tender_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tender_revisions_tender_revisions_RetenderId",
                        column: x => x.RetenderId,
                        principalTable: "tender_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "award_records",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    TenderId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PackageId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    VendorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    IssuerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(90)", maxLength: 90, nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Decision = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Evidence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SignerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    GrantId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    GrantVersion = table.Column<int>(type: "int", nullable: false),
                    OfficerId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    ApprovalId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    ApprovalVersion = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_award_records", x => x.Id);
                    table.CheckConstraint("CK_award_records", "Amount>0");
                    table.ForeignKey(
                        name: "FK_award_records_access_grants_ApprovalId",
                        column: x => x.ApprovalId,
                        principalTable: "access_grants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_award_records_access_grants_GrantId",
                        column: x => x.GrantId,
                        principalTable: "access_grants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_award_records_access_parties_IssuerId",
                        column: x => x.IssuerId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_award_records_project_packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "project_packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_award_records_tender_revisions_TenderId",
                        column: x => x.TenderId,
                        principalTable: "tender_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_award_records_users_OfficerId",
                        column: x => x.OfficerId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_award_records_users_SignerId",
                        column: x => x.SignerId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_award_records_vendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bid_references",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    TenderId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ActorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(90)", maxLength: 90, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bid_references", x => x.Id);
                    table.ForeignKey(
                        name: "FK_bid_references_tender_revisions_TenderId",
                        column: x => x.TenderId,
                        principalTable: "tender_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bid_references_users_ActorId",
                        column: x => x.ActorId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "notice_alerts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    WatchId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    TenderId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notice_alerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_notice_alerts_notice_watch_WatchId",
                        column: x => x.WatchId,
                        principalTable: "notice_watch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_notice_alerts_tender_revisions_TenderId",
                        column: x => x.TenderId,
                        principalTable: "tender_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tender_pins",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    TenderId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Pin = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tender_pins", x => x.Id);
                    table.CheckConstraint("CK_tender_pins", "Pin LIKE '[1-9][0-9][0-9][0-9][0-9][0-9]'");
                    table.ForeignKey(
                        name: "FK_tender_pins_tender_revisions_TenderId",
                        column: x => x.TenderId,
                        principalTable: "tender_revisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_award_records_ApprovalId",
                table: "award_records",
                column: "ApprovalId");

            migrationBuilder.CreateIndex(
                name: "IX_award_records_GrantId",
                table: "award_records",
                column: "GrantId");

            migrationBuilder.CreateIndex(
                name: "IX_award_records_IssuerId",
                table: "award_records",
                column: "IssuerId");

            migrationBuilder.CreateIndex(
                name: "IX_award_records_OfficerId",
                table: "award_records",
                column: "OfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_award_records_PackageId",
                table: "award_records",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_award_records_SignerId",
                table: "award_records",
                column: "SignerId");

            migrationBuilder.CreateIndex(
                name: "IX_award_records_TenderId",
                table: "award_records",
                column: "TenderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_award_records_VendorId",
                table: "award_records",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_bid_references_ActorId",
                table: "bid_references",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_bid_references_TenderId_ActorId_Reference",
                table: "bid_references",
                columns: new[] { "TenderId", "ActorId", "Reference" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_budget_entries_ActorId",
                table: "budget_entries",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_budget_entries_AdjustmentOf",
                table: "budget_entries",
                column: "AdjustmentOf");

            migrationBuilder.CreateIndex(
                name: "IX_budget_entries_PackageId",
                table: "budget_entries",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_budget_entries_ProjectId_Source",
                table: "budget_entries",
                columns: new[] { "ProjectId", "Source" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_conflict_features_ExtentId_Name",
                table: "conflict_features",
                columns: new[] { "ExtentId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_controlled_history_ActorId_Operation",
                table: "controlled_history",
                columns: new[] { "ActorId", "Operation" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_controlled_history_GrantId",
                table: "controlled_history",
                column: "GrantId");

            migrationBuilder.CreateIndex(
                name: "IX_controlled_history_ProjectId",
                table: "controlled_history",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_corridors_AuthorityId",
                table: "corridors",
                column: "AuthorityId");

            migrationBuilder.CreateIndex(
                name: "IX_corridors_Code",
                table: "corridors",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_corridors_PartnerId",
                table: "corridors",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_extent_impacts_AssignmentId",
                table: "extent_impacts",
                column: "AssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_extent_impacts_AuthorityId",
                table: "extent_impacts",
                column: "AuthorityId");

            migrationBuilder.CreateIndex(
                name: "IX_extent_impacts_ExtentId_AssignmentId",
                table: "extent_impacts",
                columns: new[] { "ExtentId", "AssignmentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_extent_impacts_PreviousId",
                table: "extent_impacts",
                column: "PreviousId");

            migrationBuilder.CreateIndex(
                name: "IX_extent_revisions_AuthorityId",
                table: "extent_revisions",
                column: "AuthorityId");

            migrationBuilder.CreateIndex(
                name: "IX_extent_revisions_CorridorId",
                table: "extent_revisions",
                column: "CorridorId");

            migrationBuilder.CreateIndex(
                name: "IX_extent_revisions_PlannerId",
                table: "extent_revisions",
                column: "PlannerId");

            migrationBuilder.CreateIndex(
                name: "IX_extent_revisions_PreviousId",
                table: "extent_revisions",
                column: "PreviousId");

            migrationBuilder.CreateIndex(
                name: "IX_extent_revisions_ProjectId",
                table: "extent_revisions",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_extent_revisions_ZoneId",
                table: "extent_revisions",
                column: "ZoneId",
                unique: true,
                filter: "[Status]='APPROVED'");

            migrationBuilder.CreateIndex(
                name: "IX_extent_revisions_ZoneId_Edition",
                table: "extent_revisions",
                columns: new[] { "ZoneId", "Edition" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_extent_segments_ExtentId_Name",
                table: "extent_segments",
                columns: new[] { "ExtentId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_funding_programmes_AuthorityId",
                table: "funding_programmes",
                column: "AuthorityId");

            migrationBuilder.CreateIndex(
                name: "IX_funding_programmes_CorridorId",
                table: "funding_programmes",
                column: "CorridorId");

            migrationBuilder.CreateIndex(
                name: "IX_funding_programmes_ManagerId",
                table: "funding_programmes",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_funding_programmes_ProjectId",
                table: "funding_programmes",
                column: "ProjectId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_funding_programmes_SponsorId",
                table: "funding_programmes",
                column: "SponsorId");

            migrationBuilder.CreateIndex(
                name: "IX_map_signatures_ActorId",
                table: "map_signatures",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_map_signatures_ExtentId_Duty",
                table: "map_signatures",
                columns: new[] { "ExtentId", "Duty" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_map_signatures_GrantId",
                table: "map_signatures",
                column: "GrantId");

            migrationBuilder.CreateIndex(
                name: "IX_measured_stages_PackageId_Edition_Activity",
                table: "measured_stages",
                columns: new[] { "PackageId", "Edition", "Activity" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notice_alerts_TenderId",
                table: "notice_alerts",
                column: "TenderId");

            migrationBuilder.CreateIndex(
                name: "IX_notice_alerts_WatchId_TenderId",
                table: "notice_alerts",
                columns: new[] { "WatchId", "TenderId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notice_watch_Root_UserId",
                table: "notice_watch",
                columns: new[] { "Root", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notice_watch_UserId",
                table: "notice_watch",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_obligation_transfers_AssignmentId_SourceVersion",
                table: "obligation_transfers",
                columns: new[] { "AssignmentId", "SourceVersion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_obligation_transfers_ReceiverId",
                table: "obligation_transfers",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_obligation_transfers_SignerId",
                table: "obligation_transfers",
                column: "SignerId");

            migrationBuilder.CreateIndex(
                name: "IX_package_dependencies_PackageId_Edition_PredecessorId",
                table: "package_dependencies",
                columns: new[] { "PackageId", "Edition", "PredecessorId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_package_dependencies_PredecessorId",
                table: "package_dependencies",
                column: "PredecessorId");

            migrationBuilder.CreateIndex(
                name: "IX_project_packages_CorridorId",
                table: "project_packages",
                column: "CorridorId");

            migrationBuilder.CreateIndex(
                name: "IX_project_packages_OwnerId",
                table: "project_packages",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_project_packages_ProjectId_Code",
                table: "project_packages",
                columns: new[] { "ProjectId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tender_pins_TenderId_Pin",
                table: "tender_pins",
                columns: new[] { "TenderId", "Pin" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tender_revisions_IssuerId_Reference_Revision",
                table: "tender_revisions",
                columns: new[] { "IssuerId", "Reference", "Revision" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tender_revisions_PackageId",
                table: "tender_revisions",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_tender_revisions_PreviousId",
                table: "tender_revisions",
                column: "PreviousId");

            migrationBuilder.CreateIndex(
                name: "IX_tender_revisions_ProjectId",
                table: "tender_revisions",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_tender_revisions_RetenderId",
                table: "tender_revisions",
                column: "RetenderId");

            migrationBuilder.CreateIndex(
                name: "IX_tender_revisions_Root_Revision",
                table: "tender_revisions",
                columns: new[] { "Root", "Revision" },
                unique: true);
            migrationBuilder.Sql("CREATE SPATIAL INDEX IX_extent_geography ON dbo.extent_revisions(Shape) USING GEOGRAPHY_AUTO_GRID");
            migrationBuilder.Sql("CREATE TRIGGER dbo.protect_controlled_history ON dbo.controlled_history INSTEAD OF UPDATE, DELETE AS THROW 51001, 'Immutable history', 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "award_records");

            migrationBuilder.DropTable(
                name: "bid_references");

            migrationBuilder.DropTable(
                name: "budget_entries");

            migrationBuilder.DropTable(
                name: "conflict_features");

            migrationBuilder.DropTable(
                name: "controlled_history");

            migrationBuilder.DropTable(
                name: "extent_impacts");

            migrationBuilder.DropTable(
                name: "extent_segments");

            migrationBuilder.DropTable(
                name: "funding_programmes");

            migrationBuilder.DropTable(
                name: "map_signatures");

            migrationBuilder.DropTable(
                name: "measured_stages");

            migrationBuilder.DropTable(
                name: "notice_alerts");

            migrationBuilder.DropTable(
                name: "obligation_transfers");

            migrationBuilder.DropTable(
                name: "package_dependencies");

            migrationBuilder.DropTable(
                name: "tender_pins");

            migrationBuilder.DropTable(
                name: "extent_revisions");

            migrationBuilder.DropTable(
                name: "notice_watch");

            migrationBuilder.DropTable(
                name: "tender_revisions");

            migrationBuilder.DropTable(
                name: "project_packages");

            migrationBuilder.DropTable(
                name: "corridors");

            migrationBuilder.DropColumn(
                name: "Duty",
                table: "access_grants");
        }
    }
}
