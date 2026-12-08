using KoperasiTentera.Models.Enums;

namespace KoperasiTentera.Models.Entities
{
    public class Registration : BaseEntity
    {
        public string CustomerName { get; set; } = string.Empty;

        public string ICNumber { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public RegistrationStatus Status { get; set; } = RegistrationStatus.PendingOtpMobile;

        public bool IsMobileVerified { get; set; }

        public bool IsEmailVerified { get; set; }

        public bool IsPrivacyAccepted { get; set; }

        public bool IsFaceVerified { get; set; }

        public string? FaceImagePath { get; set; }

        public string? PinHash { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public string? CreatedBy { get; set; }

        public DateTime? LastModifiedAtUtc { get; set; }

        public string? LastModifiedBy { get; set; }
    }
}
