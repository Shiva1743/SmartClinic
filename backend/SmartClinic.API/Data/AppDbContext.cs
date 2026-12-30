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

        public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Prescription> Prescriptions => Set<Prescription>();
        public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
        public DbSet<SlotDto> Slots => Set<SlotDto>(); // stored procedure result

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // Identity tables mate jaruri
            builder.Entity<SlotDto>().HasNoKey().ToView(null);


            builder.Entity<Doctor>().Property(d => d.ConsultationFees).HasPrecision(10,2);

            // 1 doctor = 1 user
            builder.Entity<Doctor>().HasIndex(d => d.UserId).IsUnique();
            builder.Entity<Patient>().HasIndex(d => d.UserId).IsUnique();

            builder.Entity<Appointment>().Property(a => a.Status).HasConversion<string>();

            // Same doctor + date + time ma 2 booking na thay
            // (Cancelled na hoy eva data ma filteration nai thase and fast search kare evi index banavi chhe)
            builder.Entity<Appointment>().HasIndex(a => new {a.DoctorId,a.AppointmentDate,a.StartTime})
                .IsUnique().HasFilter("[Status] <> 'Cancelled'");

            builder.Entity<Appointment>().HasOne(a => a.Doctor)
                .WithMany().HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>().HasOne(a=>a.Patient).WithMany()
                .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
        }

    }
}
