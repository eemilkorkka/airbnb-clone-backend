using Airbnb.Data;
using Airbnb.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Security.Claims;

namespace Airbnb.Endpoints
{
    public static class PhotoEndpoints
    {
        public static void RegisterPhotoEndpoints(this WebApplication app)
        {
            var photos = app.MapGroup("/photos")
                .RequireAuthorization()
                .RequireRateLimiting("fixed");

            photos.MapPost("", CreatePhoto)
                .WithParameterValidation();

            photos.MapDelete("", DeletePhotoByURL);
        }

        public static async Task<Results<Created<Photo>, ProblemHttpResult>> CreatePhoto(Photo photo, AppDbContext db)
        {
            var existingPhoto = await db.Photos
                .FirstOrDefaultAsync(p => p.Url == photo.Url);

            if (existingPhoto != null)
            {
                existingPhoto.IsCover = photo.IsCover;
                existingPhoto.UpdatedAt = DateTime.UtcNow;

                if (photo.IsCover)
                {
                    var oldCover = await db.Photos
                        .Where(p =>
                            p.ListingId == existingPhoto.ListingId &&
                            p.IsCover &&
                            p.Id != existingPhoto.Id)
                        .FirstOrDefaultAsync();

                    if (oldCover != null)
                    {
                        oldCover.IsCover = false;
                        oldCover.UpdatedAt = DateTime.UtcNow;
                    }
                }

                await db.SaveChangesAsync();

                return TypedResults.Created("/photos", existingPhoto);
            }

            if (photo.IsCover)
            {
                var oldCover = await db.Photos
                    .Where(p =>
                        p.ListingId == photo.ListingId &&
                        p.IsCover)
                    .ToListAsync();

                foreach (var cover in oldCover)
                {
                    cover.IsCover = false;
                    cover.UpdatedAt = DateTime.UtcNow;
                }
            }

            db.Photos.Add(photo);
            await db.SaveChangesAsync();

            return TypedResults.Created("/photos", photo);
        }

        public static async Task<Results<NoContent, UnauthorizedHttpResult>> DeletePhotoByURL(ClaimsPrincipal user, [FromQuery]string url, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var listing = await db.Listings
                .Include(l => l.Photos)
                .Where(l => l.Photos
                .Any(p => p.Url == url))
                .FirstOrDefaultAsync();

            if (listing == null)
                return TypedResults.NoContent();

            if (listing.UserId != userId)
                return TypedResults.Unauthorized();

            var photoToDelete = listing.Photos?.FirstOrDefault(p => p.Url == url);

            if (photoToDelete == null)
                return TypedResults.NoContent();

            db.Photos.Remove(photoToDelete);
            await db.SaveChangesAsync();

            return TypedResults.NoContent();
        }
    }
}
