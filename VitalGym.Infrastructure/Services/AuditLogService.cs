using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Audit;
using VitalGym.Application.Common;
using VitalGym.Domain.Entities;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class AuditLogService : IAuditLogService
{
    private static readonly string[] SensitiveKeys = { "password", "token", "secret", "key", "authorization" };

    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public AuditLogService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task WriteAsync(AuditEntry entry, CancellationToken ct)
    {
        var log = new AuditLog
        {
            OccurredAtUtc = entry.OccurredAtUtc,
            UserId = entry.UserId,
            UserName = Cut(entry.UserName, 150),
            Method = Cut(entry.Method, 10) ?? string.Empty,
            Path = Cut(entry.Path, 300) ?? string.Empty,
            QueryString = Cut(SanitizeQuery(entry.QueryString), 500),
            StatusCode = entry.StatusCode,
            DurationMs = entry.DurationMs,
            IpAddress = Cut(entry.IpAddress, 64),
            ErrorCode = Cut(entry.ErrorCode, 60)
        };

        _db.AuditLogs.Add(log);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<AuditLogDto>> GetListAsync(
        DateOnly? from, DateOnly? to, string? userName, string? method, int? statusCode,
        int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = pageSize <= 0 ? 50 : Math.Min(pageSize, 200);

        // لو مفيش فلتر تاريخ، بنعرض سجل النهارده
        if (!from.HasValue && !to.HasValue)
        {
            from = _clock.Today;
            to = _clock.Today;
        }

        if (from.HasValue && to.HasValue && to.Value < from.Value)
        {
            throw new BusinessRuleException("INVALID_DATE_RANGE", "تاريخ النهاية لا يمكن أن يسبق تاريخ البداية");
        }

        var query = _db.AuditLogs.AsNoTracking();

        if (from.HasValue)
        {
            var fromUtc = _clock.LocalDateToUtcStart(from.Value);
            query = query.Where(l => l.OccurredAtUtc >= fromUtc);
        }

        if (to.HasValue)
        {
            var toUtc = _clock.LocalDateToUtcStart(to.Value.AddDays(1));
            query = query.Where(l => l.OccurredAtUtc < toUtc);
        }

        if (!string.IsNullOrWhiteSpace(userName))
        {
            var term = userName.Trim();
            query = query.Where(l => l.UserName != null && l.UserName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(method))
        {
            var m = method.Trim().ToUpperInvariant();
            query = query.Where(l => l.Method == m);
        }

        if (statusCode.HasValue)
        {
            query = query.Where(l => l.StatusCode == statusCode.Value);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(l => l.OccurredAtUtc)
            .ThenByDescending(l => l.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<AuditLogDto>
        {
            TotalCount = total,
            Items = items.Select(l => new AuditLogDto
            {
                Id = l.Id,
                OccurredAt = _clock.UtcToLocal(l.OccurredAtUtc),
                UserId = l.UserId,
                UserName = l.UserName,
                Method = l.Method,
                Path = l.Path,
                QueryString = l.QueryString,
                StatusCode = l.StatusCode,
                DurationMs = l.DurationMs,
                IpAddress = l.IpAddress,
                ErrorCode = l.ErrorCode
            }).ToList()
        };
    }

    // أي مفتاح اسمه فيه password أو token أو secret أو key قيمته بتتبدل بـ ***
    private static string? SanitizeQuery(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return null;
        }

        var parts = query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);

        var cleaned = parts.Select(part =>
        {
            var index = part.IndexOf('=');
            var key = index >= 0 ? part.Substring(0, index) : part;

            var isSensitive = SensitiveKeys.Any(s => key.Contains(s, StringComparison.OrdinalIgnoreCase));

            return isSensitive ? key + "=***" : part;
        });

        return string.Join("&", cleaned);
    }

    private static string? Cut(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Length <= max ? value : value.Substring(0, max);
    }
}