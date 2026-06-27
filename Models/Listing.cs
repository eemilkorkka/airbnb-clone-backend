using Airbnb.Enums;
using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Models
{
    public class Listing
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [NonEmptyGuid]
        public Guid UserId { get; set; }

        public Structure? Structure { get; set; }
        public PrivacyType? PrivacyType { get; set; }

        public Location? Location { get; set; }
        public User? Host { get; set; }

        public int? Guests { get; set; }
        public int? Beds { get; set; }
        public int? Bathrooms { get; set; }
        public List<Amenities>? Amenities { get; set; } = new();
        public List<Photo>? Photos { get; set; } = new();
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? priceWeekday { get; set; }
        public decimal? priceWeekend { get; set; }

        public List<Reservation>? Reservations { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
