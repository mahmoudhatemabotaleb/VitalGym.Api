using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.Plans;
using VitalGym.Domain.Entities;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class PlanService : IPlanService
{
    private readonly AppDbContext _db;

    public PlanService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<PlanDto>> GetListAsync(bool includeInactive, CancellationToken ct)
    {
        var query = _db.Plans.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(p => p.IsActive);
        }

        var plans = await query
            .OrderBy(p => p.DurationDays)
            .ThenBy(p => p.Name)
            .ToListAsync(ct);

        return plans.Select(ToDto).ToList();
    }

    public async Task<PlanDto> GetAsync(Guid id, CancellationToken ct)
    {
        var plan = await _db.Plans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException("الباقة غير موجودة");

        return ToDto(plan);
    }

    public async Task<PlanDto> CreateAsync(PlanInputDto input, CancellationToken ct)
    {
        var name = input.Name.Trim();
        await EnsureNameUniqueAsync(name, null, ct);

        var plan = new MembershipPlan
        {
            Id = Guid.NewGuid(),
            Name = name,
            DurationDays = input.DurationDays,
            Price = EnsureTwoDecimals(input.Price),
            Description = input.Description.NullIfBlank(),
            IsActive = true
        };

        _db.Plans.Add(plan);
        await _db.SaveChangesAsync(ct);

        return ToDto(plan);
    }

    public async Task<PlanDto> UpdateAsync(Guid id, PlanInputDto input, CancellationToken ct)
    {
        var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException("الباقة غير موجودة");

        var name = input.Name.Trim();
        await EnsureNameUniqueAsync(name, id, ct);

        // الاشتراكات القديمة محتفظة بسعرها (PriceAtPurchase) فالتعديل مش بيأثر عليها
        plan.Name = name;
        plan.DurationDays = input.DurationDays;
        plan.Price = EnsureTwoDecimals(input.Price);
        plan.Description = input.Description.NullIfBlank();

        await _db.SaveChangesAsync(ct);

        return ToDto(plan);
    }

    public async Task<PlanDto> SetActiveAsync(Guid id, bool isActive, CancellationToken ct)
    {
        var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException("الباقة غير موجودة");

        plan.IsActive = isActive;
        await _db.SaveChangesAsync(ct);

        return ToDto(plan);
    }

    private async Task EnsureNameUniqueAsync(string name, Guid? excludeId, CancellationToken ct)
    {
        var exists = await _db.Plans.AnyAsync(
            p => p.Name == name && (excludeId == null || p.Id != excludeId), ct);

        if (exists)
        {
            throw new BusinessRuleException("PLAN_NAME_EXISTS", "اسم الباقة مستخدم بالفعل");
        }
    }

    private static decimal EnsureTwoDecimals(decimal value)
    {
        if (decimal.Round(value, 2) != value)
        {
            throw new BusinessRuleException("INVALID_AMOUNT", "السعر يجب ألا يزيد عن منزلتين عشريتين");
        }

        return value;
    }

    private static PlanDto ToDto(MembershipPlan p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        DurationDays = p.DurationDays,
        Price = p.Price,
        Description = p.Description,
        IsActive = p.IsActive
    };
}