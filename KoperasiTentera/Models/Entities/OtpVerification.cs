using KoperasiTentera.Models.Enums;

namespace KoperasiTentera.Models.Entities
{
    public class OtpVerification
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid RegistrationId { get; set; }

        public OtpChannel Channel { get; set; }

        public string OtpHash { get; set; } = string.Empty;

        public DateTime ExpiresAtUtc { get; set; }

        public int Attempts { get; set; }

        public bool IsUsed { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
