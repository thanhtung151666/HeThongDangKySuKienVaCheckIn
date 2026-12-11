using EventApi.DTOs.Requests;
using EventApi.DTOs.Responses;

namespace EventApi.Services.Interfaces;

/// <summary>Logic nghiệp vụ quản lý sự kiện (Phase 2: CRUD sự kiện).</summary>
public interface IEventService
{
    /// <summary>Tạo sự kiện mới và lưu vào PostgreSQL. Trả về thông tin sự kiện vừa tạo.</summary>
    Task<EventResponse> CreateAsync(CreateEventRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy danh sách sự kiện từ PostgreSQL với phân trang, tìm kiếm theo tên,
    /// lọc theo địa điểm, lọc theo khoảng thời gian bắt đầu/kết thúc
    /// (startFrom, startTo, endFrom, endTo), lọc theo trạng thái suy ra từ thời gian
    /// hiện tại UTC (status: upcoming, ongoing, completed) và sắp xếp theo các tham số truy vấn.
    /// Ném BadRequestException (400) nếu mốc From lớn hơn mốc To tương ứng
    /// hoặc status không thuộc ba giá trị trên.
    /// </summary>
    Task<PagedEventsResponse<EventResponse>> GetListAsync(EventListQuery query, CancellationToken cancellationToken = default);

    /// <summary>Lấy chi tiết một sự kiện. Ném NotFoundException nếu sự kiện không tồn tại.</summary>
    Task<EventResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cập nhật toàn bộ thông tin sự kiện. Ném NotFoundException nếu sự kiện không tồn tại;
    /// ném ConflictException nếu sức chứa mới nhỏ hơn số người đã đăng ký hợp lệ.
    /// </summary>
    Task<EventResponse> UpdateAsync(Guid id, UpdateEventRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Xóa sự kiện. Ném NotFoundException nếu sự kiện không tồn tại;
    /// ném ConflictException nếu sự kiện đã có dữ liệu đăng ký liên quan.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}