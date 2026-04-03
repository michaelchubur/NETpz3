using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankCreditAudit.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Age = table.Column<float>(type: "REAL", nullable: false),
                    Job = table.Column<string>(type: "TEXT", nullable: false),
                    Marital = table.Column<string>(type: "TEXT", nullable: false),
                    Education = table.Column<string>(type: "TEXT", nullable: false),
                    Default = table.Column<string>(type: "TEXT", nullable: false),
                    Balance = table.Column<float>(type: "REAL", nullable: false),
                    Housing = table.Column<string>(type: "TEXT", nullable: false),
                    Loan = table.Column<string>(type: "TEXT", nullable: false),
                    Contact = table.Column<string>(type: "TEXT", nullable: false),
                    Day = table.Column<float>(type: "REAL", nullable: false),
                    Month = table.Column<string>(type: "TEXT", nullable: false),
                    Duration = table.Column<float>(type: "REAL", nullable: false),
                    Campaign = table.Column<float>(type: "REAL", nullable: false),
                    Pdays = table.Column<float>(type: "REAL", nullable: false),
                    Previous = table.Column<float>(type: "REAL", nullable: false),
                    Poutcome = table.Column<string>(type: "TEXT", nullable: false),
                    AuditResult = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
