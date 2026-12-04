using System.Net;

namespace EventApi.Exceptions;

/// <summary>
/// Exception nghiệp vụ mang sẵn HTTP status code.
/// Middleware sẽ chuyển các exception này thành JSON lỗi thống nhất (ApiErrorResponse).
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    /// <summary>Mã HTTP tương ứng với lỗi nghiệp vụ này.</summary>
    public HttpStatusCode StatusCode { get; }
}