using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YourEasyWebsite.Migrations
{
    /// <inheritdoc />
    public partial class PageHeaderImageFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "BackgroundImageData",
                table: "UserExternalApplications",
                type: "longblob",
                maxLength: 5242880,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BackgroundImageData",
                table: "UserExternalApplications");
        }
    }
}
