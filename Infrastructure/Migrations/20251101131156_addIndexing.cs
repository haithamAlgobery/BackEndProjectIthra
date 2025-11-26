using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addIndexing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reports_ContentId",
                table: "Reports");

            migrationBuilder.DropIndex(
                name: "IX_Registries_UserId",
                table: "Registries");

            migrationBuilder.DropIndex(
                name: "IX_Loves_ContentId",
                table: "Loves");

            migrationBuilder.DropIndex(
                name: "IX_ContentTags_ContentId",
                table: "ContentTags");

            migrationBuilder.DropIndex(
                name: "IX_Comments_ContentId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Categories_CategoryId",
                table: "Categories");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ContentId_DateCreate",
                table: "Reports",
                columns: new[] { "ContentId", "DateCreate" });

            migrationBuilder.CreateIndex(
                name: "IX_Registries_UserId_DateCreated",
                table: "Registries",
                columns: new[] { "UserId", "DateCreated" });

            migrationBuilder.CreateIndex(
                name: "IX_Loves_ContentId_DateCreated",
                table: "Loves",
                columns: new[] { "ContentId", "DateCreated" });

            migrationBuilder.CreateIndex(
                name: "IX_GlobalNotifications_DateCreated",
                table: "GlobalNotifications",
                column: "DateCreated");

            migrationBuilder.CreateIndex(
                name: "IX_ContentTags_ContentId_TagId",
                table: "ContentTags",
                columns: new[] { "ContentId", "TagId" });

            migrationBuilder.CreateIndex(
                name: "IX_Contents_DateCreate_UserId_CategoryId_TypeId",
                table: "Contents",
                columns: new[] { "DateCreate", "UserId", "CategoryId", "TypeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ContentId_DateCreated",
                table: "Comments",
                columns: new[] { "ContentId", "DateCreated" });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryId_DateCreated",
                table: "Categories",
                columns: new[] { "CategoryId", "DateCreated" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reports_ContentId_DateCreate",
                table: "Reports");

            migrationBuilder.DropIndex(
                name: "IX_Registries_UserId_DateCreated",
                table: "Registries");

            migrationBuilder.DropIndex(
                name: "IX_Loves_ContentId_DateCreated",
                table: "Loves");

            migrationBuilder.DropIndex(
                name: "IX_GlobalNotifications_DateCreated",
                table: "GlobalNotifications");

            migrationBuilder.DropIndex(
                name: "IX_ContentTags_ContentId_TagId",
                table: "ContentTags");

            migrationBuilder.DropIndex(
                name: "IX_Contents_DateCreate_UserId_CategoryId_TypeId",
                table: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_Comments_ContentId_DateCreated",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Categories_CategoryId_DateCreated",
                table: "Categories");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ContentId",
                table: "Reports",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_Registries_UserId",
                table: "Registries",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Loves_ContentId",
                table: "Loves",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentTags_ContentId",
                table: "ContentTags",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ContentId",
                table: "Comments",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryId",
                table: "Categories",
                column: "CategoryId");
        }
    }
}
