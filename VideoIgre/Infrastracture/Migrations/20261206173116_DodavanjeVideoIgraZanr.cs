using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DodavanjeVideoIgraZanr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VideoIgraZanrovi",
                columns: table => new
                {
                    VideoIgraId = table.Column<int>(type: "int", nullable: false),
                    ZanrId = table.Column<int>(type: "int", nullable: false),
                    Primarni = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoIgraZanrovi", x => new { x.VideoIgraId, x.ZanrId });
                    table.ForeignKey(
                        name: "FK_VideoIgraZanrovi_VideoIgre_VideoIgraId",
                        column: x => x.VideoIgraId,
                        principalTable: "VideoIgre",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VideoIgraZanrovi_Zanrovi_ZanrId",
                        column: x => x.ZanrId,
                        principalTable: "Zanrovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VideoIgraZanrovi_ZanrId",
                table: "VideoIgraZanrovi",
                column: "ZanrId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VideoIgraZanrovi");
        }
    }
}
