using Airbnb.Interfaces;
using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Models
{
    public class Location : IAuditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [NonEmptyGuid]
        public Guid ListingId { get; set; }

        [Required]
        public string? Country { get; set; }

        [Required]
        public string? City { get; set; }

        [Required]
        public string? Address { get; set; }

        public double Longitude { get; set; }
        public double Latitude { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Listing? Listing { get; set; }
    }
}
