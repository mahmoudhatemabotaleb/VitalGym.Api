using Microsoft.EntityFrameworkCore;
using VitalGym.Application.CashClosing;
using VitalGym.Application.Common;
using VitalGym.Domain.Entities;
using VitalGym.Domain.Enums;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class CashClosingService : ICashClosingService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public CashClosingService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<CashClosingDto> GetSummaryAsync(DateOnly? date, CancellationToken ct)
    {
        var day = date ?? _clock.Today;
        EnsureNotFuture(day);

        // لو اليوم متقفل، بنرجّع اللقطة المحفوظة بنفس أرقامها (مش بنعيد الحساب)
        var closing = await _db.CashClosings.AsNoTracking()
            .FirstOrDefaultAsync(c => c.BusinessDate == day, ct);

        if (closing != null)
        {
            return ToDto(closing);
        }

        var totals = await CalculateAsync(day, ct);

        return new CashClosingDto
        {
            Id = null,
            BusinessDate = day,
            IsClosed = false,
            TotalIncome = totals.TotalIncome,
            TotalExpenses = totals.TotalExpenses,
            NetMovement = totals.TotalIncome - totals.TotalExpenses,
            CashIncome = totals.CashIncome,
            CashExpenses = totals.CashExpenses,
            ExpectedCash = totals.CashIncome - totals.CashExpenses,
            PaymentsCount = totals.PaymentsCount,
            ExpensesCount = totals.ExpensesCount
        };
    }

    public async Task<CashClosingDto> CloseAsync(CloseCashDto input, string? closedBy, CancellationToken ct)
    {
        var day = input.Date!.Value;
        EnsureNotFuture(day);

        if (decimal.Round(input.ActualCash, 2) != input.ActualCash)
        {
            throw new BusinessRuleException("INVALID_AMOUNT", "المبلغ يجب ألا يزيد عن منزلتين عشريتين");
        }

        var alreadyClosed = await _db.CashClosings.AnyAsync(c => c.BusinessDate == day, ct);
        if (alreadyClosed)
        {
            throw new BusinessRuleException("DAY_ALREADY_CLOSED", "تم إغلاق هذا اليوم من قبل ولا يمكن إغلاقه مرة أخرى");
        }

        var totals = await CalculateAsync(day, ct);
        var expected = totals.CashIncome - totals.CashExpenses;

        var closing = new DailyCashClosing
        {
            Id = Guid.NewGuid(),
            BusinessDate = day,
            TotalIncome = totals.TotalIncome,
            TotalExpenses = totals.TotalExpenses,
            CashIncome = totals.CashIncome,
            CashExpenses = totals.CashExpenses,
            ExpectedCash = expected,
            ActualCash = input.ActualCash,
            Difference = input.ActualCash - expected,
            PaymentsCount = totals.PaymentsCount,
            ExpensesCount = totals.ExpensesCount,
            Notes = input.Notes.NullIfBlank(),
            ClosedBy = closedBy.NullIfBlank(),
            ClosedAtUtc = _clock.UtcNow
        };

        _db.CashClosings.Add(closing);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // طلبين اتبعتوا في نفس اللحظة: الـ Index الفريد منع التاني
            throw new BusinessRuleException("DAY_ALREADY_CLOSED", "تم إغلاق هذا اليوم من قبل ولا يمكن إغلاقه مرة أخرى");
        }

        return ToDto(closing);
    }

    public async Task<List<CashClosingDto>> GetRecentAsync(int take, CancellationToken ct)
    {
        take = take <= 0 ? 30 : Math.Min(take, 100);

        var items = await _db.CashClosings
            .AsNoTracking()
            .OrderByDescending(c => c.BusinessDate)
            .Take(take)
            .ToListAsync(ct);

        return items.Select(ToDto).ToList();
    }

    private void EnsureNotFuture(DateOnly day)
    {
        if (day > _clock.Today)
        {
            throw new BusinessRuleException("INVALID_DATE", "لا يمكن عرض أو إغلاق يوم مستقبلي");
        }
    }

    private async Task<Totals> CalculateAsync(DateOnly day, CancellationToken ct)
    {
        // الدفعات متخزنة UTC، فبنحوّل حدود اليوم بتوقيت القاهرة لـ UTC
        var fromUtc = _clock.LocalDateToUtcStart(day);
        var toUtc = _clock.LocalDateToUtcStart(day.AddDays(1));

        var payments = _db.Payments.AsNoTracking()
            .Where(p => p.PaymentDate >= fromUtc && p.PaymentDate < toUtc);

        var expenses = _db.Expenses.AsNoTracking()
            .Where(e => e.ExpenseDate == day);

        return new Totals
        {
            TotalIncome = await payments.SumAsync(p => (decimal?)p.Amount, ct) ?? 0m,
            CashIncome = await payments.Where(p => p.Method == PaymentMethod.Cash)
                .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m,
            PaymentsCount = await payments.CountAsync(ct),

            TotalExpenses = await expenses.SumAsync(e => (decimal?)e.Amount, ct) ?? 0m,
            CashExpenses = await expenses.Where(e => e.PaymentMethod == PaymentMethod.Cash)
                .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m,
            ExpensesCount = await expenses.CountAsync(ct)
        };
    }

    private static CashClosingDto ToDto(DailyCashClosing c) => new()
    {
        Id = c.Id,
        BusinessDate = c.BusinessDate,
        IsClosed = true,
        TotalIncome = c.TotalIncome,
        TotalExpenses = c.TotalExpenses,
        NetMovement = c.TotalIncome - c.TotalExpenses,
        CashIncome = c.CashIncome,
        CashExpenses = c.CashExpenses,
        ExpectedCash = c.ExpectedCash,
        ActualCash = c.ActualCash,
        Difference = c.Difference,
        PaymentsCount = c.PaymentsCount,
        ExpensesCount = c.ExpensesCount,
        Notes = c.Notes,
        ClosedBy = c.ClosedBy,
        ClosedAtUtc = c.ClosedAtUtc
    };

    private sealed class Totals
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal CashIncome { get; set; }
        public decimal CashExpenses { get; set; }
        public int PaymentsCount { get; set; }
        public int ExpensesCount { get; set; }
    }
}