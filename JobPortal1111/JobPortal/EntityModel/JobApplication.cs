using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortal.EntityModel
{
    public class JobApplication
    {
        [Key]
        public int JobApplicationId { get; set; }

        public int JobDescriptionId { get; set; }

        [ForeignKey("JobDescriptionId")]
        public JobDescription? JobDescription { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string CoverLetter { get; set; } = string.Empty;

        public DateTime AppliedDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected
        public string FullName { get; set; }
        public string Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}