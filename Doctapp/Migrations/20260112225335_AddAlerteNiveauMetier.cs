using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class AddAlerteNiveauMetier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PharmacieId",
                table: "AlerteStocks",
                newName: "pharmacieId");

            migrationBuilder.RenameColumn(
                name: "Message",
                table: "AlerteStocks",
                newName: "message");

            migrationBuilder.RenameColumn(
                name: "MedicamentId",
                table: "AlerteStocks",
                newName: "medicamentId");

            migrationBuilder.RenameColumn(
                name: "DateResolution",
                table: "AlerteStocks",
                newName: "dateResolution");

            migrationBuilder.RenameColumn(
                name: "DateAlerte",
                table: "AlerteStocks",
                newName: "dateAlerte");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "AlerteStocks",
                newName: "id");

            migrationBuilder.AlterColumn<DateTime>(
                name: "dateResolution",
                table: "AlerteStocks",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "niveau",
                table: "AlerteStocks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "niveau",
                table: "AlerteStocks");

            migrationBuilder.RenameColumn(
                name: "pharmacieId",
                table: "AlerteStocks",
                newName: "PharmacieId");

            migrationBuilder.RenameColumn(
                name: "message",
                table: "AlerteStocks",
                newName: "Message");

            migrationBuilder.RenameColumn(
                name: "medicamentId",
                table: "AlerteStocks",
                newName: "MedicamentId");

            migrationBuilder.RenameColumn(
                name: "dateResolution",
                table: "AlerteStocks",
                newName: "DateResolution");

            migrationBuilder.RenameColumn(
                name: "dateAlerte",
                table: "AlerteStocks",
                newName: "DateAlerte");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AlerteStocks",
                newName: "Id");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateResolution",
                table: "AlerteStocks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
