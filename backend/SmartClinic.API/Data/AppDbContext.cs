using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartClinic.API.Models;

namespace SmartClinic.API.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Patient> Patients => Set<Patient>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // Identity tables mate jaruri

            builder.Entity<Doctor>().Property(d => d.ConsultationFees).HasPrecision(10,2);

            // 1 doctor = 1 user
            builder.Entity<Doctor>().HasIndex(d => d.UserId).IsUnique();
            builder.Entity<Patient>().HasIndex(d => d.UserId).IsUnique();
        }

    }
}
