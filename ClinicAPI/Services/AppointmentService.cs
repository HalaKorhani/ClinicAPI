using ClinicAPI.Data;
using ClinicAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Services
{
    public class AppointmentService
    {
        private readonly AppDbContext _db;

        public AppointmentService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> BookAppointmentAsync(int patientId, int availabilityId, string? notes)
        {
            var availability = await _db.Availabilities.FindAsync(availabilityId);

            if (availability == null || availability.IsBooked)
                return false;

            var appointment = new Appointement
            {
                DoctorId = availability.DoctorId,
                PatientId = patientId,
                AvailabilityId = availabilityId,
                AppointmentDate = availability.AvailableDate,
                StartTime = availability.StartTime,
                EndTime = availability.EndTime,
                Status = "Pending",
                Notes = notes,
                CreatedAt = DateTime.Now
            };

            availability.IsBooked = true;

            _db.Appointements.Add(appointment);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<List<Appointement>> GetPatientAppointmentsAsync(int patientId)
        {
            return await _db.Appointements
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Include(a => a.Availability)
                .Where(a => a.PatientId == patientId && a.Status != "Cancelled")
                .ToListAsync();
        }

        public async Task<List<Appointement>> GetDoctorAppointmentsByDateAsync(int doctorId, DateTime date)
        {
            return await _db.Appointements
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Availability)
                .Where(a => a.DoctorId == doctorId
                    && a.AppointmentDate.Year == date.Year
                    && a.AppointmentDate.Month == date.Month
                    && a.AppointmentDate.Day == date.Day)
                .ToListAsync();
        }

        public async Task<bool> CancelAppointmentAsync(int appointmentId, int patientId)
        {
            var appointment = await _db.Appointements
                .Include(a => a.Availability)
                .FirstOrDefaultAsync(a => a.Id == appointmentId && a.PatientId == patientId);

            if (appointment == null)
                return false;

            appointment.Status = "Cancelled";
            appointment.Availability.IsBooked = false;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DoctorHasAppointmentsAsync(int doctorId)
        {
            return await _db.Appointements
                .AnyAsync(a => a.DoctorId == doctorId);
        }

        public async Task<bool> ApproveAppointmentAsync(int appointmentId)
        {
            var appointment = await _db.Appointements.FindAsync(appointmentId);

            if (appointment == null)
                return false;

            appointment.Status = "Approved";
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<List<Appointement>> GetAllDoctorAppointmentsAsync(int doctorId)
        {
            return await _db.Appointements
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Availability)
                .Where(a => a.DoctorId == doctorId)
                .ToListAsync();
        }
    }
}