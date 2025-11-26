using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class QueryUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ModelUserId",
                table: "showings",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelUserId",
                table: "Reports",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelUserId",
                table: "Loves",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelUserId",
                table: "Likes",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelUserId",
                table: "Comments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_showings_ModelUserId",
                table: "showings",
                column: "ModelUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ModelUserId",
                table: "Reports",
                column: "ModelUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Loves_ModelUserId",
                table: "Loves",
                column: "ModelUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Likes_ModelUserId",
                table: "Likes",
                column: "ModelUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ModelUserId",
                table: "Comments",
                column: "ModelUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_AspNetUsers_ModelUserId",
                table: "Comments",
                column: "ModelUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Likes_AspNetUsers_ModelUserId",
                table: "Likes",
                column: "ModelUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Loves_AspNetUsers_ModelUserId",
                table: "Loves",
                column: "ModelUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reports_AspNetUsers_ModelUserId",
                table: "Reports",
                column: "ModelUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_showings_AspNetUsers_ModelUserId",
                table: "showings",
                column: "ModelUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_AspNetUsers_ModelUserId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Likes_AspNetUsers_ModelUserId",
                table: "Likes");

            migrationBuilder.DropForeignKey(
                name: "FK_Loves_AspNetUsers_ModelUserId",
                table: "Loves");

            migrationBuilder.DropForeignKey(
                name: "FK_Reports_AspNetUsers_ModelUserId",
                table: "Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_showings_AspNetUsers_ModelUserId",
                table: "showings");

            migrationBuilder.DropIndex(
                name: "IX_showings_ModelUserId",
                table: "showings");

            migrationBuilder.DropIndex(
                name: "IX_Reports_ModelUserId",
                table: "Reports");

            migrationBuilder.DropIndex(
                name: "IX_Loves_ModelUserId",
                table: "Loves");

            migrationBuilder.DropIndex(
                name: "IX_Likes_ModelUserId",
                table: "Likes");

            migrationBuilder.DropIndex(
                name: "IX_Comments_ModelUserId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "ModelUserId",
                table: "showings");

            migrationBuilder.DropColumn(
                name: "ModelUserId",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "ModelUserId",
                table: "Loves");

            migrationBuilder.DropColumn(
                name: "ModelUserId",
                table: "Likes");

            migrationBuilder.DropColumn(
                name: "ModelUserId",
                table: "Comments");
        }
    }
}
