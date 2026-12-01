using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Plans;

public interface IPlanService
{
    Task<List<PlanDto>> GetListAsync(bool includeInactive, CancellationToken ct);
    Task<PlanDto> GetAsync(Guid id, CancellationToken ct);
    Task<PlanDto> CreateAsync(PlanInputDto input, CancellationToken ct);
    Task<PlanDto> UpdateAsync(Guid id, PlanInputDto input, CancellationToken ct);
    Task<PlanDto> SetActiveAsync(Guid id, bool isActive, CancellationToken ct);
}
