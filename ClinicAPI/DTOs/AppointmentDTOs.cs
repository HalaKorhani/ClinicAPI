namespace ClinicAPI.DTOs
{
    public class BookAppointmentRequest
    {
        public int DoctorId { get; set; }
        public int AvailabilityId { get; set; }
        public string? Notes { get; set; }
    }

    public class AppointmentResponse
    {
        public int Id { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
