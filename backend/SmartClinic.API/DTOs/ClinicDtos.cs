using SmartClinic.API.Models;
using System.ComponentModel.DataAnnotations;

namespace SmartClinic.API.DTOs
{
    public record DepartmentDto(int Id, string Name, string? Description, bool IsActive, int DoctorCount);

    public record DoctorDto(int Id, string FullName, string Email, string? Phone, int DepartmentId, string DepartmentName, string Qualification, int ExperienceYears, decimal ConsultationFees);
    //public record ScheduleDto(int Id,string FullName,string Email,string? Phone,int DepartmentId,string DepartmentName,string Qualification,int ExperienceYears,decimal ConsultationFees);

    public class CreateDoctorDto()
    {
        [Required]
        public string FullName { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, MinLength(6)]
        public string Password { get; set; } = "";
        public string? Phone { get; set; }
        [Required]
        public int DepartmentId { get; set; }
        [Required]
        public string Qualification { get; set; } = "";
        public int ExperienceYears { get; set; }
        [Required]
        public decimal ConsultationFees { get; set; }
    }

    public class ScheduleSaveDto
    {
        [Required]
        public int DoctorId { get; set; }

        [Range(0, 6)]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public string StartTime { get; set; } = "";

        [Required]
        public string EndTime { get; set; } = "";

        [Range(5, 120)]
        public int SlotDurationMinutes { get; set; } = 15;

    }
    public class BookAppointmentDto
    {
        [Required] public int DoctorId { get; set; }

        [Required] public string Date { get; set; } = ""; // yyyy-MM-dd 

        [Required] public string StartTime { get; set; } = "";  // HH:mm
        [MaxLength(500)] public string? Symptoms { get; set; }
        public string? AiSuggestion { get; set; }
    }

    public record AppointmentDto(int Id, int DoctorId, string DoctorName, string DepartmentName,
         string PatientName, string? Symptoms, DateOnly Date, TimeOnly StartTime,
         AppointmentStatus Status, bool HasPrescription);

    public class CreatePrescriptionDto
    {
        [Required] public int AppointmentId { get; set; }

        [Required] public string Diagnosis { get; set; } = "";

        public string? Notes { get; set; }

        [MinLength(1)]
        public List<PrescriptionItemDto> Items { get; set; } = new();
    }

    public class PrescriptionItemDto
    {
        [Required] public string MedicineName { get; set; } = "";
        [Required] public string Dosage { get; set; } = "";
        [Required] public string Frequency { get; set; } = "";
        [Required] public string Duration { get; set; } = "";
    }
}
