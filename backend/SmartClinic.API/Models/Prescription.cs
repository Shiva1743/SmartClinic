namespace SmartClinic.API.Models
{
    public class Prescription
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }

        public string Diagnosis { get; set; } = "";
        public string? Notes { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

        public Appointment Appointment { get; set; } = null!;

        public List<PrescriptionItem> Items { get; set; } = new();
    }
}
