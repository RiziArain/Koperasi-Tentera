using KoperasiTentera.Models.Enums;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class AcceptPrivacyPolicyResponse
    {
        public Guid RegistrationId { get; set; }

        public bool IsPrivacyAccepted { get; set; }

        public RegistrationStatus Status { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
