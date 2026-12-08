
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Data;
using System.Security.Claims;

namespace PatientAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/appointments")]
    [Authorize(Roles = "Patient")]
    public class PatientAppointmentsController : ControllerBase
    {
        private readonly PatientDbContext _context;

        public PatientAppointmentsController(PatientDbContext context)
        {
            _context = context;
        }

        // GET PATIENT APPOINTMENTS
        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetPatientAppointments(int patientId)
        {
            var patientIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(patientIdClaim, out int loggedInPatientId))
            {
                return Unauthorized(new
                {
                    message = "Invalid patient authentication."
                });
            }

            if (patientId != loggedInPatientId)
            {
                return Forbid();
            }

            var appointments = await (
                from appointment in _context.Appointments

                join slot in _context.AppointmentSlots
                    on appointment.AppointmentSlotId equals slot.Id

                join doctor in _context.Doctors
                    on appointment.DoctorId equals doctor.Id

                join patient in _context.Patients
                    on appointment.PatientId equals patient.PatientId

                where appointment.PatientId == loggedInPatientId

                select new
                {
                    id = appointment.Id,
                    patientName = patient.PatientName,
                    patientEmail = patient.PatientEmail,
                    doctorName = doctor.Name,
                    appointmentDate = slot.SlotDate,
                    appointmentTime = slot.SlotTime,
                    status = appointment.Status
                }
            ).ToListAsync();

            return Ok(appointments);
        }

        // CANCEL PATIENT APPOINTMENT
        [HttpDelete("{id}/cancel")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var patientIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(patientIdClaim, out int patientId))
            {
                return Unauthorized();
            }

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a =>
                    a.Id == id &&
                    a.PatientId == patientId);

            if (appointment == null)
            {
                return NotFound(new
                {
                    message = "Appointment not found."
                });
            }

            if (appointment.Status?.ToLower() == "cancelled")
            {
                return BadRequest(new
                {
                    message = "Appointment is already cancelled."
                });
            }

            appointment.Status = "Cancelled";

            var slot = await _context.AppointmentSlots
                .FindAsync(appointment.AppointmentSlotId);

            if (slot != null)
            {
                slot.IsAvailable = true;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Appointment cancelled successfully.",
                appointmentId = id
            });
        }
    }
}
