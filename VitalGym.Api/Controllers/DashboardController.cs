using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Common;
using VitalGym.Application.Dashboard;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = Roles.AllStaff)]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Get(CancellationToken ct)
    {
        var includeFinancials = User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Accountant);
        return Ok(await _service.GetAsync(includeFinancials, ct));
    }
}