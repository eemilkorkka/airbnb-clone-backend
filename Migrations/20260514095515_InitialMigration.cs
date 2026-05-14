using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Airbnb.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "users",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    FirstName = table.Column<string>(type: "text", nullable: false),
                    LastName = table.Column<string>(type: "text", nullable: false),
                    Image = table.Column<string>(type: "text", nullable: false),
                    AboutMe = table.Column<string>(type: "text", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "listings",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Structure = table.Column<int>(type: "integer", nullable: true),
                    PrivacyType = table.Column<int>(type: "integer", nullable: true),
                    UserId1 = table.Column<Guid>(type: "uuid", nullable: false),
                    Guests = table.Column<int>(type: "integer", nullable: true),
                    Beds = table.Column<int>(type: "integer", nullable: true),
                    Bathrooms = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_listings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_listings_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_listings_users_UserId1",
                        column: x => x.UserId1,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "optional_user_info",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    School = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Travel = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Work = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Pets = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    ShowDecadeBorn = table.Column<bool>(type: "boolean", nullable: true),
                    MostUselessSkill = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    FunFact = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    SpendTooMuchTimeOn = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    FavoriteSongInHighSchool = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    BiographyTitle = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    ObsessedWith = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Languages = table.Column<int[]>(type: "integer[]", nullable: true),
                    Interests = table.Column<int[]>(type: "integer[]", nullable: true),
                    Location = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_optional_user_info", x => x.Id);
                    table.ForeignKey(
                        name: "FK_optional_user_info_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "locations",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ListingId1 = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_locations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_locations_listings_ListingId",
                        column: x => x.ListingId,
                        principalSchema: "public",
                        principalTable: "listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_locations_listings_ListingId1",
                        column: x => x.ListingId1,
                        principalSchema: "public",
                        principalTable: "listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_listings_UserId",
                schema: "public",
                table: "listings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_listings_UserId1",
                schema: "public",
                table: "listings",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_locations_ListingId",
                schema: "public",
                table: "locations",
                column: "ListingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_locations_ListingId1",
                schema: "public",
                table: "locations",
                column: "ListingId1");

            migrationBuilder.CreateIndex(
                name: "IX_optional_user_info_UserId",
                schema: "public",
                table: "optional_user_info",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "locations",
                schema: "public");

            migrationBuilder.DropTable(
                name: "optional_user_info",
                schema: "public");

            migrationBuilder.DropTable(
                name: "listings",
                schema: "public");

            migrationBuilder.DropTable(
                name: "users",
                schema: "public");
        }
    }
}
