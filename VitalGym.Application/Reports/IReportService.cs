using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Reports;

public interface IReportService
{
    Task<FinancialReportDto> GetFinancialReportAsync(DateOnly? from, DateOnly? to, CancellationToken ct);
}
