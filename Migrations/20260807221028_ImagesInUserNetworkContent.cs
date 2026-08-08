using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YourEasyWebsite.Migrations
{
    /// <inheritdoc />
    public partial class ImagesInUserNetworkContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "ImageData",
                table: "UserNetworkFeaturedContents",
                type: "longblob",
                maxLength: 5242880,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "ImageFileContentType",
                table: "UserNetworkFeaturedContents",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "UserNetworkFeaturedContents",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageData",
                table: "UserNetworkFeaturedContents");

            migrationBuilder.DropColumn(
                name: "ImageFileContentType",
                table: "UserNetworkFeaturedContents");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "UserNetworkFeaturedContents");
        }
    }
}
