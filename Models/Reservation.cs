using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Models
{
    public class Reservation
    {
        [Required]
        [NonEmptyGuid]
        public Guid Id { get; set; }

        [Required]
        [NonEmptyGuid]
        public Guid ListingId { get; set; }

        [Required]
        [NonEmptyGuid]
        public Guid UserId { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }

        [Required]
        public DateTime CheckOut { get; set; }

        public Listing? Listing { get; set; }

        public DateTime CreatedAt = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
