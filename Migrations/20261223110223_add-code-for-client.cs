using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jerely_api.Migrations
{
    /// <inheritdoc />
    public partial class addcodeforclient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Plateforme",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "Plateforme");
        }
    }
}
