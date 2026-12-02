using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Common;
using VitalGym.Application.Subscriptions;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
[Authorize(Roles = Roles.AllStaff)]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _service;

    public SubscriptionsController(ISubscriptionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<SubscriptionDto>>> GetList(
        [FromQuery] Guid? memberId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await _service.GetListAsync(memberId, page, pageSize, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SubscriptionDto>> Get(Guid id, CancellationToken ct)
    {
        return Ok(await _service.GetAsync(id, ct));
    }

    [HttpPost]
    [Authorize(Roles = Roles.AdminOrReception)]
    public async Task<ActionResult<SubscriptionDto>> Create(
        [FromBody] CreateSubscriptionDto input,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct)
    {
        var subscription = await _service.CreateAsync(input, idempotencyKey, ct);
        return CreatedAtAction(nameof(Get), new { id = subscription.Id }, subscription);
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<SubscriptionDto>> Cancel(Guid id, CancellationToken ct)
    {
        return Ok(await _service.CancelAsync(id, ct));
    }

    [HttpGet("{id:guid}/receipt")]
    public async Task<ActionResult<ReceiptDto>> Receipt(Guid id, CancellationToken ct)
    {
        return Ok(await _service.GetReceiptAsync(id, ct));
    }
}