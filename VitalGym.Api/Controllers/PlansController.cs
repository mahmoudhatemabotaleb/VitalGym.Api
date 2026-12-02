using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Common;
using VitalGym.Application.Plans;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/plans")]
[Authorize(Roles = Roles.AllStaff)]
public class PlansController : ControllerBase
{
    private readonly IPlanService _service;

    public PlansController(IPlanService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<PlanDto>>> GetList(
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default)
    {
        return Ok(await _service.GetListAsync(includeInactive, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PlanDto>> Get(Guid id, CancellationToken ct)
    {
        return Ok(await _service.GetAsync(id, ct));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<PlanDto>> Create([FromBody] PlanInputDto input, CancellationToken ct)
    {
        var plan = await _service.CreateAsync(input, ct);
        return CreatedAtAction(nameof(Get), new { id = plan.Id }, plan);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<PlanDto>> Update(Guid id, [FromBody] PlanInputDto input, CancellationToken ct)
    {
        return Ok(await _service.UpdateAsync(id, input, ct));
    }

    [HttpPost("{id:guid}/activate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<PlanDto>> Activate(Guid id, CancellationToken ct)
    {
        return Ok(await _service.SetActiveAsync(id, true, ct));
    }

    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<PlanDto>> Deactivate(Guid id, CancellationToken ct)
    {
        return Ok(await _service.SetActiveAsync(id, false, ct));
    }
}