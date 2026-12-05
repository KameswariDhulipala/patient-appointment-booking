
namespace PatientAppointmentBooking.Models
{
    public class BookAppointmentResult
    {
        public bool Success { get; set; }

        public string? ErrorMessage { get; set; }

        public string? ConfirmationNumber { get; set; }

        public int AppointmentId { get; set; }
    }
}
