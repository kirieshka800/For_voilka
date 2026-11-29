using for_violka.Data;
using for_violka.DTOs;
using for_violka.Entities;

namespace for_violka.Services;
using Microsoft.EntityFrameworkCore;

public class AppointmentService : IAppointmentService
{
   private readonly AppDbContext _dbContext;

   public AppointmentService(AppDbContext dbContext)
   {
      _dbContext = dbContext;
   }

   public async Task<IReadOnlyList<AppointmentResponse>> GetUpcomingAsync(
      string? specialty,
      int limit = 10,
      CancellationToken cancellationToken = default)
   {
      int safeLimit = limit;
      if (safeLimit <= 0)
      {
         safeLimit = 10;
      }
      else if (safeLimit > 50)
      {
         safeLimit = 50;
      }

      IQueryable<Appointment> query = _dbContext.Appointments
         .AsNoTracking()
         .Where(a => !a.IsCanseled && a.Date >= DateTime.UtcNow);

      if (!string.IsNullOrWhiteSpace(specialty))
      {
         string normalizedSpecialty = specialty.Trim();
         query = query.Where(a => a.Speciality == normalizedSpecialty);
      }

      List<AppointmentResponse> result = await query
         .OrderBy(a => a.Date)
         .Take(safeLimit)
         .Select(a => new AppointmentResponse(
            a.id,
            a.Patientname,
            a.Doctorname,
            a.Speciality,
            a.Date
         ))
         .ToListAsync(cancellationToken);

      return result;
   }
}