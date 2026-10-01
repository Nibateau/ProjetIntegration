using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetIntegration.Migrations
{
    /// <inheritdoc />
    public partial class AddTableUserAndDBSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inscriptions_Activites_ID_Activite",
                table: "Inscriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_Inscriptions_Citoyens_ID_Citoyen",
                table: "Inscriptions");

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Identifiant = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MotDePasseHash = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_Inscriptions_Activites_ID_Activite",
                table: "Inscriptions",
                column: "ID_Activite",
                principalTable: "Activites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Inscriptions_Citoyens_ID_Citoyen",
                table: "Inscriptions",
                column: "ID_Citoyen",
                principalTable: "Citoyens",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inscriptions_Activites_ID_Activite",
                table: "Inscriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_Inscriptions_Citoyens_ID_Citoyen",
                table: "Inscriptions");

            migrationBuilder.DropTable(
                name: "Utilisateurs");

            migrationBuilder.AddForeignKey(
                name: "FK_Inscriptions_Activites_ID_Activite",
                table: "Inscriptions",
                column: "ID_Activite",
                principalTable: "Activites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Inscriptions_Citoyens_ID_Citoyen",
                table: "Inscriptions",
                column: "ID_Citoyen",
                principalTable: "Citoyens",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
