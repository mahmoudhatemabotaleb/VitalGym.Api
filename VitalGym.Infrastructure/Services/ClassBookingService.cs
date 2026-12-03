using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Bookings;
using VitalGym.Application.Common;
using VitalGym.Domain.Entities;
using VitalGym.Domain.Enums;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class ClassBookingService : IClassBookingService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public ClassBookingService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<List<BookingDto>> GetByClassAsync(Guid classId, bool includeCancelled, CancellationToken ct)
    {
        var exists = await _db.GymClasses.AnyAsync(c => c.Id == classId, ct);
        if (!exists)
        {
            throw new NotFoundException("الحصة غير موجودة");
        }

        var query = _db.ClassBookings
            .AsNoTracking()
            .Include(b => b.Class)
            .Include(b => b.Member)
            .Where(b => b.ClassId == classId);

        if (!includeCancelled)
        {
            query = query.Where(b => b.Status != BookingStatus.Cancelled);
        }

        var bookings = await query.OrderBy(b => b.BookedAt).ToListAsync(ct);
        return bookings.Select(ToDto).ToList();
    }

    public async Task<BookingDto> BookAsync(Guid classId, Guid memberId, CancellationToken ct)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == memberId, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        if (!member.IsActive)
        {
            throw new BusinessRuleException("MEMBER_INACTIVE", "العضو غير نشط");
        }

        var today = _clock.Today;

        var hasSubscription = await _db.Subscriptions.AnyAsync(s =>
            s.MemberId == memberId
            && s.Status == SubscriptionStatus.Active
            && s.StartDate <= today
            && s.EndDate >= today, ct);

        if (!hasSubscription)
        {
            throw new BusinessRuleException("NO_ACTIVE_SUBSCRIPTION", "لا يوجد اشتراك ساري لهذا العضو");
        }

        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        // قفل صف الحصة لحد ما الحجز يخلص، عشان طلبين في نفس اللحظة ميعدوش السعة
        await _db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT 1 FROM GymClasses WITH (UPDLOCK, ROWLOCK) WHERE Id = {classId}", ct);

        var gymClass = await _db.GymClasses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == classId, ct)
            ?? throw new NotFoundException("الحصة غير موجودة");

        if (gymClass.IsCancelled)
        {
            throw new BusinessRuleException("CLASS_CANCELLED", "الحصة ملغاة ولا يمكن الحجز فيها");
        }

        var existing = await _db.ClassBookings
            .FirstOrDefaultAsync(b => b.ClassId == classId && b.MemberId == memberId, ct);

        if (existing != null && existing.Status != BookingStatus.Cancelled)
        {
            throw new BusinessRuleException("DUPLICATE_BOOKING", "العضو محجوز في هذه الحصة بالفعل");
        }

        var taken = await _db.ClassBookings
            .CountAsync(b => b.ClassId == classId && b.Status != BookingStatus.Cancelled, ct);

        if (taken >= gymClass.Capacity)
        {
            throw new BusinessRuleException("CLASS_FULL", "الحصة ممتلئة، لا توجد مقاعد متاحة");
        }

        ClassBooking booking;

        if (existing != null)
        {
            // حجز ملغي قبل كده: نعيد تفعيل نفس السجل
            existing.Status = BookingStatus.Booked;
            existing.BookedAt = _clock.UtcNow;
            booking = existing;
        }
        else
        {
            booking = new ClassBooking
            {
                Id = Guid.NewGuid(),
                ClassId = classId,
                MemberId = memberId,
                BookedAt = _clock.UtcNow,
                Status = BookingStatus.Booked
            };
            _db.ClassBookings.Add(booking);
        }

        try
        {
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException)
        {
            throw new BusinessRuleException("DUPLICATE_BOOKING", "العضو محجوز في هذه الحصة بالفعل");
        }

        return await LoadDtoAsync(booking.Id, ct);
    }

    public async Task<BookingDto> CancelAsync(Guid bookingId, CancellationToken ct)
    {
        var booking = await _db.ClassBookings.FirstOrDefaultAsync(b => b.Id == bookingId, ct)
            ?? throw new NotFoundException("الحجز غير موجود");

        if (booking.Status == BookingStatus.Cancelled)
        {
            throw new BusinessRuleException("ALREADY_CANCELLED", "الحجز ملغي بالفعل");
        }

        if (booking.Status == BookingStatus.Attended)
        {
            throw new BusinessRuleException("ALREADY_ATTENDED", "لا يمكن إلغاء حجز تم تأكيد حضوره");
        }

        // الإلغاء بيحرر المقعد وبيحتفظ بالسجل
        booking.Status = BookingStatus.Cancelled;
        await _db.SaveChangesAsync(ct);

        return await LoadDtoAsync(bookingId, ct);
    }

    public async Task<BookingDto> ConfirmAttendanceAsync(Guid bookingId, CancellationToken ct)
    {
        var booking = await _db.ClassBookings
            .Include(b => b.Class)
            .FirstOrDefaultAsync(b => b.Id == bookingId, ct)
            ?? throw new NotFoundException("الحجز غير موجود");

        if (booking.Class.IsCancelled)
        {
            throw new BusinessRuleException("CLASS_CANCELLED", "الحصة ملغاة ولا يمكن تأكيد الحضور");
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            throw new BusinessRuleException("BOOKING_CANCELLED", "لا يمكن تأكيد حضور حجز ملغي");
        }

        if (booking.Status == BookingStatus.Attended)
        {
            throw new BusinessRuleException("ALREADY_ATTENDED", "تم تأكيد حضور هذا الحجز بالفعل");
        }

        booking.Status = BookingStatus.Attended;
        await _db.SaveChangesAsync(ct);

        return await LoadDtoAsync(bookingId, ct);
    }

    private async Task<BookingDto> LoadDtoAsync(Guid bookingId, CancellationToken ct)
    {
        var booking = await _db.ClassBookings
            .AsNoTracking()
            .Include(b => b.Class)
            .Include(b => b.Member)
            .FirstOrDefaultAsync(b => b.Id == bookingId, ct)
            ?? throw new NotFoundException("الحجز غير موجود");

        return ToDto(booking);
    }

    private static BookingDto ToDto(ClassBooking b) => new()
    {
        Id = b.Id,
        ClassId = b.ClassId,
        ClassName = b.Class.Name,
        MemberId = b.MemberId,
        MemberName = b.Member.FullName,
        MemberCode = b.Member.MemberCode,
        BookedAtUtc = b.BookedAt,
        Status = b.Status
    };
}