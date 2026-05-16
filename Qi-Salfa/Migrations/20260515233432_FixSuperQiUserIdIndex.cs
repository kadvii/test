using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qi_Salfa.Migrations
{
    /// <inheritdoc />
    public partial class FixSuperQiUserIdIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SalfaUsers_SuperQiUserId",
                table: "SalfaUsers");

            migrationBuilder.CreateIndex(
                name: "IX_SalfaUsers_SuperQiUserId",
                table: "SalfaUsers",
                column: "SuperQiUserId",
                unique: true,
                filter: "\"SuperQiUserId\" <> ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SalfaUsers_SuperQiUserId",
                table: "SalfaUsers");

            migrationBuilder.CreateIndex(
                name: "IX_SalfaUsers_SuperQiUserId",
                table: "SalfaUsers",
                column: "SuperQiUserId",
                unique: true);
        }
    }
}
