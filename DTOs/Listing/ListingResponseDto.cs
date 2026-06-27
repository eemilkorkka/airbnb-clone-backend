using Airbnb.DTOs.User;
using Airbnb.Enums;
using Airbnb.Models;

namespace Airbnb.DTOs.Listing
{
    public class ListingResponseDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public Structure? Structure { get; set; }
        public PrivacyType? PrivacyType { get; set; }

        public Location? Location { get; set; }
        public UserResponseDto? Host { get; set; }

        public int? Guests { get; set; }
        public int? Beds { get; set; }
        public int? Bathrooms { get; set; }
        public List<Amenities>? Amenities { get; set; }
        public List<Photo>? Photos { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? priceWeekday { get; set; }
        public decimal? priceWeekend { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public ListingResponseDto(Models.Listing listing)
        {
            this.Id = listing.Id;
            this.UserId = listing.UserId;
            this.Structure = listing.Structure;
            this.PrivacyType = listing.PrivacyType;
            this.Location = listing.Location;
            this.Host = listing.Host is null ? null : new UserResponseDto(listing.Host);
            this.Guests = listing.Guests;
            this.Beds = listing.Beds;
            this.Bathrooms = listing.Bathrooms;
            this.Amenities = listing.Amenities;
            this.Photos = listing.Photos;
            this.Title = listing.Title;
            this.Description = listing.Description;
            this.priceWeekday = listing.priceWeekday;
            this.priceWeekend = listing.priceWeekend;
        }
    }
}
