using CoreAPIIkys_1.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace CoreAPIIkys_1.Models.RequestModels
{
    public class JobApplicationApproveRequest
    {
        //MVC admin başvuranı onaylarken kullanacağı istek modeli
        [Required]
        public string TCKN { get; set; }
        [Required]  
        public DateTime BirthDate { get; set; }
        [Required]
        public decimal Salary { get; set; }

        [Required]
        public Gender Gender { get; set; }
        [Required]
        public MaritalStatus MaritalStatus { get; set; }
        [Required]
        public JobType JobType { get; set; }

        [Required]
        public int BranchId { get; set; }
        //[Required]
        //public int DepartmantId { get; set; }
    }
}
