using CoreAPIIkys_1.Models.Entities;
using CoreAPIIkys_1.Models.SeedHandling;
using Microsoft.EntityFrameworkCore;

namespace CoreAPIIkys_1.Models.ContextClasses
{
    public class MyContext:DbContext
    {
        public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ApplicantHandling.SeedApplicant(modelBuilder);
        }
        public DbSet<JobApplication> jobApplications { get; set; }
    }
}
