using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261211184334_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("MySql:CharSet", "utf8mb4");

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
            name: "Comptes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Nom = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                MotDePasse = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Courriel = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Telephone = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Comptes", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Taxes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Nom = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Taux = table.Column<double>(type: "double", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Taxes", x => x.Id);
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

        migrationBuilder.CreateTable(
            name: "MethodePaiements",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Type = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Nom = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Pin = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                dateExpiration = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CVV = table.Column<int>(type: "int", nullable: false),
                CompteId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MethodePaiements", x => x.Id);
                table.ForeignKey(
                    name: "FK_MethodePaiements_Comptes_CompteId",
                    column: x => x.CompteId,
                    principalTable: "Comptes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Paniers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SousTotalPanier = table.Column<decimal>(type: "decimal(65,30)", nullable: true),
                TotalPanier = table.Column<decimal>(type: "decimal(65,30)", nullable: true),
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

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "Id", "Nom" },
            values: new object[,]
            {
                { 1, "Électronique" },
                { 2, "Vêtements" }
            });

        migrationBuilder.InsertData(
            table: "Comptes",
            columns: new[] { "Id", "Courriel", "MotDePasse", "Nom", "Telephone" },
            values: new object[,]
            {
                { 1, "maleblond@hotmail.fr", "E53B83356FA3689EF7AC96487C7B06B23ADE376001A9DC6C9D5A6EF45AC919A2", "MarcAntoine", "4188828636" },
                { 2, "simondrolet@hotmail.com", "5B5A9EB960BC42F4F045F98092E915B1A5BABDD12E5B7A5987A507E23F54FC74", "Simon", "41098828636" },
                { 3, "juvadeboncoeur@hotmail.com", "731D10447FBA910CB642D033E5410BDBC190E5EFE6DCDA3011A433BAC312E9B3", "Julien", "4188828626" }
            });

        migrationBuilder.InsertData(
            table: "Taxes",
            columns: new[] { "Id", "Nom", "Taux" },
            values: new object[,]
            {
                { 1, "TPS", 0.050000000000000003 },
                { 2, "TVQ", 0.099750000000000005 }
            });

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

        migrationBuilder.InsertData(
            table: "MethodePaiements",
            columns: new[] { "Id", "CVV", "CompteId", "Nom", "Pin", "Type", "dateExpiration" },
            values: new object[,]
            {
                { 1, 988, 1, "MarcAntoine Leblond", "1232 1211 8494 9022", "Debit", "01/27" },
                { 2, 931, 2, "Simon Drolet", "1232 1211 8494 9032", "Credit", "01/27" },
                { 3, 822, 3, "Julien Vadeboncoeur", "1232 1211 8494 9032", "Debit", "09/11" }
            });

        migrationBuilder.InsertData(
            table: "Paniers",
            columns: new[] { "Id", "CompteId", "SousTotalPanier", "TotalPanier" },
            values: new object[,]
            {
                { 1, 1, null, null },
                { 2, 2, null, null },
                { 3, 3, null, null },
                { 4, 1, 139.98m, 160.94m },
                { 5, 1, 349.99m, 402.40m },
                { 6, 1, 59.00m, 67.84m }
            });

        migrationBuilder.InsertData(
            table: "Produits",
            columns: new[] { "Id", "CategorieId", "Description", "Image", "IsAvailable", "Nom", "Prix", "Quantite" },
            values: new object[,]
            {
                { 1, 1, "Clavier sans fil avec rétroéclairage et interrupteurs silencieux", "/images/clavier.jpg", true, "Clavier mécanique", 89.99m, 10 },
                { 2, 1, "Souris verticale rechargeable pour réduire la fatigue du poignet", "/images/souris.jpg", true, "Souris ergonomique", 49.99m, 10 },
                { 3, 1, "Moniteur QHD avec dalle IPS et taux de rafraîchissement de 144 Hz", "/images/ecran.jpg", true, "Écran 27 pouces", 349.99m, 10 },
                { 4, 1, "Casque à réduction de bruit active avec 30 heures d'autonomie", "/images/casque.jpg", true, "Casque audio Bluetooth", 129.50m, 10 },
                { 5, 1, "Webcam 1080p avec microphone intégré et couvercle de confidentialité", "/images/webcam.jpg", true, "Webcam HD", 59.00m, 10 },
                { 6, 1, "Support en aluminium réglable en hauteur et pliable", "/images/support.jpg", true, "Support pour ordinateur portable", 34.99m, 10 },
                { 7, 1, "Hub avec HDMI, ports USB-A, lecteur de cartes SD et recharge 100 W", "/images/hub.jpg", true, "Hub USB-C 7 en 1", 44.95m, 10 },
                { 8, 1, "Grand tapis antidérapant en tissu pour clavier et souris", "/images/tapis.jpg", true, "Tapis de bureau XL", 24.99m, 10 }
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
            name: "IX_Adresses_CompteId",
            table: "Adresses",
            column: "CompteId");

        migrationBuilder.CreateIndex(
            name: "IX_Commandes_PanierId",
            table: "Commandes",
            column: "PanierId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MethodePaiements_CompteId",
            table: "MethodePaiements",
            column: "CompteId");

        migrationBuilder.CreateIndex(
            name: "IX_Paniers_CompteId",
            table: "Paniers",
            column: "CompteId");

        migrationBuilder.CreateIndex(
            name: "IX_ProduitDansPaniers_PanierId",
            table: "ProduitDansPaniers",
            column: "PanierId");

        migrationBuilder.CreateIndex(
            name: "IX_ProduitDansPaniers_ProduitId",
            table: "ProduitDansPaniers",
            column: "ProduitId");

        migrationBuilder.CreateIndex(
            name: "IX_Produits_CategorieId",
            table: "Produits",
            column: "CategorieId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Adresses");

        migrationBuilder.DropTable(
            name: "Commandes");

        migrationBuilder.DropTable(
            name: "MethodePaiements");

        migrationBuilder.DropTable(
            name: "ProduitDansPaniers");

        migrationBuilder.DropTable(
            name: "Taxes");

        migrationBuilder.DropTable(
            name: "Paniers");

        migrationBuilder.DropTable(
            name: "Produits");

        migrationBuilder.DropTable(
            name: "Comptes");

        migrationBuilder.DropTable(
            name: "Categories");
    }
}
