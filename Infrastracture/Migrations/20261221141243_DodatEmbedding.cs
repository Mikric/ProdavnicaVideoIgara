using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DodatEmbedding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Embedding",
                table: "VideoIgre",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 1,
                column: "Embedding",
                value: null);

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 2,
                column: "Embedding",
                value: null);

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 3,
                column: "Embedding",
                value: null);

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 4,
                column: "Embedding",
                value: null);

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 5,
                column: "Embedding",
                value: null);

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 6,
                column: "Embedding",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Embedding",
                table: "VideoIgre");
        }
    }
}
