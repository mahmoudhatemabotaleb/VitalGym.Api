using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Common;
using VitalGym.Application.Settings;

namespace VitalGym.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.AllStaff)]
public class GymSettingsController : ControllerBase
{
    private readonly IGymSettingsService _service;

    public GymSettingsController(IGymSettingsService service)
    {
        _service = service;
    }

    [HttpGet("api/gym-settings")]
    public async Task<ActionResult<GymSettingsDto>> Get(CancellationToken ct)
    {
        return Ok(await _service.GetAsync(ct));
    }

    [HttpPut("api/gym-settings")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<GymSettingsDto>> Update([FromBody] GymSettingsInputDto input, CancellationToken ct)
    {
        return Ok(await _service.UpdateAsync(input, ct));
    }

    [HttpGet("api/subscriptions/{id:guid}/renewal-message")]
    [Authorize(Roles = Roles.AdminOrReception)]
    public async Task<ActionResult<RenewalMessageDto>> GetRenewalMessage(Guid id, CancellationToken ct)
    {
        return Ok(await _service.BuildRenewalMessageAsync(id, ct));
    }
}