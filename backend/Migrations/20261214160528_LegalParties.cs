using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfraPulse.Migrations
{
    /// <inheritdoc />
    public partial class LegalParties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Issuer",
                table: "access_parties",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Kind",
                table: "access_parties",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LegalReference",
                table: "access_parties",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParentId",
                table: "access_parties",
                type: "nvarchar(36)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "party_qualifications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PartyId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ProjectId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    OfficerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    RepresentativeId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    VerifierId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    RepresentationProof = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Contact = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Categories = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pins = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Evidence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ValidFrom = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ValidTo = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_party_qualifications", x => x.Id);
                    table.CheckConstraint("CK_party_validity", "ValidFrom < ValidTo AND Revision > 0");
                    table.ForeignKey(
                        name: "FK_party_qualifications_access_parties_PartyId",
                        column: x => x.PartyId,
                        principalTable: "access_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_party_qualifications_projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_party_qualifications_users_OfficerId",
                        column: x => x.OfficerId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_party_qualifications_users_RepresentativeId",
                        column: x => x.RepresentativeId,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_party_qualifications_users_VerifierId",
                        column: x => x.VerifierId,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "continuity_cases",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    QualificationId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    AssignmentId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    OwnerId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    NextAction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Resolution = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClosedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_continuity_cases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_continuity_cases_party_qualifications_QualificationId",
                        column: x => x.QualificationId,
                        principalTable: "party_qualifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_continuity_cases_users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_continuity_cases_work_assignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "work_assignments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "party_decisions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QualificationId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ActorId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Proposal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    At = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_party_decisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_party_decisions_party_qualifications_QualificationId",
                        column: x => x.QualificationId,
                        principalTable: "party_qualifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_party_decisions_users_ActorId",
                        column: x => x.ActorId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "party_memberships",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    QualificationId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    ProofHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    AcceptedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Invalidated = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_party_memberships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_party_memberships_party_qualifications_QualificationId",
                        column: x => x.QualificationId,
                        principalTable: "party_qualifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_party_memberships_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_access_parties_Issuer_LegalReference",
                table: "access_parties",
                columns: new[] { "Issuer", "LegalReference" },
                unique: true,
                filter: "[Issuer] IS NOT NULL AND [LegalReference] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_access_parties_ParentId",
                table: "access_parties",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_continuity_cases_AssignmentId",
                table: "continuity_cases",
                column: "AssignmentId",
                unique: true,
                filter: "[ClosedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_continuity_cases_OwnerId",
                table: "continuity_cases",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_continuity_cases_QualificationId",
                table: "continuity_cases",
                column: "QualificationId");

            migrationBuilder.CreateIndex(
                name: "IX_party_decisions_ActorId",
                table: "party_decisions",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_party_decisions_QualificationId_Revision",
                table: "party_decisions",
                columns: new[] { "QualificationId", "Revision" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_party_memberships_ProofHash",
                table: "party_memberships",
                column: "ProofHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_party_memberships_QualificationId",
                table: "party_memberships",
                column: "QualificationId");

            migrationBuilder.CreateIndex(
                name: "IX_party_memberships_UserId",
                table: "party_memberships",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_party_qualifications_OfficerId",
                table: "party_qualifications",
                column: "OfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_party_qualifications_PartyId_ProjectId",
                table: "party_qualifications",
                columns: new[] { "PartyId", "ProjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_party_qualifications_ProjectId",
                table: "party_qualifications",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_party_qualifications_RepresentativeId",
                table: "party_qualifications",
                column: "RepresentativeId");

            migrationBuilder.CreateIndex(
                name: "IX_party_qualifications_Status_ValidTo",
                table: "party_qualifications",
                columns: new[] { "Status", "ValidTo" });

            migrationBuilder.CreateIndex(
                name: "IX_party_qualifications_VerifierId",
                table: "party_qualifications",
                column: "VerifierId");

            migrationBuilder.AddForeignKey(
                name: "FK_access_parties_access_parties_ParentId",
                table: "access_parties",
                column: "ParentId",
                principalTable: "access_parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
            migrationBuilder.Sql("CREATE TRIGGER party_history_append ON party_decisions INSTEAD OF UPDATE, DELETE AS THROW 51000, 'Decision history is immutable', 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_access_parties_access_parties_ParentId",
                table: "access_parties");

            migrationBuilder.DropTable(
                name: "continuity_cases");

            migrationBuilder.DropTable(
                name: "party_decisions");

            migrationBuilder.DropTable(
                name: "party_memberships");

            migrationBuilder.DropTable(
                name: "party_qualifications");

            migrationBuilder.DropIndex(
                name: "IX_access_parties_Issuer_LegalReference",
                table: "access_parties");

            migrationBuilder.DropIndex(
                name: "IX_access_parties_ParentId",
                table: "access_parties");

            migrationBuilder.DropColumn(
                name: "Issuer",
                table: "access_parties");

            migrationBuilder.DropColumn(
                name: "Kind",
                table: "access_parties");

            migrationBuilder.DropColumn(
                name: "LegalReference",
                table: "access_parties");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "access_parties");
        }
    }
}
