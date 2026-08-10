using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.DTOs.Reservation
{
    public class CreateReservationDto
    {
        [Required]
        public Guid ListingId { get; set; }

        public string CheckIn { get; set; }

        public string CheckOut { get; set; }

        public int Guests { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public int Infants { get; set; }
    }
}
