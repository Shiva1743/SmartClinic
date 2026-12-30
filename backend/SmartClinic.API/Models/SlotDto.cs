namespace SmartClinic.API.Models
{
    // Stored Procedure no result lava mate (table nathi, keyless)
    public class SlotDto
    {
        public TimeOnly SlotStart { get; set; }
        public TimeOnly SlotEnd { get; set; }
        public bool IsAvailable { get; set; }
    }
}
