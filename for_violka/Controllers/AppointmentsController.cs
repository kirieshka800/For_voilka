using ForViolka.Dtos;
using ForViolka.Services;
using Microsoft.AspNetCore.Mvc;

namespace ForViolka.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AppointmentResponse>>> GetUpcomingAsync(
        [FromQuery] string? specialty,
        [FromQuery] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        var appointments = await appointmentService.GetUpcomingAsync(
            specialty,
            limit,
            cancellationToken);

        return Ok(appointments);
    }
}
