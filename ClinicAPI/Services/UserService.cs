using ClinicAPI.Data;
using ClinicAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Services
{
    public class UserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<User>> GetDoctorsAsync()
        {
            return await _db.Users
                .Where(u => u.Role == "Doctor")
                .ToListAsync();
        }

        public async Task<List<User>> FilterDoctorsAsync(string? specialty, string? region)
        {
            var query = _db.Users.Where(u => u.Role == "Doctor");

            if (!string.IsNullOrEmpty(specialty))
                query = query.Where(u => u.Specialty == specialty);

            if (!string.IsNullOrEmpty(region))
                query = query.Where(u => u.Region == region);

            return await query.ToListAsync();
        }

        public async Task<bool> UpdateDoctorAsync(int id, User updatedUser)
        {
            var doctor = await _db.Users.FindAsync(id);

            if (doctor == null) return false;

            bool emailTaken = await _db.Users
                .AnyAsync(u => u.Email == updatedUser.Email && u.Id != id);

            if (emailTaken) return false;

            doctor.FullName = updatedUser.FullName;
            doctor.Email = updatedUser.Email;
            doctor.Specialty = updatedUser.Specialty;
            doctor.Region = updatedUser.Region;
            doctor.PhoneNumber = updatedUser.PhoneNumber;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            var doctor = await _db.Users.FindAsync(id);

            if (doctor == null) return false;

            bool hasAppointments = await _db.Appointements
                .AnyAsync(a => a.DoctorId == id);

            if (hasAppointments) return false;

            _db.Users.Remove(doctor);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}