using ClinicAPI.Data;
using ClinicAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Services
{
    public class AvailabilityService
    {
        private readonly AppDbContext _db;

        public AvailabilityService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> AddAvailabilityAsync(int doctorId, DateTime date, string startTime, string endTime)
        {
            bool exists = await _db.Availabilities
                .AnyAsync(a => a.DoctorId == doctorId
                    && a.AvailableDate.Year == date.Year
                    && a.AvailableDate.Month == date.Month
                    && a.AvailableDate.Day == date.Day
                    && a.StartTime == startTime);

            if (exists)
                return false;

            var availability = new Availability
            {
                DoctorId = doctorId,
                AvailableDate = date.Date,
                StartTime = startTime,
                EndTime = endTime,
                IsBooked = false,
                CreatedAt = DateTime.Now
            };

            _db.Availabilities.Add(availability);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<Availability>> GetDoctorAvailabilitiesAsync(int doctorId)
        {
            return await _db.Availabilities
                .Where(a => a.DoctorId == doctorId)
                .ToListAsync();
        }

        public async Task<List<Availability>> GetAvailableSlotsByDateAsync(int doctorId, DateTime date)
        {
            return await _db.Availabilities
                .Where(a => a.DoctorId == doctorId
                    && a.AvailableDate.Year == date.Year
                    && a.AvailableDate.Month == date.Month
                    && a.AvailableDate.Day == date.Day
                    && !a.IsBooked)
                .ToListAsync();
        }
    }
}