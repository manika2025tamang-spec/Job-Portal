
using JobPortal.EntityModel;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Data
{
    
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Organization> Organization { get; set; }
        public DbSet<Vendor> Vendor { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<JobDescription> JobDescription { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
    }
}

