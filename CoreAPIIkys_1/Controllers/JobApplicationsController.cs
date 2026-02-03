using CoreAPIIkys_1.Models.ContextClasses;
using CoreAPIIkys_1.Models.Entities;
using CoreAPIIkys_1.Models.Enums;
using CoreAPIIkys_1.Models.RequestModels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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


        //Misafir kullanıcı iş başvurusu 
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] JobApplicationCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string fileName = null;

            if (request.CvFilePath != null)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/cv");
                Directory.CreateDirectory(uploads);

                fileName = Guid.NewGuid() + Path.GetExtension(request.CvFilePath.FileName);
                var filePath = Path.Combine(uploads, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await request.CvFilePath.CopyToAsync(stream);
            }

            JobApplication jobApplication = new JobApplication
            {
                ApplicantName = request.ApplicantName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                PositionId = request.PositionId,
                PrivacyAccepted = request.PrivacyAccepted,
                CvFilePath = fileName,
                BranchId = 0, //Admin dolduracak
                //ApplicateDate = DateTime.Now,
                ApplicationStatus = ApplicationStatus.Pending
            };

            _context.jobApplications.Add(jobApplication);
            await _context.SaveChangesAsync();

            return Ok();
        }


        //Admin tüm başvurular
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var applications = await _context.jobApplications.ToListAsync();
            return Ok(applications);
        }

        //Admin tek başvuru
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var application = await _context.jobApplications.FirstOrDefaultAsync(x => x.Id == id);
            if (application == null)
                return NotFound();
            return Ok(application);
        }

        //Admin başvuru onaylama
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(int id, [FromBody] JobApplicationApproveRequest request)
        {
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}

            var application = await _context.jobApplications.FindAsync(id);
            if (application == null)
                return NotFound();

            //Admin doldurur
            application.TCKN = request.TCKN;
            application.BirthDate = request.BirthDate;
            application.Salary = request.Salary;
            application.Gender = request.Gender;
            application.MaritalStatus = request.MaritalStatus;
            application.JobType = request.JobType;
            application.BranchId = request.BranchId;

            application.ApplicationStatus = ApplicationStatus.Approved;
            application.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok("Başvuru onaylandı!");
        }

        //Admin başvuru reddetme
        [HttpPut("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var application = await _context.jobApplications.FindAsync(id);
            if (application == null)
                return NotFound();
            application.ApplicationStatus = ApplicationStatus.Rejected;
            application.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return Ok("Başvuru reddedildi!");
        }
    }
}


