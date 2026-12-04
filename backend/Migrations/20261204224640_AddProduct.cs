using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261204224640_AddProduct : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "TotalPanier",
            table: "Paniers",
            type: "decimal(65,30)",
            nullable: true,
            oldClrType: typeof(float),
            oldType: "float",
            oldNullable: true);

        migrationBuilder.AlterColumn<decimal>(
            name: "SousTotalPanier",
            table: "Paniers",
            type: "decimal(65,30)",
            nullable: true,
            oldClrType: typeof(float),
            oldType: "float",
            oldNullable: true);

        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Nom = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Produits",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Nom = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Description = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Prix = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                Image = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Quantite = table.Column<int>(type: "int", nullable: false),
                IsAvailable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                CategorieId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Produits", x => x.Id);
                table.ForeignKey(
                    name: "FK_Produits_Categories_CategorieId",
                    column: x => x.CategorieId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "Id", "Nom" },
            values: new object[,]
            {
                { 1, "Électronique" },
                { 2, "Vêtements" }
            });

        migrationBuilder.UpdateData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "SousTotalPanier", "TotalPanier" },
            values: new object[] { null, null });

        migrationBuilder.UpdateData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 2,
            columns: new[] { "SousTotalPanier", "TotalPanier" },
            values: new object[] { null, null });

        migrationBuilder.UpdateData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 3,
            columns: new[] { "SousTotalPanier", "TotalPanier" },
            values: new object[] { null, null });

        migrationBuilder.InsertData(
            table: "Produits",
            columns: new[] { "Id", "CategorieId", "Description", "Image", "IsAvailable", "Nom", "Prix", "Quantite" },
            values: new object[,]
            {
                { 1, 1, "Clavier RGB", null, true, "Clavier mécanique", 99.99m, 10 },
                { 2, 2, "T-Shirt de couleur rouge", null, true, "T-Shirt", 29.99m, 20 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Produits_CategorieId",
            table: "Produits",
            column: "CategorieId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Produits");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.AlterColumn<float>(
            name: "TotalPanier",
            table: "Paniers",
            type: "float",
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(65,30)",
            oldNullable: true);

        migrationBuilder.AlterColumn<float>(
            name: "SousTotalPanier",
            table: "Paniers",
            type: "float",
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(65,30)",
            oldNullable: true);

        migrationBuilder.UpdateData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "SousTotalPanier", "TotalPanier" },
            values: new object[] { null, null });

        migrationBuilder.UpdateData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 2,
            columns: new[] { "SousTotalPanier", "TotalPanier" },
            values: new object[] { null, null });

        migrationBuilder.UpdateData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 3,
            columns: new[] { "SousTotalPanier", "TotalPanier" },
            values: new object[] { null, null });
    }
}
