using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261208171803_HashPasswords : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Comptes",
            keyColumn: "Id",
            keyValue: 1,
            column: "MotDePasse",
            value: "E53B83356FA3689EF7AC96487C7B06B23ADE376001A9DC6C9D5A6EF45AC919A2");

        migrationBuilder.UpdateData(
            table: "Comptes",
            keyColumn: "Id",
            keyValue: 2,
            column: "MotDePasse",
            value: "5B5A9EB960BC42F4F045F98092E915B1A5BABDD12E5B7A5987A507E23F54FC74");

        migrationBuilder.UpdateData(
            table: "Comptes",
            keyColumn: "Id",
            keyValue: 3,
            column: "MotDePasse",
            value: "731D10447FBA910CB642D033E5410BDBC190E5EFE6DCDA3011A433BAC312E9B3");

        migrationBuilder.UpdateData(
            table: "Taxes",
            keyColumn: "Id",
            keyValue: 1,
            column: "Taux",
            value: 0.050000000000000003);

        migrationBuilder.UpdateData(
            table: "Taxes",
            keyColumn: "Id",
            keyValue: 2,
            column: "Taux",
            value: 0.099750000000000005);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Comptes",
            keyColumn: "Id",
            keyValue: 1,
            column: "MotDePasse",
            value: "marc123*");

        migrationBuilder.UpdateData(
            table: "Comptes",
            keyColumn: "Id",
            keyValue: 2,
            column: "MotDePasse",
            value: "simon123*");

        migrationBuilder.UpdateData(
            table: "Comptes",
            keyColumn: "Id",
            keyValue: 3,
            column: "MotDePasse",
            value: "julien123*");

        migrationBuilder.UpdateData(
            table: "Taxes",
            keyColumn: "Id",
            keyValue: 1,
            column: "Taux",
            value: 0.5);

        migrationBuilder.UpdateData(
            table: "Taxes",
            keyColumn: "Id",
            keyValue: 2,
            column: "Taux",
            value: 0.97499999999999998);
    }
}
