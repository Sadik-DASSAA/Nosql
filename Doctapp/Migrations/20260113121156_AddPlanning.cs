using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanning : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MedecinId",
                table: "Plannings",
                newName: "medecinId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Plannings",
                newName: "id");

            migrationBuilder.CreateTable(
                name: "PlageHoraire",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Debut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Fin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstLibre = table.Column<bool>(type: "bit", nullable: false),
                    Planningid = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlageHoraire", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlageHoraire_Plannings_Planningid",
                        column: x => x.Planningid,
                        principalTable: "Plannings",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlageHoraire_Planningid",
                table: "PlageHoraire",
                column: "Planningid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlageHoraire");

            migrationBuilder.RenameColumn(
                name: "medecinId",
                table: "Plannings",
                newName: "MedecinId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Plannings",
                newName: "Id");
        }
    }
}
