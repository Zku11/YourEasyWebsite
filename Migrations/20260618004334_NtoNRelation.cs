using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YourEasyWebsite.Migrations
{
    /// <inheritdoc />
    public partial class NtoNRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserExternalApplicationUserPage",
                columns: table => new
                {
                    ExternalApplicationsId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PagesId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserExternalApplicationUserPage", x => new { x.ExternalApplicationsId, x.PagesId });
                    table.ForeignKey(
                        name: "FK_UserExternalApplicationUserPage_UserExternalApplications_Ext~",
                        column: x => x.ExternalApplicationsId,
                        principalTable: "UserExternalApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserExternalApplicationUserPage_UserPages_PagesId",
                        column: x => x.PagesId,
                        principalTable: "UserPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_UserExternalApplicationUserPage_PagesId",
                table: "UserExternalApplicationUserPage",
                column: "PagesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserExternalApplicationUserPage");
        }
    }
}
