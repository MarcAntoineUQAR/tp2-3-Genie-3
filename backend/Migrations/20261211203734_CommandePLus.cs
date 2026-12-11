using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261211203734_CommandePLus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Commandes",
            columns: new[] { "Id", "AdresseLivraison", "CompteId", "DateCommande", "DateLivraison", "FraisLivraison", "ModeLivraison", "MontantPaye", "MontantRembourse", "NumeroSuivi", "Statut", "Total" },
            values: new object[,]
            {
                { 5, "123 Rue dans Lévis, Lévis, Canada", 1, new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 15m, "Express", 163.89m, null, "CA987654321", "Expediee", 163.89m },
                { 6, "Rue dans Lévis 2, Lévis, Canada", 1, new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8m, "Standard", 331.50m, null, null, "AttenteClient", 331.50m }
            });

        migrationBuilder.InsertData(
            table: "ProduitDansCommandes",
            columns: new[] { "Id", "CommandeId", "EstDisponible", "PrixUnitaire", "ProduitId", "Quantite", "SousTotal" },
            values: new object[,]
            {
                { 7, 5, true, 129.50m, 4, 1, 129.50m },
                { 8, 6, false, 89.99m, 1, 1, 89.99m },
                { 9, 6, false, 349.99m, 3, 1, 349.99m },
                { 10, 6, true, 24.99m, 8, 1, 24.99m }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "ProduitDansCommandes",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "ProduitDansCommandes",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "ProduitDansCommandes",
            keyColumn: "Id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "ProduitDansCommandes",
            keyColumn: "Id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 6);
    }
}
