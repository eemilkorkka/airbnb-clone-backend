using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Airbnb.Models
{
    public class Reservation
    {
        [Required]
        [NonEmptyGuid]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [NonEmptyGuid]
        public Guid ListingId { get; set; } 

        public Guid UserId { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }

        [Required]
        public DateTime CheckOut { get; set; }

        [Required]
        public int Guests { get; set; }

        [Required]
        public int Adults { get; set; }

        [Required]
        public int Children { get; set; }

        [Required]
        public int Infants { get; set; }

        public Listing? Listing { get; set; }

        public DateTime CreatedAt = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
