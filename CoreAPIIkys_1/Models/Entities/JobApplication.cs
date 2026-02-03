using CoreAPIIkys_1.Models.Enums;

namespace CoreAPIIkys_1.Models.Entities
{
    public class JobApplication:BaseEntity
    {
        // Misafir doldurur
        public string ApplicantName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int PositionId { get; set; }
        public bool PrivacyAccepted { get; set; }
        public string CvFilePath { get; set; }


        // Admin doldurur (nullable!)
        public string? TCKN { get; set; }
        public DateTime? BirthDate { get; set; }
        public decimal? Salary { get; set; }

        public Gender? Gender { get; set; }
        public MaritalStatus? MaritalStatus { get; set; }
        public JobType? JobType { get; set; }
        public int BranchId { get; set; }

        public ApplicationStatus ApplicationStatus { get; set; }
    }
}
