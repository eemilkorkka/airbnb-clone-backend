using Airbnb.DTOs.Listing;

namespace Airbnb.DTOs.Wishlist
{
    public class SaveToWishlistResponseDto
    {
        public required Guid WishlistId { get; init; }
        public required ListingResponseDto Listing { get; init; }
    }
}
