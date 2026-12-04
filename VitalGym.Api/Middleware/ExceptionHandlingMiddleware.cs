using System.Text.Encodings.Web;
using System.Text.Json;
using VitalGym.Application.Common;

namespace VitalGym.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            await WriteAsync(context, StatusCodes.Status404NotFound, "NOT_FOUND", ex.Message);
        }
        catch (UnauthorizedException ex)
        {
            await WriteAsync(context, StatusCodes.Status401Unauthorized, "UNAUTHORIZED", ex.Message);
        }
        catch (BusinessRuleException ex)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest, ex.Code, ex.Message);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // المستخدم قطع الطلب، مفيش حاجة نعملها
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", context.TraceIdentifier);

            await WriteAsync(context, StatusCodes.Status500InternalServerError, "INTERNAL_ERROR",
                $"حدث خطأ غير متوقع (رقم التتبع: {context.TraceIdentifier})");
        }
    }

    private static Task WriteAsync(HttpContext context, int status, string code, string message)
    {
        context.Items["ErrorCode"] = code;
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json; charset=utf-8";

        var body = JsonSerializer.Serialize(new { code, message }, JsonOptions);
        return context.Response.WriteAsync(body);
    }
}