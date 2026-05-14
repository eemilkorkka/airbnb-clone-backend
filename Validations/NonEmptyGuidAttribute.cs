using System.ComponentModel.DataAnnotations;

namespace Airbnb.Validations
{
    public class NonEmptyGuidAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is Guid guid && guid == Guid.Empty)
                return new ValidationResult("Id must be a valid non-empty GUID.");

            return ValidationResult.Success;
        }
    }
}
