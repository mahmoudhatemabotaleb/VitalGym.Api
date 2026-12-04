using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Common;
using VitalGym.Application.Reports;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = Roles.AdminOrAccountant)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service)
    {
        _service = service;
    }

    [HttpGet("financial")]
    public async Task<ActionResult<FinancialReportDto>> GetFinancial(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken ct)
    {
        return Ok(await _service.GetFinancialReportAsync(from, to, ct));
    }
}