
using System;
using System.Threading.Tasks;
using PatientAppointmentBooking.Data;
using PatientAppointmentBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace PatientAppointmentBooking.Services
{
    public class PatientService
    {
        private readonly PatientDbContext _context;

        public PatientService(PatientDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UpdateReminderPreferences(
            int patientId,
            bool smsReminderEnabled,
            string phoneNumber)
        {
            try
            {
                var patient = await _context.Patients.FindAsync(patientId);

                if (patient == null)
                {
                    return false;
                }

                patient.PatientPhoneNumber = phoneNumber;
                patient.SmsReminderEnabled = smsReminderEnabled;

                _context.Patients.Update(patient);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating reminder preferences: {ex.Message}");
                return false;
            }
        }
    }
}
