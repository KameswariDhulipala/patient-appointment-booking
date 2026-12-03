
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Data;
using PatientAppointmentBooking.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PatientAppointmentBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly PatientDbContext _context;
        private readonly IConfiguration _configuration;

        public DoctorController(
            PatientDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // DOCTOR LOGIN
        [HttpPost("doctor-login")]
        public async Task<IActionResult> DoctorLogin(
            [FromBody] DoctorLoginRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    message = "Email and password are required."
                });
            }

            var doctor = await _context.Doctors.FirstOrDefaultAsync(d =>
                d.Email == request.Email.Trim());

            if (doctor == null || doctor.Password != request.Password)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            // Generate JWT token
            var token = GenerateDoctorToken(doctor);

            return Ok(new
            {
                id = doctor.Id,
                name = doctor.Name,
                email = doctor.Email,
                message = "Doctor login successful.",
                token = token
            });
        }

        // GENERATE JWT TOKEN
        private string GenerateDoctorToken(Doctor doctor)
        {
            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "JWT Key is missing.");

            var jwtIssuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException(
                    "JWT Issuer is missing.");

            var jwtAudience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException(
                    "JWT Audience is missing.");

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    doctor.Id.ToString()
                ),
                new Claim(ClaimTypes.Name, doctor.Name),
                new Claim(ClaimTypes.Email, doctor.Email),
                new Claim(ClaimTypes.Role, "Doctor")
            };

            var jwtToken = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(jwtToken);
        }
    }

    public class DoctorLoginRequest
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
