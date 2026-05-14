using Microsoft.EntityFrameworkCore.Storage.Json;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Validations
{
    public class ValidDateOfBirthAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is DateTime date)
            {
                if (date == DateTime.MinValue)
                    return new ValidationResult("DateOfBirth is required.");

                if (date > DateTime.UtcNow)
                    return new ValidationResult("DateOfBirth cannot be in the future.");
            }

            return ValidationResult.Success;
        }
    }
}
