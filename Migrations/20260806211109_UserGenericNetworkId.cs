using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YourEasyWebsite.Migrations
{
    /// <inheritdoc />
    public partial class UserGenericNetworkId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserNetworkFeaturedContents_UserExternalApplications_UserGen~",
                table: "UserNetworkFeaturedContents");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserGenericNetworkProfileId",
                table: "UserNetworkFeaturedContents",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AddForeignKey(
                name: "FK_UserNetworkFeaturedContents_UserExternalApplications_UserGen~",
                table: "UserNetworkFeaturedContents",
                column: "UserGenericNetworkProfileId",
                principalTable: "UserExternalApplications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserNetworkFeaturedContents_UserExternalApplications_UserGen~",
                table: "UserNetworkFeaturedContents");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserGenericNetworkProfileId",
                table: "UserNetworkFeaturedContents",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AddForeignKey(
                name: "FK_UserNetworkFeaturedContents_UserExternalApplications_UserGen~",
                table: "UserNetworkFeaturedContents",
                column: "UserGenericNetworkProfileId",
                principalTable: "UserExternalApplications",
                principalColumn: "Id");
        }
    }
}
