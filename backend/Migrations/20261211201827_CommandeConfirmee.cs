using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261211201827_CommandeConfirmee : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Commandes",
            columns: new[] { "Id", "AdresseLivraison", "CompteId", "DateCommande", "DateLivraison", "FraisLivraison", "ModeLivraison", "MontantPaye", "MontantRembourse", "NumeroSuivi", "Statut", "Total" },
            values: new object[] { 4, "123 Rue dans Lévis, Lévis, Canada", 1, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8m, "Standard", 168.94m, null, null, "Confirmee", 168.94m });

        migrationBuilder.InsertData(
            table: "ProduitDansCommandes",
            columns: new[] { "Id", "CommandeId", "EstDisponible", "PrixUnitaire", "ProduitId", "Quantite", "SousTotal" },
            values: new object[,]
            {
                { 5, 4, true, 89.99m, 1, 1, 89.99m },
                { 6, 4, true, 49.99m, 2, 1, 49.99m }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "ProduitDansCommandes",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "ProduitDansCommandes",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 4);
    }
}
