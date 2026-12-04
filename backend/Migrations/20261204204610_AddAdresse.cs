using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261204204610_AddAdresse : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Adresses",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                IsPrincipal = table.Column<bool>(type: "tinyint(1)", nullable: false),
                Rue = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Ville = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CodePostal = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Pays = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                numPorte = table.Column<int>(type: "int", nullable: false),
                numAppart = table.Column<int>(type: "int", nullable: true),
                CompteId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Adresses", x => x.Id);
                table.ForeignKey(
                    name: "FK_Adresses_Comptes_CompteId",
                    column: x => x.CompteId,
                    principalTable: "Comptes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.InsertData(
            table: "Adresses",
            columns: new[] { "Id", "CodePostal", "CompteId", "IsPrincipal", "Pays", "Rue", "Ville", "numAppart", "numPorte" },
            values: new object[,]
            {
                { 1, "G0S 2S0", 1, true, "Canada", "Rue des Pinsons", "Saint-Isidore", null, 144 },
                { 2, "G0S 2S0", 1, false, "Canada", "Rue des Pinsons", "Saint-Isidore", 200, 145 },
                { 3, "G90 LO2", 2, true, "Canada", "Rue dans Lévis", "Lévis", 201, 123 },
                { 4, "G90 LO2", 3, true, "Canada", "Rue dans Lévis 2", "Lévis", 207, 688 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Adresses_CompteId",
            table: "Adresses",
            column: "CompteId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Adresses");
    }
}
