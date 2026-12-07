using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PoboljsanjeModelovanjaZanrova : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 1,
                column: "Naziv",
                value: "CD Projekt Red");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 1,
                column: "Naziv",
                value: "CD Projekt");
        }
    }
}
