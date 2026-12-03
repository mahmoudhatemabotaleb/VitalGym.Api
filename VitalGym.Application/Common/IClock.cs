using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Common;

public interface IClock
{
    DateTime UtcNow { get; }
    DateOnly Today { get; }
    DateTime LocalDateToUtcStart(DateOnly date);
    DateTime LocalToUtc(DateTime local);
    DateTime UtcToLocal(DateTime utc);
}