namespace SmartClinic.API.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public String? Gender { get; set; }
        public String? BloodGroup { get; set; }
        public String? Phone { get; set; }
        public String? Address { get; set; }

        public ApplicationUser User { get; set; } = null!;
    }
}
