using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VenteId",
                table: "Invoices",
                newName: "venteId");

            migrationBuilder.RenameColumn(
                name: "TotalTTC",
                table: "Invoices",
                newName: "totalTTC");

            migrationBuilder.RenameColumn(
                name: "TotalHT",
                table: "Invoices",
                newName: "totalHT");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "Invoices",
                newName: "patientId");

            migrationBuilder.RenameColumn(
                name: "PaiementId",
                table: "Invoices",
                newName: "paiementId");

            migrationBuilder.RenameColumn(
                name: "DateEmission",
                table: "Invoices",
                newName: "dateEmission");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Invoices",
                newName: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "venteId",
                table: "Invoices",
                newName: "VenteId");

            migrationBuilder.RenameColumn(
                name: "totalTTC",
                table: "Invoices",
                newName: "TotalTTC");

            migrationBuilder.RenameColumn(
                name: "totalHT",
                table: "Invoices",
                newName: "TotalHT");

            migrationBuilder.RenameColumn(
                name: "patientId",
                table: "Invoices",
                newName: "PatientId");

            migrationBuilder.RenameColumn(
                name: "paiementId",
                table: "Invoices",
                newName: "PaiementId");

            migrationBuilder.RenameColumn(
                name: "dateEmission",
                table: "Invoices",
                newName: "DateEmission");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Invoices",
                newName: "Id");
        }
    }
}
