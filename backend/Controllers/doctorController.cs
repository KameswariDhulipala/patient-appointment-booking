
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

        // =====================================
        // GET ALL DOCTORS
        // GET: api/Doctor
        // =====================================

        [HttpGet]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doctors = await _context.Doctors
                .Select(d => new
                {
                    id = d.Id,
                    name = d.Name,
                    email = d.Email,
                    specialty = d.Specialty
                })
                .ToListAsync();

            return Ok(doctors);
        }

        // =====================================
        // DOCTOR REGISTRATION / PROFILE CREATION
        // POST: api/Doctor/create
        // =====================================

        [HttpPost("create")]
        public async Task<IActionResult> CreateDoctor(
            [FromBody] Doctor doctor)
        {
            if (doctor == null)
            {
                return BadRequest(new
                {
                    message = "Invalid doctor details."
                });
            }

            if (string.IsNullOrWhiteSpace(doctor.Name) ||
                string.IsNullOrWhiteSpace(doctor.Email) ||
                string.IsNullOrWhiteSpace(doctor.Password))
            {
                return BadRequest(new
                {
                    message = "Name, Email and Password are required."
                });
            }

            string email = doctor.Email.Trim();

            bool emailExists = await _context.Doctors
                .AnyAsync(d => d.Email == email);

            if (emailExists)
            {
                return BadRequest(new
                {
                    message = "A doctor with this email already exists."
                });
            }

            doctor.Name = doctor.Name.Trim();
            doctor.Email = email;

            _context.Doctors.Add(doctor);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Doctor profile created successfully.",
                id = doctor.Id,
                name = doctor.Name,
                email = doctor.Email,
                qualifications = doctor.Qualifications,
                specialty = doctor.Specialty,
                bio = doctor.Bio
            });
        }

        // =====================================
        // DOCTOR LOGIN
        // POST: api/Doctor/doctor-login
        // =====================================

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

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d =>
                    d.Email == request.Email.Trim());

            if (doctor == null ||
                doctor.Password != request.Password)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            string token = GenerateDoctorToken(doctor);

            return Ok(new
            {
                id = doctor.Id,
                name = doctor.Name,
                email = doctor.Email,
                qualifications = doctor.Qualifications,
                specialty = doctor.Specialty,
                bio = doctor.Bio,
                message = "Doctor login successful.",
                token = token
            });
        }

        // =====================================
        // GENERATE JWT TOKEN
        // =====================================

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

                new Claim(
                    ClaimTypes.Name,
                    doctor.Name
                ),

                new Claim(
                    ClaimTypes.Email,
                    doctor.Email
                ),

                new Claim(
                    ClaimTypes.Role,
                    "Doctor"
                )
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

    // =====================================
    // DOCTOR LOGIN REQUEST MODEL
    // =====================================

    public class DoctorLoginRequest
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
