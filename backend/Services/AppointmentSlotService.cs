
using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Data;
using PatientAppointmentBooking.Models;

namespace PatientAppointmentBooking.Services
{
    public class AppointmentSlotService
    {
        private readonly PatientDbContext _context;
        private readonly WorkingHoursService _workingHoursService;

        public AppointmentSlotService(
            PatientDbContext context,
            WorkingHoursService workingHoursService)
        {
            _context = context;
            _workingHoursService = workingHoursService;
        }

        // Filter appointment slots according to doctor's working hours
        public async Task<List<AppointmentSlot>> FilterSlotsByWorkingHoursAsync(
            List<AppointmentSlot> slots,
            int doctorId,
            DateTime slotDate)
        {
            var workingHours =
                await _workingHoursService.GetWorkingHoursByDoctorAsync(doctorId);

            string dayOfWeek = slotDate.ToString("dddd");

            var dayHours = workingHours.FirstOrDefault(wh =>
                wh.DayOfWeek.Equals(
                    dayOfWeek,
                    StringComparison.OrdinalIgnoreCase));

            // Return empty list if no working hours exist or the day is closed
            if (dayHours == null ||
                dayHours.StartTime == "CLOSED" ||
                dayHours.EndTime == "CLOSED")
            {
                return new List<AppointmentSlot>();
            }

            // Convert working hours into TimeSpan
            if (!TimeSpan.TryParse(dayHours.StartTime, out var startTime) ||
                !TimeSpan.TryParse(dayHours.EndTime, out var endTime))
            {
                return new List<AppointmentSlot>();
            }

            // Filter slots within working hours
            var filteredSlots = slots.Where(slot =>
            {
                if (!TimeSpan.TryParse(slot.SlotTime, out var slotTime))
                {
                    return false;
                }

                return slotTime >= startTime &&
                       slotTime < endTime;

            }).ToList();

            return filteredSlots;
        }

        // Get available appointment slots for a doctor on a selected date
        public async Task<List<AppointmentSlot>> GetAvailableSlotsByDoctorAsync(
            int doctorId,
            DateTime date)
        {
            var slots = await _context.AppointmentSlots
                .Where(s =>
                    s.DoctorId == doctorId &&
                    s.SlotDate >= date.Date &&
                    s.SlotDate < date.Date.AddDays(1) &&
                    s.IsAvailable == true)
                .ToListAsync();

            // Apply doctor's working hours
            var filteredSlots =
                await FilterSlotsByWorkingHoursAsync(
                    slots,
                    doctorId,
                    date);

            return filteredSlots;
        }
    }
}
