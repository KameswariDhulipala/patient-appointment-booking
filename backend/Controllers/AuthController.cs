
using Microsoft.AspNetCore.Mvc;
using PatientAppointmentBooking.Models;
using PatientAppointmentBooking.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Linq;

namespace PatientAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly PatientDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            PatientDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // PATIENT LOGIN
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { message = "Invalid request." });
            }

            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            var patient = _context.Patients
                .FirstOrDefault(p => p.PatientEmail == request.Email.Trim());

            if (patient == null ||
                patient.PatientPassword != request.Password)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            // Generate patient JWT token
            var token = GeneratePatientToken(patient);

            return Ok(new
            {
                message = "Login successful.",
                patientId = patient.PatientId,
                name = patient.PatientName,
                token = token
            });
        }

        // DOCTOR LOGIN
        [HttpPost("doctor-login")]
        public IActionResult DoctorLogin([FromBody] LoginRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { message = "Invalid request." });
            }

            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            var doctor = _context.Doctors
                .FirstOrDefault(d => d.Email == request.Email.Trim());

            if (doctor == null)
            {
                return Unauthorized(new
                {
                    message = "Doctor email not found in backend database."
                });
            }

            bool passwordMatches = doctor.Password == request.Password;

            if (!passwordMatches)
            {
                return Unauthorized(new
                {
                    message = "Password does not match."
                });
            }

            // Generate JWT token
            var token = GenerateDoctorToken(doctor);

            return Ok(new
            {
                message = "Doctor login successful.",
                id = doctor.Id,
                name = doctor.Name,
                email = doctor.Email,
                token = token
            });
        }

        // GENERATE PATIENT JWT TOKEN
        private string GeneratePatientToken(Patient patient)
        {
            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key is missing.");

            var jwtIssuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException("JWT Issuer is missing.");

            var jwtAudience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException("JWT Audience is missing.");

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, patient.PatientId.ToString()),
                new Claim(ClaimTypes.Name, patient.PatientName),
                new Claim(ClaimTypes.Email, patient.PatientEmail),
                new Claim(ClaimTypes.Role, "Patient")
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // GENERATE DOCTOR JWT TOKEN
        private string GenerateDoctorToken(Doctor doctor)
        {
            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key is missing.");

            var jwtIssuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException("JWT Issuer is missing.");

            var jwtAudience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException("JWT Audience is missing.");

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, doctor.Id.ToString()),
                new Claim(ClaimTypes.Name, doctor.Name),
                new Claim(ClaimTypes.Email, doctor.Email),
                new Claim(ClaimTypes.Role, "Doctor")
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    // LOGIN REQUEST MODEL
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
