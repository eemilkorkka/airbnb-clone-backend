using Airbnb.Data;
using Airbnb.DTOs.Location;
using Airbnb.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Claims;

namespace Airbnb.Endpoints
{
    public static class LocationEndpoints
    {
        public static void RegisterLocationEndpoints(this WebApplication app)
        {
            var locations = app.MapGroup("/locations")
                .RequireRateLimiting("fixed");

            locations.MapGet("", GetAllLocations);

            locations.MapPost("", CreateNewLocation)
                .WithParameterValidation()
                .RequireAuthorization();
        }

        public static async Task<Ok<List<Location>>> GetAllLocations(AppDbContext db)
        {
            var locations = await db.Locations.ToListAsync();
            return TypedResults.Ok(locations);
        }

        public static async Task<Results<Created<LocationResponseDto>, ProblemHttpResult, BadRequest>> CreateNewLocation(ClaimsPrincipal user, Location location, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var listing = await db.Listings
                .Include(l => l.Location)
                .FirstOrDefaultAsync(l => l.Id == location.ListingId && l.UserId == userId);

            if (listing == null)
                return TypedResults.Problem(
                    type: "Not Found",
                    title: $"Couldn't find a listing with id {location.ListingId}",
                    statusCode: (int)HttpStatusCode.NotFound
                );

            if (listing.Location == null)
            {
                location.Id = Guid.NewGuid();
                db.Locations.Add(location);
            }
            else
            {
                listing.Location.Address = location.Address;
                listing.Location.City = location.City;
                listing.Location.Country = location.Country;
                listing.Location.Longitude = location.Longitude;
                listing.Location.Latitude = location.Latitude;
            }

            await db.SaveChangesAsync();
            return TypedResults.Created("/locations", new LocationResponseDto(location));
        }
    }
}
