using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261204202641_AddCompte : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Telephone",
            table: "Comptes",
            type: "longtext",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int")
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.InsertData(
            table: "Comptes",
            columns: new[] { "Id", "Courriel", "MotDePasse", "Nom", "Telephone" },
            values: new object[,]
            {
                { 1, "maleblond@hotmail.fr", "marc123*", "MarcAntoine", "4188828636" },
                { 2, "simondrolet@hotmail.com", "simon123*", "Simon", "41098828636" },
                { 3, "juvadeboncoeur@hotmail.com", "julien123*", "Julien", "4188828626" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Comptes",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Comptes",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Comptes",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.AlterColumn<int>(
            name: "Telephone",
            table: "Comptes",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "longtext")
            .OldAnnotation("MySql:CharSet", "utf8mb4");
    }
}
