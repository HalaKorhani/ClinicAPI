using System;

namespace ClinicAPI.Models
{
    public class Appointement
    {




        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public int AvailabilityId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User Doctor { get; set; } = null!;
        public User Patient { get; set; } = null!;
        public Availability Availability { get; set; } = null!;
    }


    }

