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
            var listings = app.MapGroup("/listings")
                .RequireRateLimiting("fixed");

            listings.MapGet("{id}", GetListingById);

            listings.MapDelete("{id}", DeleteListingById);

            listings.MapGet("", GetListings);

            listings.MapGet("/me", GetOwnListings)
                .RequireAuthorization();

            listings.MapGet("{id}/photos", GetPhotosByListingId);

            listings.MapGet("{id}/book/confirmation", GetBookingConfirmationByListingId);

            listings.MapPatch("{id}/edit", EditListing)
                .RequireAuthorization();

            listings.MapPost("", CreateListing)
                .WithParameterValidation()
                .RequireAuthorization();
        }

        public static async Task<Ok<List<ListingResponseDto>>> GetListings(
            AppDbContext db, 
            DateOnly? checkIn, 
            DateOnly? checkOut
        ){
            var listings = await db.Listings
                .Include(l => l.Location)
                .Include(l => l.Photos)
                .Include(l => l.Host)
                .ToListAsync();

            return TypedResults.Ok(listings
                .Where(l => l.IsCompleted())
                .Select(l => new ListingResponseDto(l))
                .ToList());
        }

        public static async Task<Ok<List<ListingResponseDto>>> GetOwnListings(ClaimsPrincipal user, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var listings = await db.Listings
                .Include(l => l.Location)
                .Include(l => l.Photos)
                .Where(l => l.UserId == userId)
                .ToListAsync();

            return TypedResults.Ok(listings.Select(l => new ListingResponseDto(l)).ToList());
        }

        public static async Task<Results<Ok<ListingResponseDto>, ProblemHttpResult, NotFound>> GetListingById(Guid id, AppDbContext db)
        {
            var listing = await db.Listings
                .Include(l => l.Location)
                .Include(l => l.Photos)
                .Include(l => l.Host).ThenInclude(u => u.OptionalUserInfo)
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

            var patchErrors = new List<JsonPatchError>();
            patchDoc.ApplyTo(listing, patchErrors.Add);

            if (patchErrors.Count > 0)
            {
                var errors = patchErrors
                    .GroupBy(e => e.AffectedObject?.GetType().Name ?? "")
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                return TypedResults.ValidationProblem(errors);
            }

            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(listing, new ValidationContext(listing), validationResults, validateAllProperties: true))
            {
                var errors = validationResults
                    .GroupBy(v => v.MemberNames.FirstOrDefault() ?? "")
                    .ToDictionary(g => g.Key, g => g.Select(v => v.ErrorMessage!).ToArray());
                return TypedResults.ValidationProblem(errors);
            }

            await db.SaveChangesAsync();

            var updatedListing = await db.Listings
                .Include(l => l.Location)
                .Include(l => l.Photos)
                .Include(l => l.Host)
                .FirstOrDefaultAsync(l => l.Id == id);

            return TypedResults.Ok(new ListingResponseDto(updatedListing!));
        }

        public static async Task<Results<Created<ListingResponseDto>, BadRequest>> CreateListing(ClaimsPrincipal user, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var listing = await db.Listings
                .Where(l => l.UserId == userId)
                .Include(l => l.Location)
                .Include(l => l.Photos)
                .Include(l => l.Host)
                .OrderByDescending(l => l.CreatedAt)
                .FirstOrDefaultAsync();

            if (listing == null || listing.IsCompleted())
            {
                var newListing = new Listing { UserId = userId };
                await db.Listings.AddAsync(newListing);
                await db.SaveChangesAsync();

                var createdListing = await db.Listings
                    .Include(l => l.Location)
                    .Include(l => l.Photos)
                    .Include(l => l.Host)
                    .FirstOrDefaultAsync(l => l.Id == newListing.Id);

                return TypedResults.Created("/listings", new ListingResponseDto(createdListing!));
            }

            return TypedResults.Created("/listings", new ListingResponseDto(listing));
        }

        public static async Task<Ok<List<Photo>>> GetPhotosByListingId(Guid id, AppDbContext db)
        {
            var photos = await db.Photos
                .Where(p => p.ListingId == id)
                .OrderByDescending(p => p.IsCover)
                .ToListAsync();
            return TypedResults.Ok(photos);
        }

        public static async Task<Results<Ok<BookingConfirmationDto>, NotFound>> GetBookingConfirmationByListingId(Guid id, AppDbContext db)
        {
            var details = await db.Listings
                .Where(l => l.Id == id)
                .Select(l => new BookingConfirmationDto(
                    l.PriceWeekday, 
                    l.PriceWeekend, 
                    l.Title, 
                    l.Photos.FirstOrDefault(p => p.IsCover).Url, 
                    l.Location.Country, 
                    l.Location.City,
                    l.Location.Address
                ))
                .FirstOrDefaultAsync();

            if (details == null)
                return TypedResults.NotFound();

            return TypedResults.Ok(details);
        }

        public static async Task<Results<NotFound, NoContent>> DeleteListingById(Guid id, AppDbContext db)
        {
            var listing = await db.Listings.FirstOrDefaultAsync(l => l.Id == id);

            if (listing == null)
                return TypedResults.NotFound();

            db.Remove(listing);
            await db.SaveChangesAsync();
            return TypedResults.NoContent();
        }
    }
}
