using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261209201010_test : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "Description", "Image", "Prix" },
            values: new object[] { "Clavier sans fil avec rétroéclairage et interrupteurs silencieux", "/images/clavier.jpg", 89.99m });

        migrationBuilder.UpdateData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 2,
            columns: new[] { "CategorieId", "Description", "Image", "Nom", "Prix", "Quantite" },
            values: new object[] { 1, "Souris verticale rechargeable pour réduire la fatigue du poignet", "/images/souris.jpg", "Souris ergonomique", 49.99m, 10 });

        migrationBuilder.InsertData(
            table: "Produits",
            columns: new[] { "Id", "CategorieId", "Description", "Image", "IsAvailable", "Nom", "Prix", "Quantite" },
            values: new object[,]
            {
                { 3, 1, "Moniteur QHD avec dalle IPS et taux de rafraîchissement de 144 Hz", "/images/ecran.jpg", true, "Écran 27 pouces", 349.99m, 10 },
                { 4, 1, "Casque à réduction de bruit active avec 30 heures d'autonomie", "/images/casque.jpg", true, "Casque audio Bluetooth", 129.50m, 10 },
                { 5, 1, "Webcam 1080p avec microphone intégré et couvercle de confidentialité", "/images/webcam.jpg", true, "Webcam HD", 59.00m, 10 },
                { 6, 1, "Support en aluminium réglable en hauteur et pliable", "/images/support.jpg", true, "Support pour ordinateur portable", 34.99m, 10 },
                { 7, 1, "Hub avec HDMI, ports USB-A, lecteur de cartes SD et recharge 100 W", "/images/hub.jpg", true, "Hub USB-C 7 en 1", 44.95m, 10 },
                { 8, 1, "Grand tapis antidérapant en tissu pour clavier et souris", "/images/tapis.jpg", true, "Tapis de bureau XL", 24.99m, 10 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.UpdateData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "Description", "Image", "Prix" },
            values: new object[] { "Clavier RGB", null, 99.99m });

        migrationBuilder.UpdateData(
            table: "Produits",
            keyColumn: "Id",
            keyValue: 2,
            columns: new[] { "CategorieId", "Description", "Image", "Nom", "Prix", "Quantite" },
            values: new object[] { 2, "T-Shirt de couleur rouge", null, "T-Shirt", 29.99m, 20 });
    }
}
