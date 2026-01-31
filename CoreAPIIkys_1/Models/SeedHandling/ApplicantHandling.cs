using CoreAPIIkys_1.Models.Entities;
using CoreAPIIkys_1.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace CoreAPIIkys_1.Models.SeedHandling
{
    public class ApplicantHandling
    {
        public static void SeedApplicant(ModelBuilder modelBuilder)
        {
            JobApplication jobApplication = new JobApplication 
            {
                Id = 1,
                ApplicantName = "Mehmet Demir",
                Email = "mehmet@example.com",
                PhoneNumber = "05001112233",
                Address = "Istanbul, Turkey",
                ApplicationStatus = ApplicationStatus.Pending,
                CvFilePath = "CVs/MehmetDemir.pdf",
                PositionId = 2
            };

            modelBuilder.Entity<JobApplication>().HasData(jobApplication);
        }
    }
}
