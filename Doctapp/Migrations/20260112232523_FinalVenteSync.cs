using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class FinalVenteSync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VenteId",
                table: "Paiements",
                newName: "venteId");

            migrationBuilder.RenameColumn(
                name: "TransactionId",
                table: "Paiements",
                newName: "transactionId");

            migrationBuilder.RenameColumn(
                name: "Montant",
                table: "Paiements",
                newName: "montant");

            migrationBuilder.RenameColumn(
                name: "DatePaiement",
                table: "Paiements",
                newName: "datePaiement");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Paiements",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "Factures",
                newName: "patientId");

            migrationBuilder.RenameColumn(
                name: "MontantTTC",
                table: "Factures",
                newName: "montantTTC");

            migrationBuilder.RenameColumn(
                name: "MontantHT",
                table: "Factures",
                newName: "montantHT");

            migrationBuilder.RenameColumn(
                name: "DateEmission",
                table: "Factures",
                newName: "dateEmission");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Factures",
                newName: "id");

            migrationBuilder.AddColumn<string>(
                name: "factureId",
                table: "Paiements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modePaiement",
                table: "Paiements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "statut",
                table: "Paiements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "patientId",
                table: "Factures",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "statut",
                table: "Factures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "venteId",
                table: "Factures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "InventaireMouvements",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    inventaireId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    quantite = table.Column<int>(type: "int", nullable: false),
                    reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dateMouvement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    auteurId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    typeMouvement = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventaireMouvements", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventaireMouvements");

            migrationBuilder.DropColumn(
                name: "factureId",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "modePaiement",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "statut",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "statut",
                table: "Factures");

            migrationBuilder.DropColumn(
                name: "venteId",
                table: "Factures");

            migrationBuilder.RenameColumn(
                name: "venteId",
                table: "Paiements",
                newName: "VenteId");

            migrationBuilder.RenameColumn(
                name: "transactionId",
                table: "Paiements",
                newName: "TransactionId");

            migrationBuilder.RenameColumn(
                name: "montant",
                table: "Paiements",
                newName: "Montant");

            migrationBuilder.RenameColumn(
                name: "datePaiement",
                table: "Paiements",
                newName: "DatePaiement");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Paiements",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "patientId",
                table: "Factures",
                newName: "PatientId");

            migrationBuilder.RenameColumn(
                name: "montantTTC",
                table: "Factures",
                newName: "MontantTTC");

            migrationBuilder.RenameColumn(
                name: "montantHT",
                table: "Factures",
                newName: "MontantHT");

            migrationBuilder.RenameColumn(
                name: "dateEmission",
                table: "Factures",
                newName: "DateEmission");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Factures",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "PatientId",
                table: "Factures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
