using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Models;

namespace PatientAppointmentBooking.Data
{
    public class PatientDbContext : DbContext
    {
        public PatientDbContext(DbContextOptions<PatientDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }

        public DbSet<Doctor> Doctors { get; set; }

        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<AppointmentSlot> AppointmentSlots { get; set; }

        public DbSet<WorkingHours> WorkingHours { get; set; }
        
        public DbSet<Reminder> Reminders { get; set; }
    }
}