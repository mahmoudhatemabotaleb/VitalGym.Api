using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.DTOs;
using VitalGym.Application.Members;
using VitalGym.Domain.Entities;
using VitalGym.Infrastructure.Data;
using System.Globalization;
using VitalGym.Domain.Enums;

namespace VitalGym.Infrastructure.Services;

public class MemberService : IMemberService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public MemberService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<PagedResult<MemberDto>> GetListAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = pageSize <= 0 ? 20 : Math.Min(pageSize, 200);

        var query = _db.Members.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(m =>
                m.FullName.Contains(term) ||
                m.Phone.Contains(term) ||
                m.MemberCode.Contains(term));
        }

        var total = await query.CountAsync(ct);

        var members = await query
            .OrderBy(m => m.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<MemberDto>
        {
            TotalCount = total,
            Items = members.Select(m => ToDto(m, false)).ToList()
        };
    }

    public async Task<MemberDto> GetAsync(Guid id, CancellationToken ct)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        return ToDto(member, false);
    }

    public async Task<MemberDto> CreateAsync(MemberInputDto input, CancellationToken ct)
    {
        ValidateBirthDate(input.DateOfBirth);

        var phone = input.Phone.Trim();
        var duplicatePhone = await _db.Members.AnyAsync(m => m.Phone == phone, ct);

        var member = new Member
        {
            Id = Guid.NewGuid(),
            MemberCode = await GenerateCodeAsync(ct),
            FullName = input.FullName.Trim(),
            Phone = phone,
            Email = input.Email.NullIfBlank(),
            Gender = input.Gender.NullIfBlank(),
            DateOfBirth = input.DateOfBirth,
            JoinDate = _clock.Today,
            EmergencyPhone = input.EmergencyPhone.NullIfBlank(),
            Notes = input.Notes.NullIfBlank(),
            IsActive = true
        };

        _db.Members.Add(member);
        await _db.SaveChangesAsync(ct);

        return ToDto(member, duplicatePhone);
    }

    public async Task<MemberDto> UpdateAsync(Guid id, MemberInputDto input, CancellationToken ct)
    {
        ValidateBirthDate(input.DateOfBirth);

        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        // كود العضو وتاريخ الانضمام لا يتغيران أبدا
        member.FullName = input.FullName.Trim();
        member.Phone = input.Phone.Trim();
        member.Email = input.Email.NullIfBlank();
        member.Gender = input.Gender.NullIfBlank();
        member.DateOfBirth = input.DateOfBirth;
        member.EmergencyPhone = input.EmergencyPhone.NullIfBlank();
        member.Notes = input.Notes.NullIfBlank();

        await _db.SaveChangesAsync(ct);

        return ToDto(member, false);
    }

    public async Task<MemberDto> SetActiveAsync(Guid id, bool isActive, CancellationToken ct)
    {
        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        if (!isActive)
        {
            var hasOpenAttendance = await _db.AttendanceRecords
                .AnyAsync(a => a.MemberId == id && a.CheckOutAt == null, ct);

            if (hasOpenAttendance)
            {
                throw new BusinessRuleException("OPEN_ATTENDANCE",
                    "لا يمكن إيقاف العضو وهو مسجل دخول، سجّل انصرافه أولا");
            }
        }

        member.IsActive = isActive;
        await _db.SaveChangesAsync(ct);

        return ToDto(member, false);
    }
    public async Task<MemberActivityDto> GetActivityAsync(Guid id, CancellationToken ct)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        var today = _clock.Today;
        var inv = CultureInfo.InvariantCulture;

        var visitCount = await _db.AttendanceRecords.CountAsync(a => a.MemberId == id, ct);

        var totalPaid = await _db.Payments
            .Where(p => p.MemberId == id)
            .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m;

        var activeSubscriptions = await _db.Subscriptions.CountAsync(s =>
            s.MemberId == id
            && s.Status == SubscriptionStatus.Active
            && s.StartDate <= today
            && s.EndDate >= today, ct);

        var subscriptions = await _db.Subscriptions
            .AsNoTracking()
            .Include(s => s.Plan)
            .Where(s => s.MemberId == id)
            .OrderByDescending(s => s.StartDate)
            .Take(100)
            .ToListAsync(ct);

        var payments = await _db.Payments
            .AsNoTracking()
            .Where(p => p.MemberId == id)
            .OrderByDescending(p => p.PaymentDate)
            .Take(100)
            .ToListAsync(ct);

        var visits = await _db.AttendanceRecords
            .AsNoTracking()
            .Where(a => a.MemberId == id)
            .OrderByDescending(a => a.CheckInAt)
            .Take(100)
            .ToListAsync(ct);
         var classVisits = await _db.ClassBookings
            .AsNoTracking()
            .Include(b => b.Class)
            .Where(b => b.MemberId == id && b.Status == BookingStatus.Attended)
            .OrderByDescending(b => b.Class.StartsAt)
            .Take(100)
            .ToListAsync(ct);

        var events = new List<ActivityEventDto>();

        events.AddRange(subscriptions.Select(s => new ActivityEventDto
        {
            Type = ActivityEventType.Subscription,
            OccurredAtUtc = _clock.LocalDateToUtcStart(s.StartDate),
            Title = "اشتراك " + s.Plan.Name + (s.Status == SubscriptionStatus.Cancelled ? " (ملغي)" : string.Empty),
            Details = $"{s.StartDate:yyyy-MM-dd} إلى {s.EndDate:yyyy-MM-dd} | السعر {s.PriceAtPurchase.ToString("0.00", inv)}"
        }));

        events.AddRange(payments.Select(p => new ActivityEventDto
        {
            Type = ActivityEventType.Payment,
            OccurredAtUtc = p.PaymentDate,
            Title = "دفعة " + p.Amount.ToString("0.00", inv),
            Details = p.Method + (string.IsNullOrWhiteSpace(p.ReferenceNo) ? string.Empty : " | مرجع " + p.ReferenceNo)
        }));

        events.AddRange(visits.Select(a => new ActivityEventDto
        {
            Type = ActivityEventType.Attendance,
            OccurredAtUtc = a.CheckInAt,
            Title = a.CheckOutAt == null ? "دخول (لم يسجل انصراف)" : "زيارة",
            Details = a.CheckOutAt == null
                ? null
                : "الانصراف: " + a.CheckOutAt.Value.ToString("yyyy-MM-dd HH:mm", inv) + " UTC"
        }));
        events.AddRange(classVisits.Select(b => new ActivityEventDto
        {
            Type = ActivityEventType.ClassAttendance,
            OccurredAtUtc = b.Class.StartsAt,
            Title = "حصة " + b.Class.Name,
            Details = null
        }));

        return new MemberActivityDto
        {
            MemberId = member.Id,
            MemberName = member.FullName,
            MemberCode = member.MemberCode,
            VisitCount = visitCount,
            TotalPaid = totalPaid,
            ActiveSubscriptions = activeSubscriptions,
            Timeline = events
                .OrderByDescending(e => e.OccurredAtUtc)
                .Take(100)
                .ToList()
        };
    }

    private void ValidateBirthDate(DateOnly? dateOfBirth)
    {
        if (dateOfBirth.HasValue && dateOfBirth.Value > _clock.Today)
        {
            throw new BusinessRuleException("INVALID_DATE", "تاريخ الميلاد لا يمكن أن يكون في المستقبل");
        }
    }

    private async Task<string> GenerateCodeAsync(CancellationToken ct)
    {
        var datePart = _clock.Today.ToString("yyMMdd");

        for (var i = 0; i < 10; i++)
        {
            var randomPart = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
            var code = "VG" + datePart + randomPart;

            if (!await _db.Members.AnyAsync(m => m.MemberCode == code, ct))
            {
                return code;
            }
        }

        throw new BusinessRuleException("CODE_GENERATION_FAILED", "تعذر توليد كود عضو فريد، حاول مرة أخرى");
    }

    private static MemberDto ToDto(Member m, bool duplicatePhone) => new()
    {
        Id = m.Id,
        MemberCode = m.MemberCode,
        FullName = m.FullName,
        Phone = m.Phone,
        Email = m.Email,
        Gender = m.Gender,
        DateOfBirth = m.DateOfBirth,
        JoinDate = m.JoinDate,
        EmergencyPhone = m.EmergencyPhone,
        Notes = m.Notes,
        IsActive = m.IsActive,
        PhoneDuplicateWarning = duplicatePhone
    };
}