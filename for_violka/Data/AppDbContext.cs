using for_violka.Entities;
using Microsoft.EntityFrameworkCore;
namespace for_violka.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    public DbSet<Appointment> Appointments { get; set; }
}