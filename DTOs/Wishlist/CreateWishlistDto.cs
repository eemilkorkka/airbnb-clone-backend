using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.DTOs.Wishlist
{
    public record CreateWishlistDto
    {
        [Required]
        public required string Title { get; set; }

        [Required]
        [NonEmptyGuid]
        public Guid ListingId { get; set; }
    }
}
