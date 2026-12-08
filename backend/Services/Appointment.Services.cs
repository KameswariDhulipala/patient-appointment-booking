
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Data;
using PatientAppointmentBooking.Models;

namespace PatientAppointmentBooking.Services
{
    public class AppointmentService
    {
        private readonly PatientDbContext _context;

        public AppointmentService(PatientDbContext context)
        {
            _context = context;
        }

        public async Task<BookAppointmentResult> BookAppointmentAsync(
            int patientId,
            int slotId)
        {
            try
            {
                // Find the appointment slot
                var slot = await _context.AppointmentSlots
                    .FirstOrDefaultAsync(s => s.Id == slotId);

                if (slot == null)
                {
                    return new BookAppointmentResult
                    {
                        Success = false,
                        ErrorMessage = "Appointment slot not found."
                    };
                }

                // Check slot availability
                if (slot.IsAvailable != true)
                {
                    return new BookAppointmentResult
                    {
                        Success = false,
                        ErrorMessage = "This slot has already been booked."
                    };
                }

                // Mark slot as unavailable
                slot.IsAvailable = false;

                // Create appointment
                var appointment = new Appointment
                {
                    PatientId = patientId,
                    DoctorId = slot.DoctorId,
                    AppointmentSlotId = slotId,
                    Status = "Confirmed"
                };

                _context.Appointments.Add(appointment);

                // Save changes
                await _context.SaveChangesAsync();

                // Generate confirmation number
                string confirmationNumber = $"APT-{appointment.Id:D5}";

                return new BookAppointmentResult
                {
                    Success = true,
                    ConfirmationNumber = confirmationNumber,
                    AppointmentId = appointment.Id
                };
            }
            catch (Exception ex)
            {
                return new BookAppointmentResult
                {
                    Success = false,
                    ErrorMessage = $"An error occurred while booking: {ex.Message}"
                };
            }
        }

        // MAKE SLOT AVAILABLE AGAIN
        public async Task<bool> MakeSlotAvailable(int appointmentSlotId)
        {
            var slot = await _context.AppointmentSlots
                .FindAsync(appointmentSlotId);

            if (slot == null)
            {
                return false;
            }

            slot.IsAvailable = true;

            _context.AppointmentSlots.Update(slot);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
