
using KoperasiTentera.Models.Common.Results;
using KoperasiTentera.Models.DTOs.Registration;
using KoperasiTentera.Models.Entities;
using KoperasiTentera.Models.Enums;
using KoperasiTentera.Repositories.Interfaces;
using KoperasiTentera.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace KoperasiTentera.Services.Implementations
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRepository<Registration> _registrationRepository;
        private readonly IRepository<OtpVerification> _otpRepository;
        private readonly IWebHostEnvironment _environment;

        public RegistrationService(
            IRepository<Registration> registrationRepository,
            IWebHostEnvironment environment,
            IRepository<OtpVerification> otpRepository)
        {
            _registrationRepository = registrationRepository;
            _environment = environment;
            _otpRepository = otpRepository;
        }

        public async Task<CheckIcNumberResponse> CheckIcAsync(
            CheckIcNumberRequest request,
            CancellationToken cancellationToken = default)
        {
            var icNumber = request.ICNumber.Trim();

            var registration = await _registrationRepository.FirstOrDefaultAsync(
                x => x.ICNumber == icNumber, cancellationToken);

            if (registration == null)
            {
                return new CheckIcNumberResponse
                {
                    Exists = false,
                    Message = "IC number is not registered. Please continue registration."
                };
            }

            return new CheckIcNumberResponse
            {
                Exists = true,
                RegistrationId = registration.Id,
                Status = registration.Status,
                Message = "IC number is already registered."
            };
        }

        public async Task<Result<RegistrationResponse>> StartRegistrationAsync(
            StartRegistrationRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.ICNumber) ||
                string.IsNullOrWhiteSpace(request.CustomerName) ||
                string.IsNullOrWhiteSpace(request.MobileNumber) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                return Result<RegistrationResponse>.Failure(
                    "VALIDATION_FAILED", "All fields are required.");
            }

            var icNumber = request.ICNumber.Trim();

            var existingRegistration = await _registrationRepository.FirstOrDefaultAsync(
                x => x.ICNumber == icNumber, cancellationToken);

            if (existingRegistration != null)
            {
                var code = existingRegistration.Status == RegistrationStatus.Completed
                    ? "ACCOUNT_ALREADY_EXISTS"
                    : "REGISTRATION_ALREADY_IN_PROGRESS";

                var message = existingRegistration.Status == RegistrationStatus.Completed
                    ? "An account already exists with this IC number."
                    : "Registration is already in progress for this IC number.";

                return Result<RegistrationResponse>.Failure(code, message);
            }

            var registration = new Registration
            {
                ICNumber = icNumber,
                CustomerName = request.CustomerName.Trim(),
                MobileNumber = request.MobileNumber.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                Status = RegistrationStatus.PendingOtpMobile,
                IsMobileVerified = false,
                IsEmailVerified = false,
                IsPrivacyAccepted = false
            };

            await _registrationRepository.AddAsync(registration, cancellationToken);

            var otp = await GenerateAndStoreOtpAsync(
                registration.Id, OtpChannel.Mobile, cancellationToken);

            await _registrationRepository.SaveChangesAsync(cancellationToken);

            var response = new RegistrationResponse
            {
                RegistrationId = registration.Id,
                Status = registration.Status,
                NextStep = RegistrationNextSteps.VerifyMobileOtp,
                MaskedMobile = RegistrationHelpers.MaskMobile(registration.MobileNumber),
                Message = "Registration started successfully. Mobile OTP is required."
            };

            return Result<RegistrationResponse>.Success(
                response, "REGISTRATION_STARTED", response.Message);
        }

        public async Task<SendMobileOtpResponse> SendMobileOtpAsync(SendMobileOtpRequest request,CancellationToken cancellationToken = default)
        {
            var registration = await _registrationRepository.FirstOrDefaultAsync(x => x.Id == request.RegistrationId,cancellationToken);

            if (registration is null)
            {
                throw new KeyNotFoundException("Registration was not found.");
            }

            var otp = RandomNumberGenerator.GetInt32(100000,1000000).ToString();

            var expiresAtUtc = DateTime.UtcNow.AddMinutes(5);

            var otpHash = Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(otp)));

            var otpVerification = new OtpVerification
            {
                Id = Guid.NewGuid(),
                RegistrationId = registration.Id,
                Channel = OtpChannel.Mobile,
                OtpHash = otpHash,
                ExpiresAtUtc = expiresAtUtc,
                Attempts = 0,
                IsUsed = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _otpRepository.AddAsync(otpVerification,cancellationToken);

            registration.Status = RegistrationStatus.PendingOtpMobile;

            _registrationRepository.Update(registration);

            await _otpRepository.SaveChangesAsync(cancellationToken);

            return new SendMobileOtpResponse
            {
                RegistrationId = registration.Id,
                Channel = "Mobile",
                ExpiresAtUtc = expiresAtUtc,
                Message =
                    "Mobile OTP has been generated successfully.",
                DevelopmentOtp = _environment.IsDevelopment()
                    ? otp
                    : null
            };
        }
        public async Task<VerifyMobileOtpResponse> VerifyMobileOtpAsync(VerifyMobileOtpRequest request,CancellationToken cancellationToken = default)
        {
            var registration =await _registrationRepository.FirstOrDefaultAsync(x => x.Id == request.RegistrationId, cancellationToken);

            if (registration is null)
            {
                throw new KeyNotFoundException(
                    "Registration was not found.");
            }

            var otpRecords = await _otpRepository.FindAsync(x => x.RegistrationId == request.RegistrationId && x.Channel == OtpChannel.Mobile && !x.IsUsed,cancellationToken);

            var otpRecord = otpRecords.OrderByDescending(x => x.CreatedAtUtc).FirstOrDefault();

            if (otpRecord is null)
            {
                throw new InvalidOperationException(
                    "No active mobile OTP was found.");
            }

            if (otpRecord.ExpiresAtUtc < DateTime.UtcNow)
            {
                throw new InvalidOperationException(
                    "OTP has expired.");
            }

            if (otpRecord.Attempts >= 5)
            {
                throw new InvalidOperationException(
                    "Maximum OTP attempts exceeded.");
            }

            otpRecord.Attempts++;

            var enteredOtpHash = Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(request.Otp)));

            var isOtpValid = CryptographicOperations.FixedTimeEquals(Convert.FromHexString(otpRecord.OtpHash),Convert.FromHexString(enteredOtpHash));

            if (!isOtpValid)
            {
                _otpRepository.Update(otpRecord);

                await _otpRepository.SaveChangesAsync(cancellationToken);
                throw new InvalidOperationException("Invalid OTP.");
            }

            otpRecord.IsUsed = true;

            registration.IsMobileVerified = true;
            registration.Status = RegistrationStatus.PendingOtpEmail;

            _otpRepository.Update(otpRecord);
            _registrationRepository.Update(registration);
            await _otpRepository.SaveChangesAsync(cancellationToken);

            return new VerifyMobileOtpResponse
            {
                RegistrationId = registration.Id,
                IsVerified = true,
                Message = "Mobile OTP verified successfully."
            };
        }
        public async Task<SendMobileOtpResponse> SendEmailOtpAsync(SendMobileOtpRequest request,CancellationToken cancellationToken = default)
        {
            var registration =await _registrationRepository.FirstOrDefaultAsync(x => x.Id == request.RegistrationId,cancellationToken);

            if (registration is null)
            {
                throw new KeyNotFoundException("Registration was not found.");
            }

            if (!registration.IsMobileVerified)
            {
                throw new InvalidOperationException("Mobile OTP must be verified first.");
            }

            if (string.IsNullOrWhiteSpace(registration.Email))
            {
                throw new InvalidOperationException("Registration email was not found.");
            }

            var otp = RandomNumberGenerator.GetInt32(100000,1000000).ToString();

            var expiresAtUtc = DateTime.UtcNow.AddMinutes(5);

            var otpHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));

            var otpVerification = new OtpVerification
            {
                Id = Guid.NewGuid(),
                RegistrationId = registration.Id,
                Channel = OtpChannel.Email,
                OtpHash = otpHash,
                ExpiresAtUtc = expiresAtUtc,
                Attempts = 0,
                IsUsed = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _otpRepository.AddAsync(otpVerification,cancellationToken);

            registration.Status = RegistrationStatus.PendingOtpEmail;

            _registrationRepository.Update(registration);

            await _otpRepository.SaveChangesAsync(cancellationToken);

            return new SendMobileOtpResponse
            {
                RegistrationId = registration.Id,
                Channel = "Email",
                ExpiresAtUtc = expiresAtUtc,
                Message = "Email OTP has been generated successfully.",
                DevelopmentOtp = _environment.IsDevelopment() ? otp : null
            };
        }
        public async Task<VerifyMobileOtpResponse> VerifyEmailOtpAsync(VerifyMobileOtpRequest request,CancellationToken cancellationToken = default)
        {
            var registration = await _registrationRepository.FirstOrDefaultAsync(x => x.Id == request.RegistrationId,cancellationToken);

            if (registration is null)
            {
                throw new KeyNotFoundException("Registration was not found.");
            }

            if (!registration.IsMobileVerified)
            {
                throw new InvalidOperationException("Mobile OTP must be verified first.");
            }

            var otpRecords = await _otpRepository.FindAsync(x => x.RegistrationId == request.RegistrationId && x.Channel == OtpChannel.Email && !x.IsUsed, cancellationToken);

            var otpRecord = otpRecords.OrderByDescending(x => x.CreatedAtUtc).FirstOrDefault();

            if (otpRecord is null)
            {
                throw new InvalidOperationException("No active email OTP was found.");
            }

            if (otpRecord.ExpiresAtUtc < DateTime.UtcNow)
            {
                throw new InvalidOperationException("Email OTP has expired.");
            }

            if (otpRecord.Attempts >= 5)
            {
                throw new InvalidOperationException("Maximum OTP attempts exceeded.");
            }

            otpRecord.Attempts++;

            var enteredOtpHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.Otp)));
            var isOtpValid = CryptographicOperations.FixedTimeEquals(Convert.FromHexString(otpRecord.OtpHash),Convert.FromHexString(enteredOtpHash));

            if (!isOtpValid)
            {
                _otpRepository.Update(otpRecord);
                await _otpRepository.SaveChangesAsync(cancellationToken);
                throw new InvalidOperationException("Invalid email OTP.");
            }

            otpRecord.IsUsed = true;

            registration.IsEmailVerified = true;
            registration.Status = RegistrationStatus.PendingPrivacyPolicy;

            _otpRepository.Update(otpRecord);
            _registrationRepository.Update(registration);

            await _otpRepository.SaveChangesAsync(cancellationToken);

            return new VerifyMobileOtpResponse
            {
                RegistrationId = registration.Id,
                IsVerified = true,
                Message = "Email OTP verified successfully."
            };
        }
        public async Task<AcceptPrivacyPolicyResponse> AcceptPrivacyPolicyAsync(AcceptPrivacyPolicyRequest request,CancellationToken cancellationToken = default)
        {
            var registration =await _registrationRepository.FirstOrDefaultAsync(x => x.Id == request.RegistrationId, cancellationToken);

            if (registration is null)
            {
                throw new KeyNotFoundException("Registration was not found.");
            }

            if (!registration.IsMobileVerified)
            {
                throw new InvalidOperationException("Mobile OTP must be verified first.");
            }

            if (!registration.IsEmailVerified)
            {
                throw new InvalidOperationException("Email OTP must be verified first.");
            }

            if (!request.Accepted)
            {
                throw new InvalidOperationException("Privacy policy must be accepted.");
            }

            registration.IsPrivacyAccepted = true;
            registration.Status = RegistrationStatus.PendingPin;

            _registrationRepository.Update(registration);

            await _registrationRepository.SaveChangesAsync(cancellationToken);

            return new AcceptPrivacyPolicyResponse
            {
                RegistrationId = registration.Id,
                IsPrivacyAccepted = true,
                Status = registration.Status,
                Message = "Privacy policy accepted successfully."
            };
        }

        public async Task<SetPinResponse> SetPinAsync(SetPinRequest request, CancellationToken cancellationToken = default)
        {
            var registration = await _registrationRepository.FirstOrDefaultAsync(x => x.Id == request.RegistrationId, cancellationToken);

            if (registration is null)
            {
                throw new KeyNotFoundException("Registration was not found.");
            }

            if (!registration.IsMobileVerified)
            {
                throw new InvalidOperationException("Mobile OTP must be verified first.");
            }

            if (!registration.IsEmailVerified)
            {
                throw new InvalidOperationException("Email OTP must be verified first.");
            }

            if (!registration.IsPrivacyAccepted)
            {
                throw new InvalidOperationException("Privacy policy must be accepted first.");
            }

            if (registration.Status != RegistrationStatus.PendingPin)
            {
                throw new InvalidOperationException("PIN setup is not available at the current step.");
            }

            if (request.Pin != request.ConfirmPin)
            {
                throw new InvalidOperationException("PIN and confirm PIN must match.");
            }

            registration.PinHash = HashPin(request.Pin);
            registration.Status = RegistrationStatus.PendingFaceVerification;

            _registrationRepository.Update(registration);

            await _registrationRepository.SaveChangesAsync(cancellationToken);

            return new SetPinResponse
            {
                RegistrationId = registration.Id,
                Status = registration.Status,
                NextStep = "FaceVerification",
                Message = "PIN set successfully. Please complete face verification."
            };
        }

        private static string HashPin(string pin)
        {
            const int iterations = 100_000;
            const int saltSize = 16;
            const int hashSize = 32;

            var salt = RandomNumberGenerator.GetBytes(saltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(pin, salt, iterations, HashAlgorithmName.SHA256, hashSize);
            return string.Join(".", "PBKDF2-SHA256", iterations, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }

        public async Task<VerifyFaceResponse> VerifyFaceAsync(VerifyFaceRequest request,CancellationToken cancellationToken = default)
        {
            var registration = await _registrationRepository.FirstOrDefaultAsync(x => x.Id == request.RegistrationId,cancellationToken);

            if (registration is null)
            {
                throw new KeyNotFoundException("Registration was not found.");
            }

            if (!registration.IsPrivacyAccepted)
            {
                throw new InvalidOperationException("Privacy policy must be accepted first.");
            }

            if (string.IsNullOrWhiteSpace(registration.PinHash))
            {
                throw new InvalidOperationException("PIN must be set before face verification.");
            }

            if (registration.Status != RegistrationStatus.PendingFaceVerification)
            {
                throw new InvalidOperationException("Face verification is not available at the current step.");
            }

            if (request.FaceImage is null || request.FaceImage.Length == 0)
            {
                throw new InvalidOperationException("Face image is required.");
            }

            const long maxFileSize = 5 * 1024 * 1024;

            if (request.FaceImage.Length > maxFileSize)
            {
                throw new InvalidOperationException("Face image cannot exceed 5 MB.");
            }

            var allowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase){".jpg",".jpeg",".png"};

            var extension = Path.GetExtension(request.FaceImage.FileName);

            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException("Only JPG, JPEG and PNG images are allowed.");
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(),"wwwroot"),"faces",registration.Id.ToString());

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

            var filePath = Path.Combine(uploadsFolder,fileName);

            await using (var stream = new FileStream(filePath,FileMode.CreateNew))
            {
                await request.FaceImage.CopyToAsync(stream,cancellationToken);
            }

            var relativePath = $"/faces/{registration.Id}/{fileName}";

            registration.FaceImagePath = relativePath;
            registration.IsFaceVerified = true;
            registration.Status = RegistrationStatus.Completed;

            _registrationRepository.Update(registration);

            await _registrationRepository.SaveChangesAsync(cancellationToken);

            return new VerifyFaceResponse
            {
                RegistrationId = registration.Id,
                IsFaceVerified = true,
                Status = registration.Status,
                Message = "Face verification completed successfully."
            };
        }

        private async Task<string> GenerateAndStoreOtpAsync(Guid registrationId, OtpChannel channel, CancellationToken cancellationToken)
        {
            var plainOtp = RegistrationHelpers.GenerateOtp();

            var otp = new OtpVerification
            {
                RegistrationId = registrationId,
                Channel = channel,
                OtpHash = RegistrationHelpers.HashOtp(plainOtp),
                ExpiresAtUtc = DateTime.UtcNow.Add(RegistrationHelpers.OtpValidity),
                Attempts = 0,
                IsUsed = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _otpRepository.AddAsync(otp, cancellationToken);

            return plainOtp;
        }
    }
}
