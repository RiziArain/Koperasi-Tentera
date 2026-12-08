using KoperasiTentera.Models.Enums;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class SetPinResponse
    {
        public Guid RegistrationId { get; set; }

        public RegistrationStatus Status { get; set; }

        public string NextStep { get; set; } = "FaceVerification";

        public string Message { get; set; } = string.Empty;
    }
}
