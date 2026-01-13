using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class AddCmdRetourVent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VenteId",
                table: "CmdRetourVents",
                newName: "venteId");

            migrationBuilder.RenameColumn(
                name: "RetourId",
                table: "CmdRetourVents",
                newName: "retourId");

            migrationBuilder.RenameColumn(
                name: "DateCreation",
                table: "CmdRetourVents",
                newName: "dateCreation");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "CmdRetourVents",
                newName: "id");

            migrationBuilder.AddColumn<string>(
                name: "statut",
                table: "CmdRetourVents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "statut",
                table: "CmdRetourVents");

            migrationBuilder.RenameColumn(
                name: "venteId",
                table: "CmdRetourVents",
                newName: "VenteId");

            migrationBuilder.RenameColumn(
                name: "retourId",
                table: "CmdRetourVents",
                newName: "RetourId");

            migrationBuilder.RenameColumn(
                name: "dateCreation",
                table: "CmdRetourVents",
                newName: "DateCreation");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "CmdRetourVents",
                newName: "Id");
        }
    }
}
