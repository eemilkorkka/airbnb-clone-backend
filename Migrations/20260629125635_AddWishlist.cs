using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Airbnb.Migrations
{
    /// <inheritdoc />
    public partial class AddWishlist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "priceWeekend",
                schema: "public",
                table: "listings",
                newName: "PriceWeekend");

            migrationBuilder.RenameColumn(
                name: "priceWeekday",
                schema: "public",
                table: "listings",
                newName: "PriceWeekday");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "public",
                table: "listings",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "public",
                table: "listings",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "wishlists",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wishlists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_wishlists_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "wishlist_listings",
                columns: table => new
                {
                    ListingsId = table.Column<Guid>(type: "uuid", nullable: false),
                    WishlistsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wishlist_listings", x => new { x.ListingsId, x.WishlistsId });
                    table.ForeignKey(
                        name: "FK_wishlist_listings_listings_ListingsId",
                        column: x => x.ListingsId,
                        principalSchema: "public",
                        principalTable: "listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_wishlist_listings_wishlists_WishlistsId",
                        column: x => x.WishlistsId,
                        principalSchema: "public",
                        principalTable: "wishlists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_reservations_UserId",
                schema: "public",
                table: "reservations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_wishlist_listings_WishlistsId",
                table: "wishlist_listings",
                column: "WishlistsId");

            migrationBuilder.CreateIndex(
                name: "IX_wishlists_UserId",
                schema: "public",
                table: "wishlists",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_reservations_users_UserId",
                schema: "public",
                table: "reservations",
                column: "UserId",
                principalSchema: "public",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_reservations_users_UserId",
                schema: "public",
                table: "reservations");

            migrationBuilder.DropTable(
                name: "wishlist_listings");

            migrationBuilder.DropTable(
                name: "wishlists",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_reservations_UserId",
                schema: "public",
                table: "reservations");

            migrationBuilder.RenameColumn(
                name: "PriceWeekend",
                schema: "public",
                table: "listings",
                newName: "priceWeekend");

            migrationBuilder.RenameColumn(
                name: "PriceWeekday",
                schema: "public",
                table: "listings",
                newName: "priceWeekday");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "public",
                table: "listings",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "public",
                table: "listings",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
