using Airbnb.Interfaces;
using Airbnb.Validations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Models
{
    public static class UserConstants
    {
        public const string DefaultPfpUrl = "https://xqxyulynlgcdioxdrwec.supabase.co/storage/v1/object/public/Airbnb/default.jpg";
    }

    [Index(nameof(Email), IsUnique = true)]
    public class User : IAuditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public string? Email { get; set; }

        [Required]
        [MaxLength(100)]
        public string? FirstName { get; set; } 

        [Required]
        [MaxLength(100)]
        public string? LastName { get; set; }

        [MaxLength(2048)]
        public string Image { get; set; } = UserConstants.DefaultPfpUrl;

        public string? AboutMe { get; set; } 

        public OptionalUserInfo? OptionalUserInfo { get; set; }
        public List<Listing> Listings { get; set; } = new();
        public List<Reservation> Reservations { get; set; } = new();
        public List<Wishlist> Wishlists { get; set; } = new();


        [ValidDateOfBirth]
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}