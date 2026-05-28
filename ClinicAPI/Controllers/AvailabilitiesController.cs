using ClinicAPI.DTOs;
using ClinicAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvailabilitiesController : ControllerBase
    {
        private readonly AvailabilityService _availabilityService;

        public AvailabilitiesController(AvailabilityService availabilityService)
        {
            _availabilityService = availabilityService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> AddAvailability(AddAvailabilityRequest request)
        {
            int doctorId = GetUserId();

            bool success = await _availabilityService.AddAvailabilityAsync(
                doctorId,
                request.AvailableDate,
                request.StartTime,
                request.EndTime);

            if (!success)
                return BadRequest("Availability already exists for this slot.");

            return Ok("Availability added successfully.");
        }

        [HttpGet("my")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetMyAvailabilities()
        {
            int doctorId = GetUserId();
            var availabilities = await _availabilityService.GetDoctorAvailabilitiesAsync(doctorId);
            return Ok(availabilities);
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult> GetDoctorAvailabilities(int doctorId, [FromQuery] DateTime date)
        {
            var slots = await _availabilityService.GetAvailableSlotsByDateAsync(doctorId, date);
            return Ok(slots);
        }
    }
}