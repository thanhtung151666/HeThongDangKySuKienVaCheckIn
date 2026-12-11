using EventApi.DTOs.Requests;
using EventApi.DTOs.Responses;
using EventApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace EventApi.Controllers;

/// <summary>
/// API quản lý sự kiện (Phase 2): tạo, liệt kê (phân trang/tìm kiếm/lọc/sắp xếp),
/// xem chi tiết, cập nhật và xóa sự kiện. Logic nghiệp vụ nằm trong IEventService.
/// </summary>
[ApiController]
[Route("events")]
[Produces("application/json")]
[SwaggerTag("Quản lý sự kiện: tạo, liệt kê, xem chi tiết, cập nhật và xóa sự kiện.")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    /// <summary>Tạo sự kiện mới.</summary>
    /// <param name="request">Thông tin sự kiện cần tạo.</param>
    /// <param name="cancellationToken">Token hủy thao tác.</param>
    /// <response code="201">Tạo sự kiện thành công, trả về thông tin sự kiện vừa tạo.</response>
    /// <response code="400">Dữ liệu đầu vào không hợp lệ.</response>
    [HttpPost]
    [SwaggerOperation(Summary = "Tạo sự kiện mới", Description = "Lưu sự kiện mới vào PostgreSQL và trả về thông tin sự kiện vừa tạo.")]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create(
        [FromBody] CreateEventRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _eventService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Lấy danh sách sự kiện.</summary>
    /// <param name="query">Tham số phân trang, tìm kiếm theo tên (keyword), lọc theo địa điểm (location), lọc theo khoảng thời gian bắt đầu/kết thúc (startFrom, startTo, endFrom, endTo), lọc theo trạng thái (status: upcoming, ongoing, completed) và sắp xếp (sortBy, descending).</param>
    /// <param name="cancellationToken">Token hủy thao tác.</param>
    /// <response code="200">Danh sách sự kiện (đã phân trang).</response>
    /// <response code="400">Tham số truy vấn không hợp lệ.</response>
    [HttpGet]
    [SwaggerOperation(Summary = "Lấy danh sách sự kiện", Description = "Hỗ trợ phân trang (page, pageSize), tìm kiếm theo tên (keyword), lọc theo địa điểm (location), lọc theo khoảng thời gian (startFrom/startTo lọc StartTime, endFrom/endTo lọc EndTime, gồm biên, ISO 8601 theo UTC), lọc theo trạng thái suy ra từ thời gian hiện tại UTC (status: upcoming = chưa bắt đầu, ongoing = đang diễn ra, completed = đã kết thúc), sắp xếp theo thời gian bắt đầu mặc định (sortBy: startTime, endTime, createdAt, capacity, name; descending). Trả 400 nếu startFrom > startTo, endFrom > endTo hoặc status không thuộc ba giá trị trên.")]
    [ProducesResponseType(typeof(PagedEventsResponse<EventResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedEventsResponse<EventResponse>>> GetList(
        [FromQuery] EventListQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _eventService.GetListAsync(query, cancellationToken);

        return Ok(result);
    }

    /// <summary>Lấy chi tiết sự kiện theo Id.</summary>
    /// <param name="id">Định danh sự kiện.</param>
    /// <param name="cancellationToken">Token hủy thao tác.</param>
    /// <response code="200">Thông tin chi tiết sự kiện.</response>
    /// <response code="404">Không tìm thấy sự kiện.</response>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(Summary = "Xem chi tiết sự kiện", Description = "Trả về đầy đủ thông tin sự kiện theo Id.")]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EventResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _eventService.GetByIdAsync(id, cancellationToken);

        return Ok(result);
    }

    /// <summary>Cập nhật thông tin sự kiện.</summary>
    /// <param name="id">Định danh sự kiện.</param>
    /// <param name="request">Thông tin sự kiện sau cập nhật.</param>
    /// <param name="cancellationToken">Token hủy thao tác.</param>
    /// <response code="200">Thông tin sự kiện sau cập nhật.</response>
    /// <response code="400">Dữ liệu đầu vào không hợp lệ.</response>
    /// <response code="404">Không tìm thấy sự kiện.</response>
    /// <response code="409">Sức chứa mới thấp hơn số người đã đăng ký hợp lệ.</response>
    [HttpPut("{id:guid}")]
    [SwaggerOperation(Summary = "Cập nhật sự kiện", Description = "Cập nhật toàn bộ thông tin sự kiện. Không cho phép sức chứa thấp hơn số người đã đăng ký hợp lệ; không thay đổi dữ liệu đăng ký hiện có.")]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EventResponse>> Update(
        Guid id,
        [FromBody] UpdateEventRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _eventService.UpdateAsync(id, request, cancellationToken);

        return Ok(result);
    }

    /// <summary>Xóa sự kiện.</summary>
    /// <param name="id">Định danh sự kiện.</param>
    /// <param name="cancellationToken">Token hủy thao tác.</param>
    /// <response code="204">Xóa sự kiện thành công (chỉ khi chưa có người đăng ký).</response>
    /// <response code="404">Không tìm thấy sự kiện.</response>
    /// <response code="409">Sự kiện đã có dữ liệu đăng ký liên quan, không thể xóa.</response>
    [HttpDelete("{id:guid}")]
    [SwaggerOperation(Summary = "Xóa sự kiện", Description = "Chỉ xóa khi sự kiện chưa có dữ liệu đăng ký. Trả về 409 nếu sự kiện đã có người đăng ký.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _eventService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}