using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.DTOs.Wishlist
{
    public record CreateWishlistDto
    {
        [Required]
        public string? Title { get; set; }

        [Required]
        public Guid ListingId { get; set; }
    }
}
