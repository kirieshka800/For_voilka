using ForViolka.Data;
using ForViolka.Dtos;
using ForViolka.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForViolka.Services;

public class AppointmentService(AppDbContext dbContext) : IAppointmentService
{
    public async Task<IReadOnlyList<AppointmentResponse>> GetUpcomingAsync(
        string? specialty,
        int limit = 10,
        CancellationToken cancellationToken = default)
    {
        var safeLimit = limit <= 0 ? 10 : Math.Min(limit, 50);
        var now = DateTime.UtcNow;
        IQueryable<Appointment> query = dbContext.Appointments
            .AsNoTracking()
            .Where(appointment => !appointment.IsCanceled && appointment.Date >= now);

        if (!string.IsNullOrWhiteSpace(specialty))
        {
            var normalizedSpecialty = specialty.Trim();
            query = query.Where(appointment => appointment.Specialty == normalizedSpecialty);
        }

        return await query
            .OrderBy(appointment => appointment.Date)
            .ThenBy(appointment => appointment.Id)
            .Take(safeLimit)
            .Select(appointment => new AppointmentResponse(
                appointment.Id,
                appointment.DoctorName,
                appointment.Specialty,
                appointment.Date))
            .ToListAsync(cancellationToken);
    }
}
