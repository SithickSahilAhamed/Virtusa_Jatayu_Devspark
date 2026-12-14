using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfraPulse.Migrations
{
    /// <inheritdoc />
    public partial class ScopedDelegations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ScopeDigest",
                table: "analytics_report_jobs",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "access_parties",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    VendorId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_parties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_access_parties_vendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "vendors",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "access_grants",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PartyId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ProjectId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    Scope = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ValidFrom = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ValidTo = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    AlternateId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    IssuerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ApprovalRef = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    RevokedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RevokerId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_grants", x => x.Id);
                    table.CheckConstraint("CK_grant_interval", "[ValidFrom]<[ValidTo]");
                    table.CheckConstraint("CK_grant_scope", "([Scope]='PLATFORM' AND [ProjectId] IS NULL AND [Action]='ADMIN') OR ([Scope]='PROJECT' AND [ProjectId] IS NOT NULL AND [Action] IN ('MANAGE','REVIEW','SUBMIT','FINANCE'))");
                    table.ForeignKey(
                        name: "FK_access_grants_access_parties_PartyId",
                        column: x => x.PartyId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_access_grants_projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_access_grants_users_AlternateId",
                        column: x => x.AlternateId,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_access_grants_users_IssuerId",
                        column: x => x.IssuerId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_access_grants_users_RevokerId",
                        column: x => x.RevokerId,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_access_grants_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "decision_proofs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    SessionId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    GrantId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Binding = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Used = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_decision_proofs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_decision_proofs_access_grants_GrantId",
                        column: x => x.GrantId,
                        principalTable: "access_grants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_decision_proofs_refresh_tokens_SessionId",
                        column: x => x.SessionId,
                        principalTable: "refresh_tokens",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "delegated_tasks",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    EvidenceId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    GrantId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    GrantRevision = table.Column<int>(type: "int", nullable: false),
                    SignedBy = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    SignedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_delegated_tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_delegated_tasks_access_grants_GrantId",
                        column: x => x.GrantId,
                        principalTable: "access_grants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_delegated_tasks_users_SignedBy",
                        column: x => x.SignedBy,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_delegated_tasks_work_evidence_EvidenceId",
                        column: x => x.EvidenceId,
                        principalTable: "work_evidence",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "grant_events",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GrantId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ActorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    OperationId = table.Column<string>(type: "nvarchar(96)", maxLength: 96, nullable: false),
                    Digest = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    At = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grant_events", x => x.Id);
                    table.ForeignKey(
                        name: "FK_grant_events_access_grants_GrantId",
                        column: x => x.GrantId,
                        principalTable: "access_grants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_grant_events_users_ActorId",
                        column: x => x.ActorId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_access_grants_AlternateId",
                table: "access_grants",
                column: "AlternateId");

            migrationBuilder.CreateIndex(
                name: "IX_access_grants_IssuerId",
                table: "access_grants",
                column: "IssuerId");

            migrationBuilder.CreateIndex(
                name: "IX_access_grants_PartyId",
                table: "access_grants",
                column: "PartyId");

            migrationBuilder.CreateIndex(
                name: "IX_access_grants_ProjectId",
                table: "access_grants",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_access_grants_RevokerId",
                table: "access_grants",
                column: "RevokerId");

            migrationBuilder.CreateIndex(
                name: "IX_access_grants_Status_ValidTo",
                table: "access_grants",
                columns: new[] { "Status", "ValidTo" });

            migrationBuilder.CreateIndex(
                name: "IX_access_grants_UserId_PartyId_ProjectId_Action_ValidFrom",
                table: "access_grants",
                columns: new[] { "UserId", "PartyId", "ProjectId", "Action", "ValidFrom" },
                unique: true,
                filter: "[Status]='ACTIVE'");

            migrationBuilder.CreateIndex(
                name: "IX_access_parties_VendorId",
                table: "access_parties",
                column: "VendorId",
                unique: true,
                filter: "[VendorId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_decision_proofs_GrantId",
                table: "decision_proofs",
                column: "GrantId");

            migrationBuilder.CreateIndex(
                name: "IX_decision_proofs_SessionId",
                table: "decision_proofs",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_delegated_tasks_EvidenceId",
                table: "delegated_tasks",
                column: "EvidenceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_delegated_tasks_GrantId",
                table: "delegated_tasks",
                column: "GrantId");

            migrationBuilder.CreateIndex(
                name: "IX_delegated_tasks_SignedBy",
                table: "delegated_tasks",
                column: "SignedBy");

            migrationBuilder.CreateIndex(
                name: "IX_grant_events_ActorId_OperationId",
                table: "grant_events",
                columns: new[] { "ActorId", "OperationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_grant_events_GrantId",
                table: "grant_events",
                column: "GrantId");
            migrationBuilder.Sql("""
                CREATE TRIGGER dbo.grant_events_immutable ON dbo.grant_events INSTEAD OF UPDATE, DELETE AS
                THROW 51001, 'Grant history is immutable', 1;
                """);
            migrationBuilder.Sql("""
                CREATE TRIGGER dbo.task_signatures_immutable ON dbo.delegated_tasks AFTER UPDATE, DELETE AS
                IF EXISTS(SELECT 1 FROM deleted WHERE SignedAt IS NOT NULL)
                    THROW 51002, 'Completed signatures are immutable', 1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "decision_proofs");

            migrationBuilder.DropTable(
                name: "delegated_tasks");

            migrationBuilder.DropTable(
                name: "grant_events");

            migrationBuilder.DropTable(
                name: "access_grants");

            migrationBuilder.DropTable(
                name: "access_parties");

            migrationBuilder.DropColumn(
                name: "ScopeDigest",
                table: "analytics_report_jobs");
        }
    }
}
