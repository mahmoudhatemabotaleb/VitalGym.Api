using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Trainers;

public interface ITrainerService
{
    Task<List<TrainerDto>> GetListAsync(bool includeInactive, CancellationToken ct);
    Task<TrainerDto> GetAsync(Guid id, CancellationToken ct);
    Task<TrainerDto> CreateAsync(TrainerInputDto input, CancellationToken ct);
    Task<TrainerDto> UpdateAsync(Guid id, TrainerInputDto input, CancellationToken ct);
    Task<TrainerDto> SetActiveAsync(Guid id, bool isActive, CancellationToken ct);
}
