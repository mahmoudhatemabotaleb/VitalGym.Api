using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Common;
using VitalGym.Application.Payments;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize(Roles = Roles.AdminOrAccountant)]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<PaymentDto>>> GetList(
        [FromQuery] Guid? memberId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await _service.GetListAsync(memberId, from, to, page, pageSize, ct));
    }
}