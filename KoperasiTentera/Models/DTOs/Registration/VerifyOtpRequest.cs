using KoperasiTentera.Models.Enums;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class VerifyOtpRequest
    {
        public Guid RegistrationId { get; set; }

        public OtpChannel Channel { get; set; }

        public string Otp { get; set; } = string.Empty;
    }
}
