using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doctapp.Migrations
{
    /// <inheritdoc />
    public partial class FixChatMessageSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "items",
                table: "CommandeFournisseurs");

            migrationBuilder.AddColumn<string>(
                name: "CommandeFournisseurid",
                table: "OrderItems",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Teleconsultations",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    rendezVousId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    patientId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    medecinId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    scheduledAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    startedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    endedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    videoCallLink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    recordingUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    aiAssistanceEnabled = table.Column<bool>(type: "bit", nullable: false),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teleconsultations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    teleconsultationId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    senderId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    senderRole = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    contentType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.id);
                    table.ForeignKey(
                        name: "FK_ChatMessages_Teleconsultations_teleconsultationId",
                        column: x => x.teleconsultationId,
                        principalTable: "Teleconsultations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_CommandeFournisseurid",
                table: "OrderItems",
                column: "CommandeFournisseurid");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_teleconsultationId",
                table: "ChatMessages",
                column: "teleconsultationId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_CommandeFournisseurs_CommandeFournisseurid",
                table: "OrderItems",
                column: "CommandeFournisseurid",
                principalTable: "CommandeFournisseurs",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_CommandeFournisseurs_CommandeFournisseurid",
                table: "OrderItems");

            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropTable(
                name: "Teleconsultations");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_CommandeFournisseurid",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "CommandeFournisseurid",
                table: "OrderItems");

            migrationBuilder.AddColumn<string>(
                name: "items",
                table: "CommandeFournisseurs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
