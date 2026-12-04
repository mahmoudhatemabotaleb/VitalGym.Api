using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalGym.Application.Common;
using VitalGym.Application.Expenses;

namespace VitalGym.Api.Controllers;

[ApiController]
[Route("api/expenses")]
[Authorize(Roles = Roles.AdminOrAccountant)]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _service;

    public ExpensesController(IExpenseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ExpenseDto>>> GetList(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        return Ok(await _service.GetListAsync(from, to, page, pageSize, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExpenseDto>> Get(Guid id, CancellationToken ct)
    {
        return Ok(await _service.GetAsync(id, ct));
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseDto>> Create([FromBody] ExpenseInputDto input, CancellationToken ct)
    {
        var expense = await _service.CreateAsync(input, ct);
        return CreatedAtAction(nameof(Get), new { id = expense.Id }, expense);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ExpenseDto>> Update(Guid id, [FromBody] ExpenseInputDto input, CancellationToken ct)
    {
        return Ok(await _service.UpdateAsync(id, input, ct));
    }
}