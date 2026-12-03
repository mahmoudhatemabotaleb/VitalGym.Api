using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Classes;
using VitalGym.Application.Common;
using VitalGym.Domain.Entities;
using VitalGym.Domain.Enums;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class GymClassService : IGymClassService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public GymClassService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<List<GymClassDto>> GetListAsync(DateOnly? date, CancellationToken ct)
    {
        var day = date ?? _clock.Today;
        var fromUtc = _clock.LocalDateToUtcStart(day);
        var toUtc = _clock.LocalDateToUtcStart(day.AddDays(1));

        var rows = await _db.GymClasses
            .AsNoTracking()
            .Where(c => c.StartsAt >= fromUtc && c.StartsAt < toUtc)
            .OrderBy(c => c.StartsAt)
            .Select(c => new ClassRow
            {
                Class = c,
                TrainerName = c.Trainer != null ? c.Trainer.FullName : null,
                BookedCount = c.Bookings.Count(b => b.Status != BookingStatus.Cancelled)
            })
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<GymClassDto> GetAsync(Guid id, CancellationToken ct)
    {
        var row = await _db.GymClasses
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ClassRow
            {
                Class = c,
                TrainerName = c.Trainer != null ? c.Trainer.FullName : null,
                BookedCount = c.Bookings.Count(b => b.Status != BookingStatus.Cancelled)
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("الحصة غير موجودة");

        return ToDto(row);
    }

    public async Task<GymClassDto> CreateAsync(GymClassInputDto input, CancellationToken ct)
    {
        var startUtc = _clock.LocalToUtc(input.StartsAt);
        var endUtc = _clock.LocalToUtc(input.EndsAt);
        ValidateTimes(startUtc, endUtc);

        await EnsureTrainerAllowedAsync(input.TrainerId, null, ct);

        var gymClass = new GymClass
        {
            Id = Guid.NewGuid(),
            Name = input.Name.Trim(),
            TrainerId = input.TrainerId,
            StartsAt = startUtc,
            EndsAt = endUtc,
            Capacity = input.Capacity,
            Room = input.Room.NullIfBlank(),
            IsCancelled = false
        };

        _db.GymClasses.Add(gymClass);
        await _db.SaveChangesAsync(ct);

        return await GetAsync(gymClass.Id, ct);
    }

    public async Task<GymClassDto> UpdateAsync(Guid id, GymClassInputDto input, CancellationToken ct)
    {
        var gymClass = await _db.GymClasses.FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException("الحصة غير موجودة");

        if (gymClass.IsCancelled)
        {
            throw new BusinessRuleException("CLASS_CANCELLED", "لا يمكن تعديل حصة ملغاة");
        }

        var startUtc = _clock.LocalToUtc(input.StartsAt);
        var endUtc = _clock.LocalToUtc(input.EndsAt);
        ValidateTimes(startUtc, endUtc);

        await EnsureTrainerAllowedAsync(input.TrainerId, gymClass.TrainerId, ct);

        var bookedCount = await _db.ClassBookings
            .CountAsync(b => b.ClassId == id && b.Status != BookingStatus.Cancelled, ct);

        if (input.Capacity < bookedCount)
        {
            throw new BusinessRuleException("CAPACITY_TOO_LOW",
                $"السعة لا يمكن أن تقل عن عدد الحجوزات الحالية ({bookedCount})");
        }

        gymClass.Name = input.Name.Trim();
        gymClass.TrainerId = input.TrainerId;
        gymClass.StartsAt = startUtc;
        gymClass.EndsAt = endUtc;
        gymClass.Capacity = input.Capacity;
        gymClass.Room = input.Room.NullIfBlank();

        await _db.SaveChangesAsync(ct);

        return await GetAsync(id, ct);
    }

    public async Task<GymClassDto> CancelAsync(Guid id, CancellationToken ct)
    {
        var gymClass = await _db.GymClasses.FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException("الحصة غير موجودة");

        if (gymClass.IsCancelled)
        {
            throw new BusinessRuleException("ALREADY_CANCELLED", "الحصة ملغاة بالفعل");
        }

        // الإلغاء علامة بس: الحصة والحجوزات التاريخية فاضلة زي ما هي
        gymClass.IsCancelled = true;
        await _db.SaveChangesAsync(ct);

        return await GetAsync(id, ct);
    }

    private static void ValidateTimes(DateTime startUtc, DateTime endUtc)
    {
        if (endUtc <= startUtc)
        {
            throw new BusinessRuleException("INVALID_DATE", "وقت نهاية الحصة يجب أن يكون بعد وقت البداية");
        }
    }

    // المدرب لازم يكون موجود ونشط، إلا لو هو نفس المدرب الحالي للحصة (في التعديل)
    private async Task EnsureTrainerAllowedAsync(Guid? trainerId, Guid? currentTrainerId, CancellationToken ct)
    {
        if (!trainerId.HasValue)
        {
            return;
        }

        var trainer = await _db.Trainers.AsNoTracking().FirstOrDefaultAsync(t => t.Id == trainerId.Value, ct)
            ?? throw new NotFoundException("المدرب غير موجود");

        if (!trainer.IsActive && trainerId != currentTrainerId)
        {
            throw new BusinessRuleException("TRAINER_INACTIVE", "المدرب غير نشط ولا يمكن تعيينه لحصة جديدة");
        }
    }

    private GymClassDto ToDto(ClassRow row) => new()
    {
        Id = row.Class.Id,
        Name = row.Class.Name,
        TrainerId = row.Class.TrainerId,
        TrainerName = row.TrainerName ?? "بدون مدرب",
        StartsAt = _clock.UtcToLocal(row.Class.StartsAt),
        EndsAt = _clock.UtcToLocal(row.Class.EndsAt),
        Capacity = row.Class.Capacity,
        BookedCount = row.BookedCount,
        AvailableSeats = Math.Max(row.Class.Capacity - row.BookedCount, 0),
        Room = row.Class.Room,
        IsCancelled = row.Class.IsCancelled
    };

    private sealed class ClassRow
    {
        public GymClass Class { get; set; } = null!;
        public string? TrainerName { get; set; }
        public int BookedCount { get; set; }
    }
}