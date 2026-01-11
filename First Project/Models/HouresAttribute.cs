using System.ComponentModel.DataAnnotations;

namespace First_Project.Models
{
    public class HouresAttribute:ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is int hours && hours % 3==0)
                return ValidationResult.Success;

            return new ValidationResult("Hours must be divide  3");
    }
}
}
