using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261211194930_RefactorCommande : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Commandes_Paniers_PanierId",
            table: "Commandes");

        migrationBuilder.DropIndex(
            name: "IX_Commandes_PanierId",
            table: "Commandes");

        migrationBuilder.DeleteData(
            table: "ProduitDansPaniers",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "ProduitDansPaniers",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "ProduitDansPaniers",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "ProduitDansPaniers",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.RenameColumn(
            name: "PanierId",
            table: "Commandes",
            newName: "CompteId");

        migrationBuilder.AddColumn<int>(
            name: "CommandeId",
            table: "Paniers",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "ProduitDansCommandes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                CommandeId = table.Column<int>(type: "int", nullable: false),
                ProduitId = table.Column<int>(type: "int", nullable: false),
                Quantite = table.Column<int>(type: "int", nullable: false),
                PrixUnitaire = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                SousTotal = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                EstDisponible = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProduitDansCommandes", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProduitDansCommandes_Commandes_CommandeId",
                    column: x => x.CommandeId,
                    principalTable: "Commandes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProduitDansCommandes_Produits_ProduitId",
                    column: x => x.ProduitId,
                    principalTable: "Produits",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 1,
            column: "CompteId",
            value: 1);

        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 2,
            column: "CompteId",
            value: 1);

        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 3,
            column: "CompteId",
            value: 1);

        migrationBuilder.UpdateData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 1,
            column: "CommandeId",
            value: null);

        migrationBuilder.UpdateData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 2,
            column: "CommandeId",
            value: null);

        migrationBuilder.UpdateData(
            table: "Paniers",
            keyColumn: "Id",
            keyValue: 3,
            column: "CommandeId",
            value: null);

        migrationBuilder.InsertData(
            table: "ProduitDansCommandes",
            columns: new[] { "Id", "CommandeId", "EstDisponible", "PrixUnitaire", "ProduitId", "Quantite", "SousTotal" },
            values: new object[,]
            {
                { 1, 1, true, 89.99m, 1, 1, 89.99m },
                { 2, 1, true, 49.99m, 2, 1, 49.99m },
                { 3, 2, true, 349.99m, 3, 1, 349.99m },
                { 4, 3, true, 59.00m, 5, 1, 59.00m }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Paniers_CommandeId",
            table: "Paniers",
            column: "CommandeId");

        migrationBuilder.CreateIndex(
            name: "IX_Commandes_CompteId",
            table: "Commandes",
            column: "CompteId");

        migrationBuilder.CreateIndex(
            name: "IX_ProduitDansCommandes_CommandeId",
            table: "ProduitDansCommandes",
            column: "CommandeId");

        migrationBuilder.CreateIndex(
            name: "IX_ProduitDansCommandes_ProduitId",
            table: "ProduitDansCommandes",
            column: "ProduitId");

        migrationBuilder.AddForeignKey(
            name: "FK_Commandes_Comptes_CompteId",
            table: "Commandes",
            column: "CompteId",
            principalTable: "Comptes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Paniers_Commandes_CommandeId",
            table: "Paniers",
            column: "CommandeId",
            principalTable: "Commandes",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Commandes_Comptes_CompteId",
            table: "Commandes");

        migrationBuilder.DropForeignKey(
            name: "FK_Paniers_Commandes_CommandeId",
            table: "Paniers");

        migrationBuilder.DropTable(
            name: "ProduitDansCommandes");

        migrationBuilder.DropIndex(
            name: "IX_Paniers_CommandeId",
            table: "Paniers");

        migrationBuilder.DropIndex(
            name: "IX_Commandes_CompteId",
            table: "Commandes");

        migrationBuilder.DropColumn(
            name: "CommandeId",
            table: "Paniers");

        migrationBuilder.RenameColumn(
            name: "CompteId",
            table: "Commandes",
            newName: "PanierId");

        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 1,
            column: "PanierId",
            value: 4);

        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 2,
            column: "PanierId",
            value: 5);

        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 3,
            column: "PanierId",
            value: 6);

        migrationBuilder.InsertData(
            table: "Paniers",
            columns: new[] { "Id", "CompteId", "SousTotalPanier", "TotalPanier" },
            values: new object[,]
            {
                { 4, 1, 139.98m, 160.94m },
                { 5, 1, 349.99m, 402.40m },
                { 6, 1, 59.00m, 67.84m }
            });

        migrationBuilder.InsertData(
            table: "ProduitDansPaniers",
            columns: new[] { "Id", "PanierId", "ProduitId", "Quantite", "SousTotal" },
            values: new object[,]
            {
                { 1, 4, 1, 1, 89.99m },
                { 2, 4, 2, 1, 49.99m },
                { 3, 5, 3, 1, 349.99m },
                { 4, 6, 5, 1, 59.00m }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Commandes_PanierId",
            table: "Commandes",
            column: "PanierId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Commandes_Paniers_PanierId",
            table: "Commandes",
            column: "PanierId",
            principalTable: "Paniers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
