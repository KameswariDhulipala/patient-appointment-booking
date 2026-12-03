using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Data;
using System.Security.Claims;

namespace PatientAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api")]
    public class AppointmentsController : ControllerBase
    {
        private readonly PatientDbContext _context;

        public AppointmentsController(PatientDbContext context)
        {
            _context = context;
        }

        // Get appointments belonging to the logged-in doctor
        [Authorize(Roles = "Doctor")]
        [HttpGet("appointments/doctor/{doctorId}")]
        public IActionResult GetDoctorAppointments(int doctorId)
        {
            var loggedInDoctorId = GetLoggedInDoctorId();

            if (loggedInDoctorId == null)
                return Unauthorized();

            if (doctorId != loggedInDoctorId.Value)
                return Forbid();

            var appointments =
                from appointment in _context.Appointments
                join patient in _context.Patients
                    on appointment.PatientId equals patient.PatientId
                join slot in _context.AppointmentSlots
                    on appointment.AppointmentSlotId equals slot.Id
                where appointment.DoctorId == loggedInDoctorId.Value
                select new
                {
                    appointmentId = appointment.Id,
                    patientId = patient.PatientId,
                    patientName = patient.PatientName,
                    doctorId = appointment.DoctorId,
                    appointmentSlotId = slot.Id,
                    slot_date = slot.SlotDate,
                    slot_time = slot.SlotTime,
                    status = appointment.Status,
                    is_available = slot.IsAvailable
                };

            return Ok(appointments.ToList());
        }

        // Get ALL slots belonging to the logged-in doctor
        [Authorize(Roles = "Doctor")]
        [HttpGet("appointment-slots/doctor/{doctorId}")]
        public IActionResult GetDoctorSlots(int doctorId)
        {
            var loggedInDoctorId = GetLoggedInDoctorId();

            if (loggedInDoctorId == null)
                return Unauthorized();

            if (doctorId != loggedInDoctorId.Value)
                return Forbid();

            var slots = _context.AppointmentSlots
                .Where(slot => slot.DoctorId == loggedInDoctorId.Value)
                .Select(slot => new
                {
                    id = slot.Id,
                    appointmentSlotId = slot.Id,
                    doctorId = slot.DoctorId,
                    slot_date = slot.SlotDate,
                    slot_time = slot.SlotTime,
                    is_available = slot.IsAvailable,

                    appointmentId = _context.Appointments
                        .Where(a => a.AppointmentSlotId == slot.Id)
                        .Select(a => (int?)a.Id)
                        .FirstOrDefault(),

                    patientName = (
                        from a in _context.Appointments
                        join p in _context.Patients
                            on a.PatientId equals p.PatientId
                        where a.AppointmentSlotId == slot.Id
                        select p.PatientName
                    ).FirstOrDefault(),

                    status = _context.Appointments
                        .Where(a => a.AppointmentSlotId == slot.Id)
                        .Select(a => a.Status)
                        .FirstOrDefault()
                });

            return Ok(slots.ToList());
        }

        // Read doctor ID from JWT token
        private int? GetLoggedInDoctorId()
        {
            var doctorId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(doctorId, out int id))
                return id;

            return null;
        }
    }
}