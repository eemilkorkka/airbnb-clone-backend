using System.ComponentModel.DataAnnotations;
using Airbnb.Enums;
using Airbnb.Interfaces;
using Airbnb.Validations;

namespace Airbnb.Models
{
    public class OptionalUserInfo : IAuditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [NonEmptyGuid]
        public Guid UserId { get; set; } = Guid.NewGuid();

        [MaxLength(40)]
        public string? School { get; set; }

        [MaxLength(40)]
        public string? Travel { get; set; }

        [MaxLength(20)]
        public string? Work { get; set; }

        [MaxLength(40)]
        public string? Pets { get; set; }

        public bool? ShowDecadeBorn { get; set; } = false;

        [MaxLength(40)]
        public string? MostUselessSkill { get; set; }

        [MaxLength(40)]
        public string? FunFact { get; set; }

        [MaxLength(40)]
        public string? SpendTooMuchTimeOn { get; set; }

        [MaxLength(40)]
        public string? FavoriteSongInHighSchool { get; set; }

        [MaxLength(40)]
        public string? BiographyTitle { get; set; }

        [MaxLength(40)]
        public string? ObsessedWith { get; set; }

        public List<Languages>? Languages { get; set; } = new();

        [MaxCount(20)]
        public List<Interests>? Interests { get; set; } = new();

        [MaxLength(40)]
        public string? Location { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
