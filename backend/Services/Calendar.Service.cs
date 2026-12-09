
using PatientAppointmentBooking.Models;
using PatientAppointmentBooking.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PatientAppointmentBooking.Services
{
    public class CalendarService
    {
        private readonly PatientDbContext _context;

        public CalendarService(PatientDbContext context)
        {
            _context = context;
        }

        public async Task<List<AppointmentDto>> GetDoctorAppointmentsAsync(
            int doctorId,
            int? year,
            int? month)
        {
            var appointments = await (
                from appointment in _context.Appointments

                join slot in _context.AppointmentSlots
                    on appointment.AppointmentSlotId equals slot.Id

                join patient in _context.Patients
                    on appointment.PatientId equals patient.PatientId

                join doctor in _context.Doctors
                    on appointment.DoctorId equals doctor.Id

                where appointment.DoctorId == doctorId

                orderby slot.SlotDate, slot.SlotTime

                select new AppointmentDto
                {
                    Id = appointment.Id,
                    PatientName = patient.PatientName,
                    PatientEmail = patient.PatientEmail,
                    DoctorName = doctor.Name,
                    AppointmentDate = slot.SlotDate ?? DateTime.MinValue,
                    AppointmentTime = slot.SlotTime ?? "",
                    Status = appointment.Status ?? ""
                }
            ).ToListAsync();

            return appointments;
        }
    }

    public class AppointmentDto
    {
        public int Id { get; set; }

        public string PatientName { get; set; } = "";

        public string PatientEmail { get; set; } = "";

        public string DoctorName { get; set; } = "";

        public DateTime AppointmentDate { get; set; }

        public string AppointmentTime { get; set; } = "";

        public string Status { get; set; } = "";
    }
}
