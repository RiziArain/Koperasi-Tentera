
using KoperasiTentera.Models.Common.Results;
using KoperasiTentera.Models.DTOs.Registration;

namespace KoperasiTentera.Services.Interfaces
{
    public interface IRegistrationService
    {
        Task<CheckIcNumberResponse> CheckIcAsync(CheckIcNumberRequest request,CancellationToken cancellationToken = default);
        Task<Result<RegistrationResponse>> StartRegistrationAsync(StartRegistrationRequest request,CancellationToken cancellationToken = default);
        Task<SendMobileOtpResponse> SendMobileOtpAsync(SendMobileOtpRequest request,CancellationToken cancellationToken = default);
        Task<VerifyMobileOtpResponse> VerifyMobileOtpAsync(VerifyMobileOtpRequest request,CancellationToken cancellationToken = default);
        Task<SendMobileOtpResponse> SendEmailOtpAsync(SendMobileOtpRequest request,CancellationToken cancellationToken = default);
        Task<VerifyMobileOtpResponse> VerifyEmailOtpAsync(VerifyMobileOtpRequest request,CancellationToken cancellationToken = default);
        Task<AcceptPrivacyPolicyResponse> AcceptPrivacyPolicyAsync(AcceptPrivacyPolicyRequest request,CancellationToken cancellationToken = default);
        Task<SetPinResponse> SetPinAsync(SetPinRequest request,CancellationToken cancellationToken = default);
        Task<VerifyFaceResponse> VerifyFaceAsync(VerifyFaceRequest request,CancellationToken cancellationToken = default);
    }
}
