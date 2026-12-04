using System.Net;

namespace EventApi.Exceptions;

/// <summary>Lỗi không tìm thấy tài nguyên (HTTP 404).</summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(HttpStatusCode.NotFound, message)
    {
    }

    public static NotFoundException ForEvent(Guid eventId) =>
        new($"Không tìm thấy sự kiện với Id '{eventId}'.");
}