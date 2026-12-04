
using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Data;
using PatientAppointmentBooking.Models;

namespace PatientAppointmentBooking.Services
{
    public class WorkingHoursService
    {
        private readonly PatientDbContext _context;

        public WorkingHoursService(PatientDbContext context)
        {
            _context = context;
        }

        public async Task<List<WorkingHours>> GetWorkingHoursByDoctorAsync(int doctorId)
        {
            return await _context.WorkingHours
                .Where(wh => wh.DoctorId == doctorId)
                .ToListAsync();
        }

        public async Task<WorkingHours> SaveWorkingHoursAsync(WorkingHours workingHours)
        {
            var existing = await _context.WorkingHours
                .FirstOrDefaultAsync(wh =>
                    wh.DoctorId == workingHours.DoctorId &&
                    wh.DayOfWeek == workingHours.DayOfWeek);

            if (existing != null)
            {
                existing.StartTime = workingHours.StartTime;
                existing.EndTime = workingHours.EndTime;
            }
            else
            {
                _context.WorkingHours.Add(workingHours);
            }

            await _context.SaveChangesAsync();

            return existing ?? workingHours;
        }

        public async Task<WorkingHours> MarkDayAsClosedAsync(
            int doctorId, string dayOfWeek)
        {
            var workingHours = await _context.WorkingHours
                .FirstOrDefaultAsync(wh =>
                    wh.DoctorId == doctorId &&
                    wh.DayOfWeek == dayOfWeek);

            if (workingHours == null)
            {
                workingHours = new WorkingHours
                {
                    DoctorId = doctorId,
                    DayOfWeek = dayOfWeek,
                    StartTime = "CLOSED",
                    EndTime = "CLOSED"
                };

                _context.WorkingHours.Add(workingHours);
            }
            else
            {
                workingHours.StartTime = "CLOSED";
                workingHours.EndTime = "CLOSED";
            }

            await _context.SaveChangesAsync();

            return workingHours;
        }

        public async Task<List<Doctor>> GetAllDoctorsAsync()
        {
            return await _context.Doctors.ToListAsync();
        }
    }
}
