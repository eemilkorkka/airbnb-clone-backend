using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Airbnb.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAppDbContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Photo_listings_ListingId",
                table: "Photo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Photo",
                table: "Photo");

            migrationBuilder.RenameTable(
                name: "Photo",
                newName: "photos",
                newSchema: "public");

            migrationBuilder.RenameIndex(
                name: "IX_Photo_ListingId",
                schema: "public",
                table: "photos",
                newName: "IX_photos_ListingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_photos",
                schema: "public",
                table: "photos",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_photos_listings_ListingId",
                schema: "public",
                table: "photos",
                column: "ListingId",
                principalSchema: "public",
                principalTable: "listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_photos_listings_ListingId",
                schema: "public",
                table: "photos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_photos",
                schema: "public",
                table: "photos");

            migrationBuilder.RenameTable(
                name: "photos",
                schema: "public",
                newName: "Photo");

            migrationBuilder.RenameIndex(
                name: "IX_photos_ListingId",
                table: "Photo",
                newName: "IX_Photo_ListingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Photo",
                table: "Photo",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Photo_listings_ListingId",
                table: "Photo",
                column: "ListingId",
                principalSchema: "public",
                principalTable: "listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
