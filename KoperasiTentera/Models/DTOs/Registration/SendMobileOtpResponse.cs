namespace KoperasiTentera.Models.DTOs.Registration
{
    public class SendMobileOtpResponse
    {
        public Guid RegistrationId { get; set; }

        public string Channel { get; set; } = "Mobile";

        public DateTime ExpiresAtUtc { get; set; }

        public string Message { get; set; } = string.Empty;

        // Sirf development testing ke liye.
        public string? DevelopmentOtp { get; set; }
    }
}
