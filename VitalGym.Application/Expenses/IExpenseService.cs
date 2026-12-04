using VitalGym.Application.Common;

namespace VitalGym.Application.Expenses;

public interface IExpenseService
{
    Task<PagedResult<ExpenseDto>> GetListAsync(DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct);
    Task<ExpenseDto> GetAsync(Guid id, CancellationToken ct);
    Task<ExpenseDto> CreateAsync(ExpenseInputDto input, CancellationToken ct);
    Task<ExpenseDto> UpdateAsync(Guid id, ExpenseInputDto input, CancellationToken ct);
}