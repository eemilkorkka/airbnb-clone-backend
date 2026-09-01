using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.DTOs.Reservation
{
    public class ReservationResponseDto
    {
        public Guid Id { get; set; }
        public Guid ListingId { get; set; }
        public Guid UserId { get; set; }
        public DateOnly CheckIn { get; set; }
        public DateOnly CheckOut { get; set; }
        public int Guests { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public int Infants { get; set; }

        public DateTime CreatedAt { get; set; }

        public ReservationResponseDto(Models.Reservation reservation)
        {
            Id = reservation.Id;
            ListingId = reservation.ListingId;
            UserId = reservation.UserId;
            CheckIn = reservation.CheckIn;
            CheckOut = reservation.CheckOut;
            Guests = reservation.Guests;
            Adults = reservation.Adults;
            Children = reservation.Children;
            Infants = reservation.Infants;
            CreatedAt = reservation.CreatedAt;
        }
    }
}
