using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class FixOrderAndAddRetour : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_CommandeClients_CommandeClientId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_RetourItems_RetourFournisseurs_RetourFournisseurId",
                table: "RetourItems");

            migrationBuilder.RenameColumn(
                name: "RetourFournisseurId",
                table: "RetourItems",
                newName: "RetourFournisseurid");

            migrationBuilder.RenameIndex(
                name: "IX_RetourItems_RetourFournisseurId",
                table: "RetourItems",
                newName: "IX_RetourItems_RetourFournisseurid");

            migrationBuilder.RenameColumn(
                name: "Statut",
                table: "RetourFournisseurs",
                newName: "statut");

            migrationBuilder.RenameColumn(
                name: "PharmacieId",
                table: "RetourFournisseurs",
                newName: "pharmacieId");

            migrationBuilder.RenameColumn(
                name: "FournisseurId",
                table: "RetourFournisseurs",
                newName: "fournisseurId");

            migrationBuilder.RenameColumn(
                name: "DateCreation",
                table: "RetourFournisseurs",
                newName: "dateCreation");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RetourFournisseurs",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "CommandeClientId",
                table: "OrderItems",
                newName: "CommandeClientid");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_CommandeClientId",
                table: "OrderItems",
                newName: "IX_OrderItems_CommandeClientid");

            migrationBuilder.RenameColumn(
                name: "PharmacieId",
                table: "CommandeClients",
                newName: "pharmacieId");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "CommandeClients",
                newName: "patientId");

            migrationBuilder.RenameColumn(
                name: "OrdonnanceId",
                table: "CommandeClients",
                newName: "ordonnanceId");

            migrationBuilder.RenameColumn(
                name: "MontantTotalTTC",
                table: "CommandeClients",
                newName: "montantTotalTTC");

            migrationBuilder.RenameColumn(
                name: "MontantTotalHT",
                table: "CommandeClients",
                newName: "montantTotalHT");

            migrationBuilder.RenameColumn(
                name: "DateCommande",
                table: "CommandeClients",
                newName: "dateCommande");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "CommandeClients",
                newName: "id");

            migrationBuilder.AddColumn<string>(
                name: "motif",
                table: "RetourFournisseurs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "ordonnanceId",
                table: "CommandeClients",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "modeLivraison",
                table: "CommandeClients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "statut",
                table: "CommandeClients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_CommandeClients_CommandeClientid",
                table: "OrderItems",
                column: "CommandeClientid",
                principalTable: "CommandeClients",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_RetourItems_RetourFournisseurs_RetourFournisseurid",
                table: "RetourItems",
                column: "RetourFournisseurid",
                principalTable: "RetourFournisseurs",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_CommandeClients_CommandeClientid",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_RetourItems_RetourFournisseurs_RetourFournisseurid",
                table: "RetourItems");

            migrationBuilder.DropColumn(
                name: "motif",
                table: "RetourFournisseurs");

            migrationBuilder.DropColumn(
                name: "modeLivraison",
                table: "CommandeClients");

            migrationBuilder.DropColumn(
                name: "statut",
                table: "CommandeClients");

            migrationBuilder.RenameColumn(
                name: "RetourFournisseurid",
                table: "RetourItems",
                newName: "RetourFournisseurId");

            migrationBuilder.RenameIndex(
                name: "IX_RetourItems_RetourFournisseurid",
                table: "RetourItems",
                newName: "IX_RetourItems_RetourFournisseurId");

            migrationBuilder.RenameColumn(
                name: "statut",
                table: "RetourFournisseurs",
                newName: "Statut");

            migrationBuilder.RenameColumn(
                name: "pharmacieId",
                table: "RetourFournisseurs",
                newName: "PharmacieId");

            migrationBuilder.RenameColumn(
                name: "fournisseurId",
                table: "RetourFournisseurs",
                newName: "FournisseurId");

            migrationBuilder.RenameColumn(
                name: "dateCreation",
                table: "RetourFournisseurs",
                newName: "DateCreation");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "RetourFournisseurs",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CommandeClientid",
                table: "OrderItems",
                newName: "CommandeClientId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_CommandeClientid",
                table: "OrderItems",
                newName: "IX_OrderItems_CommandeClientId");

            migrationBuilder.RenameColumn(
                name: "pharmacieId",
                table: "CommandeClients",
                newName: "PharmacieId");

            migrationBuilder.RenameColumn(
                name: "patientId",
                table: "CommandeClients",
                newName: "PatientId");

            migrationBuilder.RenameColumn(
                name: "ordonnanceId",
                table: "CommandeClients",
                newName: "OrdonnanceId");

            migrationBuilder.RenameColumn(
                name: "montantTotalTTC",
                table: "CommandeClients",
                newName: "MontantTotalTTC");

            migrationBuilder.RenameColumn(
                name: "montantTotalHT",
                table: "CommandeClients",
                newName: "MontantTotalHT");

            migrationBuilder.RenameColumn(
                name: "dateCommande",
                table: "CommandeClients",
                newName: "DateCommande");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "CommandeClients",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "OrdonnanceId",
                table: "CommandeClients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_CommandeClients_CommandeClientId",
                table: "OrderItems",
                column: "CommandeClientId",
                principalTable: "CommandeClients",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RetourItems_RetourFournisseurs_RetourFournisseurId",
                table: "RetourItems",
                column: "RetourFournisseurId",
                principalTable: "RetourFournisseurs",
                principalColumn: "Id");
        }
    }
}
