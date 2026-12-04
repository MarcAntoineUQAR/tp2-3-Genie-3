using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261204205523_AddPaiement : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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

        migrationBuilder.InsertData(
            table: "MethodePaiements",
            columns: new[] { "Id", "CVV", "CompteId", "Nom", "Pin", "Type", "dateExpiration" },
            values: new object[,]
            {
                { 1, 988, 1, "MarcAntoine Leblond", "1232 1211 8494 9022", "Debit", "01/27" },
                { 2, 931, 2, "Simon Drolet", "1232 1211 8494 9032", "Credit", "01/27" },
                { 3, 822, 3, "Julien Vadeboncoeur", "1232 1211 8494 9032", "Debit", "09/11" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_MethodePaiements_CompteId",
            table: "MethodePaiements",
            column: "CompteId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MethodePaiements");
    }
}
