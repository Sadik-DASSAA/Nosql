using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class FinalReferenceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nom",
                table: "TypeMedicaments",
                newName: "nom");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "TypeMedicaments",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TypeMedicaments",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Libelle",
                table: "ClassementMedicaments",
                newName: "libelle");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ClassementMedicaments",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Nom",
                table: "CategorieMedicaments",
                newName: "nom");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "CategorieMedicaments",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "CategorieMedicaments",
                newName: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "nom",
                table: "TypeMedicaments",
                newName: "Nom");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "TypeMedicaments",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "TypeMedicaments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "libelle",
                table: "ClassementMedicaments",
                newName: "Libelle");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "ClassementMedicaments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "nom",
                table: "CategorieMedicaments",
                newName: "Nom");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "CategorieMedicaments",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "CategorieMedicaments",
                newName: "Id");
        }
    }
}
