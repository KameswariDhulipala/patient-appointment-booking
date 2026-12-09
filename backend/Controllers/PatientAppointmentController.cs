
using PatientAppointmentBooking.Models;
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

            // UPDATE REMINDER WHEN APPOINTMENT IS CANCELLED
            var reminder = await _context.Reminders
                .FirstOrDefaultAsync(r => r.AppointmentId == id);

            if (reminder != null)
            {
                reminder.Sent = true;
                reminder.SentAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Appointment cancelled successfully.",
                appointmentId = id
            });
        }

        // GET SAVED PATIENT REMINDER PREFERENCES
        [HttpGet("{id}/reminder-preferences")]
        public async Task<IActionResult> GetReminderPreferences(int id)
        {
            var patientIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(patientIdClaim, out int loggedInPatientId))
            {
                return Unauthorized();
            }

            if (id != loggedInPatientId)
            {
                return Forbid();
            }

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound(new
                {
                    message = "Patient not found."
                });
            }

            return Ok(new
            {
                smsReminderEnabled = patient.SmsReminderEnabled,
                phoneNumber = patient.PatientPhoneNumber
            });
        }

        // UPDATE PATIENT REMINDER PREFERENCES
        [HttpPost("{id}/reminder-preferences")]
        public async Task<IActionResult> UpdateReminderPreferences(
            int id,
            [FromBody] ReminderPreferencesDto dto)
        {
            var patientIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(patientIdClaim, out int loggedInPatientId))
            {
                return Unauthorized();
            }

            if (id != loggedInPatientId)
            {
                return Forbid();
            }

            if (dto == null)
            {
                return BadRequest(new
                {
                    error = "Invalid request."
                });
            }

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound(new
                {
                    error = "Patient not found."
                });
            }

            patient.SmsReminderEnabled = dto.SmsReminderEnabled;
            patient.PatientPhoneNumber = dto.PhoneNumber;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Reminder preferences updated successfully."
            });
        }
    }
}
