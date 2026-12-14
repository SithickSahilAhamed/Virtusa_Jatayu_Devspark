using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfraPulse.Migrations
{
    /// <inheritdoc />
    public partial class SqlPersistence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "storage_provider",
                table: "work_evidence",
                type: "nvarchar(32)",
                nullable: false,
                defaultValueSql: "'SQL_SERVER'",
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldDefaultValueSql: "'LOCAL'");

            migrationBuilder.AddColumn<byte[]>(
                name: "file_content",
                table: "work_evidence",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "preview_content",
                table: "work_evidence",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "department",
                table: "users",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "duty_station",
                table: "users",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "document_content",
                table: "contract_documents",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "file_content",
                table: "work_evidence");

            migrationBuilder.DropColumn(
                name: "preview_content",
                table: "work_evidence");

            migrationBuilder.DropColumn(
                name: "department",
                table: "users");

            migrationBuilder.DropColumn(
                name: "duty_station",
                table: "users");

            migrationBuilder.DropColumn(
                name: "document_content",
                table: "contract_documents");

            migrationBuilder.AlterColumn<string>(
                name: "storage_provider",
                table: "work_evidence",
                type: "nvarchar(32)",
                nullable: false,
                defaultValueSql: "'LOCAL'",
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldDefaultValueSql: "'SQL_SERVER'");
        }
    }
}
