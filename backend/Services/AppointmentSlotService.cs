
using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Data;
using PatientAppointmentBooking.Models;
using System.Globalization;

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

        // Generate appointment slots automatically
        public async Task GenerateSlotsForDateAsync(
            int doctorId,
            DateTime date)
        {
            var workingHours =
                await _workingHoursService
                    .GetWorkingHoursByDoctorAsync(doctorId);

            string dayOfWeek =
                date.ToString("dddd", CultureInfo.InvariantCulture);

            var dayHours = workingHours.FirstOrDefault(wh =>
                wh.DayOfWeek.Equals(
                    dayOfWeek,
                    StringComparison.OrdinalIgnoreCase));

            // No working hours or closed day
            if (dayHours == null ||
                dayHours.StartTime == "CLOSED" ||
                dayHours.EndTime == "CLOSED")
            {
                return;
            }

            if (!TimeSpan.TryParse(
                    dayHours.StartTime, out var startTime) ||
                !TimeSpan.TryParse(
                    dayHours.EndTime, out var endTime) ||
                startTime >= endTime)
            {
                return;
            }

            // Get existing slots for this doctor and date
            var existingSlots = await _context.AppointmentSlots
                .Where(s =>
                    s.DoctorId == doctorId &&
                    s.SlotDate >= date.Date &&
                    s.SlotDate < date.Date.AddDays(1))
                .ToListAsync();

            var existingTimes = new HashSet<TimeSpan>();

            foreach (var slot in existingSlots)
            {
                if (TimeSpan.TryParse(slot.SlotTime, out var time))
                {
                    existingTimes.Add(time);
                }
            }

            // Generate one-hour appointment slots
            TimeSpan slotTime = startTime;
            TimeSpan interval = TimeSpan.FromHours(1);

            while (slotTime.Add(interval) <= endTime)
            {
                if (!existingTimes.Contains(slotTime))
                {
                    _context.AppointmentSlots.Add(
                        new AppointmentSlot
                        {
                            DoctorId = doctorId,
                            SlotDate = date.Date,
                            SlotTime = slotTime.ToString(@"hh\:mm\:ss"),
                            IsAvailable = true
                        });
                }

                slotTime = slotTime.Add(interval);
            }

            await _context.SaveChangesAsync();
        }

        // Filter slots according to working hours
        public async Task<List<AppointmentSlot>>
            FilterSlotsByWorkingHoursAsync(
                List<AppointmentSlot> slots,
                int doctorId,
                DateTime slotDate)
        {
            var workingHours =
                await _workingHoursService
                    .GetWorkingHoursByDoctorAsync(doctorId);

            string dayOfWeek =
                slotDate.ToString("dddd", CultureInfo.InvariantCulture);

            var dayHours = workingHours.FirstOrDefault(wh =>
                wh.DayOfWeek.Equals(
                    dayOfWeek,
                    StringComparison.OrdinalIgnoreCase));

            if (dayHours == null ||
                dayHours.StartTime == "CLOSED" ||
                dayHours.EndTime == "CLOSED")
            {
                return new List<AppointmentSlot>();
            }

            if (!TimeSpan.TryParse(
                    dayHours.StartTime, out var startTime) ||
                !TimeSpan.TryParse(
                    dayHours.EndTime, out var endTime))
            {
                return new List<AppointmentSlot>();
            }

            return slots.Where(slot =>
            {
                if (!TimeSpan.TryParse(
                        slot.SlotTime, out var time))
                    return false;

                return time >= startTime && time < endTime;

            }).ToList();
        }

        // Get available slots for selected doctor and date
        public async Task<List<AppointmentSlot>>
            GetAvailableSlotsByDoctorAsync(
                int doctorId,
                DateTime date)
        {
            // First generate slots from working hours
            await GenerateSlotsForDateAsync(doctorId, date);

            // Then retrieve available slots
            var slots = await _context.AppointmentSlots
                .Where(s =>
                    s.DoctorId == doctorId &&
                    s.SlotDate >= date.Date &&
                    s.SlotDate < date.Date.AddDays(1) &&
                    s.IsAvailable == true)
                .ToListAsync();

            // Apply working-hours filter
            var filteredSlots =
                await FilterSlotsByWorkingHoursAsync(
                    slots, doctorId, date);

            return filteredSlots;
        }
    }
}
