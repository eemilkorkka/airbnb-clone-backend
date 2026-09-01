namespace Airbnb.DTOs.Photo
{
    public class PhotoResponseDto
    {
        public Guid Id { get; set; }
        public Guid ListingId { get; set; }
        public string Url { get; set; }
        public bool IsCover { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public PhotoResponseDto(Models.Photo photo)
        {
            Id = photo.Id;
            ListingId = photo.ListingId;
            Url = photo.Url;
            IsCover = photo.IsCover;
            CreatedAt = photo.CreatedAt;
            UpdatedAt = photo.UpdatedAt;
        }
    }
}
