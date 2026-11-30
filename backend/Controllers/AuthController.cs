
using Microsoft.AspNetCore.Mvc;
using PatientAppointmentBooking.Models;
using PatientAppointmentBooking.Data;
using System.Linq;

namespace PatientAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly PatientDbContext _context;

        public AuthController(PatientDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    message = "Invalid request."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    message = "Email and password are required."
                });
            }

            var patient = _context.Patients
                .FirstOrDefault(p => p.PatientEmail == request.Email);

            if (patient == null ||
                patient.PatientPassword != request.Password)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            return Ok(new
            {
                message = "Login successful.",
                patientId = patient.PatientId,
                name = patient.PatientName
            });
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
