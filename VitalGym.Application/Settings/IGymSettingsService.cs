using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Settings;

public interface IGymSettingsService
{
    Task<GymSettingsDto> GetAsync(CancellationToken ct);
    Task<GymSettingsDto> UpdateAsync(GymSettingsInputDto input, CancellationToken ct);
    Task<RenewalMessageDto> BuildRenewalMessageAsync(Guid subscriptionId, CancellationToken ct);
}
