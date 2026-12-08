using KoperasiTentera.Models.Enums;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class CheckIcNumberResponse
    {
        public bool Exists { get; set; }

        public Guid? RegistrationId { get; set; }

        public RegistrationStatus? Status { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
