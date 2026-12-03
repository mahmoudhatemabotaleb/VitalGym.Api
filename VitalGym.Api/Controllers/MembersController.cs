using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Common;
using VitalGym.Application.DTOs;
using VitalGym.Application.Members;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/members")]
[Authorize(Roles = Roles.AllStaff)]
public class MembersController : ControllerBase
{
    private readonly IMemberService _service;

    public MembersController(IMemberService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<MemberDto>>> GetList(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await _service.GetListAsync(search, page, pageSize, ct));
    }
    [HttpGet("{id:guid}/activity")]
    public async Task<ActionResult<MemberActivityDto>> GetActivity(Guid id, CancellationToken ct)
    {
        return Ok(await _service.GetActivityAsync(id, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MemberDto>> Get(Guid id, CancellationToken ct)
    {
        return Ok(await _service.GetAsync(id, ct));
    }

    [HttpPost]
    [Authorize(Roles = Roles.AdminOrReception)]
    public async Task<ActionResult<MemberDto>> Create([FromBody] MemberInputDto input, CancellationToken ct)
    {
        var member = await _service.CreateAsync(input, ct);
        return CreatedAtAction(nameof(Get), new { id = member.Id }, member);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.AdminOrReception)]
    public async Task<ActionResult<MemberDto>> Update(Guid id, [FromBody] MemberInputDto input, CancellationToken ct)
    {
        return Ok(await _service.UpdateAsync(id, input, ct));
    }

    [HttpPost("{id:guid}/activate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<MemberDto>> Activate(Guid id, CancellationToken ct)
    {
        return Ok(await _service.SetActiveAsync(id, true, ct));
    }

    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<MemberDto>> Deactivate(Guid id, CancellationToken ct)
    {
        return Ok(await _service.SetActiveAsync(id, false, ct));
    }
}