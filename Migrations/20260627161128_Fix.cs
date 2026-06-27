using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Airbnb.Migrations
{
    /// <inheritdoc />
    public partial class Fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_listings_ListingId",
                table: "Reservations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reservations",
                table: "Reservations");

            migrationBuilder.RenameTable(
                name: "Reservations",
                newName: "reservations",
                newSchema: "public");

            migrationBuilder.RenameIndex(
                name: "IX_Reservations_ListingId",
                schema: "public",
                table: "reservations",
                newName: "IX_reservations_ListingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_reservations",
                schema: "public",
                table: "reservations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_reservations_listings_ListingId",
                schema: "public",
                table: "reservations",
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
                name: "FK_reservations_listings_ListingId",
                schema: "public",
                table: "reservations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_reservations",
                schema: "public",
                table: "reservations");

            migrationBuilder.RenameTable(
                name: "reservations",
                schema: "public",
                newName: "Reservations");

            migrationBuilder.RenameIndex(
                name: "IX_reservations_ListingId",
                table: "Reservations",
                newName: "IX_Reservations_ListingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reservations",
                table: "Reservations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_listings_ListingId",
                table: "Reservations",
                column: "ListingId",
                principalSchema: "public",
                principalTable: "listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
