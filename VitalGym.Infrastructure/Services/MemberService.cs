using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.DTOs;
using VitalGym.Application.Members;
using VitalGym.Domain.Entities;
using VitalGym.Infrastructure.Data;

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

        // لاحقا (مرحلة الحضور): منع الإيقاف لو للعضو حضور مفتوح
        member.IsActive = isActive;
        await _db.SaveChangesAsync(ct);

        return ToDto(member, false);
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