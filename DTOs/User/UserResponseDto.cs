using Airbnb.Models;

namespace Airbnb.DTOs.User
{
    public class UserResponseDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Image { get; set; } = UserConstants.DefaultPfpUrl;
        public string? AboutMe { get; set; }
        public OptionalUserInfo? OptionalUserInfo { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public UserResponseDto(Models.User user)
        {
            Id = user.Id;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Image = user.Image;
            AboutMe = user.AboutMe;
            OptionalUserInfo = user.OptionalUserInfo;
            DateOfBirth = user.DateOfBirth;
            CreatedAt = user.CreatedAt;
            UpdatedAt = user.UpdatedAt;
        }
    }
}
