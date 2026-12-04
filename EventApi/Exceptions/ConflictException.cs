using System.Net;

namespace EventApi.Exceptions;

/// <summary>
/// Lỗi xung đột dữ liệu (HTTP 409): xóa sự kiện đã có đăng ký,
/// hoặc cập nhật sức chứa thấp hơn số người đã đăng ký hợp lệ.
/// </summary>
public class ConflictException : AppException
{
    public ConflictException(string message)
        : base(HttpStatusCode.Conflict, message)
    {
    }
}