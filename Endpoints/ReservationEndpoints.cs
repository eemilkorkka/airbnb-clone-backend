using Airbnb.Data;
using Airbnb.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Claims;
using Airbnb.DTOs.Reservation;

namespace Airbnb.Endpoints
{
    public static class ReservationEndpoints
    {
        public static void RegisterReservationEndpoints(this WebApplication app)
        {
            var reservations = app.MapGroup("/reservations");

            reservations.MapPost("", CreateReservation)
                .WithParameterValidation()
                .RequireAuthorization()
                .RequireRateLimiting("fixed");

            reservations.MapGet("/listing/{id}", GetBookedDatesByListingId)
                .RequireRateLimiting("fixed");
        }

        public static async Task<Results<Created<Reservation>, ProblemHttpResult>> CreateReservation(ClaimsPrincipal user, Reservation reservation, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var existingReservation = await db.Reservations
                .Where(r => r.ListingId == reservation.ListingId
                    && r.CheckIn < reservation.CheckOut
                    && r.CheckOut > reservation.CheckIn)
                .FirstOrDefaultAsync();

            if (existingReservation != null)
                return TypedResults.Problem(
                    type: "Bad Request",
                    title: "A reservation with these dates already exists for this listing",
                    statusCode: (int)HttpStatusCode.BadRequest
                );

            var listing = await db.Listings.Where(l => l.Id == reservation.ListingId).FirstAsync();

            if (listing == null)
                return TypedResults.Problem(
                    type: "Not Found",
                    title: $"A listing with the id {reservation.ListingId} doesn't exist.",
                    statusCode: (int)HttpStatusCode.NotFound
                );

            if (reservation.CheckIn >= reservation.CheckOut)
                return TypedResults.Problem(
                    type: "Bad Request",
                    title: "Check-out date must be after check-in date.",
                    statusCode: (int)HttpStatusCode.BadRequest
                );

            reservation.UserId = userId;
            db.Reservations.Add(reservation);
            await db.SaveChangesAsync();
            return TypedResults.Created("/reservations", reservation);
        }

        public static Task<List<BookedDatesDto>> GetBookedDatesByListingId(Guid id, AppDbContext db)
        {
            var bookedDates = db.Reservations
                .Where(r => r.ListingId == id)
                .Select(r => new BookedDatesDto(r.CheckIn, r.CheckOut))
                .ToListAsync();

            return bookedDates;
        }
    }
}
