namespace ClinicAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Gender { get; set; }
        public int? Age { get; set; }
        public string? Region { get; set; }
        public string? Specialty { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Availability> Availabilities { get; set; } = new List<Availability>();
        public ICollection<Appointement> AppointementsAsDoctor { get; set; } = new List<Appointement>();
        public ICollection<Appointement> AppointementsAsPatient { get; set; } = new List<Appointement>();
      
    }
}
