namespace ClinicAPI.DTOs
{
    public class AddAvailabilityRequest
    {
        public DateTime AvailableDate { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
    }

    public class AvailabilityResponse
    {
        public int Id { get; set; }
        public DateTime AvailableDate { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public bool IsBooked { get; set; }
        public string DoctorName { get; set; } = string.Empty;
    }
}
