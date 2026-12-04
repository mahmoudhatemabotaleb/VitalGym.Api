using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.Expenses;
using VitalGym.Domain.Entities;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class ExpenseService : IExpenseService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public ExpenseService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<PagedResult<ExpenseDto>> GetListAsync(
        DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = pageSize <= 0 ? 50 : Math.Min(pageSize, 500);

        // لو مفيش فلتر تاريخ، بنعرض من أول الشهر الحالي لحد النهارده
        if (!from.HasValue && !to.HasValue)
        {
            var today = _clock.Today;
            from = new DateOnly(today.Year, today.Month, 1);
            to = today;
        }

        if (from.HasValue && to.HasValue && to.Value < from.Value)
        {
            throw new BusinessRuleException("INVALID_DATE_RANGE", "تاريخ النهاية لا يمكن أن يسبق تاريخ البداية");
        }

        var query = _db.Expenses.AsNoTracking();

        if (from.HasValue)
        {
            query = query.Where(e => e.ExpenseDate >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(e => e.ExpenseDate <= to.Value);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(e => e.ExpenseDate)
            .ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<ExpenseDto>
        {
            TotalCount = total,
            Items = items.Select(ToDto).ToList()
        };
    }

    public async Task<ExpenseDto> GetAsync(Guid id, CancellationToken ct)
    {
        var expense = await _db.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct)
            ?? throw new NotFoundException("المصروف غير موجود");

        return ToDto(expense);
    }

    public async Task<ExpenseDto> CreateAsync(ExpenseInputDto input, CancellationToken ct)
    {
        Validate(input);

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            Category = input.Category.Trim(),
            Description = input.Description.Trim(),
            Amount = input.Amount,
            ExpenseDate = input.ExpenseDate!.Value,
            PaidTo = input.PaidTo.NullIfBlank(),
            PaymentMethod = input.PaymentMethod,
            ReferenceNo = input.ReferenceNo.NullIfBlank()
        };

        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync(ct);

        return ToDto(expense);
    }

    public async Task<ExpenseDto> UpdateAsync(Guid id, ExpenseInputDto input, CancellationToken ct)
    {
        Validate(input);

        var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id, ct)
            ?? throw new NotFoundException("المصروف غير موجود");

        // التعديل هنا بيحدّث نفس السجل. لقطة الإغلاق اليومي المحفوظة مبتتغيرش (الخطوة الجاية)
        expense.Category = input.Category.Trim();
        expense.Description = input.Description.Trim();
        expense.Amount = input.Amount;
        expense.ExpenseDate = input.ExpenseDate!.Value;
        expense.PaidTo = input.PaidTo.NullIfBlank();
        expense.PaymentMethod = input.PaymentMethod;
        expense.ReferenceNo = input.ReferenceNo.NullIfBlank();

        await _db.SaveChangesAsync(ct);

        return ToDto(expense);
    }

    private void Validate(ExpenseInputDto input)
    {
        if (decimal.Round(input.Amount, 2) != input.Amount)
        {
            throw new BusinessRuleException("INVALID_AMOUNT", "المبلغ يجب ألا يزيد عن منزلتين عشريتين");
        }

        if (input.ExpenseDate!.Value > _clock.Today)
        {
            throw new BusinessRuleException("INVALID_DATE", "تاريخ المصروف لا يمكن أن يكون في المستقبل");
        }
    }

    private static ExpenseDto ToDto(Expense e) => new()
    {
        Id = e.Id,
        Category = e.Category,
        Description = e.Description,
        Amount = e.Amount,
        ExpenseDate = e.ExpenseDate,
        PaidTo = e.PaidTo,
        PaymentMethod = e.PaymentMethod,
        ReferenceNo = e.ReferenceNo
    };
}