using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankCreditAudit.Migrations
{
    /// <inheritdoc />
    public partial class NormalizedDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuditResult",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Balance",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Campaign",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Contact",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Day",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Default",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Housing",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Loan",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Month",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Pdays",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Poutcome",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Previous",
                table: "Customers");

            migrationBuilder.CreateTable(
                name: "AuditRecord",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Verdict = table.Column<string>(type: "TEXT", nullable: false),
                    Probability = table.Column<float>(type: "REAL", nullable: false),
                    AuditDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditRecord_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomerFinancials",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Balance = table.Column<float>(type: "REAL", nullable: false),
                    HasDefault = table.Column<string>(type: "TEXT", nullable: false),
                    HasHousingLoan = table.Column<string>(type: "TEXT", nullable: false),
                    HasPersonalLoan = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerFinancials", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_CustomerFinancials_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditRecord_CustomerId",
                table: "AuditRecord",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditRecord");

            migrationBuilder.DropTable(
                name: "CustomerFinancials");

            migrationBuilder.AddColumn<string>(
                name: "AuditResult",
                table: "Customers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Balance",
                table: "Customers",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "Campaign",
                table: "Customers",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "Contact",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<float>(
                name: "Day",
                table: "Customers",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "Default",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<float>(
                name: "Duration",
                table: "Customers",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "Housing",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Loan",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Month",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<float>(
                name: "Pdays",
                table: "Customers",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "Poutcome",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<float>(
                name: "Previous",
                table: "Customers",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
