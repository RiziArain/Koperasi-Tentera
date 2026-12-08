using System.ComponentModel.DataAnnotations;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class SetPinRequest : IValidatableObject
    {
        [Required(ErrorMessage = "Registration ID is required.")]
        public Guid RegistrationId { get; set; }

        [Required(ErrorMessage = "PIN is required.")]
        [RegularExpression(
            @"^\d{6}$",
            ErrorMessage = "PIN must contain exactly 6 digits.")]
        public string Pin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm PIN is required.")]
        [RegularExpression(
            @"^\d{6}$",
            ErrorMessage = "Confirm PIN must contain exactly 6 digits.")]
        public string ConfirmPin { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Pin != ConfirmPin)
            {
                yield return new ValidationResult(
                    "PIN and confirm PIN must match.",
                    [nameof(Pin), nameof(ConfirmPin)]);
            }

            if (Pin.Distinct().Count() == 1)
            {
                yield return new ValidationResult(
                    "PIN cannot contain the same digit repeatedly.",
                    [nameof(Pin)]);
            }
        }
    }
}
