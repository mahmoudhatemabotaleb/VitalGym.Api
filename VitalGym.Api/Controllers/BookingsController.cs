using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Bookings;
using VitalGym.Application.Common;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize(Roles = Roles.AdminOrReception)]
public class BookingsController : ControllerBase
{
    private readonly IClassBookingService _service;

    public BookingsController(IClassBookingService service)
    {
        _service = service;
    }

    [HttpGet("classes/{classId:guid}/bookings")]
    public async Task<ActionResult<List<BookingDto>>> GetByClass(
        Guid classId,
        [FromQuery] bool includeCancelled = false,
        CancellationToken ct = default)
    {
        return Ok(await _service.GetByClassAsync(classId, includeCancelled, ct));
    }

    [HttpPost("classes/{classId:guid}/bookings")]
    public async Task<ActionResult<BookingDto>> Book(
        Guid classId,
        [FromBody] BookClassDto input,
        CancellationToken ct)
    {
        var booking = await _service.BookAsync(classId, input.MemberId, ct);
        return StatusCode(StatusCodes.Status201Created, booking);
    }

    [HttpPost("bookings/{id:guid}/cancel")]
    public async Task<ActionResult<BookingDto>> Cancel(Guid id, CancellationToken ct)
    {
        return Ok(await _service.CancelAsync(id, ct));
    }

    [HttpPost("bookings/{id:guid}/attend")]
    public async Task<ActionResult<BookingDto>> Attend(Guid id, CancellationToken ct)
    {
        return Ok(await _service.ConfirmAttendanceAsync(id, ct));
    }
}