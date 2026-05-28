using ClinicAPI.Data;

using ClinicAPI.DTOs;
using ClinicAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCryptNet = BCrypt.Net.BCrypt;

namespace ClinicAPI.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                return null;

            bool validPassword = BCryptNet.Verify(request.Password, user.PasswordHash);

            if (!validPassword)
                return null;

            return new AuthResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = GenerateToken(user)
            };
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            bool emailExists = await _db.Users
                .AnyAsync(u => u.Email == request.Email);

            if (emailExists)
                return null;

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = BCryptNet.HashPassword(request.Password),
                Role = request.Role,
                PhoneNumber = request.PhoneNumber,
                Gender = request.Gender,
                Age = request.Age,
                Region = request.Region,
                Specialty = request.Specialty,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return new AuthResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = GenerateToken(user)
            };
        }

        private string GenerateToken(User user)
        {

            //var key = new SymmetricSecurityKey(
            //    Encoding.UTF8.GetBytes(_config["JwtSettings:SecretKey"]!));
            var secretKey = "MyClinicAppSuperSecretKey2025!@#XYZ";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);



            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.Name, user.FullName)
            };

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(
                    double.Parse(_config["JwtSettings:ExpiryHours"]!)),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}