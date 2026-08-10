using Airbnb.Data;
using Airbnb.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Claims;
using Airbnb.DTOs.Reservation;
using System.Diagnostics;

namespace Airbnb.Endpoints
{
    public static class ReservationEndpoints
    {
        public static void RegisterReservationEndpoints(this WebApplication app)
        {
            var reservations = app.MapGroup("/reservations")
                .RequireRateLimiting("fixed");

            reservations.MapPost("", CreateReservation)
                .WithParameterValidation()
                .RequireAuthorization();

            reservations.MapGet("/listing/{id}", GetBookedDatesByListingId);

            reservations.MapGet("/bookings/me", GetOwnBookings)
                .RequireAuthorization();
        }

        public static async Task<Results<Created<ReservationResponseDto>, ProblemHttpResult>> CreateReservation(ClaimsPrincipal user, CreateReservationDto reservation, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            DateOnly checkInParsed = DateOnly.Parse(reservation.CheckIn);
            DateOnly checkOutParsed = DateOnly.Parse(reservation.CheckOut);

            var existingReservation = await db.Reservations
                .Where(r => r.ListingId == reservation.ListingId
                    && r.CheckIn < checkOutParsed
                    && r.CheckOut > checkInParsed)
                .FirstOrDefaultAsync();

            if (existingReservation != null)
                return TypedResults.Problem(
                    type: "Bad Request",
                    title: "A reservation with these dates already exists for this listing",
                    statusCode: (int)HttpStatusCode.BadRequest
                );

            var listing = await db.Listings.Where(l => l.Id == reservation.ListingId).FirstOrDefaultAsync();

            if (listing == null)
                return TypedResults.Problem(
                    type: "Not Found",
                    title: $"A listing with the id {reservation.ListingId} doesn't exist.",
                    statusCode: (int)HttpStatusCode.NotFound
                );

            if (checkInParsed >= checkOutParsed)
                return TypedResults.Problem(
                    type: "Bad Request",
                    title: "Check-out date must be after check-in date.",
                    statusCode: (int)HttpStatusCode.BadRequest
                );

            if (reservation.Adults + reservation.Children > listing.Guests)
                return TypedResults.Problem(
                    type: "Bad Request",
                    title: "Guest count cannot be higher than the maximum guest count for this listing.",
                    statusCode: (int)HttpStatusCode.BadRequest
                );

            var newReservation = new Reservation
            {
                ListingId = listing.Id,
                UserId = userId,
                CheckIn = checkInParsed,
                CheckOut = checkOutParsed,
                Adults = reservation.Adults,
                Children = reservation.Children,
                Infants = reservation.Infants,
                Guests = reservation.Guests
            };

            db.Reservations.Add(newReservation);
            await db.SaveChangesAsync();
            return TypedResults.Created("/reservations", new ReservationResponseDto(newReservation));
        }

        public static async Task<Ok<List<BookedDatesDto>>> GetBookedDatesByListingId(Guid id, AppDbContext db)
        {
            var bookedDates = await db.Reservations
                .Where(r => r.ListingId == id)
                .Select(r => new BookedDatesDto(r.CheckIn, r.CheckOut))
                .ToListAsync();

            return TypedResults.Ok(bookedDates);
        }

        public static async Task<Ok<List<Reservation>>> GetOwnBookings(ClaimsPrincipal user, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var bookings = await db.Reservations
                .Where(r => r.Listing.Host.Id == userId)
                .ToListAsync();

            return TypedResults.Ok(bookings);
        }
    }
}
