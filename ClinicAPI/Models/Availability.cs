namespace ClinicAPI.Models
{
    public class Availability
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public DateTime AvailableDate { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public bool IsBooked { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public User Doctor { get; set; } = null!;
        public ICollection<Appointement> Appointements { get; set; } = new List<Appointement>();
    }
}
