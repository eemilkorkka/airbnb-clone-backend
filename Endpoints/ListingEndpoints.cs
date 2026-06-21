using Airbnb.Data;
using Airbnb.DTOs.Listing;
using Airbnb.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Claims;

namespace Airbnb.Endpoints
{
    public static class ListingEndpoints
    {
        public static void RegisterListingEndpoints(this WebApplication app)
        {
            var listings = app.MapGroup("/listings");

            listings.MapGet("{id}", GetListingById)
                .RequireRateLimiting("fixed");

            listings.MapPatch("{id}/edit", EditListing)
                .RequireAuthorization()
                .RequireRateLimiting("fixed");

            listings.MapPost("", CreateListing)
                .WithParameterValidation()
                .RequireAuthorization()
                .RequireRateLimiting("fixed");
        }

        public static async Task<Results<Ok<ListingResponseDto>, ProblemHttpResult, NotFound>> GetListingById(Guid id, AppDbContext db)
        {
            var listing = await db.Listings
                .Include(l => l.Location)
                .Include(l => l.Photos)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (listing == null)
                return TypedResults.Problem(
                    type: "Not Found",
                    title: $"Couldn't find a listing with id {id}",
                    statusCode: (int)HttpStatusCode.NotFound
                );

            return TypedResults.Ok(new ListingResponseDto(listing));
        }

        public static async Task<Results<Ok<ListingResponseDto>, BadRequest, ValidationProblem, NotFound>> EditListing(ClaimsPrincipal user, Guid id, JsonPatchDocument<Listing> patchDoc, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var userExists = await db.Users.AnyAsync(u => u.Id == userId);

            if (!userExists)
                return TypedResults.BadRequest();

            var listing = await db.Listings.FirstOrDefaultAsync(l => l.Id == id);

            if (listing == null)
                return TypedResults.NotFound();

            patchDoc.ApplyTo(listing);

            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(listing, new ValidationContext(listing), validationResults, validateAllProperties: true))
            {
                var errors = validationResults
                    .GroupBy(v => v.MemberNames.FirstOrDefault() ?? "")
                    .ToDictionary(g => g.Key, g => g.Select(v => v.ErrorMessage!).ToArray());
                return TypedResults.ValidationProblem(errors);
            }

            await db.SaveChangesAsync();

            return TypedResults.Ok(new ListingResponseDto(listing));
        }

        public static async Task<Results<Created<ListingResponseDto>, BadRequest>> CreateListing(ClaimsPrincipal user, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var userExists = await db.Users.AnyAsync(u => u.Id == userId);

            if (!userExists)
                return TypedResults.BadRequest();

            var listing = await db.Listings
                .Where(l => l.UserId == userId)
                .Include(l => l.Location)
                .Include(l => l.Photos)
                .OrderByDescending(l => l.CreatedAt)
                .FirstOrDefaultAsync(); 

            if (listing == null)
            {
                var newListing = new Listing
                {
                    Id = Guid.NewGuid(),
                    UserId = userId
                };

                await db.Listings.AddAsync(newListing);
                await db.SaveChangesAsync();

                return TypedResults.Created("/listings", new ListingResponseDto(newListing));

            } 
            else
            {
                return TypedResults.Created("/listings", new ListingResponseDto(listing));
            }
        }
    }
}
