using BookAppointment.Models;
using Microsoft.EntityFrameworkCore;

namespace BookAppointment.Data
{
    public class AppointmentDbContext : DbContext
    {
        public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Appointment> Appointments { get; set; } = null!;
    }
}
