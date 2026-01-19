using CoreAPIIkys_1.Models.ContextClasses;
using CoreAPIIkys_1.Models.Entities;
using CoreAPIIkys_1.Models.RequestModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreAPIIkys_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobApplicationsController : ControllerBase
    {
        private readonly MyContext _context;
        public JobApplicationsController(MyContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(JobApplicationCreateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/cv");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string filename = $"{Guid.NewGuid}_{request.CvFilePath.FileName}";
            string filePath = Path.Combine(uploadsFolder, filename);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await request.CvFilePath.CopyToAsync(fileStream);
            }

            var jobApplication = new JobApplication 
            {
                ApplicantName = request.ApplicantName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PositionId = request.PositionId,
                PrivacyAccepted = request.PrivacyAccepted,
                CvFilePath = "/uploads/cv/" + filename
            };

            _context.jobApplications.Add(jobApplication);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Başvuru başarıyla alınmıştır." });
        }
    }
}
