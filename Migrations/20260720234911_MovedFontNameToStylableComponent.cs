using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YourEasyWebsite.Migrations
{
    /// <inheritdoc />
    public partial class MovedFontNameToStylableComponent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FontName",
                table: "UserSites");

            migrationBuilder.AddColumn<int>(
                name: "FontName",
                table: "StylableComponents",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FontName",
                table: "StylableComponents");

            migrationBuilder.AddColumn<int>(
                name: "FontName",
                table: "UserSites",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
