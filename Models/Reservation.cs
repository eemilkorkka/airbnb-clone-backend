using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Airbnb.Models
{
    public class Reservation
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [NonEmptyGuid]
        public Guid ListingId { get; set; }

        [Required]
        [NonEmptyGuid]
        public Guid UserId { get; set; }

        public DateTime CheckIn { get; set; }

        public DateTime CheckOut { get; set; }

        public int Guests { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public int Infants { get; set; }

        public Listing? Listing { get; set; }
        public User? User { get; set; }

        public DateTime CreatedAt = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
