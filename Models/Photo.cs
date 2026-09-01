using Airbnb.Interfaces;
using Airbnb.Validations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Models
{
    [Index(nameof(Url), IsUnique = true)]
    public class Photo : IAuditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [NonEmptyGuid]
        public Guid ListingId { get; set; }

        [Required]
        public string? Url { get; set; }

        [Required]
        public bool IsCover { get; set; } 

        public Listing? Listing { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
