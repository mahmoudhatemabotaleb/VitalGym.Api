using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Dashboard;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(bool includeFinancials, CancellationToken ct);
}
