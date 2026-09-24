using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetIntegration.Migrations
{
    /// <inheritdoc />
    public partial class AddTableUser : Migration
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

            migrationBuilder.AlterColumn<string>(
                name: "Courriel",
                table: "Citoyens",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Citoyens_Courriel",
                table: "Citoyens",
                column: "Courriel",
                unique: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inscriptions_Activites_ID_Activite",
                table: "Inscriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_Inscriptions_Citoyens_ID_Citoyen",
                table: "Inscriptions");

            migrationBuilder.DropIndex(
                name: "IX_Citoyens_Courriel",
                table: "Citoyens");

            migrationBuilder.AlterColumn<string>(
                name: "Courriel",
                table: "Citoyens",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(150)",
                oldMaxLength: 150)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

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
    }
}
