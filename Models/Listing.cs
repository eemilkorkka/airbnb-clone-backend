using Airbnb.Enums;
using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Models
{
    public class Listing
    {
        [Required]
        [NonEmptyGuid]
        public Guid Id { get; set; }

        [Required]
        [NonEmptyGuid]
        public Guid UserId { get; set; }

        public Structure? Structure { get; set; }
        public PrivacyType? PrivacyType { get; set; }

        public Location? Location { get; set; }
        public User User { get; set; }

        public int? Guests { get; set; }
        public int? Beds { get; set; }
        public int? Bathrooms { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
