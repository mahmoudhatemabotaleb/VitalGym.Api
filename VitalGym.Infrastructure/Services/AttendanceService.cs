using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Attendance;
using VitalGym.Application.Common;
using VitalGym.Domain.Entities;
using VitalGym.Domain.Enums;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class AttendanceService : IAttendanceService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public AttendanceService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<AttendanceDto> CheckInAsync(CheckInDto input, string? recordedBy, CancellationToken ct)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == input.MemberId, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        // لو جاي من QR، الكود لازم يطابق كود العضو
        var code = input.MemberCode.NullIfBlank();
        if (code != null && !string.Equals(code, member.MemberCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException("INVALID_QR", "كود العضو غير مطابق، الـ QR غير صالح");
        }

        if (!member.IsActive)
        {
            throw new BusinessRuleException("MEMBER_INACTIVE", "العضو غير نشط");
        }

        var today = _clock.Today;

        var subscription = await _db.Subscriptions
            .AsNoTracking()
            .Include(s => s.Plan)
            .Where(s => s.MemberId == member.Id
                        && s.Status == SubscriptionStatus.Active
                        && s.StartDate <= today
                        && s.EndDate >= today)
            .OrderByDescending(s => s.EndDate)
            .FirstOrDefaultAsync(ct);

        if (subscription == null)
        {
            throw new BusinessRuleException("NO_ACTIVE_SUBSCRIPTION", "لا يوجد اشتراك ساري لهذا العضو");
        }

        var hasOpen = await _db.AttendanceRecords
            .AnyAsync(a => a.MemberId == member.Id && a.CheckOutAt == null, ct);

        if (hasOpen)
        {
            throw new BusinessRuleException("ALREADY_CHECKED_IN", "العضو مسجل دخول بالفعل ولم يسجل انصراف");
        }

        var record = new AttendanceRecord
        {
            Id = Guid.NewGuid(),
            MemberId = member.Id,
            CheckInAt = _clock.UtcNow,
            RecordedBy = recordedBy.NullIfBlank()
        };

        _db.AttendanceRecords.Add(record);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // طلبين اتبعتوا في نفس اللحظة: الـ Index الفريد منع التاني
            throw new BusinessRuleException("ALREADY_CHECKED_IN", "العضو مسجل دخول بالفعل ولم يسجل انصراف");
        }

        return new AttendanceDto
        {
            Id = record.Id,
            MemberId = member.Id,
            MemberName = member.FullName,
            MemberCode = member.MemberCode,
            CheckInAt = record.CheckInAt,
            CheckOutAt = null,
            RecordedBy = record.RecordedBy,
            PlanName = subscription.Plan.Name,
            SubscriptionEndDate = subscription.EndDate
        };
    }

    public async Task<AttendanceDto> CheckOutAsync(CheckInDto input, CancellationToken ct)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == input.MemberId, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        var code = input.MemberCode.NullIfBlank();
        if (code != null && !string.Equals(code, member.MemberCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException("INVALID_QR", "كود العضو غير مطابق، الـ QR غير صالح");
        }

        var record = await _db.AttendanceRecords
            .FirstOrDefaultAsync(a => a.MemberId == member.Id && a.CheckOutAt == null, ct)
            ?? throw new BusinessRuleException("NO_OPEN_ATTENDANCE", "لا يوجد تسجيل دخول مفتوح لهذا العضو");

        record.CheckOutAt = _clock.UtcNow;
        await _db.SaveChangesAsync(ct);

        return new AttendanceDto
        {
            Id = record.Id,
            MemberId = member.Id,
            MemberName = member.FullName,
            MemberCode = member.MemberCode,
            CheckInAt = record.CheckInAt,
            CheckOutAt = record.CheckOutAt,
            RecordedBy = record.RecordedBy
        };
    }

    public async Task<PagedResult<AttendanceDto>> GetListAsync(
        DateOnly? from, DateOnly? to, Guid? memberId, bool openOnly, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = pageSize <= 0 ? 20 : Math.Min(pageSize, 500);

        // لو مفيش فلتر تاريخ خالص، بنعرض سجل النهارده
        if (!from.HasValue && !to.HasValue)
        {
            from = _clock.Today;
            to = _clock.Today;
        }

        if (from.HasValue && to.HasValue && to.Value < from.Value)
        {
            throw new BusinessRuleException("INVALID_DATE_RANGE", "تاريخ النهاية لا يمكن أن يسبق تاريخ البداية");
        }

        var query = _db.AttendanceRecords.AsNoTracking().Include(a => a.Member).AsQueryable();

        if (memberId.HasValue)
        {
            query = query.Where(a => a.MemberId == memberId.Value);
        }

        if (openOnly)
        {
            query = query.Where(a => a.CheckOutAt == null);
        }

        if (from.HasValue)
        {
            var fromUtc = _clock.LocalDateToUtcStart(from.Value);
            query = query.Where(a => a.CheckInAt >= fromUtc);
        }

        if (to.HasValue)
        {
            var toUtc = _clock.LocalDateToUtcStart(to.Value.AddDays(1));
            query = query.Where(a => a.CheckInAt < toUtc);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(a => a.CheckInAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<AttendanceDto>
        {
            TotalCount = total,
            Items = items.Select(a => new AttendanceDto
            {
                Id = a.Id,
                MemberId = a.MemberId,
                MemberName = a.Member.FullName,
                MemberCode = a.Member.MemberCode,
                CheckInAt = a.CheckInAt,
                CheckOutAt = a.CheckOutAt,
                RecordedBy = a.RecordedBy
            }).ToList()
        };
    }
}