using System.ComponentModel.DataAnnotations;

namespace CoreAPIIkys_1.Models.RequestModels
{
    public class JobApplicationCreateRequest
    {

        //Misafir kullanıcı iş başvurusu için gerekli alanlar
        [Required]
        public string ApplicantName { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public int PositionId { get; set; }

        [Range(typeof(bool), "true", "true", 
            ErrorMessage = "Veri işleme onayı zorunludur.")]
        public bool PrivacyAccepted { get; set; }

        [Required]
        public IFormFile CvFilePath { get; set; }
    }
}
