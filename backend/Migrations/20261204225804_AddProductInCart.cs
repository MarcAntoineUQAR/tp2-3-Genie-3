using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261204225804_AddProductInCart : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ProduitDansPaniers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Quantite = table.Column<int>(type: "int", nullable: false),
                SousTotal = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                ProduitId = table.Column<int>(type: "int", nullable: false),
                PanierId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProduitDansPaniers", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProduitDansPaniers_Paniers_PanierId",
                    column: x => x.PanierId,
                    principalTable: "Paniers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProduitDansPaniers_Produits_ProduitId",
                    column: x => x.ProduitId,
                    principalTable: "Produits",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ProduitDansPaniers_PanierId",
            table: "ProduitDansPaniers",
            column: "PanierId");

        migrationBuilder.CreateIndex(
            name: "IX_ProduitDansPaniers_ProduitId",
            table: "ProduitDansPaniers",
            column: "ProduitId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ProduitDansPaniers");
    }
}
