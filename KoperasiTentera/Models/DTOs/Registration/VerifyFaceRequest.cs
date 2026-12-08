using System.ComponentModel.DataAnnotations;

namespace KoperasiTentera.Models.DTOs.Registration
{
    public class VerifyFaceRequest
    {
        [Required(ErrorMessage = "Registration ID is required.")]
        public Guid RegistrationId { get; set; }

        [Required(ErrorMessage = "Face image is required.")]
        public IFormFile? FaceImage { get; set; }
    }
}
