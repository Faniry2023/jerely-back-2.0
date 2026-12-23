using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jerely_api.Migrations
{
    /// <inheritdoc />
    public partial class savenewplateforminbd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Utilisateur");

            migrationBuilder.DropColumn(
                name: "Icon",
                table: "Plateforme");

            migrationBuilder.RenameColumn(
                name: "Sous_nom_plateforme",
                table: "Plateforme",
                newName: "Slug");

            migrationBuilder.RenameColumn(
                name: "Slogon",
                table: "Plateforme",
                newName: "Pl_type");

            migrationBuilder.RenameColumn(
                name: "Second_logo",
                table: "Plateforme",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Nom_plateforme",
                table: "Plateforme",
                newName: "Id_client");

            migrationBuilder.RenameColumn(
                name: "Logo",
                table: "Plateforme",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "Id_login",
                table: "Plateforme",
                newName: "Compagny_name");

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Plateforme",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Statut",
                table: "Plateforme",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "Update_at",
                table: "Plateforme",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "PlateformeConfiguration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id_plateform = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Favicon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Primary_color = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Secondary_color = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Background = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Theme = table.Column<bool>(type: "bit", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timezone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlateformeConfiguration", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductConfiguration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id_plateforme = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Is_photo = table.Column<bool>(type: "bit", nullable: false),
                    Nombre_photo = table.Column<int>(type: "int", nullable: false),
                    Mode_paiemnt = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductConfiguration", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UtilisateurConfiguration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id_plateform = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Is_photo = table.Column<bool>(type: "bit", nullable: false),
                    Type_user = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UtilisateurConfiguration", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlateformeConfiguration");

            migrationBuilder.DropTable(
                name: "ProductConfiguration");

            migrationBuilder.DropTable(
                name: "UtilisateurConfiguration");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Plateforme");

            migrationBuilder.DropColumn(
                name: "Statut",
                table: "Plateforme");

            migrationBuilder.DropColumn(
                name: "Update_at",
                table: "Plateforme");

            migrationBuilder.RenameColumn(
                name: "Slug",
                table: "Plateforme",
                newName: "Sous_nom_plateforme");

            migrationBuilder.RenameColumn(
                name: "Pl_type",
                table: "Plateforme",
                newName: "Slogon");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Plateforme",
                newName: "Second_logo");

            migrationBuilder.RenameColumn(
                name: "Id_client",
                table: "Plateforme",
                newName: "Nom_plateforme");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Plateforme",
                newName: "Logo");

            migrationBuilder.RenameColumn(
                name: "Compagny_name",
                table: "Plateforme",
                newName: "Id_login");

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "Plateforme",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Utilisateur",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Id_login = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Id_plateforme = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateur", x => x.Id);
                });
        }
    }
}
