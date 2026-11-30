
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
    }
}
