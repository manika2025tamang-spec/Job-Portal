using JobPortal.EntityModel;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobPortal.Models
{
    public class JobApplicationViewModel
    {
        public int JobApplicationId { get; set; }
        public int JobDescriptionId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string CoverLetter { get; set; } = string.Empty;
        public DateTime AppliedDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";

        // For displaying job details in views
        public string? Position { get; set; }
        public string? CompanyName { get; set; }
        public string? Salary { get; set; }
        public DateTime? EndDate { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public DateTime? DateOfBirth { get; set; }

        // For dropdowns
        public List<SelectListItem> JobList { get; set; } = new List<SelectListItem>();

        // For listing all applications
        public List<JobApplication> JobApplicationList { get; set; } = new List<JobApplication>();
    }
}