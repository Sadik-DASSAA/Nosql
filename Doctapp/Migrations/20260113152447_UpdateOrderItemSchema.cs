using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrderItemSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SousTotalHT",
                table: "OrderItems",
                newName: "sousTotalHT");

            migrationBuilder.RenameColumn(
                name: "Quantite",
                table: "OrderItems",
                newName: "quantite");

            migrationBuilder.RenameColumn(
                name: "PrixUnitaireHT",
                table: "OrderItems",
                newName: "prixUnitaireHT");

            migrationBuilder.RenameColumn(
                name: "MedicamentId",
                table: "OrderItems",
                newName: "medicamentId");

            migrationBuilder.RenameColumn(
                name: "CommandeId",
                table: "OrderItems",
                newName: "commandeId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "OrderItems",
                newName: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "sousTotalHT",
                table: "OrderItems",
                newName: "SousTotalHT");

            migrationBuilder.RenameColumn(
                name: "quantite",
                table: "OrderItems",
                newName: "Quantite");

            migrationBuilder.RenameColumn(
                name: "prixUnitaireHT",
                table: "OrderItems",
                newName: "PrixUnitaireHT");

            migrationBuilder.RenameColumn(
                name: "medicamentId",
                table: "OrderItems",
                newName: "MedicamentId");

            migrationBuilder.RenameColumn(
                name: "commandeId",
                table: "OrderItems",
                newName: "CommandeId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "OrderItems",
                newName: "Id");
        }
    }
}
