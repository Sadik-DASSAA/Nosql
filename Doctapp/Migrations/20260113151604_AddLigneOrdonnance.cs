using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class AddLigneOrdonnance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_LigneOrdonnances",
                table: "LigneOrdonnances");

            migrationBuilder.RenameTable(
                name: "LigneOrdonnances",
                newName: "LigneOrdonnance");

            migrationBuilder.RenameColumn(
                name: "Quantite",
                table: "LigneOrdonnance",
                newName: "quantite");

            migrationBuilder.RenameColumn(
                name: "PrixEstimeHT",
                table: "LigneOrdonnance",
                newName: "prixEstimeHT");

            migrationBuilder.RenameColumn(
                name: "Posologie",
                table: "LigneOrdonnance",
                newName: "posologie");

            migrationBuilder.RenameColumn(
                name: "OrdonnanceId",
                table: "LigneOrdonnance",
                newName: "ordonnanceId");

            migrationBuilder.RenameColumn(
                name: "MedicamentId",
                table: "LigneOrdonnance",
                newName: "medicamentId");

            migrationBuilder.RenameColumn(
                name: "Instructions",
                table: "LigneOrdonnance",
                newName: "instructions");

            migrationBuilder.RenameColumn(
                name: "Forme",
                table: "LigneOrdonnance",
                newName: "forme");

            migrationBuilder.RenameColumn(
                name: "EstSubstituable",
                table: "LigneOrdonnance",
                newName: "estSubstituable");

            migrationBuilder.RenameColumn(
                name: "DureeJours",
                table: "LigneOrdonnance",
                newName: "dureeJours");

            migrationBuilder.RenameColumn(
                name: "Dosage",
                table: "LigneOrdonnance",
                newName: "dosage");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "LigneOrdonnance",
                newName: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LigneOrdonnance",
                table: "LigneOrdonnance",
                column: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_LigneOrdonnance",
                table: "LigneOrdonnance");

            migrationBuilder.RenameTable(
                name: "LigneOrdonnance",
                newName: "LigneOrdonnances");

            migrationBuilder.RenameColumn(
                name: "quantite",
                table: "LigneOrdonnances",
                newName: "Quantite");

            migrationBuilder.RenameColumn(
                name: "prixEstimeHT",
                table: "LigneOrdonnances",
                newName: "PrixEstimeHT");

            migrationBuilder.RenameColumn(
                name: "posologie",
                table: "LigneOrdonnances",
                newName: "Posologie");

            migrationBuilder.RenameColumn(
                name: "ordonnanceId",
                table: "LigneOrdonnances",
                newName: "OrdonnanceId");

            migrationBuilder.RenameColumn(
                name: "medicamentId",
                table: "LigneOrdonnances",
                newName: "MedicamentId");

            migrationBuilder.RenameColumn(
                name: "instructions",
                table: "LigneOrdonnances",
                newName: "Instructions");

            migrationBuilder.RenameColumn(
                name: "forme",
                table: "LigneOrdonnances",
                newName: "Forme");

            migrationBuilder.RenameColumn(
                name: "estSubstituable",
                table: "LigneOrdonnances",
                newName: "EstSubstituable");

            migrationBuilder.RenameColumn(
                name: "dureeJours",
                table: "LigneOrdonnances",
                newName: "DureeJours");

            migrationBuilder.RenameColumn(
                name: "dosage",
                table: "LigneOrdonnances",
                newName: "Dosage");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "LigneOrdonnances",
                newName: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LigneOrdonnances",
                table: "LigneOrdonnances",
                column: "Id");
        }
    }
}
