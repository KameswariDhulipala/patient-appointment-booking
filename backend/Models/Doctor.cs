using System.ComponentModel.DataAnnotations.Schema;

namespace PatientAppointmentBooking.Models
{
    [Table("doctors")]
    public class Doctor
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("password")]
        public string Password { get; set; } = string.Empty;

        [Column("qualifications")]
        public string Qualifications { get; set; } = string.Empty;
    }
}