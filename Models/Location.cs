using Airbnb.Validations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Airbnb.Models
{
    public class Location
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [NonEmptyGuid]
        public Guid ListingId { get; set; }

        [Required]
        public required string Country { get; set; }

        [Required]
        public required string City { get; set; }

        [Required]
        public required string Address { get; set; }

        public double Longitude { get; set; }
        public double Latitude { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public Listing? Listing { get; set; }
    }
}
