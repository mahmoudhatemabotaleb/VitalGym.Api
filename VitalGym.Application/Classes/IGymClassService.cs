using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Classes;

public interface IGymClassService
{
    Task<List<GymClassDto>> GetListAsync(DateOnly? date, CancellationToken ct);
    Task<GymClassDto> GetAsync(Guid id, CancellationToken ct);
    Task<GymClassDto> CreateAsync(GymClassInputDto input, CancellationToken ct);
    Task<GymClassDto> UpdateAsync(Guid id, GymClassInputDto input, CancellationToken ct);
    Task<GymClassDto> CancelAsync(Guid id, CancellationToken ct);
}
