namespace EventApi.DTOs.Requests;

/// <summary>Tham số truy vấn cho GET /events (phân trang, tìm kiếm, lọc, sắp xếp).</summary>
public class EventListQuery
{
    /// <summary>Số trang, bắt đầu từ 1. Mặc định: 1.</summary>
    public int Page { get; set; } = 1;

    /// <summary>Số sự kiện mỗi trang (1-100). Mặc định: 10.</summary>
    public int PageSize { get; set; } = 10;

    /// <summary>Tìm kiếm theo tên sự kiện (không phân biệt hoa thường). Tùy chọn.</summary>
    public string? Keyword { get; set; }

    /// <summary>Lọc theo địa điểm (không phân biệt hoa thường). Tùy chọn.</summary>
    public string? Location { get; set; }

    /// <summary>
    /// Trường sắp xếp: startTime (mặc định), endTime, createdAt, capacity, name.
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>true để sắp xếp giảm dần, false để tăng dần. Mặc định: false.</summary>
    public bool Descending { get; set; }
}