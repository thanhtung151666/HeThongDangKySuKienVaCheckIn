using EventApi.DTOs.Responses;
using EventApi.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace EventApi.Middleware;

/// <summary>
/// Chuyển mọi lỗi chưa xử lý thành JSON ApiErrorResponse thống nhất:
/// AppException -> theo StatusCode nghiệp vụ (404, 409...),
/// JSON/body không hợp lệ -> 400,
/// còn lại -> 500 và ghi log đầy đủ.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ApiErrorResponse payload;

        switch (exception)
        {
            case AppException appException:
                payload = new ApiErrorResponse((int)appException.StatusCode, appException.Message)
                {
                    TraceId = httpContext.TraceIdentifier
                };
                break;

            case BadHttpRequestException badRequestException
                when badRequestException.StatusCode == StatusCodes.Status400BadRequest:
                // JSON sai định dạng / sai kiểu dữ liệu trong body.
                payload = new ApiErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Dữ liệu đầu vào không hợp lệ.")
                {
                    TraceId = httpContext.TraceIdentifier
                };
                break;

            default:
                _logger.LogError(
                    exception,
                    "Lỗi hệ thống không xử lý được. TraceId={TraceId} Path={Path} Method={Method}",
                    httpContext.TraceIdentifier,
                    httpContext.Request.Path,
                    httpContext.Request.Method);
                payload = new ApiErrorResponse(
                    StatusCodes.Status500InternalServerError,
                    "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.")
                {
                    TraceId = httpContext.TraceIdentifier
                };
                break;
        }

        httpContext.Response.StatusCode = payload.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(payload, cancellationToken);

        return true;
    }
}