using Airbnb.DTOs.Location;
using Airbnb.DTOs.Photo;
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

        public LocationResponseDto? Location { get; set; }
        public UserResponseDto? Host { get; set; }

        public int? Guests { get; set; }
        public int? Beds { get; set; }
        public int? Bathrooms { get; set; }
        public List<Amenities>? Amenities { get; set; }
        public List<PhotoResponseDto>? Photos { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? PriceWeekday { get; set; }
        public decimal? PriceWeekend { get; set; }
        public bool? IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ListingResponseDto(Models.Listing listing)
        {
            Id = listing.Id;
            UserId = listing.UserId;
            Structure = listing.Structure;
            PrivacyType = listing.PrivacyType;
            Location = listing.Location is null ? null : new LocationResponseDto(listing.Location);
            Host = listing.Host is null ? null : new UserResponseDto(listing.Host);
            Guests = listing.Guests;
            Beds = listing.Beds;
            Bathrooms = listing.Bathrooms;
            Amenities = listing.Amenities;
            Photos = listing.Photos?.Select(p => new PhotoResponseDto(p)).OrderByDescending(p => p.IsCover).ToList();
            Title = listing.Title;
            Description = listing.Description;
            PriceWeekday = listing.PriceWeekday;
            PriceWeekend = listing.PriceWeekend;
            IsCompleted = listing.IsCompleted();
            CreatedAt = listing.CreatedAt;
            UpdatedAt = listing.UpdatedAt;
        }
    }
}
