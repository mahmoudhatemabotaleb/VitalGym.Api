using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.Trainers;
using VitalGym.Domain.Entities;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class TrainerService : ITrainerService
{
    private readonly AppDbContext _db;

    public TrainerService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TrainerDto>> GetListAsync(bool includeInactive, CancellationToken ct)
    {
        var query = _db.Trainers.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(t => t.IsActive);
        }

        var trainers = await query.OrderBy(t => t.FullName).ToListAsync(ct);
        return trainers.Select(ToDto).ToList();
    }

    public async Task<TrainerDto> GetAsync(Guid id, CancellationToken ct)
    {
        var trainer = await _db.Trainers.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("المدرب غير موجود");

        return ToDto(trainer);
    }

    public async Task<TrainerDto> CreateAsync(TrainerInputDto input, CancellationToken ct)
    {
        var trainer = new Trainer
        {
            Id = Guid.NewGuid(),
            FullName = input.FullName.Trim(),
            Phone = input.Phone.Trim(),
            Email = input.Email.NullIfBlank(),
            Specialty = input.Specialty.NullIfBlank(),
            HireDate = input.HireDate,
            IsActive = true
        };

        _db.Trainers.Add(trainer);
        await _db.SaveChangesAsync(ct);

        return ToDto(trainer);
    }

    public async Task<TrainerDto> UpdateAsync(Guid id, TrainerInputDto input, CancellationToken ct)
    {
        var trainer = await _db.Trainers.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("المدرب غير موجود");

        trainer.FullName = input.FullName.Trim();
        trainer.Phone = input.Phone.Trim();
        trainer.Email = input.Email.NullIfBlank();
        trainer.Specialty = input.Specialty.NullIfBlank();
        trainer.HireDate = input.HireDate;

        await _db.SaveChangesAsync(ct);

        return ToDto(trainer);
    }

    public async Task<TrainerDto> SetActiveAsync(Guid id, bool isActive, CancellationToken ct)
    {
        var trainer = await _db.Trainers.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("المدرب غير موجود");

        // الإيقاف مش بيأثر على الحصص التاريخية، بس المدرب مبيظهرش لحصة جديدة
        trainer.IsActive = isActive;
        await _db.SaveChangesAsync(ct);

        return ToDto(trainer);
    }

    private static TrainerDto ToDto(Trainer t) => new()
    {
        Id = t.Id,
        FullName = t.FullName,
        Phone = t.Phone,
        Email = t.Email,
        Specialty = t.Specialty,
        HireDate = t.HireDate,
        IsActive = t.IsActive
    };
}