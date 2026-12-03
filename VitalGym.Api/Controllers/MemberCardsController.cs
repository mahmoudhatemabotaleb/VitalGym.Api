using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Cards;
using VitalGym.Application.Common;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/members/{id:guid}")]
[Authorize(Roles = Roles.AdminOrReception)]
public class MemberCardsController : ControllerBase
{
    private readonly IMemberCardService _service;

    public MemberCardsController(IMemberCardService service)
    {
        _service = service;
    }

    [HttpGet("card")]
    public async Task<ActionResult<MemberCardDto>> GetCard(Guid id, CancellationToken ct)
    {
        return Ok(await _service.GetCardAsync(id, ct));
    }

    [HttpGet("qr")]
    [Produces("image/png")]
    public async Task<IActionResult> GetQr(Guid id, CancellationToken ct)
    {
        var bytes = await _service.GetQrPngAsync(id, ct);
        return File(bytes, "image/png");
    }
}