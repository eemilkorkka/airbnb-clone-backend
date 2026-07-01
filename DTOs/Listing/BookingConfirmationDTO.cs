namespace Airbnb.DTOs.Listing
{
    public record BookingConfirmationDto(
        decimal? PriceWeekday,
        decimal? PriceWeekend,
        string Title,
        string CoverPhotoUrl,
        string Country,
        string City,
        string Address
    );
}
