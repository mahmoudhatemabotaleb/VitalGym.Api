using System.Diagnostics;
using System.Security.Claims;
using VitalGym.Application.Audit;

namespace VitalGym.Api.Middleware;

public class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AuditLoggingMiddleware> _logger;

    public AuditLoggingMiddleware(
        RequestDelegate next,
        IServiceScopeFactory scopeFactory,
        ILogger<AuditLoggingMiddleware> logger)
    {
        _next = next;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!ShouldAudit(context))
        {
            await _next(context);
            return;
        }

        var occurredAt = DateTime.UtcNow;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            await WriteAsync(context, occurredAt, stopwatch.ElapsedMilliseconds);
        }
    }

    private static bool ShouldAudit(HttpContext context)
    {
        return context.Request.Path.StartsWithSegments("/api")
               && !HttpMethods.IsOptions(context.Request.Method);
    }

    private async Task WriteAsync(HttpContext context, DateTime occurredAt, long durationMs)
    {
        try
        {
            // بعد ما الطلب يخلص، الـ Authentication Middleware بيكون ملّى context.User
            Guid? userId = null;
            string? userName = null;

            if (context.User.Identity?.IsAuthenticated == true)
            {
                var idValue = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (Guid.TryParse(idValue, out var parsed))
                {
                    userId = parsed;
                }

                userName = context.User.FindFirst(ClaimTypes.Name)?.Value
                           ?? context.User.FindFirst(ClaimTypes.Email)?.Value;
            }

            var entry = new AuditEntry
            {
                OccurredAtUtc = occurredAt,
                UserId = userId,
                UserName = userName,
                Method = context.Request.Method,
                Path = context.Request.Path.Value ?? string.Empty,
                QueryString = context.Request.QueryString.Value,
                StatusCode = context.RequestAborted.IsCancellationRequested ? 499 : context.Response.StatusCode,
                DurationMs = durationMs,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                ErrorCode = context.Items["ErrorCode"] as string
            };

            // Scope منفصل عن الطلب، عشان لو الطلب فشل في قاعدة البيانات السجل يتحفظ برضه
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IAuditLogService>();

            await service.WriteAsync(entry, CancellationToken.None);
        }
        catch (Exception ex)
        {
            // فشل التسجيل مينفعش يوقّع الطلب نفسه
            _logger.LogError(ex, "Failed to write audit log.");
        }
    }
}