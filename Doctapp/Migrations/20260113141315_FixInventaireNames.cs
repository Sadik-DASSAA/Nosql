using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class FixInventaireNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "typeMouvement",
                table: "InventaireMouvements",
                newName: "type");

            migrationBuilder.RenameColumn(
                name: "dateMouvement",
                table: "InventaireMouvements",
                newName: "date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "type",
                table: "InventaireMouvements",
                newName: "typeMouvement");

            migrationBuilder.RenameColumn(
                name: "date",
                table: "InventaireMouvements",
                newName: "dateMouvement");
        }
    }
}
