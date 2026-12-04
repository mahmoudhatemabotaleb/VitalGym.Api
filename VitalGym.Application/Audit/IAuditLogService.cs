using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using VitalGym.Application.Common;

namespace VitalGym.Application.Audit;

public interface IAuditLogService
{
    Task WriteAsync(AuditEntry entry, CancellationToken ct);

    Task<PagedResult<AuditLogDto>> GetListAsync(
        DateOnly? from, DateOnly? to, string? userName, string? method, int? statusCode,
        int page, int pageSize, CancellationToken ct);
}
