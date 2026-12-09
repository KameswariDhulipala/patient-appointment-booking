
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatientAppointmentBooking.Models
{
    [Table("reminders")]
    public class Reminder
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("appointment_id")]
        public int AppointmentId { get; set; }

        [Column("reminder_time")]
        public DateTime ReminderTime { get; set; }

        [Column("sent")]
        public bool Sent { get; set; }

        [Column("sent_at")]
        public DateTime? SentAt { get; set; }
    }
}
