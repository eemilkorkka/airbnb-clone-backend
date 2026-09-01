using Airbnb.Enums;
using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;
using Airbnb.Interfaces;

namespace Airbnb.Models
{

    public class Listing : IAuditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [NonEmptyGuid]
        public Guid UserId { get; set; }

        [EnumDataType(typeof(Structure))]
        public Structure? Structure { get; set; }

        [EnumDataType(typeof(PrivacyType))]
        public PrivacyType? PrivacyType { get; set; }

        public Location? Location { get; set; }
        public User? Host { get; set; }

        [Range(1, 16)]
        public int? Guests { get; set; }

        [Range(0, 50)]
        public int? Beds { get; set; }

        [Range(0, 50)]
        public int? Bathrooms { get; set; }

        public List<Amenities>? Amenities { get; set; } = new();
        public List<Photo>? Photos { get; set; } = new();

        [MaxLength(50)]
        [MinLength(5)]
        public string? Title { get; set; }

        [MaxLength(500)]
        [MinLength(50)]
        public string? Description { get; set; }

        public decimal? PriceWeekday { get; set; }
        public decimal? PriceWeekend { get; set; }

        public List<Reservation>? Reservations { get; set; } = new();
        public List<Wishlist> Wishlists { get; set; } = new();

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        public bool IsCompleted()
        {
            return Structure != null
                && PrivacyType != null
                && Location != null
                && Guests != null
                && Beds != null
                && Bathrooms != null
                && Amenities?.Count > 0
                && Photos?.Count > 0
                && !string.IsNullOrEmpty(Title)
                && !string.IsNullOrEmpty(Description)
                && PriceWeekday != null
                && PriceWeekend != null;
        }
    }
}
