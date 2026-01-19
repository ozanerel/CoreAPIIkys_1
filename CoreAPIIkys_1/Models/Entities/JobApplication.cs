using CoreAPIIkys_1.Models.Enums;

namespace CoreAPIIkys_1.Models.Entities
{
    public class JobApplication:BaseEntity
    {
        public string ApplicantName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int PositionId { get; set; }
        public bool PrivacyAccepted { get; set; }
        public string CvFilePath { get; set; }

        public ApplicationStatus ApplicationStatus { get; set; }
    }
}
