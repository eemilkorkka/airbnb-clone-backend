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
        public string Country { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Address { get; set; }

        public double Longitude { get; set; }
        public double Latitude { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        [JsonIgnore]
        public Listing? Listing { get; set; }
    }
}
