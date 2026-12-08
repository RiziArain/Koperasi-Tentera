using System.ComponentModel.DataAnnotations;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class StartRegistrationRequest
    {
        [Required(ErrorMessage = "IC number is required.")]
        [RegularExpression(@"^\d{12}$",ErrorMessage = "IC number must contain exactly 12 digits.")]
        public string ICNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Customer name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Customer name must be between 3 and 100 characters.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^01\d{8,9}$", ErrorMessage = "Mobile number must be a valid number.")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        public string Email { get; set; } = string.Empty;
    }
}
