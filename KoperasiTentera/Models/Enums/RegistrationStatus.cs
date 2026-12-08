namespace KoperasiTentera.Models.Enums
{
    public enum RegistrationStatus
    {
        PendingOtpMobile = 1,
        PendingOtpEmail = 2,
        PendingPrivacyPolicy = 3,
        PendingPin = 4,
        PendingFaceVerification = 5,
        Completed = 6
    }
}
