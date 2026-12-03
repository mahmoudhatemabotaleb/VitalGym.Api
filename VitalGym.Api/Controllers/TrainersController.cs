using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Common;
using VitalGym.Application.Trainers;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/trainers")]
[Authorize(Roles = Roles.AdminOrReception)]
public class TrainersController : ControllerBase
{
    private readonly ITrainerService _service;

    public TrainersController(ITrainerService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<TrainerDto>>> GetList(
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default)
    {
        return Ok(await _service.GetListAsync(includeInactive, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TrainerDto>> Get(Guid id, CancellationToken ct)
    {
        return Ok(await _service.GetAsync(id, ct));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TrainerDto>> Create([FromBody] TrainerInputDto input, CancellationToken ct)
    {
        var trainer = await _service.CreateAsync(input, ct);
        return CreatedAtAction(nameof(Get), new { id = trainer.Id }, trainer);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TrainerDto>> Update(Guid id, [FromBody] TrainerInputDto input, CancellationToken ct)
    {
        return Ok(await _service.UpdateAsync(id, input, ct));
    }

    [HttpPost("{id:guid}/activate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TrainerDto>> Activate(Guid id, CancellationToken ct)
    {
        return Ok(await _service.SetActiveAsync(id, true, ct));
    }

    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TrainerDto>> Deactivate(Guid id, CancellationToken ct)
    {
        return Ok(await _service.SetActiveAsync(id, false, ct));
    }
}