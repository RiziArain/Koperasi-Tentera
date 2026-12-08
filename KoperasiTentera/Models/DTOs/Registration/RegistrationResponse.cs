using KoperasiTentera.Models.Enums;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class RegistrationResponse
    {
        public Guid? RegistrationId { get; set; }

        public RegistrationStatus Status { get; set; }

        public string? NextStep { get; set; }

        public string? MaskedMobile { get; set; }

        public string? MaskedEmail { get; set; }

        public string? Message { get; set; }
    }
}
