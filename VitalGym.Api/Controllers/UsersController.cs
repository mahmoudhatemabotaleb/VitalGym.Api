using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Auth;
using VitalGym.Application.Common;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = Roles.Admin)]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetList(CancellationToken ct)
    {
        return Ok(await _service.GetListAsync(ct));
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto input, CancellationToken ct)
    {
        var user = await _service.CreateAsync(input, ct);
        return StatusCode(StatusCodes.Status201Created, user);
    }

    [HttpPost("{id:guid}/activate")]
    public async Task<ActionResult<UserDto>> Activate(Guid id, CancellationToken ct)
    {
        return Ok(await _service.SetActiveAsync(id, true, GetCurrentUserId(), ct));
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<ActionResult<UserDto>> Deactivate(Guid id, CancellationToken ct)
    {
        return Ok(await _service.SetActiveAsync(id, false, GetCurrentUserId(), ct));
    }

    private Guid GetCurrentUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }
}