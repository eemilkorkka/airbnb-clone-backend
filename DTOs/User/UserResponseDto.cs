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
            this.Id = user.Id;
            this.FirstName = user.FirstName;
            this.LastName = user.LastName;
            this.Image = user.Image;
            this.AboutMe = user.AboutMe;
            this.OptionalUserInfo = user.OptionalUserInfo;
            this.DateOfBirth = user.DateOfBirth;
            this.CreatedAt = user.CreatedAt;
            this.UpdatedAt = user.UpdatedAt;
        }
    }
}
