using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VitalGym.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGymSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GymSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    GymName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    RenewalMessageTemplate = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GymSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "GymSettings",
                columns: new[] { "Id", "Address", "GymName", "Phone", "RenewalMessageTemplate" },
                values: new object[] { 1, null, "Gym Vital", null, "مرحبا {name}، نذكرك بأن اشتراكك في {gym} (باقة {plan}) ينتهي بتاريخ {date}. يسعدنا تجديدك معنا." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GymSettings");
        }
    }
}
