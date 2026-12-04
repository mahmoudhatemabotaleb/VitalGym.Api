using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Attendance;
using VitalGym.Application.Common;
using VitalGym.Application.Cards;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/attendance")]
[Authorize(Roles = Roles.AdminOrReception)]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _service;

    public AttendanceController(IAttendanceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<AttendanceDto>>> GetList(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] Guid? memberId,
        [FromQuery] bool openOnly = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await _service.GetListAsync(from, to, memberId, openOnly, page, pageSize, ct));
    }
    [HttpGet("export")]
    public async Task<IActionResult> Export(
    [FromQuery] DateOnly? from,
    [FromQuery] DateOnly? to,
    [FromQuery] Guid? memberId,
    [FromQuery] bool openOnly = false,
    CancellationToken ct = default)
    {
        var (content, fileName) = await _service.ExportCsvAsync(from, to, memberId, openOnly, ct);
        return File(content, "text/csv; charset=utf-8", fileName);
    }

    [HttpPost("check-in")]
    public async Task<ActionResult<AttendanceDto>> CheckIn([FromBody] CheckInDto input, CancellationToken ct)
    {
        var staffName = User.FindFirst(ClaimTypes.Name)?.Value;
        return Ok(await _service.CheckInAsync(input, staffName, ct));
    }

    [HttpPost("check-out")]
    public async Task<ActionResult<AttendanceDto>> CheckOut([FromBody] CheckInDto input, CancellationToken ct)
    {
        return Ok(await _service.CheckOutAsync(input, ct));
    }
    [HttpPost("scan/check-in")]
    public async Task<ActionResult<AttendanceDto>> ScanCheckIn([FromBody] ScanDto input, CancellationToken ct)
    {
        var request = ParseQr(input.Payload);
        var staffName = User.FindFirst(ClaimTypes.Name)?.Value;
        return Ok(await _service.CheckInAsync(request, staffName, ct));
    }

    [HttpPost("scan/check-out")]
    public async Task<ActionResult<AttendanceDto>> ScanCheckOut([FromBody] ScanDto input, CancellationToken ct)
    {
        var request = ParseQr(input.Payload);
        return Ok(await _service.CheckOutAsync(request, ct));
    }

    private static CheckInDto ParseQr(string payload)
    {
        if (!QrPayload.TryParse(payload, out var memberId, out var memberCode))
        {
            throw new BusinessRuleException("INVALID_QR", "الـ QR غير صالح");
        }

        return new CheckInDto { MemberId = memberId, MemberCode = memberCode };
    }
}