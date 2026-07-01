using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Models
{
    public static class UserConstants
    {
        public const string DefaultPfpUrl = "https://xqxyulynlgcdioxdrwec.supabase.co/storage/v1/object/public/Airbnb/default.jpg";
    }

    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public required string Email { get; set; }

        [Required]
        [MaxLength(100)]
        public required string FirstName { get; set; } 

        [Required]
        [MaxLength(100)]
        public required string LastName { get; set; }

        [MaxLength(2048)]
        public string Image { get; set; } = UserConstants.DefaultPfpUrl;

        public string? AboutMe { get; set; } 

        public OptionalUserInfo? OptionalUserInfo { get; set; }
        public List<Listing> Listings { get; set; } = new();
        public List<Reservation> Reservations { get; set; } = new();
        public List<Wishlist> Wishlists { get; set; } = new();


        [Required]
        [ValidDateOfBirth]
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}