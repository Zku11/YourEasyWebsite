using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YourEasyWebsite.Migrations
{
    /// <inheritdoc />
    public partial class ImagUrlDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserApplicationOrders_UserSites_UserSiteId",
                table: "UserApplicationOrders");

            migrationBuilder.DropIndex(
                name: "IX_UserApplicationOrders_UserSiteId",
                table: "UserApplicationOrders");

            migrationBuilder.DropColumn(
                name: "BackgroundImageUrl",
                table: "UserExternalApplications");

            migrationBuilder.DropColumn(
                name: "UserSiteId",
                table: "UserApplicationOrders");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UserApplicationOrders",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_UserApplicationOrders_UserId",
                table: "UserApplicationOrders",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserApplicationOrders_AspNetUsers_UserId",
                table: "UserApplicationOrders",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserApplicationOrders_AspNetUsers_UserId",
                table: "UserApplicationOrders");

            migrationBuilder.DropIndex(
                name: "IX_UserApplicationOrders_UserId",
                table: "UserApplicationOrders");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserApplicationOrders");

            migrationBuilder.AddColumn<string>(
                name: "BackgroundImageUrl",
                table: "UserExternalApplications",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<Guid>(
                name: "UserSiteId",
                table: "UserApplicationOrders",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.CreateIndex(
                name: "IX_UserApplicationOrders_UserSiteId",
                table: "UserApplicationOrders",
                column: "UserSiteId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserApplicationOrders_UserSites_UserSiteId",
                table: "UserApplicationOrders",
                column: "UserSiteId",
                principalTable: "UserSites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
