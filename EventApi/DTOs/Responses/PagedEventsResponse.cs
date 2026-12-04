namespace EventApi.DTOs.Responses;

/// <summary>Kết quả phân trang cho các danh sách trả về từ API.</summary>
public class PagedEventsResponse<T>
{
    /// <summary>Danh sách phần tử trong trang hiện tại.</summary>
    public IReadOnlyList<T> Items { get; set; } = [];

    /// <summary>Số trang hiện tại (bắt đầu từ 1).</summary>
    public int Page { get; set; }

    /// <summary>Số phần tử mỗi trang.</summary>
    public int PageSize { get; set; }

    /// <summary>Tổng số phần tử thỏa điều kiện lọc/tìm kiếm (trước khi phân trang).</summary>
    public int TotalCount { get; set; }

    /// <summary>Tổng số trang.</summary>
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}