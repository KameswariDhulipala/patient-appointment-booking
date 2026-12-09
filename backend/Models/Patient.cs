
using System.ComponentModel.DataAnnotations.Schema;

namespace PatientAppointmentBooking.Models
{
    [Table("patients")]
    public class Patient
    {
        [Column("id")]
        public int PatientId { get; set; }

        [Column("name")]
        public string PatientName { get; set; } = string.Empty;

        [Column("email")]
        public string PatientEmail { get; set; } = string.Empty;

        [Column("password")]
        public string PatientPassword { get; set; } = string.Empty;

        [Column("phone_number")]
        public string PatientPhoneNumber { get; set; } = string.Empty;

        [Column("sms_reminder_enabled")]
        public bool SmsReminderEnabled { get; set; } = true;
    }
}
