using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.Dashboard;
using VitalGym.Domain.Enums;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private const int ExpiringDays = 7;
    private const int ExpiringListSize = 7;

    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public DashboardService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<DashboardDto> GetAsync(bool includeFinancials, CancellationToken ct)
    {
        var today = _clock.Today;
        var monthStart = new DateOnly(today.Year, today.Month, 1);

        var dayStartUtc = _clock.LocalDateToUtcStart(today);
        var dayEndUtc = _clock.LocalDateToUtcStart(today.AddDays(1));

        var result = new DashboardDto { Today = today };

        result.TotalMembers = await _db.Members.CountAsync(m => m.IsActive, ct);

        result.ActiveSubscriptions = await _db.Subscriptions.CountAsync(s =>
            s.Status == SubscriptionStatus.Active
            && s.StartDate <= today
            && s.EndDate >= today
            && s.Member.IsActive, ct);

        result.TodayVisits = await _db.AttendanceRecords.CountAsync(a =>
            a.CheckInAt >= dayStartUtc && a.CheckInAt < dayEndUtc, ct);

        // اشتراكات Active بتنتهي من النهارده لحد 7 أيام
        var expiringEnd = today.AddDays(ExpiringDays);

        var expiringQuery = _db.Subscriptions
            .AsNoTracking()
            .Where(s => s.Status == SubscriptionStatus.Active
                        && s.EndDate >= today
                        && s.EndDate <= expiringEnd);

        result.ExpiringSoonCount = await expiringQuery.CountAsync(ct);

        var expiring = await expiringQuery
            .Include(s => s.Member)
            .Include(s => s.Plan)
            .OrderBy(s => s.EndDate)
            .ThenBy(s => s.Member.FullName)
            .Take(ExpiringListSize)
            .ToListAsync(ct);

        result.ExpiringSoon = expiring.Select(s => new ExpiringSubscriptionDto
        {
            SubscriptionId = s.Id,
            MemberId = s.MemberId,
            MemberName = s.Member.FullName,
            MemberCode = s.Member.MemberCode,
            Phone = s.Member.Phone,
            PlanName = s.Plan.Name,
            EndDate = s.EndDate,
            DaysLeft = s.EndDate.DayNumber - today.DayNumber
        }).ToList();

        if (includeFinancials)
        {
            // الدفعات متخزنة UTC، فبنحوّل حدود الشهر بتوقيت القاهرة لـ UTC
            var monthStartUtc = _clock.LocalDateToUtcStart(monthStart);

            var income = await _db.Payments
                .Where(p => p.PaymentDate >= monthStartUtc && p.PaymentDate < dayEndUtc)
                .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m;

            var expenses = await _db.Expenses
                .Where(e => e.ExpenseDate >= monthStart && e.ExpenseDate <= today)
                .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;

            result.MonthIncome = income;
            result.MonthExpenses = expenses;
            result.MonthNet = income - expenses;
        }

        return result;
    }
}