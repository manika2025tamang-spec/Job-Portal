using JobPortal.Data;
using JobPortal.EntityModel;
using JobPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public DashboardController(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public IActionResult Index()
        {
            // Total jobs posted
            var totalJobs = _applicationDbContext.JobDescription.Count();
            // Active jobs (end date not passed)
            var activeJobs = _applicationDbContext.JobDescription
                .Where(x => x.EndDate >= DateTime.Now).Count();
            // Total applications received
            var totalApplications = _applicationDbContext.JobApplications.Count();
            // Accepted/Hired this month
            var hiredThisMonth = _applicationDbContext.JobApplications
                .Where(x => x.Status == "Accepted" &&
                            x.AppliedDate.Month == DateTime.Now.Month &&
                            x.AppliedDate.Year == DateTime.Now.Year).Count();
            // Pending applications
            var pendingCount = _applicationDbContext.JobApplications
                .Where(x => x.Status == "Pending").Count();
            // Accepted applications
            var acceptedCount = _applicationDbContext.JobApplications
                .Where(x => x.Status == "Accepted").Count();
            // Rejected applications
            var rejectedCount = _applicationDbContext.JobApplications
                .Where(x => x.Status == "Rejected").Count();
            // Recent 4 jobs
            var recentJobs = _applicationDbContext.JobDescription
                .OrderByDescending(x => x.JobDescriptionId)
                .Take(4)
                .ToList();
            // Recent 4 applications
            var recentApplications = _applicationDbContext.JobApplications
                .Include(x => x.JobDescription)
                .OrderByDescending(x => x.AppliedDate)
                .Take(4)
                .ToList();

            ViewBag.TotalJobs = totalJobs;
            ViewBag.ActiveJobs = activeJobs;
            ViewBag.TotalApplications = totalApplications;
            ViewBag.HiredThisMonth = hiredThisMonth;
            ViewBag.PendingCount = pendingCount;
            ViewBag.AcceptedCount = acceptedCount;
            ViewBag.RejectedCount = rejectedCount;
            ViewBag.RecentJobs = recentJobs;
            ViewBag.RecentApplications = recentApplications;

            return View();
        }

        // All applications page
        public IActionResult Applications()
        {
            var applications = _applicationDbContext.JobApplications
                .Include(x => x.JobDescription)
                .OrderByDescending(x => x.AppliedDate)
                .ToList();

            return View(applications);
        }

        // Update application status
        public IActionResult UpdateStatus(int id, string status)
        {
            var application = _applicationDbContext.JobApplications
                .FirstOrDefault(x => x.JobApplicationId == id);

            if (application != null)
            {
                application.Status = status;
                _applicationDbContext.SaveChanges();
                TempData["Success"] = "Application status updated!";
            }
            return RedirectToAction("Applications");
        }
    }
}