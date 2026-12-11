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
    /// Lọc sự kiện có thời gian bắt đầu từ mốc này trở đi (StartTime &gt;= startFrom, gồm biên).
    /// Nhận ISO 8601, ví dụ 2027-01-01T00:00:00Z; mốc được quy về UTC khi so sánh. Tùy chọn.
    /// Phải thỏa startFrom &lt;= startTo nếu cả hai cùng được cung cấp, ngược lại trả lỗi 400.
    /// </summary>
    public DateTimeOffset? StartFrom { get; set; }

    /// <summary>
    /// Lọc sự kiện có thời gian bắt đầu đến mốc này trở lại (StartTime &lt;= startTo, gồm biên).
    /// Nhận ISO 8601, ví dụ 2027-01-31T23:59:59Z; mốc được quy về UTC khi so sánh. Tùy chọn.
    /// </summary>
    public DateTimeOffset? StartTo { get; set; }

    /// <summary>
    /// Lọc sự kiện có thời gian kết thúc từ mốc này trở đi (EndTime &gt;= endFrom, gồm biên).
    /// Nhận ISO 8601, ví dụ 2027-01-01T00:00:00Z; mốc được quy về UTC khi so sánh. Tùy chọn.
    /// Phải thỏa endFrom &lt;= endTo nếu cả hai cùng được cung cấp, ngược lại trả lỗi 400.
    /// </summary>
    public DateTimeOffset? EndFrom { get; set; }

    /// <summary>
    /// Lọc sự kiện có thời gian kết thúc đến mốc này trở lại (EndTime &lt;= endTo, gồm biên).
    /// Nhận ISO 8601, ví dụ 2027-01-31T23:59:59Z; mốc được quy về UTC khi so sánh. Tùy chọn.
    /// </summary>
    public DateTimeOffset? EndTo { get; set; }

    /// <summary>
    /// Lọc theo trạng thái tính từ thời gian hiện tại (UTC): upcoming (chưa bắt đầu,
    /// StartTime &gt; now), ongoing (đang diễn ra, StartTime &lt;= now &lt; EndTime),
    /// completed (đã kết thúc, EndTime &lt;= now). Không phân biệt hoa thường. Tùy chọn;
    /// giá trị khác ba giá trị trên trả lỗi 400.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Trường sắp xếp: startTime (mặc định), endTime, createdAt, capacity, name.
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>true để sắp xếp giảm dần, false để tăng dần. Mặc định: false.</summary>
    public bool Descending { get; set; }
}