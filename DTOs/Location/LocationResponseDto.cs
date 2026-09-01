namespace Airbnb.DTOs.Location
{
    public class LocationResponseDto
    {
        public Guid Id { get; set; }
        public Guid ListingId { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public LocationResponseDto(Models.Location location)
        {
            Id = location.Id;
            ListingId = location.ListingId;
            Country = location.Country;
            City = location.City;
            Address = location.Address;
            Longitude = location.Longitude;
            Latitude = location.Latitude;
            CreatedAt = location.CreatedAt;
            UpdatedAt = location.UpdatedAt;
        }
    }
}
