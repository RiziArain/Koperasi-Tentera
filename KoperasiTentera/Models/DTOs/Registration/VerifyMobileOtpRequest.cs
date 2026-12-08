using System.ComponentModel.DataAnnotations;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class VerifyMobileOtpRequest
    {
        [Required(ErrorMessage = "Registration ID is required.")]
        public Guid RegistrationId { get; set; }

        [Required(ErrorMessage = "OTP is required.")]
        [RegularExpression(
            @"^\d{6}$",
            ErrorMessage = "OTP must contain exactly 6 digits.")]
        public string Otp { get; set; } = string.Empty;
    }
}
