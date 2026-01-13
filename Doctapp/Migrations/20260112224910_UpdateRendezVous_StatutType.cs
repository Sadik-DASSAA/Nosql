using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRendezVous_StatutType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VenteRef",
                table: "Ventes",
                newName: "venteRef");

            migrationBuilder.RenameColumn(
                name: "PharmacieId",
                table: "Ventes",
                newName: "pharmacieId");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "Ventes",
                newName: "patientId");

            migrationBuilder.RenameColumn(
                name: "MontantTTC",
                table: "Ventes",
                newName: "montantTTC");

            migrationBuilder.RenameColumn(
                name: "MontantHT",
                table: "Ventes",
                newName: "montantHT");

            migrationBuilder.RenameColumn(
                name: "ModePaiement",
                table: "Ventes",
                newName: "modePaiement");

            migrationBuilder.RenameColumn(
                name: "DateVente",
                table: "Ventes",
                newName: "dateVente");

            migrationBuilder.RenameColumn(
                name: "CommandeClientId",
                table: "Ventes",
                newName: "commandeClientId");

            migrationBuilder.RenameColumn(
                name: "CaissierId",
                table: "Ventes",
                newName: "caissierId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Ventes",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "RendezVous",
                newName: "patientId");

            migrationBuilder.RenameColumn(
                name: "Motif",
                table: "RendezVous",
                newName: "motif");

            migrationBuilder.RenameColumn(
                name: "MedecinId",
                table: "RendezVous",
                newName: "medecinId");

            migrationBuilder.RenameColumn(
                name: "DureeMinutes",
                table: "RendezVous",
                newName: "dureeMinutes");

            migrationBuilder.RenameColumn(
                name: "DateHeure",
                table: "RendezVous",
                newName: "dateHeure");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RendezVous",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SeuilAlerte",
                table: "Inventaires",
                newName: "seuilAlerte");

            migrationBuilder.RenameColumn(
                name: "QuantiteActuelle",
                table: "Inventaires",
                newName: "quantiteActuelle");

            migrationBuilder.RenameColumn(
                name: "PharmacieId",
                table: "Inventaires",
                newName: "pharmacieId");

            migrationBuilder.RenameColumn(
                name: "MedicamentId",
                table: "Inventaires",
                newName: "medicamentId");

            migrationBuilder.RenameColumn(
                name: "Emplacement",
                table: "Inventaires",
                newName: "emplacement");

            migrationBuilder.RenameColumn(
                name: "DateDernierMouvement",
                table: "Inventaires",
                newName: "dateDernierMouvement");

            migrationBuilder.AlterColumn<string>(
                name: "commandeClientId",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "statut",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "statut",
                table: "RendezVous",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "type",
                table: "RendezVous",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "LigneVente",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    medicamentId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    quantite = table.Column<int>(type: "int", nullable: false),
                    prixUnitaireHT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Venteid = table.Column<string>(type: "nvarchar(450)", nullable: true)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LigneVente");

            migrationBuilder.DropColumn(
                name: "statut",
                table: "Ventes");

            migrationBuilder.DropColumn(
                name: "statut",
                table: "RendezVous");

            migrationBuilder.DropColumn(
                name: "type",
                table: "RendezVous");

            migrationBuilder.RenameColumn(
                name: "venteRef",
                table: "Ventes",
                newName: "VenteRef");

            migrationBuilder.RenameColumn(
                name: "pharmacieId",
                table: "Ventes",
                newName: "PharmacieId");

            migrationBuilder.RenameColumn(
                name: "patientId",
                table: "Ventes",
                newName: "PatientId");

            migrationBuilder.RenameColumn(
                name: "montantTTC",
                table: "Ventes",
                newName: "MontantTTC");

            migrationBuilder.RenameColumn(
                name: "montantHT",
                table: "Ventes",
                newName: "MontantHT");

            migrationBuilder.RenameColumn(
                name: "modePaiement",
                table: "Ventes",
                newName: "ModePaiement");

            migrationBuilder.RenameColumn(
                name: "dateVente",
                table: "Ventes",
                newName: "DateVente");

            migrationBuilder.RenameColumn(
                name: "commandeClientId",
                table: "Ventes",
                newName: "CommandeClientId");

            migrationBuilder.RenameColumn(
                name: "caissierId",
                table: "Ventes",
                newName: "CaissierId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Ventes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "patientId",
                table: "RendezVous",
                newName: "PatientId");

            migrationBuilder.RenameColumn(
                name: "motif",
                table: "RendezVous",
                newName: "Motif");

            migrationBuilder.RenameColumn(
                name: "medecinId",
                table: "RendezVous",
                newName: "MedecinId");

            migrationBuilder.RenameColumn(
                name: "dureeMinutes",
                table: "RendezVous",
                newName: "DureeMinutes");

            migrationBuilder.RenameColumn(
                name: "dateHeure",
                table: "RendezVous",
                newName: "DateHeure");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "RendezVous",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "seuilAlerte",
                table: "Inventaires",
                newName: "SeuilAlerte");

            migrationBuilder.RenameColumn(
                name: "quantiteActuelle",
                table: "Inventaires",
                newName: "QuantiteActuelle");

            migrationBuilder.RenameColumn(
                name: "pharmacieId",
                table: "Inventaires",
                newName: "PharmacieId");

            migrationBuilder.RenameColumn(
                name: "medicamentId",
                table: "Inventaires",
                newName: "MedicamentId");

            migrationBuilder.RenameColumn(
                name: "emplacement",
                table: "Inventaires",
                newName: "Emplacement");

            migrationBuilder.RenameColumn(
                name: "dateDernierMouvement",
                table: "Inventaires",
                newName: "DateDernierMouvement");

            migrationBuilder.AlterColumn<string>(
                name: "CommandeClientId",
                table: "Ventes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
