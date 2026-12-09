
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Models;
using PatientAppointmentBooking.Services;
using PatientAppointmentBooking.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Security.Claims;
using System;
using System.Linq;

namespace PatientAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Doctor")]
    public class AppointmentsController : ControllerBase
    {
        private readonly CalendarService _calendarService;
        private readonly PatientDbContext _context;

        public AppointmentsController(
            CalendarService calendarService,
            PatientDbContext context)
        {
            _calendarService = calendarService;
            _context = context;
        }

        private bool TryGetDoctorId(out int doctorId)
        {
            var doctorIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            return int.TryParse(doctorIdClaim?.Value, out doctorId);
        }

        // PATIENT BOOKING
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> BookAppointment(
            [FromBody] BookAppointmentRequest request)
        {
            if (request == null ||
                request.PatientId <= 0 ||
                request.AppointmentSlotId <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid booking details."
                });
            }

            var slot = await _context.AppointmentSlots
                .FirstOrDefaultAsync(s =>
                    s.Id == request.AppointmentSlotId &&
                    s.IsAvailable == true);

            if (slot == null)
            {
                return NotFound(new
                {
                    message = "This appointment slot is no longer available."
                });
            }

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                DoctorId = slot.DoctorId,
                AppointmentSlotId = slot.Id,
                Status = "Pending"
            };

            slot.IsAvailable = false;

            _context.Appointments.Add(appointment);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Appointment booked successfully.",
                confirmationNumber = $"APT-{appointment.Id:D6}",
                appointmentId = appointment.Id
            });
        }

        // GET MY APPOINTMENTS
        [HttpGet("my-appointments")]
        public async Task<ActionResult<List<AppointmentDto>>> GetMyAppointments(
            [FromQuery] int? year,
            [FromQuery] int? month)
        {
            if (!TryGetDoctorId(out int doctorId))
            {
                return Unauthorized(new
                {
                    message = "Only doctors can view appointments"
                });
            }

            var appointments =
                await _calendarService.GetDoctorAppointmentsAsync(
                    doctorId, year, month);

            return Ok(appointments);
        }

        // GET APPOINTMENTS WITH DOCTOR AND DATE FILTERS
        [HttpGet]
        public async Task<IActionResult> GetAllAppointments(
            [FromQuery] int? doctorId,
            [FromQuery] string? date)
        {
            if (!TryGetDoctorId(out _))
            {
                return Unauthorized();
            }

            var query =
                from appointment in _context.Appointments
                join patient in _context.Patients
                    on appointment.PatientId equals patient.PatientId
                join doctor in _context.Doctors
                    on appointment.DoctorId equals doctor.Id
                join slot in _context.AppointmentSlots
                    on appointment.AppointmentSlotId equals slot.Id
                select new
                {
                    appointment,
                    patient,
                    doctor,
                    slot
                };

            // FILTER BY DOCTOR
            if (doctorId.HasValue)
            {
                query = query.Where(x =>
                    x.appointment.DoctorId == doctorId.Value);
            }

            // FILTER BY DATE
            if (!string.IsNullOrEmpty(date))
            {
                if (!DateTime.TryParse(date, out DateTime selectedDate))
                {
                    return BadRequest(new
                    {
                        message = "Invalid date format. Use yyyy-MM-dd."
                    });
                }

                DateTime startDate = selectedDate.Date;
                DateTime endDate = startDate.AddDays(1);

                query = query.Where(x =>
                    x.slot.SlotDate.HasValue &&
                    x.slot.SlotDate.Value >= startDate &&
                    x.slot.SlotDate.Value < endDate);
            }

            var appointments = await query
                .Select(x => new
                {
                    id = x.appointment.Id,

                    patient_name = x.patient.PatientName,
                    patientName = x.patient.PatientName,

                    patient_email = x.patient.PatientEmail,
                    patientEmail = x.patient.PatientEmail,

                    doctor_id = x.appointment.DoctorId,
                    doctorId = x.appointment.DoctorId,

                    doctor_name = x.doctor.Name,
                    doctorName = x.doctor.Name,

                    slot_date = x.slot.SlotDate,
                    appointmentDate = x.slot.SlotDate,

                    slot_time = x.slot.SlotTime,
                    appointmentTime = x.slot.SlotTime,

                    status = x.appointment.Status
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // GET APPOINTMENTS BY DOCTOR
        [HttpGet("doctor/{doctorId}")]
        public async Task<ActionResult<List<AppointmentDto>>> GetDoctorAppointments(
            int doctorId,
            [FromQuery] int? year,
            [FromQuery] int? month)
        {
            if (!TryGetDoctorId(out int loggedInDoctorId))
            {
                return Unauthorized();
            }

            if (loggedInDoctorId != doctorId)
            {
                return Forbid();
            }

            var appointments =
                await _calendarService.GetDoctorAppointmentsAsync(
                    doctorId, year, month);

            return Ok(appointments);
        }

        // GET PENDING APPOINTMENTS
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingAppointments()
        {
            if (!TryGetDoctorId(out int doctorId))
            {
                return Unauthorized();
            }

            var appointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId &&
                            a.Status.ToLower() == "pending")
                .ToListAsync();

            return Ok(appointments);
        }

        // CONFIRM APPOINTMENT
        [HttpPut("{appointmentId}/confirm")]
        public async Task<IActionResult> ConfirmAppointment(int appointmentId)
        {
            if (!TryGetDoctorId(out int doctorId))
            {
                return Unauthorized();
            }

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a =>
                    a.Id == appointmentId &&
                    a.DoctorId == doctorId);

            if (appointment == null)
            {
                return NotFound(new
                {
                    message = "Appointment not found"
                });
            }

            if (!string.Equals(
                appointment.Status,
                "Pending",
                System.StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message = "Only pending appointments can be confirmed"
                });
            }

            appointment.Status = "Confirmed";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Appointment confirmed successfully",
                status = appointment.Status
            });
        }

        // REJECT APPOINTMENT
        [HttpPut("{appointmentId}/reject")]
        public async Task<IActionResult> RejectAppointment(int appointmentId)
        {
            if (!TryGetDoctorId(out int doctorId))
            {
                return Unauthorized();
            }

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a =>
                    a.Id == appointmentId &&
                    a.DoctorId == doctorId);

            if (appointment == null)
            {
                return NotFound(new
                {
                    message = "Appointment not found"
                });
            }

            if (!string.Equals(
                appointment.Status,
                "Pending",
                System.StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message = "Only pending appointments can be rejected"
                });
            }

            appointment.Status = "Rejected";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Appointment rejected successfully",
                status = appointment.Status
            });
        }

        // CANCEL APPOINTMENT
        [HttpDelete("appointments/{id}/cancel")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            if (!TryGetDoctorId(out int doctorId))
            {
                return Unauthorized();
            }

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a =>
                    a.Id == id &&
                    a.DoctorId == doctorId);

            if (appointment == null)
            {
                return NotFound(new
                {
                    message = "Appointment not found"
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
                message = "Appointment cancelled successfully",
                appointmentId = id
            });
        }
    }

    public class BookAppointmentRequest
    {
        public int PatientId { get; set; }

        public int AppointmentSlotId { get; set; }
    }
}
