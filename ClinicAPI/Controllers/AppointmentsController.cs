using ClinicAPI.DTOs;
using ClinicAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;

        public AppointmentsController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpPost("book")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> BookAppointment(BookAppointmentRequest request)
        {
            int patientId = GetUserId();

            bool success = await _appointmentService.BookAppointmentAsync(
                patientId,
                request.AvailabilityId,
                request.Notes);

            if (!success)
                return BadRequest("Booking failed. Slot may already be taken.");

            return Ok("Appointment booked successfully.");
        }

        [HttpGet("my")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> GetMyAppointments()
        {
            int patientId = GetUserId();
            var appointments = await _appointmentService.GetPatientAppointmentsAsync(patientId);

            var result = appointments.Select(a => new
            {
                a.Id,
                DoctorName = a.Doctor != null ? a.Doctor.FullName : "Unknown",
                PatientName = a.Patient != null ? a.Patient.FullName : "Unknown",
                AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-dd"),
                a.StartTime,
                a.EndTime,
                a.Status,
                a.Notes
            });

            return Ok(result);
        }

        [HttpGet("doctor")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetDoctorAppointments([FromQuery] DateTime? date)
        {
            int doctorId = GetUserId();
            List<ClinicAPI.Models.Appointement> appointments;

            if (date.HasValue)
                appointments = await _appointmentService.GetDoctorAppointmentsByDateAsync(doctorId, date.Value);
            else
                appointments = await _appointmentService.GetAllDoctorAppointmentsAsync(doctorId);

            var result = appointments.Select(a => new
            {
                a.Id,
                DoctorName = a.Doctor != null ? a.Doctor.FullName : "Unknown",
                PatientName = a.Patient != null ? a.Patient.FullName : "Unknown",
                AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-dd"),
                a.StartTime,
                a.EndTime,
                a.Status,
                a.Notes
            });

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            int patientId = GetUserId();
            bool success = await _appointmentService.CancelAppointmentAsync(id, patientId);

            if (!success)
                return BadRequest("Cancel failed.");

            return Ok("Appointment cancelled.");
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> ApproveAppointment(int id)
        {
            bool success = await _appointmentService.ApproveAppointmentAsync(id);

            if (!success)
                return BadRequest("Appointment not found.");

            return Ok("Appointment approved.");
        }
    }
}