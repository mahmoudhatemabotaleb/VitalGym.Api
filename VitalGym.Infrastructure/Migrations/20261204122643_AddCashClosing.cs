using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VitalGym.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCashClosing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DailyCashClosings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BusinessDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TotalIncome = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalExpenses = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CashIncome = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CashExpenses = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpectedCash = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualCash = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Difference = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentsCount = table.Column<int>(type: "int", nullable: false),
                    ExpensesCount = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ClosedBy = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ClosedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyCashClosings", x => x.Id);
                    table.CheckConstraint("CK_DailyCashClosings_ActualCash", "[ActualCash] >= 0");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyCashClosings_BusinessDate",
                table: "DailyCashClosings",
                column: "BusinessDate",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyCashClosings");
        }
    }
}
