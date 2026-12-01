
using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.Subscriptions;
using VitalGym.Domain.Entities;
using VitalGym.Domain.Enums;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public SubscriptionService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<PagedResult<SubscriptionDto>> GetListAsync(Guid? memberId, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = pageSize <= 0 ? 20 : Math.Min(pageSize, 200);

        var query = _db.Subscriptions.AsNoTracking();

        if (memberId.HasValue)
        {
            query = query.Where(s => s.MemberId == memberId.Value);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .Include(s => s.Member)
            .Include(s => s.Plan)
            .Include(s => s.Payments)
            .OrderByDescending(s => s.StartDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var today = _clock.Today;

        return new PagedResult<SubscriptionDto>
        {
            TotalCount = total,
            Items = items.Select(s => ToDto(s, today)).ToList()
        };
    }

    public async Task<SubscriptionDto> GetAsync(Guid id, CancellationToken ct)
    {
        var subscription = await LoadAsync(id, ct);
        return ToDto(subscription, _clock.Today);
    }

    public async Task<SubscriptionDto> CreateAsync(CreateSubscriptionDto input, string? idempotencyKey, CancellationToken ct)
    {
        idempotencyKey = idempotencyKey.NullIfBlank();

        if (idempotencyKey is { Length: > 100 })
        {
            throw new BusinessRuleException("INVALID_IDEMPOTENCY_KEY", "مفتاح منع التكرار طويل جدا");
        }

        // لو نفس الطلب اتبعت قبل كده، نرجّع نفس النتيجة من غير دفع جديد
        if (idempotencyKey != null)
        {
            var existing = await FindByKeyAsync(idempotencyKey, ct);
            if (existing != null)
            {
                return existing;
            }
        }

        if (decimal.Round(input.Amount, 2) != input.Amount)
        {
            throw new BusinessRuleException("INVALID_AMOUNT", "المبلغ يجب ألا يزيد عن منزلتين عشريتين");
        }

        if (input.Amount > 0 && input.Method is null)
        {
            throw new BusinessRuleException("PAYMENT_METHOD_REQUIRED", "طريقة الدفع مطلوبة عندما يكون المبلغ أكبر من صفر");
        }

        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == input.MemberId, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        if (!member.IsActive)
        {
            throw new BusinessRuleException("MEMBER_INACTIVE", "العضو غير نشط");
        }

        var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == input.PlanId, ct)
            ?? throw new NotFoundException("الباقة غير موجودة");

        if (!plan.IsActive)
        {
            throw new BusinessRuleException("PLAN_INACTIVE", "الباقة غير فعالة");
        }

        var today = _clock.Today;

        // آخر نهاية لاشتراك فعّال (ساري أو قادم): التجديد يبدأ تاني يوم
        var lastEnd = await _db.Subscriptions
            .Where(s => s.MemberId == member.Id
                        && s.Status == SubscriptionStatus.Active
                        && s.EndDate >= today)
            .MaxAsync(s => (DateOnly?)s.EndDate, ct);

        var start = lastEnd.HasValue ? lastEnd.Value.AddDays(1) : today;
        var end = start.AddDays(plan.DurationDays - 1);

        var subscription = new MemberSubscription
        {
            Id = Guid.NewGuid(),
            MemberId = member.Id,
            PlanId = plan.Id,
            StartDate = start,
            EndDate = end,
            PriceAtPurchase = input.Amount,
            Status = SubscriptionStatus.Active,
            Notes = input.Notes.NullIfBlank()
        };

        _db.Subscriptions.Add(subscription);

        if (input.Amount > 0)
        {
            _db.Payments.Add(new Payment
            {
                Id = Guid.NewGuid(),
                MemberId = member.Id,
                SubscriptionId = subscription.Id,
                Amount = input.Amount,
                PaymentDate = _clock.UtcNow,
                Method = input.Method!.Value,
                PaymentType = "Membership",
                ReferenceNo = input.ReferenceNo.NullIfBlank(),
                Notes = input.PaymentNotes.NullIfBlank(),
                IdempotencyKey = idempotencyKey
            });
        }

        try
        {
            // SaveChanges واحدة = معاملة واحدة: الاشتراك والدفع معا أو لا شيء
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException) when (idempotencyKey != null)
        {
            // ممكن يكون طلب مكرر اتنفذ في نفس اللحظة
            _db.ChangeTracker.Clear();

            var existing = await FindByKeyAsync(idempotencyKey, ct);
            if (existing != null)
            {
                return existing;
            }

            throw;
        }

        return await GetAsync(subscription.Id, ct);
    }

    public async Task<SubscriptionDto> CancelAsync(Guid id, CancellationToken ct)
    {
        var subscription = await _db.Subscriptions.FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new NotFoundException("الاشتراك غير موجود");

        if (subscription.Status == SubscriptionStatus.Cancelled)
        {
            throw new BusinessRuleException("ALREADY_CANCELLED", "الاشتراك ملغي بالفعل");
        }

        if (subscription.EndDate < _clock.Today)
        {
            throw new BusinessRuleException("SUBSCRIPTION_EXPIRED", "لا يمكن إلغاء اشتراك منتهي");
        }

        subscription.Status = SubscriptionStatus.Cancelled;
        await _db.SaveChangesAsync(ct);

        return await GetAsync(id, ct);
    }

    public async Task<ReceiptDto> GetReceiptAsync(Guid subscriptionId, CancellationToken ct)
    {
        var s = await LoadAsync(subscriptionId, ct);
        var payment = s.Payments.OrderBy(p => p.PaymentDate).FirstOrDefault();

        return new ReceiptDto
        {
            SubscriptionId = s.Id,
            MemberName = s.Member.FullName,
            MemberCode = s.Member.MemberCode,
            PlanName = s.Plan.Name,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            Amount = s.PriceAtPurchase,
            Method = payment?.Method,
            PaymentDate = payment?.PaymentDate,
            ReferenceNo = payment?.ReferenceNo
        };
    }

    private async Task<MemberSubscription> LoadAsync(Guid id, CancellationToken ct)
    {
        return await _db.Subscriptions
                   .AsNoTracking()
                   .Include(s => s.Member)
                   .Include(s => s.Plan)
                   .Include(s => s.Payments)
                   .FirstOrDefaultAsync(s => s.Id == id, ct)
               ?? throw new NotFoundException("الاشتراك غير موجود");
    }

    private async Task<SubscriptionDto?> FindByKeyAsync(string key, CancellationToken ct)
    {
        var subscriptionId = await _db.Payments
            .AsNoTracking()
            .Where(p => p.IdempotencyKey == key)
            .Select(p => p.SubscriptionId)
            .FirstOrDefaultAsync(ct);

        return subscriptionId.HasValue ? await GetAsync(subscriptionId.Value, ct) : null;
    }

    private static SubscriptionDisplayStatus GetDisplayStatus(MemberSubscription s, DateOnly today)
    {
        if (s.Status == SubscriptionStatus.Cancelled) return SubscriptionDisplayStatus.Cancelled;
        if (s.StartDate > today) return SubscriptionDisplayStatus.Upcoming;
        if (s.EndDate < today) return SubscriptionDisplayStatus.Expired;
        return SubscriptionDisplayStatus.Active;
    }

    private static SubscriptionDto ToDto(MemberSubscription s, DateOnly today) => new()
    {
        Id = s.Id,
        MemberId = s.MemberId,
        MemberName = s.Member.FullName,
        MemberCode = s.Member.MemberCode,
        PlanId = s.PlanId,
        PlanName = s.Plan.Name,
        StartDate = s.StartDate,
        EndDate = s.EndDate,
        PriceAtPurchase = s.PriceAtPurchase,
        Status = GetDisplayStatus(s, today),
        Notes = s.Notes,
        PaymentId = s.Payments.Select(p => (Guid?)p.Id).FirstOrDefault()
    };
}