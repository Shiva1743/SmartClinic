namespace SmartClinic.API.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int DepartmentId { get; set; }
        public String Qualification { get; set; }
        public int ExperienceYears { get; set; }
        public decimal ConsultationFees { get; set; }

        public ApplicationUser User { get; set; } = null!;
        public Department Department { get; set; } = null!;
    }
}
