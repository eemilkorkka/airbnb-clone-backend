namespace Airbnb.Models
{
    public class ListingSave
    {
        public Guid ListingId { get; set; }
        public Listing? Listing { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }

        public DateTime createdAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
    }
}
