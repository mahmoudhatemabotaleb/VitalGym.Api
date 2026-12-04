using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.Reports;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class ReportService : IReportService
{
    private const int MaxDays = 366;

    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public ReportService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<FinancialReportDto> GetFinancialReportAsync(DateOnly? from, DateOnly? to, CancellationToken ct)
    {
        var today = _clock.Today;
        var start = from ?? new DateOnly(today.Year, today.Month, 1);
        var end = to ?? today;

        if (end < start)
        {
            throw new BusinessRuleException("INVALID_DATE_RANGE", "تاريخ النهاية لا يمكن أن يسبق تاريخ البداية");
        }

        if (end.DayNumber - start.DayNumber + 1 > MaxDays)
        {
            throw new BusinessRuleException("RANGE_TOO_LARGE", $"الفترة لا يمكن أن تزيد عن {MaxDays} يوم");
        }

        // الدفعات متخزنة UTC، فبنحوّل حدود الفترة بتوقيت القاهرة لـ UTC
        var fromUtc = _clock.LocalDateToUtcStart(start);
        var toUtc = _clock.LocalDateToUtcStart(end.AddDays(1));

        var payments = await _db.Payments
            .AsNoTracking()
            .Where(p => p.PaymentDate >= fromUtc && p.PaymentDate < toUtc)
            .Select(p => new { p.PaymentDate, p.Amount })
            .ToListAsync(ct);

        // نحوّل وقت كل دفعة ليوم بتوقيت القاهرة ونجمّع بيه
        var incomeByDay = payments
            .GroupBy(p => DateOnly.FromDateTime(_clock.UtcToLocal(p.PaymentDate)))
            .ToDictionary(g => g.Key, g => (Sum: g.Sum(x => x.Amount), Count: g.Count()));

        var expenseRows = await _db.Expenses
            .AsNoTracking()
            .Where(e => e.ExpenseDate >= start && e.ExpenseDate <= end)
            .GroupBy(e => e.ExpenseDate)
            .Select(g => new { Date = g.Key, Sum = g.Sum(x => x.Amount), Count = g.Count() })
            .ToListAsync(ct);

        var expenseByDay = expenseRows.ToDictionary(r => r.Date, r => (Sum: r.Sum, Count: r.Count));

        var activeDates = incomeByDay.Keys
            .Union(expenseByDay.Keys)
            .OrderBy(d => d)
            .ToList();

        var days = new List<DailyFinancialDto>();

        foreach (var date in activeDates)
        {
            incomeByDay.TryGetValue(date, out var income);
            expenseByDay.TryGetValue(date, out var expense);

            days.Add(new DailyFinancialDto
            {
                Date = date,
                Income = income.Sum,
                Expenses = expense.Sum,
                Net = income.Sum - expense.Sum,
                PaymentsCount = income.Count,
                ExpensesCount = expense.Count
            });
        }

        var totalIncome = days.Sum(d => d.Income);
        var totalExpenses = days.Sum(d => d.Expenses);

        return new FinancialReportDto
        {
            From = start,
            To = end,
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            Net = totalIncome - totalExpenses,
            PaymentsCount = days.Sum(d => d.PaymentsCount),
            ExpensesCount = days.Sum(d => d.ExpensesCount),
            ActiveDaysCount = days.Count,
            Days = days
        };
    }
}