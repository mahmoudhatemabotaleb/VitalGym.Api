using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.CashClosing;
using VitalGym.Application.Common;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/cash-closing")]
[Authorize(Roles = Roles.AdminOrAccountant)]
public class CashClosingController : ControllerBase
{
    private readonly ICashClosingService _service;

    public CashClosingController(ICashClosingService service)
    {
        _service = service;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<CashClosingDto>> GetSummary([FromQuery] DateOnly? date, CancellationToken ct)
    {
        return Ok(await _service.GetSummaryAsync(date, ct));
    }

    [HttpPost]
    public async Task<ActionResult<CashClosingDto>> Close([FromBody] CloseCashDto input, CancellationToken ct)
    {
        var staffName = User.FindFirst(ClaimTypes.Name)?.Value;
        var closing = await _service.CloseAsync(input, staffName, ct);
        return StatusCode(StatusCodes.Status201Created, closing);
    }

    [HttpGet]
    public async Task<ActionResult<List<CashClosingDto>>> GetRecent([FromQuery] int take = 30, CancellationToken ct = default)
    {
        return Ok(await _service.GetRecentAsync(take, ct));
    }
}