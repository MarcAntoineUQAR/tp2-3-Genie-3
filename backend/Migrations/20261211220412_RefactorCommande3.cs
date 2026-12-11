using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261211220412_RefactorCommande3 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 2,
            column: "DateLivraison",
            value: null);

        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 5,
            column: "NumeroSuivi",
            value: "987654321");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 2,
            column: "DateLivraison",
            value: new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Commandes",
            keyColumn: "Id",
            keyValue: 5,
            column: "NumeroSuivi",
            value: "CA987654321");
    }
}
