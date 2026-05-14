namespace Airbnb.DTOs.Listing
{
    public class CreateListingResponseDto
    {
        public Guid Id { get; set; }
        public bool Success { get; set; }
        public string RedirectUrl { get; set; }
    }
}
