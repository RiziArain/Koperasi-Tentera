using System.ComponentModel.DataAnnotations;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class AcceptPrivacyPolicyRequest
    {
        [Required(ErrorMessage = "Registration ID is required.")]
        public Guid RegistrationId { get; set; }

        public bool Accepted { get; set; }
    }
}
