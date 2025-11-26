using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class koko : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ModelUserId",
                table: "Contents",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contents_ModelUserId",
                table: "Contents",
                column: "ModelUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contents_AspNetUsers_ModelUserId",
                table: "Contents",
                column: "ModelUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contents_AspNetUsers_ModelUserId",
                table: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_Contents_ModelUserId",
                table: "Contents");

            migrationBuilder.DropColumn(
                name: "ModelUserId",
                table: "Contents");
        }
    }
}
