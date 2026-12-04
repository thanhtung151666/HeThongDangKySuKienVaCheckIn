using EventApi.DTOs.Responses;
using Microsoft.AspNetCore.Http;

namespace EventApi.Middleware;

/// <summary>
/// Ghi JSON lỗi thống nhất (ApiErrorResponse) cho các trường hợp
/// không đi qua được GlobalExceptionHandler (ví dụ 404 khi route không tồn tại).
/// </summary>
public static class ApiErrorResponseWriter
{
    public static async Task WriteAsync(
        HttpContext httpContext,
        int statusCode,
        string message,
        IDictionary<string, string[]>? errors = null)
    {
        if (httpContext.Response.HasStarted)
        {
            return;
        }

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/json";

        var payload = new ApiErrorResponse(statusCode, message)
        {
            Errors = errors,
            TraceId = httpContext.TraceIdentifier
        };

        await httpContext.Response.WriteAsJsonAsync(payload, httpContext.RequestAborted);
    }
}