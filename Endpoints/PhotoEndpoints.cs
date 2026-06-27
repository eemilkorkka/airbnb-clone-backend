using Airbnb.Data;
using Airbnb.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Airbnb.Endpoints
{
    public static class PhotoEndpoints
    {
        public static void RegisterPhotoEndpoints(this WebApplication app)
        {
            var photos = app.MapGroup("/photos");

            photos.MapPost("", CreatePhoto)
                .WithParameterValidation()
                .RequireAuthorization()
                .RequireRateLimiting("fixed");
        }
        
        public static async Task<Results<Created<Photo>, ProblemHttpResult>> CreatePhoto(Photo photo, AppDbContext db)
        {
            var record = await db.Photos.FirstOrDefaultAsync(p => p.Url == photo.Url);

            if (record != null)
                return TypedResults.Problem(
                    type: "Conflict",
                    title: $"Resource already exists: {photo.Url}",
                    statusCode: (int)HttpStatusCode.Conflict
                );

            db.Photos.Add(photo);
            await db.SaveChangesAsync();
            return TypedResults.Created("/photos", photo);
        }
    }
}
