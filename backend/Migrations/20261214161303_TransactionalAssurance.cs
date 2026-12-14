using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfraPulse.Migrations
{
    /// <inheritdoc />
    public partial class TransactionalAssurance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AuditOnly",
                table: "access_grants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "record_holds",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProjectId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    EvidenceId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    ActorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EffectiveAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ReleasedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReleasedBy = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    ReleaseReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_record_holds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_record_holds_projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_record_holds_users_ActorId",
                        column: x => x.ActorId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_record_holds_users_ReleasedBy",
                        column: x => x.ReleasedBy,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_record_holds_work_evidence_EvidenceId",
                        column: x => x.EvidenceId,
                        principalTable: "work_evidence",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UX_chain_sequence",
                table: "audit_events",
                columns: new[] { "chain_scope", "sequence_number" },
                unique: true,
                filter: "[sequence_number] IS NOT NULL AND [chain_scope] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_record_holds_ActorId",
                table: "record_holds",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_record_holds_EvidenceId",
                table: "record_holds",
                column: "EvidenceId");

            migrationBuilder.CreateIndex(
                name: "IX_record_holds_ProjectId_EvidenceId_ReleasedAt",
                table: "record_holds",
                columns: new[] { "ProjectId", "EvidenceId", "ReleasedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_record_holds_ReleasedBy",
                table: "record_holds",
                column: "ReleasedBy");
            migrationBuilder.Sql("CREATE TRIGGER audit_append ON audit_events INSTEAD OF UPDATE, DELETE AS THROW 51000, 'Audit history is immutable', 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER audit_append");
            migrationBuilder.DropTable(
                name: "record_holds");

            migrationBuilder.DropIndex(
                name: "UX_chain_sequence",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "AuditOnly",
                table: "access_grants");
        }
    }
}
