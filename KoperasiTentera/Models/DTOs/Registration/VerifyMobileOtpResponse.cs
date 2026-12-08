namespace KoperasiTentera.Models.DTOs.Registration
{
    public class VerifyMobileOtpResponse
    {
        public Guid RegistrationId { get; set; }

        public bool IsVerified { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
