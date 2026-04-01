using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CutURL.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueLongUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Url",
                table: "Url");

            migrationBuilder.RenameTable(
                name: "Url",
                newName: "Urls");

            migrationBuilder.RenameIndex(
                name: "IX_Url_ShortUrl",
                table: "Urls",
                newName: "IX_Urls_ShortUrl");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Urls",
                table: "Urls",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Urls",
                table: "Urls");

            migrationBuilder.RenameTable(
                name: "Urls",
                newName: "Url");

            migrationBuilder.RenameIndex(
                name: "IX_Urls_ShortUrl",
                table: "Url",
                newName: "IX_Url_ShortUrl");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Url",
                table: "Url",
                column: "Id");
        }
    }
}
