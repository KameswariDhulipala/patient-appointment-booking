
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PatientAppointmentBooking.Data;
using PatientAppointmentBooking.Models;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace PatientAppointmentBooking.Services
{
    public class ReminderService
    {
        private readonly PatientDbContext _context;
        private readonly string _twilioAccountSid;
        private readonly string _twilioAuthToken;
        private readonly string _twilioPhoneNumber;

        public ReminderService(
            PatientDbContext context,
            IConfiguration config)
        {
            _context = context;

            _twilioAccountSid = config["Twilio:AccountSid"] ?? "";
            _twilioAuthToken = config["Twilio:AuthToken"] ?? "";
            _twilioPhoneNumber = config["Twilio:PhoneNumber"] ?? "";
        }

        public async Task<ReminderCheckResult> CheckAndSendReminders()
        {
            var result = new ReminderCheckResult();
            var now = DateTime.Now;

            var appointments = await (
                from appointment in _context.Appointments
                join slot in _context.AppointmentSlots
                    on appointment.AppointmentSlotId equals slot.Id
                where slot.SlotDate != null
                select new
                {
                    AppointmentId = appointment.Id,
                    Status = appointment.Status,
                    SlotDate = slot.SlotDate,
                    SlotTime = slot.SlotTime
                }
            ).ToListAsync();

            foreach (var appointment in appointments)
            {
                // Create reminders only for confirmed appointments.
                if (!string.Equals(
                    appointment.Status,
                    "Confirmed",
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!TimeSpan.TryParse(
                    appointment.SlotTime,
                    out TimeSpan slotTime))
                {
                    continue;
                }

                var appointmentDateTime =
                    appointment.SlotDate!.Value.Date.Add(slotTime);

                if (appointmentDateTime <= now)
                    continue;

                var existingReminder = await _context.Reminders
                    .FirstOrDefaultAsync(r =>
                        r.AppointmentId == appointment.AppointmentId);

                if (existingReminder == null)
                {
                    _context.Reminders.Add(new Reminder
                    {
                        AppointmentId = appointment.AppointmentId,
                        ReminderTime = appointmentDateTime.AddHours(-24),
                        Sent = false
                    });
                }
            }

            await _context.SaveChangesAsync();

            var dueReminders = await _context.Reminders
                .Where(r => !r.Sent && r.ReminderTime <= now)
                .ToListAsync();

            result.Checked = dueReminders.Count;

            foreach (var reminder in dueReminders)
            {
                var sendResult = await SendReminderSms(reminder);

                if (sendResult.Status == "Sent")
                {
                    result.Sent++;
                }
                else if (sendResult.Status == "Failed")
                {
                    result.Failed++;
                }
                else
                {
                    result.Skipped++;
                }

                result.Details.Add(
                    $"Appointment {reminder.AppointmentId}: " +
                    $"{sendResult.Status} - {sendResult.Message}"
                );
            }

            return result;
        }

        private async Task<ReminderSendResult> SendReminderSms(
            Reminder reminder)
        {
            try
            {
                var details = await (
                    from appointment in _context.Appointments
                    join patient in _context.Patients
                        on appointment.PatientId equals patient.PatientId
                    join doctor in _context.Doctors
                        on appointment.DoctorId equals doctor.Id
                    join slot in _context.AppointmentSlots
                        on appointment.AppointmentSlotId equals slot.Id
                    where appointment.Id == reminder.AppointmentId
                    select new
                    {
                        patient.PatientName,
                        patient.PatientPhoneNumber,
                        patient.SmsReminderEnabled,
                        doctor.Name,
                        appointment.Status,
                        slot.SlotDate,
                        slot.SlotTime
                    }
                ).FirstOrDefaultAsync();

                // If appointment no longer exists, skip it.
                if (details == null)
                {
                    reminder.Sent = true;
                    reminder.SentAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return new ReminderSendResult
                    {
                        Status = "Skipped",
                        Message = "Appointment was not found."
                    };
                }

                // Cancelled and rejected appointments must not receive SMS.
                if (string.Equals(
                        details.Status,
                        "Cancelled",
                        StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(
                        details.Status,
                        "Rejected",
                        StringComparison.OrdinalIgnoreCase))
                {
                    reminder.Sent = true;
                    reminder.SentAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return new ReminderSendResult
                    {
                        Status = "Skipped",
                        Message = "Appointment was cancelled or rejected."
                    };
                }

                // Pending appointments remain unsent.
                // If the doctor confirms later, they can still receive a reminder.
                if (!string.Equals(
                    details.Status,
                    "Confirmed",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return new ReminderSendResult
                    {
                        Status = "Skipped",
                        Message = "Appointment is not confirmed yet. Reminder remains unsent."
                    };
                }

                // Check whether the patient enabled SMS reminders.
                if (!details.SmsReminderEnabled)
                {
                    return new ReminderSendResult
                    {
                        Status = "Skipped",
                        Message = "Patient has disabled SMS reminders."
                    };
                }

                if (string.IsNullOrWhiteSpace(details.PatientPhoneNumber))
                {
                    return new ReminderSendResult
                    {
                        Status = "Failed",
                        Message = "Patient phone number is missing."
                    };
                }

                if (string.IsNullOrWhiteSpace(_twilioAccountSid) ||
                    string.IsNullOrWhiteSpace(_twilioAuthToken) ||
                    string.IsNullOrWhiteSpace(_twilioPhoneNumber))
                {
                    return new ReminderSendResult
                    {
                        Status = "Failed",
                        Message = "Twilio configuration is missing."
                    };
                }

                TwilioClient.Init(
                    _twilioAccountSid,
                    _twilioAuthToken
                );

                var doctorName = details.Name.StartsWith(
                    "Dr.",
                    StringComparison.OrdinalIgnoreCase
                )
                    ? details.Name
                    : $"Dr. {details.Name}";

                var appointmentDate =
                    details.SlotDate?.ToString("yyyy-MM-dd")
                    ?? "Date unavailable";

                var message =
                    $"Hi {details.PatientName}, reminder: " +
                    $"you have an appointment with {doctorName} " +
                    $"on {appointmentDate} at {details.SlotTime}.";

                Console.WriteLine("----------------------------------");
                Console.WriteLine("APPOINTMENT REMINDER");
                Console.WriteLine(message);
                Console.WriteLine("----------------------------------");

                await MessageResource.CreateAsync(
                    body: message,
                    from: new PhoneNumber(_twilioPhoneNumber),
                    to: new PhoneNumber(details.PatientPhoneNumber)
                );

                // Mark as sent only after Twilio accepts the request.
                reminder.Sent = true;
                reminder.SentAt = DateTime.Now;

                await _context.SaveChangesAsync();

                Console.WriteLine(
                    $"Reminder sent for appointment {reminder.AppointmentId}"
                );

                return new ReminderSendResult
                {
                    Status = "Sent",
                    Message = "Twilio accepted the SMS request."
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"SMS could not be sent for appointment " +
                    $"{reminder.AppointmentId}."
                );

                Console.WriteLine($"Reason: {ex.Message}");
                Console.WriteLine("Reminder remains unsent.");

                return new ReminderSendResult
                {
                    Status = "Failed",
                    Message = ex.Message
                };
            }
        }
    }

    public class ReminderCheckResult
    {
        public int Checked { get; set; }
        public int Sent { get; set; }
        public int Failed { get; set; }
        public int Skipped { get; set; }
        public List<string> Details { get; set; } = new List<string>();
    }

    public class ReminderSendResult
    {
        public string Status { get; set; } = "";
        public string Message { get; set; } = "";
    }
}
