using KoperasiTentera.Models.Common.Results;
using KoperasiTentera.Models.DTOs.Registration;
using KoperasiTentera.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KoperasiTentera.Controllers
{
    [ApiController]
    [Route("api/registration")]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpPost("CheckICNumber")]
        public async Task<IActionResult> CheckICNumber(CheckIcNumberRequest request, CancellationToken cancellationToken)
        {
            var response = await _registrationService.CheckIcAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost("RegistrationStart")]
        public async Task<IActionResult> RegistrationStart([FromBody] StartRegistrationRequest request, CancellationToken cancellationToken)
        {
            var result = await _registrationService.StartRegistrationAsync(request, cancellationToken);
            return ToActionResult(result);
        }

        [HttpPost("SendOTPOnMobileNumber")]
        public async Task<ActionResult<SendMobileOtpResponse>> SendOTPOnMobileNumber([FromBody] SendMobileOtpRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _registrationService.SendMobileOtpAsync(request,cancellationToken);
                return Ok(response);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(new{message = exception.Message});
            }
        }
        [HttpPost("VerifyMobileOTP")]
        public async Task<ActionResult<VerifyMobileOtpResponse>> VerifyMobileOtp(VerifyMobileOtpRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _registrationService.VerifyMobileOtpAsync(request,cancellationToken);
                return Ok(response);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(new { message = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new { message = exception.Message });
            }
        }
        [HttpPost("SendEmailOTP")]
        public async Task<ActionResult<SendMobileOtpResponse>> SendEmailOtp([FromBody] SendMobileOtpRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _registrationService.SendEmailOtpAsync(request,cancellationToken);
                return Ok(response);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(new { message = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new { message = exception.Message });
            }
        }

        [HttpPost("VerifyEmailOTP")]
        public async Task<ActionResult<VerifyMobileOtpResponse>> VerifyEmailOtp([FromBody] VerifyMobileOtpRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _registrationService.VerifyEmailOtpAsync(request,cancellationToken);
                return Ok(response);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(new{ message = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new{ message = exception.Message});
            }
        }
        [HttpPost("AcceptPrivacyPolicy")]
        public async Task<ActionResult<AcceptPrivacyPolicyResponse>> AcceptPrivacyPolicy([FromBody] AcceptPrivacyPolicyRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _registrationService.AcceptPrivacyPolicyAsync(request,cancellationToken);
                return Ok(response);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(new { message = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new { message = exception.Message });
            }
        }
        [HttpPost("SetSecretPIN")]
        public async Task<ActionResult<SetPinResponse>> SetSecretPIN([FromBody] SetPinRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _registrationService.SetPinAsync(request, cancellationToken);
                return Ok(response);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(new { message = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new{ message = exception.Message });
            }
        }
        [HttpPost("VerifyFacialRecognition")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<VerifyFaceResponse>> VerifyFacialRecognition([FromForm] VerifyFaceRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _registrationService.VerifyFaceAsync(request, cancellationToken);
                return Ok(response);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(new { message = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new { message = exception.Message });
            }
        }
        private IActionResult ToActionResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                var response = ApiResponse<T>.Ok(result.Value!, result.Code, result.Message);
                return Ok(response);
            }

            int status;

            switch (result.Code)
            {
                case "VALIDATION_FAILED":
                case "INVALID_OTP":
                case "OTP_EXPIRED":
                case "PIN_MISMATCH":
                case "PRIVACY_NOT_ACCEPTED":
                    status = StatusCodes.Status400BadRequest;
                    break;

                case "ACCOUNT_ALREADY_EXISTS":
                    status = StatusCodes.Status409Conflict;
                    break;

                case "NOT_FOUND":
                    status = StatusCodes.Status404NotFound;
                    break;

                default:
                    status = StatusCodes.Status400BadRequest;
                    break;
            }

            var fail = ApiResponse<T>.Fail(status, result.Code, result.Message, result.Errors);

            return StatusCode(status, fail);
        }
    }
}
