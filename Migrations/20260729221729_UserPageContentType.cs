using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YourEasyWebsite.Migrations
{
    /// <inheritdoc />
    public partial class UserPageContentType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageFileContentType",
                table: "UserExternalApplications",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageFileContentType",
                table: "UserExternalApplications");
        }
    }
}
