using System.ComponentModel.DataAnnotations;

namespace SmartClinic.API.Models
{
    public class PrescriptionItem
    {
        public int Id { get; set; }
        public int PrescriptionId { get; set; }
        public string MedicineName { get; set; } = "";
        public string Dosage { get; set; } = ""; // 500mg
        public string Frequency { get; set; } = ""; // 1-0-1
        public string Duration { get; set; } = ""; // 5 day
    }
}