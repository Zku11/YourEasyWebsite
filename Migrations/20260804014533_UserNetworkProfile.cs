using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YourEasyWebsite.Migrations
{
    /// <inheritdoc />
    public partial class UserNetworkProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Followers",
                table: "UserExternalApplications",
                type: "int",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Following",
                table: "UserExternalApplications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NetworkType",
                table: "UserExternalApplications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfileLink",
                table: "UserExternalApplications",
                type: "varchar(2048)",
                maxLength: 2048,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PublicUserName",
                table: "UserExternalApplications",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Publications",
                table: "UserExternalApplications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserGenericNetworkProfile_Description",
                table: "UserExternalApplications",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<long>(
                name: "UserYoutube_Followers",
                table: "UserExternalApplications",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserNetworkFeaturedContents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    NetworkType = table.Column<int>(type: "int", nullable: false),
                    UserNetworContentType = table.Column<int>(type: "int", nullable: false),
                    ContentUrl = table.Column<string>(type: "varchar(2048)", maxLength: 2048, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserGenericNetworkProfileId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserNetworkFeaturedContents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserNetworkFeaturedContents_UserExternalApplications_UserGen~",
                        column: x => x.UserGenericNetworkProfileId,
                        principalTable: "UserExternalApplications",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_UserNetworkFeaturedContents_UserGenericNetworkProfileId",
                table: "UserNetworkFeaturedContents",
                column: "UserGenericNetworkProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserNetworkFeaturedContents");

            migrationBuilder.DropColumn(
                name: "Following",
                table: "UserExternalApplications");

            migrationBuilder.DropColumn(
                name: "NetworkType",
                table: "UserExternalApplications");

            migrationBuilder.DropColumn(
                name: "ProfileLink",
                table: "UserExternalApplications");

            migrationBuilder.DropColumn(
                name: "PublicUserName",
                table: "UserExternalApplications");

            migrationBuilder.DropColumn(
                name: "Publications",
                table: "UserExternalApplications");

            migrationBuilder.DropColumn(
                name: "UserGenericNetworkProfile_Description",
                table: "UserExternalApplications");

            migrationBuilder.DropColumn(
                name: "UserYoutube_Followers",
                table: "UserExternalApplications");

            migrationBuilder.AlterColumn<long>(
                name: "Followers",
                table: "UserExternalApplications",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
