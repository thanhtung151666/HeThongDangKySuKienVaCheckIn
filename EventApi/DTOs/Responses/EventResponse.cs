using Shared.Entities;

namespace EventApi.DTOs.Responses;

/// <summary>Thông tin sự kiện trả về cho client. Không expose trực tiếp Entity của Database.</summary>
public class EventResponse
{
    /// <summary>Định danh sự kiện.</summary>
    public Guid Id { get; set; }

    /// <summary>Tên sự kiện.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Mô tả sự kiện.</summary>
    public string? Description { get; set; }

    /// <summary>Địa điểm tổ chức sự kiện.</summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>Thời gian bắt đầu sự kiện.</summary>
    public DateTimeOffset StartTime { get; set; }

    /// <summary>Thời gian kết thúc sự kiện.</summary>
    public DateTimeOffset EndTime { get; set; }

    /// <summary>Sức chứa tối đa của sự kiện.</summary>
    public int Capacity { get; set; }

    /// <summary>Số người đã đăng ký hợp lệ (đăng ký có trạng thái Registered).</summary>
    public int RegisteredCount { get; set; }

    /// <summary>Thời gian tạo sự kiện (UTC), được hệ thống thiết lập tự động.</summary>
    public DateTimeOffset CreatedAt { get; set; }

    public static EventResponse FromEntity(Event entity, int registeredCount = 0) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description,
        Location = entity.Location,
        StartTime = entity.StartTime,
        EndTime = entity.EndTime,
        Capacity = entity.Capacity,
        RegisteredCount = registeredCount,
        CreatedAt = entity.CreatedAt
    };
}