using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserApp.Migrations
{
    /// <inheritdoc />
    public partial class RenameTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Renommer colonnes dans la table Evenements
            migrationBuilder.RenameColumn(
                name: "Ville",
                table: "Evenements",
                newName: "City");

            migrationBuilder.RenameColumn(
                name: "Prix",
                table: "Evenements",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "Titre",
                table: "Evenements",
                newName: "Title");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback (si jamais tu reviens en arrière)
            migrationBuilder.RenameColumn(
                name: "City",
                table: "Evenements",
                newName: "Ville");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Evenements",
                newName: "Prix");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Evenements",
                newName: "Titre");
        }
    }
}
