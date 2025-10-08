using JobApplicationTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        // DbSets for each entity
        public DbSet<Models.User> Users { get; set; }
        public DbSet<Models.Company> Companies { get; set; }    // Here I changes Company to Models.Company
        public DbSet<Models.Role> Roles { get; set; }
        public DbSet<Models.Application> Applications { get; set; }
        public DbSet<Models.Status> Statuses { get; set; }
        public DbSet<Models.Interview> Interviews { get; set; }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    // Additional configurations can be added here if needed
        //}
    }
}
