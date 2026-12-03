using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Classes;
using VitalGym.Application.Common;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/classes")]
[Authorize(Roles = Roles.AdminOrReception)]
public class ClassesController : ControllerBase
{
    private readonly IGymClassService _service;

    public ClassesController(IGymClassService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<GymClassDto>>> GetList([FromQuery] DateOnly? date, CancellationToken ct)
    {
        return Ok(await _service.GetListAsync(date, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GymClassDto>> Get(Guid id, CancellationToken ct)
    {
        return Ok(await _service.GetAsync(id, ct));
    }

    [HttpPost]
    public async Task<ActionResult<GymClassDto>> Create([FromBody] GymClassInputDto input, CancellationToken ct)
    {
        var gymClass = await _service.CreateAsync(input, ct);
        return CreatedAtAction(nameof(Get), new { id = gymClass.Id }, gymClass);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GymClassDto>> Update(Guid id, [FromBody] GymClassInputDto input, CancellationToken ct)
    {
        return Ok(await _service.UpdateAsync(id, input, ct));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<GymClassDto>> Cancel(Guid id, CancellationToken ct)
    {
        return Ok(await _service.CancelAsync(id, ct));
    }
}