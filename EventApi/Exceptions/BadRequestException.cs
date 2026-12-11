using System.Net;

namespace EventApi.Exceptions;

/// <summary>
/// Lỗi dữ liệu đầu vào không hợp lệ (HTTP 400): ví dụ khoảng thời gian lọc
/// có mốc bắt đầu lớn hơn mốc kết thúc, hoặc giá trị status không được hỗ trợ.
/// </summary>
public class BadRequestException : AppException
{
    public BadRequestException(string message)
        : base(HttpStatusCode.BadRequest, message)
    {
    }
}