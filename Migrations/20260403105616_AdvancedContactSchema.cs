using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankCreditAudit.Migrations
{
    /// <inheritdoc />
    public partial class AdvancedContactSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "CampaignContacts",
                table: "AuditRecord",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DaysSinceLastContact",
                table: "AuditRecord",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DurationSeconds",
                table: "AuditRecord",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "PreviousOutcome",
                table: "AuditRecord",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ContactInfo",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    CommunicationType = table.Column<string>(type: "TEXT", nullable: false),
                    LastContactMonth = table.Column<string>(type: "TEXT", nullable: false),
                    LastContactDay = table.Column<float>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactInfo", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_ContactInfo_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactInfo");

            migrationBuilder.DropColumn(
                name: "CampaignContacts",
                table: "AuditRecord");

            migrationBuilder.DropColumn(
                name: "DaysSinceLastContact",
                table: "AuditRecord");

            migrationBuilder.DropColumn(
                name: "DurationSeconds",
                table: "AuditRecord");

            migrationBuilder.DropColumn(
                name: "PreviousOutcome",
                table: "AuditRecord");
        }
    }
}
