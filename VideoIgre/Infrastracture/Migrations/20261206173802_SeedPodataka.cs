using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedPodataka : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Izdavaci",
                columns: new[] { "Id", "Drzava", "Naziv" },
                values: new object[,]
                {
                    { 1, "Poljska", "CD Projekt" },
                    { 2, "Japan", "Nintendo" },
                    { 3, "SAD", "Valve" }
                });

            migrationBuilder.InsertData(
                table: "Zanrovi",
                columns: new[] { "Id", "Naziv" },
                values: new object[,]
                {
                    { 1, "RPG" },
                    { 2, "Akcija" },
                    { 3, "Avantura" },
                    { 4, "Platformer" },
                    { 5, "Puzzle" },
                    { 6, "Pucacina" }
                });

            migrationBuilder.InsertData(
                table: "VideoIgre",
                columns: new[] { "Id", "Cena", "GodinaIzdavanja", "IzdavacId", "Naziv", "Opis" },
                values: new object[,]
                {
                    { 1, 39.99m, 2015, 1, "The Witcher 3", "Epska igra uloga otvorenog sveta u kojoj lovac na cudovista trazi izgubljeno dete." },
                    { 2, 49.99m, 2020, 1, "Cyberpunk 2077", "Igra uloga u futuristickom gradu punom implantata, korporacija i kriminala." },
                    { 3, 59.99m, 2017, 2, "Zelda: Breath of the Wild", "Avantura otvorenog sveta u kojoj junak istrazuje kraljevstvo i spasava princezu." },
                    { 4, 49.99m, 2017, 2, "Super Mario Odyssey", "Sarena platformska avantura u kojoj Mario putuje kroz razlicita kraljevstva." },
                    { 5, 9.99m, 2011, 3, "Portal 2", "Logicka igra u kojoj se zagonetke u laboratoriji resavaju pomocu portala." },
                    { 6, 9.99m, 2004, 3, "Half-Life 2", "Pucacina iz prvog lica o otporu protiv vanzemaljske okupacije." }
                });

            migrationBuilder.InsertData(
                table: "VideoIgraZanrovi",
                columns: new[] { "VideoIgraId", "ZanrId", "Primarni" },
                values: new object[,]
                {
                    { 1, 1, true },
                    { 1, 2, false },
                    { 1, 3, false },
                    { 2, 1, true },
                    { 2, 2, false },
                    { 3, 2, false },
                    { 3, 3, true },
                    { 4, 3, false },
                    { 4, 4, true },
                    { 5, 3, false },
                    { 5, 5, true },
                    { 6, 2, false },
                    { 6, 6, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 5, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 6, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 6, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
