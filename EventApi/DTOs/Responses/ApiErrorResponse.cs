namespace EventApi.DTOs.Responses;

/// <summary>
/// Cấu trúc JSON phản hồi lỗi thống nhất cho toàn bộ API.
/// Thuộc tính Errors chỉ xuất hiện khi lỗi để lại là lỗi dữ liệu đầu vào (400).
/// </summary>
public class ApiErrorResponse
{
    public ApiErrorResponse()
    {
    }

    public ApiErrorResponse(int statusCode, string message)
    {
        StatusCode = statusCode;
        Message = message;
    }

    /// <summary>Mã HTTP của lỗi (400, 404, 409, 500...).</summary>
    public int StatusCode { get; set; }

    /// <summary>Thông báo lỗi thân thiện với người dùng.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Chi tiết lỗi theo từng trường dữ liệu, nếu có.</summary>
    public IDictionary<string, string[]>? Errors { get; set; }

    /// <summary>TraceId của request để tra cứu log khi cần.</summary>
    public string? TraceId { get; set; }

    /// <summary>Thời điểm phát sinh lỗi (UTC).</summary>
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}