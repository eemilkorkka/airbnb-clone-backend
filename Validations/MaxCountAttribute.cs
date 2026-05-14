using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Validations
{
    public class MaxCountAttribute : ValidationAttribute
    {
        private readonly int _maxCount;

        public MaxCountAttribute(int maxCount)
        {
            _maxCount = maxCount;
            ErrorMessage = $"The field {{0}} must contain no more than {maxCount} items.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is ICollection collection && collection.Count > _maxCount)
            {
                return new ValidationResult(
                    FormatErrorMessage(validationContext.DisplayName),
                    new[] { validationContext.MemberName! }
                );
            }

            return ValidationResult.Success;
        }
    }
}
