using Airbnb.Data;
using Airbnb.DTOs.Listing;
using Airbnb.DTOs.Wishlist;
using Airbnb.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace Airbnb.Endpoints
{
    public static class WishlistEndpoints
    {
        public static void RegisterWishlistEndpoints(this WebApplication app)
        {
            var wishlists = app.MapGroup("/wishlists")
                .RequireAuthorization()
                .RequireRateLimiting("fixed");

            wishlists.MapGet("/me", GetOwnWishlists);

            wishlists.MapGet("{id}", GetWishlistById);

            wishlists.MapPost("", CreateWishlist)
                .WithParameterValidation();

            wishlists.MapPost("{wishlistId}/listing/{listingId}", SaveToWishlist)
                .WithParameterValidation();

            wishlists.MapDelete("/listing/{listingId}", UnsaveFromWishlist)
                .WithParameterValidation();
        }

        public static async Task<Ok<List<WishlistResponseDto>>> GetOwnWishlists(ClaimsPrincipal user, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var wishlists = await db.Wishlists
                .Where(w => w.UserId == userId)
                .Include(w => w.Listings)
                .ThenInclude(l => l.Photos)
                .ToListAsync();

            return TypedResults.Ok(wishlists.Select(w => new WishlistResponseDto(w)).ToList());
        }

        public static async Task<Results<Ok<WishlistResponseDto>, NotFound>> GetWishlistById(ClaimsPrincipal user, Guid id, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var wishlist = await db.Wishlists
                .Where(w => w.UserId == userId && w.Id == id)
                .Include(w => w.Listings)
                    .ThenInclude(l => l.Photos)
                .Include(w => w.Listings)
                    .ThenInclude(l => l.Location)
                .FirstOrDefaultAsync();     

            if (wishlist == null)
                return TypedResults.NotFound();

            return TypedResults.Ok(new WishlistResponseDto(wishlist));
        }

        public static async Task<Results<Created<WishlistResponseDto>, NotFound>> CreateWishlist(ClaimsPrincipal user, CreateWishlistDto wishlist, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var listing = await db.Listings.FirstOrDefaultAsync(l => l.Id == wishlist.ListingId);

            if (listing == null)
                return TypedResults.NotFound();

            var newWishlist = new Wishlist
            {
                Title = wishlist.Title,
                UserId = userId,
                Listings = new List<Listing> { listing }
            };

            db.Wishlists.Add(newWishlist);
            await db.SaveChangesAsync();

            var created = await db.Wishlists
                .Include(w => w.Listings)
                .FirstAsync(w => w.Id == newWishlist.Id);

            return TypedResults.Created("/wishlists", new WishlistResponseDto(created));
        }

        public static async Task<Results<NotFound, Created<SaveToWishlistResponseDto>, Conflict>> SaveToWishlist(ClaimsPrincipal user, Guid listingId, Guid wishlistId, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var listing = await db.Listings.FirstOrDefaultAsync(l => l.Id == listingId);

            if (listing == null)
                return TypedResults.NotFound();

            var wishlist = await db.Wishlists.FirstOrDefaultAsync(w => w.Id == wishlistId);

            if (wishlist == null)
                return TypedResults.NotFound();

            if (wishlist.Listings.Contains(listing))
                return TypedResults.Conflict();

            wishlist.Listings.Add(listing);
            await db.SaveChangesAsync();

            return TypedResults.Created($"/wishlists/listing/{listingId}",
                new SaveToWishlistResponseDto
                {
                    WishlistId = wishlistId,
                    Listing = new ListingResponseDto(listing)
                });
        }

        public static async Task<Results<NotFound, NoContent>> UnsaveFromWishlist(ClaimsPrincipal user, Guid listingId, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var wishlist = await db.Wishlists
                .Include(w => w.Listings)
                .FirstOrDefaultAsync(w => w.UserId == userId && w.Listings.Any(l => l.Id == listingId));

            if (wishlist == null)
                return TypedResults.NotFound();

            var listing = wishlist.Listings.First(l => l.Id == listingId);
            wishlist.Listings.Remove(listing);

            await db.SaveChangesAsync();
            return TypedResults.NoContent();
        }
    }
}
