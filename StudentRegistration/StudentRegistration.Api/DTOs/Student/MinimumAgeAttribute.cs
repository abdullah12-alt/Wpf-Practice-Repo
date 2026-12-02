using System.ComponentModel.DataAnnotations;

namespace StudentRegistration.Api.DTOs.Student
{
    public class MinimumAgeAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;
        public MinimumAgeAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateOnly dateOfBirth)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var age = today.Year - dateOfBirth.Year;
                if (dateOfBirth > today.AddYears(-age))
                {
                    age--;
                }
                if (age < _minimumAge)
                {
                    return new ValidationResult($"The student must be at least {_minimumAge} years old.");
                }
            }
            return ValidationResult.Success;
        }
    }
}
