using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Airbnb.Migrations
{
    /// <inheritdoc />
    public partial class Fixes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_listings_users_UserId1",
                schema: "public",
                table: "listings");

            migrationBuilder.DropForeignKey(
                name: "FK_locations_listings_ListingId1",
                schema: "public",
                table: "locations");

            migrationBuilder.DropIndex(
                name: "IX_locations_ListingId1",
                schema: "public",
                table: "locations");

            migrationBuilder.DropIndex(
                name: "IX_listings_UserId1",
                schema: "public",
                table: "listings");

            migrationBuilder.DropColumn(
                name: "ListingId1",
                schema: "public",
                table: "locations");

            migrationBuilder.DropColumn(
                name: "UserId1",
                schema: "public",
                table: "listings");

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                schema: "public",
                table: "users",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Image",
                schema: "public",
                table: "users",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                schema: "public",
                table: "users",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "public",
                table: "users",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                schema: "public",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Image",
                schema: "public",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2048)",
                oldMaxLength: 2048);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                schema: "public",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "public",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256);

            migrationBuilder.AddColumn<Guid>(
                name: "ListingId1",
                schema: "public",
                table: "locations",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                schema: "public",
                table: "listings",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_locations_ListingId1",
                schema: "public",
                table: "locations",
                column: "ListingId1");

            migrationBuilder.CreateIndex(
                name: "IX_listings_UserId1",
                schema: "public",
                table: "listings",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_listings_users_UserId1",
                schema: "public",
                table: "listings",
                column: "UserId1",
                principalSchema: "public",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_locations_listings_ListingId1",
                schema: "public",
                table: "locations",
                column: "ListingId1",
                principalSchema: "public",
                principalTable: "listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
