using Airbnb.Interfaces;
using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Models
{
    public class Reservation : IAuditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [NonEmptyGuid]
        public Guid ListingId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        public DateOnly CheckIn { get; set; }

        public DateOnly CheckOut { get; set; }

        public int Guests { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public int Infants { get; set; }

        public Listing? Listing { get; set; }
        public User? User { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
