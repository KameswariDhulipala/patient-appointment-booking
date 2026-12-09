
namespace PatientAppointmentBooking.Models
{
    public class ReminderPreferencesDto
    {
        public bool SmsReminderEnabled { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;
    }
}
