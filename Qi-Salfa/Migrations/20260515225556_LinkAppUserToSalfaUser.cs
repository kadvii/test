using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qi_Salfa.Migrations
{
    /// <inheritdoc />
    public partial class LinkAppUserToSalfaUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppUserId",
                table: "SalfaUsers",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalfaUsers_AppUserId",
                table: "SalfaUsers",
                column: "AppUserId",
                unique: true,
                filter: "\"AppUserId\" IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_SalfaUsers_AspNetUsers_AppUserId",
                table: "SalfaUsers",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalfaUsers_AspNetUsers_AppUserId",
                table: "SalfaUsers");

            migrationBuilder.DropIndex(
                name: "IX_SalfaUsers_AppUserId",
                table: "SalfaUsers");

            migrationBuilder.DropColumn(
                name: "AppUserId",
                table: "SalfaUsers");
        }
    }
}
