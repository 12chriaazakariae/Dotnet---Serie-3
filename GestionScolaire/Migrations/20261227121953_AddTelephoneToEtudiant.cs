using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionScolaire.Migrations
{
    /// <inheritdoc />
    public partial class AddTelephoneToEtudiant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Telephone",
                table: "Etudiants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Telephone",
                table: "Etudiants");
        }
    }
}
