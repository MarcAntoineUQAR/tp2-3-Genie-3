using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261211163150_orderHistoryMig2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Paniers_Comptes_CompteId",
            table: "Paniers");

        migrationBuilder.DropIndex(
            name: "IX_Paniers_CompteId",
            table: "Paniers");

        migrationBuilder.CreateTable(
            name: "Commandes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                DateCommande = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                DateLivraison = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                Statut = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                NumeroSuivi = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ModeLivraison = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                FraisLivraison = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                AdresseLivraison = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Total = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                MontantPaye = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                MontantRembourse = table.Column<decimal>(type: "decimal(65,30)", nullable: true),
                PanierId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Commandes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Commandes_Paniers_PanierId",
                    column: x => x.PanierId,
                    principalTable: "Paniers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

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
            table: "Commandes",
            columns: new[] { "Id", "AdresseLivraison", "DateCommande", "DateLivraison", "FraisLivraison", "ModeLivraison", "MontantPaye", "MontantRembourse", "NumeroSuivi", "PanierId", "Statut", "Total" },
            values: new object[,]
            {
                { 1, "144 Rue des Pinsons, Saint-Isidore, Canada", new DateTime(2026, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 8m, "Standard", 168.94m, null, "1234567890", 4, "Livree", 168.94m },
                { 2, "145 Rue des Pinsons, app. 200, Saint-Isidore, Canada", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 15m, "Express", 417.40m, null, null, 5, "EnPreparation", 417.40m },
                { 3, "144 Rue des Pinsons, Saint-Isidore, Canada", new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 8m, "Standard", 75.84m, 75.84m, null, 6, "Annulee", 75.84m }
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
            name: "IX_Paniers_CompteId",
            table: "Paniers",
            column: "CompteId");

        migrationBuilder.AddForeignKey(
            name: "FK_Paniers_Comptes_CompteId",
            table: "Paniers",
            column: "CompteId",
            principalTable: "Comptes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.CreateIndex(
            name: "IX_Commandes_PanierId",
            table: "Commandes",
            column: "PanierId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Commandes");

        migrationBuilder.DropForeignKey(
            name: "FK_Paniers_Comptes_CompteId",
            table: "Paniers");

        migrationBuilder.DropIndex(
            name: "IX_Paniers_CompteId",
            table: "Paniers");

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

        migrationBuilder.CreateIndex(
            name: "IX_Paniers_CompteId",
            table: "Paniers",
            column: "CompteId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Paniers_Comptes_CompteId",
            table: "Paniers",
            column: "CompteId",
            principalTable: "Comptes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}