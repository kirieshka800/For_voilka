using ForViolka.Dtos;

namespace ForViolka.Services;

public interface IAppointmentService
{
    Task<IReadOnlyList<AppointmentResponse>> GetUpcomingAsync(
        string? specialty,
        int limit = 10,
        CancellationToken cancellationToken = default);
}
