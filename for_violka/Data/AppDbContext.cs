using ForViolka.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForViolka.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Appointment> Appointments => Set<Appointment>();
}
