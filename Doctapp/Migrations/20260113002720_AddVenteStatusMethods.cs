using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class AddVenteStatusMethods : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LigneVente");

            migrationBuilder.DropColumn(
                name: "commandeClientId",
                table: "Ventes");

            migrationBuilder.RenameColumn(
                name: "statut",
                table: "Ventes",
                newName: "statutVente");

            migrationBuilder.RenameColumn(
                name: "VenteId",
                table: "VenteItems",
                newName: "venteId");

            migrationBuilder.RenameColumn(
                name: "SousTotalHT",
                table: "VenteItems",
                newName: "sousTotalHT");

            migrationBuilder.RenameColumn(
                name: "Quantite",
                table: "VenteItems",
                newName: "quantite");

            migrationBuilder.RenameColumn(
                name: "PrixUnitaireHT",
                table: "VenteItems",
                newName: "prixUnitaireHT");

            migrationBuilder.RenameColumn(
                name: "MedicamentId",
                table: "VenteItems",
                newName: "medicamentId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VenteItems",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SourceId",
                table: "Retours",
                newName: "sourceId");

            migrationBuilder.RenameColumn(
                name: "Reference",
                table: "Retours",
                newName: "reference");

            migrationBuilder.RenameColumn(
                name: "PharmacieId",
                table: "Retours",
                newName: "pharmacieId");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "Retours",
                newName: "patientId");

            migrationBuilder.RenameColumn(
                name: "Motif",
                table: "Retours",
                newName: "motif");

            migrationBuilder.RenameColumn(
                name: "MontantRemiseTTC",
                table: "Retours",
                newName: "montantRemiseTTC");

            migrationBuilder.RenameColumn(
                name: "MontantRemiseHT",
                table: "Retours",
                newName: "montantRemiseHT");

            migrationBuilder.RenameColumn(
                name: "DateRetour",
                table: "Retours",
                newName: "dateRetour");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Retours",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SousTotalHT",
                table: "RetourItems",
                newName: "sousTotalHT");

            migrationBuilder.RenameColumn(
                name: "RetourId",
                table: "RetourItems",
                newName: "retourId");

            migrationBuilder.RenameColumn(
                name: "RaisonDetail",
                table: "RetourItems",
                newName: "raisonDetail");

            migrationBuilder.RenameColumn(
                name: "Quantite",
                table: "RetourItems",
                newName: "quantite");

            migrationBuilder.RenameColumn(
                name: "PrixUnitaireHT",
                table: "RetourItems",
                newName: "prixUnitaireHT");

            migrationBuilder.RenameColumn(
                name: "MedicamentId",
                table: "RetourItems",
                newName: "medicamentId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RetourItems",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RetourId",
                table: "Remboursements",
                newName: "retourId");

            migrationBuilder.RenameColumn(
                name: "PaiementId",
                table: "Remboursements",
                newName: "paiementId");

            migrationBuilder.RenameColumn(
                name: "Montant",
                table: "Remboursements",
                newName: "montant");

            migrationBuilder.RenameColumn(
                name: "DateRemboursement",
                table: "Remboursements",
                newName: "dateRemboursement");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Remboursements",
                newName: "id");

            migrationBuilder.AlterColumn<string>(
                name: "venteRef",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "pharmacieId",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "patientId",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "modePaiement",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "caissierId",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "venteId",
                table: "VenteItems",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "reference",
                table: "Retours",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "sourceType",
                table: "Retours",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "statut",
                table: "Retours",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "retourId",
                table: "RetourItems",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "etatProduit",
                table: "RetourItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "methode",
                table: "Remboursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "statut",
                table: "Remboursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_VenteItems_venteId",
                table: "VenteItems",
                column: "venteId");

            migrationBuilder.CreateIndex(
                name: "IX_RetourItems_retourId",
                table: "RetourItems",
                column: "retourId");

            migrationBuilder.AddForeignKey(
                name: "FK_RetourItems_Retours_retourId",
                table: "RetourItems",
                column: "retourId",
                principalTable: "Retours",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VenteItems_Ventes_venteId",
                table: "VenteItems",
                column: "venteId",
                principalTable: "Ventes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RetourItems_Retours_retourId",
                table: "RetourItems");

            migrationBuilder.DropForeignKey(
                name: "FK_VenteItems_Ventes_venteId",
                table: "VenteItems");

            migrationBuilder.DropIndex(
                name: "IX_VenteItems_venteId",
                table: "VenteItems");

            migrationBuilder.DropIndex(
                name: "IX_RetourItems_retourId",
                table: "RetourItems");

            migrationBuilder.DropColumn(
                name: "sourceType",
                table: "Retours");

            migrationBuilder.DropColumn(
                name: "statut",
                table: "Retours");

            migrationBuilder.DropColumn(
                name: "etatProduit",
                table: "RetourItems");

            migrationBuilder.DropColumn(
                name: "methode",
                table: "Remboursements");

            migrationBuilder.DropColumn(
                name: "statut",
                table: "Remboursements");

            migrationBuilder.RenameColumn(
                name: "statutVente",
                table: "Ventes",
                newName: "statut");

            migrationBuilder.RenameColumn(
                name: "venteId",
                table: "VenteItems",
                newName: "VenteId");

            migrationBuilder.RenameColumn(
                name: "sousTotalHT",
                table: "VenteItems",
                newName: "SousTotalHT");

            migrationBuilder.RenameColumn(
                name: "quantite",
                table: "VenteItems",
                newName: "Quantite");

            migrationBuilder.RenameColumn(
                name: "prixUnitaireHT",
                table: "VenteItems",
                newName: "PrixUnitaireHT");

            migrationBuilder.RenameColumn(
                name: "medicamentId",
                table: "VenteItems",
                newName: "MedicamentId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "VenteItems",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "sourceId",
                table: "Retours",
                newName: "SourceId");

            migrationBuilder.RenameColumn(
                name: "reference",
                table: "Retours",
                newName: "Reference");

            migrationBuilder.RenameColumn(
                name: "pharmacieId",
                table: "Retours",
                newName: "PharmacieId");

            migrationBuilder.RenameColumn(
                name: "patientId",
                table: "Retours",
                newName: "PatientId");

            migrationBuilder.RenameColumn(
                name: "motif",
                table: "Retours",
                newName: "Motif");

            migrationBuilder.RenameColumn(
                name: "montantRemiseTTC",
                table: "Retours",
                newName: "MontantRemiseTTC");

            migrationBuilder.RenameColumn(
                name: "montantRemiseHT",
                table: "Retours",
                newName: "MontantRemiseHT");

            migrationBuilder.RenameColumn(
                name: "dateRetour",
                table: "Retours",
                newName: "DateRetour");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Retours",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "sousTotalHT",
                table: "RetourItems",
                newName: "SousTotalHT");

            migrationBuilder.RenameColumn(
                name: "retourId",
                table: "RetourItems",
                newName: "RetourId");

            migrationBuilder.RenameColumn(
                name: "raisonDetail",
                table: "RetourItems",
                newName: "RaisonDetail");

            migrationBuilder.RenameColumn(
                name: "quantite",
                table: "RetourItems",
                newName: "Quantite");

            migrationBuilder.RenameColumn(
                name: "prixUnitaireHT",
                table: "RetourItems",
                newName: "PrixUnitaireHT");

            migrationBuilder.RenameColumn(
                name: "medicamentId",
                table: "RetourItems",
                newName: "MedicamentId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "RetourItems",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "retourId",
                table: "Remboursements",
                newName: "RetourId");

            migrationBuilder.RenameColumn(
                name: "paiementId",
                table: "Remboursements",
                newName: "PaiementId");

            migrationBuilder.RenameColumn(
                name: "montant",
                table: "Remboursements",
                newName: "Montant");

            migrationBuilder.RenameColumn(
                name: "dateRemboursement",
                table: "Remboursements",
                newName: "DateRemboursement");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Remboursements",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "venteRef",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "pharmacieId",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "patientId",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "modePaiement",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "caissierId",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "commandeClientId",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VenteId",
                table: "VenteItems",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Reference",
                table: "Retours",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RetourId",
                table: "RetourItems",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "LigneVente",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Venteid = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    medicamentId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    prixUnitaireHT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    quantite = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LigneVente", x => x.id);
                    table.ForeignKey(
                        name: "FK_LigneVente_Ventes_Venteid",
                        column: x => x.Venteid,
                        principalTable: "Ventes",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LigneVente_Venteid",
                table: "LigneVente",
                column: "Venteid");
        }
    }
}
