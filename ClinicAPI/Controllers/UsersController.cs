using ClinicAPI.Services;
using ClinicAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly AuthService _authService;

        public UsersController(UserService userService, AuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }

        [HttpGet("doctors")]
        public async Task<IActionResult> GetDoctors()
        {
            var doctors = await _userService.GetDoctorsAsync();
            return Ok(doctors);
        }

        [HttpGet("doctors/filter")]
        public async Task<IActionResult> FilterDoctors(
            [FromQuery] string? specialty,
            [FromQuery] string? region)
        {
            var doctors = await _userService.FilterDoctorsAsync(specialty, region);
            return Ok(doctors);
        }

        [HttpPost("doctors")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddDoctor(RegisterRequest request)
        {
            request.Role = "Doctor";
            var result = await _authService.RegisterAsync(request);

            if (result == null)
                return BadRequest("Email already exists.");

            return Ok(result);
        }

        [HttpPut("doctors/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateDoctor(int id, RegisterRequest request)
        {
            var updatedUser = new ClinicAPI.Models.User
            {
                FullName = request.FullName,
                Email = request.Email,
                Specialty = request.Specialty,
                Region = request.Region,
                PhoneNumber = request.PhoneNumber
            };

            bool success = await _userService.UpdateDoctorAsync(id, updatedUser);

            if (!success)
                return BadRequest("Update failed. Email may already be used.");

            return Ok("Doctor updated successfully.");
        }

        [HttpDelete("doctors/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            bool success = await _userService.DeleteDoctorAsync(id);

            if (!success)
                return BadRequest("Cannot delete. Doctor has appointments or does not exist.");

            return Ok("Doctor deleted successfully.");
        }
    }
}