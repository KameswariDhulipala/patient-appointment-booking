namespace patient_appointment_booking.Models
{
    public class BookAppointmentRequest
    {
        public int PatientId { get; set; }
        public int SlotId { get; set; }
    }
}