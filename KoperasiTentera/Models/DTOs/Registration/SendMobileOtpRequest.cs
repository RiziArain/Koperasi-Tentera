using System.ComponentModel.DataAnnotations;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class SendMobileOtpRequest
    {
        [Required(ErrorMessage = "Registration ID is required.")]
        public Guid RegistrationId { get; set; }
    }
}
