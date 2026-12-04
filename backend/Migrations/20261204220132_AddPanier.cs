using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261204220132_AddPanier : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Paniers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SousTotalPanier = table.Column<float>(type: "float", nullable: true),
                TotalPanier = table.Column<float>(type: "float", nullable: true),
                CompteId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Paniers", x => x.Id);
                table.ForeignKey(
                    name: "FK_Paniers_Comptes_CompteId",
                    column: x => x.CompteId,
                    principalTable: "Comptes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.InsertData(
            table: "Paniers",
            columns: new[] { "Id", "CompteId", "SousTotalPanier", "TotalPanier" },
            values: new object[,]
            {
                { 1, 1, null, null },
                { 2, 2, null, null },
                { 3, 3, null, null }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Paniers_CompteId",
            table: "Paniers",
            column: "CompteId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Paniers");
    }
}
