using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.CashClosing;

public interface ICashClosingService
{
    Task<CashClosingDto> GetSummaryAsync(DateOnly? date, CancellationToken ct);
    Task<CashClosingDto> CloseAsync(CloseCashDto input, string? closedBy, CancellationToken ct);
    Task<List<CashClosingDto>> GetRecentAsync(int take, CancellationToken ct);
}