
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatientAppointmentBooking.Models
{
    [Table("appointment_slots")]
    public class AppointmentSlot
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("doctor_id")]
        public int DoctorId { get; set; }

        [Column("slot_date")]
        public DateTime? SlotDate { get; set; }

        [Column("slot_time")]
        public string? SlotTime { get; set; }

        [Column("is_available")]
        public bool? IsAvailable { get; set; }
    }
}
