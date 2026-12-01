using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.Payments;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public PaymentService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<PagedResult<PaymentDto>> GetListAsync(
        Guid? memberId, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = pageSize <= 0 ? 20 : Math.Min(pageSize, 200);

        if (from.HasValue && to.HasValue && to.Value < from.Value)
        {
            throw new BusinessRuleException("INVALID_DATE_RANGE", "تاريخ النهاية لا يمكن أن يسبق تاريخ البداية");
        }

        var query = _db.Payments.AsNoTracking();

        if (memberId.HasValue)
        {
            query = query.Where(p => p.MemberId == memberId.Value);
        }

        if (from.HasValue)
        {
            var fromUtc = _clock.LocalDateToUtcStart(from.Value);
            query = query.Where(p => p.PaymentDate >= fromUtc);
        }

        if (to.HasValue)
        {
            // الفترة شاملة اليومين، فبنقارن بأقل من بداية اليوم اللي بعد تاريخ النهاية
            var toUtc = _clock.LocalDateToUtcStart(to.Value.AddDays(1));
            query = query.Where(p => p.PaymentDate < toUtc);
        }

        var total = await query.CountAsync(ct);

        var payments = await query
            .OrderByDescending(p => p.PaymentDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<PaymentDto>
        {
            TotalCount = total,
            Items = payments.Select(p => new PaymentDto
            {
                Id = p.Id,
                MemberId = p.MemberId,
                SubscriptionId = p.SubscriptionId,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                Method = p.Method,
                PaymentType = p.PaymentType,
                ReferenceNo = p.ReferenceNo,
                Notes = p.Notes
            }).ToList()
        };
    }
}