using for_violka.Services;
using Microsoft.AspNetCore.Mvc;

namespace for_violka.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUpcoming(
        [FromQuery] string? specialty,
        [FromQuery] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        var appointments = await _appointmentService.GetUpcomingAsync(
            specialty,
            limit,
            cancellationToken);

        return Ok(appointments);
    }
}