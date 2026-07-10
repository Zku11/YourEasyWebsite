using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YourEasyWebsite.Migrations
{
    /// <inheritdoc />
    public partial class AppOrderNavigationProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserApplicationId",
                table: "UserApplicationOrders",
                newName: "UserExternalApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserApplicationOrders_UserExternalApplicationId",
                table: "UserApplicationOrders",
                column: "UserExternalApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserApplicationOrders_UserPageId",
                table: "UserApplicationOrders",
                column: "UserPageId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserApplicationOrders_UserExternalApplications_UserExternalA~",
                table: "UserApplicationOrders",
                column: "UserExternalApplicationId",
                principalTable: "UserExternalApplications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserApplicationOrders_UserPages_UserPageId",
                table: "UserApplicationOrders",
                column: "UserPageId",
                principalTable: "UserPages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserApplicationOrders_UserExternalApplications_UserExternalA~",
                table: "UserApplicationOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_UserApplicationOrders_UserPages_UserPageId",
                table: "UserApplicationOrders");

            migrationBuilder.DropIndex(
                name: "IX_UserApplicationOrders_UserExternalApplicationId",
                table: "UserApplicationOrders");

            migrationBuilder.DropIndex(
                name: "IX_UserApplicationOrders_UserPageId",
                table: "UserApplicationOrders");

            migrationBuilder.RenameColumn(
                name: "UserExternalApplicationId",
                table: "UserApplicationOrders",
                newName: "UserApplicationId");
        }
    }
}
