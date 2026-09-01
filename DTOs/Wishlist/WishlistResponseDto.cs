using Airbnb.DTOs.Listing;
using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.DTOs.Wishlist
{
    public class WishlistResponseDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Title { get; set; }
        public List<ListingResponseDto> Listings { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public WishlistResponseDto(Models.Wishlist wishlist)
        {
            Id = wishlist.Id;
            UserId = wishlist.UserId;
            Title = wishlist.Title;
            Listings = wishlist.Listings.Select(l => new ListingResponseDto(l)).ToList();
            CreatedAt = wishlist.CreatedAt;
            UpdatedAt = wishlist.UpdatedAt;
        }
    }
}
