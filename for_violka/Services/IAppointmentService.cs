using for_violka.DTOs;
using for_violka.Entities;

namespace for_violka.Services;

public interface IAppointmentService
{
    Task<IReadOnlyList<AppointmentResponse>> GetUpcomingAsync(
        string? specialty,
        int limit=10,
        CancellationToken cancellationToken = default); 
}