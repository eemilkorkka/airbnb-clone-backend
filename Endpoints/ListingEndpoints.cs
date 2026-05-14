using Airbnb.Data;
using Airbnb.DTOs.Listing;
using Airbnb.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Endpoints
{
    public static class ListingEndpoints
    {
        public static void RegisterListingEndpoints(this WebApplication app)
        {
            var listings = app.MapGroup("/listings").
                RequireAuthorization();

            listings.MapPost("", CreateListing)
                .WithParameterValidation();
        }

        public static async Task<Results<Ok<CreateListingResponseDto>, BadRequest>> CreateListing(Guid userId, AppDbContext db)
        {
            if (userId == null)
                return TypedResults.BadRequest();

            var listing = await db.Listings
                .Where(l => l.UserId == userId)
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

                return TypedResults.Ok(new CreateListingResponseDto
                {
                    Id = newListing.Id,
                    Success = true,
                    RedirectUrl = $"/become-a-host/{newListing.Id}/structure"
                });

            } else
            {
                return TypedResults.Ok(new CreateListingResponseDto
                {
                    Id = listing.Id,
                    Success = true,
                    RedirectUrl = $"/become-a-host/{listing.Id}/structure"
                });
            }
        }
    }
}
