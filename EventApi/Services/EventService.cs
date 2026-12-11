using EventApi.Data;
using EventApi.DTOs.Requests;
using EventApi.DTOs.Responses;
using EventApi.Exceptions;
using EventApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.Entities;
using Shared.Enums;

namespace EventApi.Services;

/// <summary>
/// Triển khai nghiệp vụ quản lý sự kiện bằng Entity Framework Core.
/// Controller chỉ nhận HTTP request và trả Response DTO; toàn bộ validation
/// nghiệp vụ và truy cập Database nằm tại đây.
/// </summary>
public class EventService : IEventService
{
    private const int MaxPageSize = 100;

    private readonly ApplicationDbContext _dbContext;

    public EventService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<EventResponse> CreateAsync(
        CreateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        var entity = new Event
        {
            Id = Guid.NewGuid(),
            Name = request.Name!.Trim(),
            Description = TrimOrNull(request.Description),
            Location = request.Location!.Trim(),
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Capacity = request.Capacity,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.Events.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return EventResponse.FromEntity(entity);
    }

    public async Task<PagedEventsResponse<EventResponse>> GetListAsync(
        EventListQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, MaxPageSize);

        var keyword = string.IsNullOrWhiteSpace(query.Keyword) ? null : query.Keyword.Trim();
        var location = string.IsNullOrWhiteSpace(query.Location) ? null : query.Location.Trim();

        // Chuẩn hóa mốc thời gian về UTC và kiểm tra khoảng thời gian hợp lệ trước khi truy vấn.
        // Định dạng ngày giờ sai đã bị model binding trả 400; ở đây chỉ còn kiểm tra From <= To.
        var startFromUtc = ToUtcOrNull(query.StartFrom);
        var startToUtc = ToUtcOrNull(query.StartTo);
        var endFromUtc = ToUtcOrNull(query.EndFrom);
        var endToUtc = ToUtcOrNull(query.EndTo);
        EnsureRangeNotInverted(startFromUtc, startToUtc, "startFrom", "startTo");
        EnsureRangeNotInverted(endFromUtc, endToUtc, "endFrom", "endTo");

        var status = NormalizeStatus(query.Status);
        // Chụp thời điểm hiện tại (UTC) một lần cho toàn bộ request để các điều kiện trạng thái nhất quán.
        var nowUtc = DateTimeOffset.UtcNow;

        IQueryable<Event> events = _dbContext.Events.AsNoTracking();

        if (keyword is not null)
        {
            events = events.Where(e => EF.Functions.ILike(e.Name, $"%{keyword}%"));
        }

        if (location is not null)
        {
            events = events.Where(e => EF.Functions.ILike(e.Location, $"%{location}%"));
        }

        // Lọc theo khoảng thời gian, gồm cả hai biên (From: >=, To: <=) như đã mô tả trong EventListQuery.
        if (startFromUtc.HasValue)
        {
            events = events.Where(e => e.StartTime >= startFromUtc.Value);
        }

        if (startToUtc.HasValue)
        {
            events = events.Where(e => e.StartTime <= startToUtc.Value);
        }

        if (endFromUtc.HasValue)
        {
            events = events.Where(e => e.EndTime >= endFromUtc.Value);
        }

        if (endToUtc.HasValue)
        {
            events = events.Where(e => e.EndTime <= endToUtc.Value);
        }

        // Trạng thái được suy ra từ thời gian hiện tại (UTC); ba trạng thái phân hoạch toàn bộ tập sự kiện.
        switch (status)
        {
            case "upcoming":
                events = events.Where(e => e.StartTime > nowUtc);
                break;
            case "ongoing":
                events = events.Where(e => e.StartTime <= nowUtc && e.EndTime > nowUtc);
                break;
            case "completed":
                events = events.Where(e => e.EndTime <= nowUtc);
                break;
        }

        var totalCount = await events.CountAsync(cancellationToken);

        IQueryable<Event> ordered = (query.SortBy?.Trim().ToLowerInvariant(), query.Descending) switch
        {
            ("endtime", true) => events.OrderByDescending(e => e.EndTime),
            ("endtime", _) => events.OrderBy(e => e.EndTime),
            ("createdat", true) => events.OrderByDescending(e => e.CreatedAt),
            ("createdat", _) => events.OrderBy(e => e.CreatedAt),
            ("capacity", true) => events.OrderByDescending(e => e.Capacity),
            ("capacity", _) => events.OrderBy(e => e.Capacity),
            ("name", true) => events.OrderByDescending(e => e.Name),
            ("name", _) => events.OrderBy(e => e.Name),
            ("starttime", true) => events.OrderByDescending(e => e.StartTime),
            _ => events.OrderBy(e => e.StartTime)
        };

        var pageEntities = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var registeredCounts = await GetRegisteredCountsAsync(
            pageEntities.Select(e => e.Id).ToList(),
            cancellationToken);

        return new PagedEventsResponse<EventResponse>
        {
            Items = pageEntities
                .Select(e => EventResponse.FromEntity(e, registeredCounts.GetValueOrDefault(e.Id)))
                .ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<EventResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw NotFoundException.ForEvent(id);

        var registeredCount = await CountRegisteredAsync(id, cancellationToken);

        return EventResponse.FromEntity(entity, registeredCount);
    }

    public async Task<EventResponse> UpdateAsync(
        Guid id,
        UpdateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Events
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw NotFoundException.ForEvent(id);

        var registeredCount = await CountRegisteredAsync(id, cancellationToken);
        if (request.Capacity < registeredCount)
        {
            throw new ConflictException(
                $"Không thể cập nhật: sức chứa ({request.Capacity}) thấp hơn số người đã đăng ký hợp lệ ({registeredCount}).");
        }

        entity.Name = request.Name!.Trim();
        entity.Description = TrimOrNull(request.Description);
        entity.Location = request.Location!.Trim();
        entity.StartTime = request.StartTime;
        entity.EndTime = request.EndTime;
        entity.Capacity = request.Capacity;
        // CreatedAt, Id và dữ liệu đăng ký liên quan không bị thay đổi.

        await _dbContext.SaveChangesAsync(cancellationToken);

        return EventResponse.FromEntity(entity, registeredCount);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Events
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw NotFoundException.ForEvent(id);

        var hasRegistrations = await _dbContext.Registrations
            .AsNoTracking()
            .AnyAsync(r => r.EventId == id, cancellationToken);

        if (hasRegistrations)
        {
            throw new ConflictException(
                "Không thể xóa sự kiện đã có người đăng ký. Sự kiện và dữ liệu đăng ký liên quan được giữ nguyên.");
        }

        _dbContext.Events.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<int> CountRegisteredAsync(Guid eventId, CancellationToken cancellationToken)
    {
        return await _dbContext.Registrations
            .AsNoTracking()
            .CountAsync(
                r => r.EventId == eventId && r.Status == RegistrationStatus.Registered,
                cancellationToken);
    }

    private async Task<Dictionary<Guid, int>> GetRegisteredCountsAsync(
        IReadOnlyCollection<Guid> eventIds,
        CancellationToken cancellationToken)
    {
        if (eventIds.Count == 0)
        {
            return [];
        }

        var counts = await _dbContext.Registrations
            .AsNoTracking()
            .Where(r => eventIds.Contains(r.EventId) && r.Status == RegistrationStatus.Registered)
            .GroupBy(r => r.EventId)
            .Select(g => new { EventId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.EventId, x => x.Count, cancellationToken);

        return counts;
    }

    private static string? TrimOrNull(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    private static DateTimeOffset? ToUtcOrNull(DateTimeOffset? value) => value?.ToUniversalTime();

    private static void EnsureRangeNotInverted(
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        string fromName,
        string toName)
    {
        if (fromUtc.HasValue && toUtc.HasValue && fromUtc.Value > toUtc.Value)
        {
            throw new BadRequestException(
                $"Tham số '{fromName}' không được lớn hơn '{toName}'.");
        }
    }

    private static string? NormalizeStatus(string? status)
    {
        var normalized = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToLowerInvariant();
        if (normalized is null)
        {
            return null;
        }

        return normalized switch
        {
            "upcoming" or "ongoing" or "completed" => normalized,
            _ => throw new BadRequestException(
                "Tham số 'status' chỉ nhận các giá trị: upcoming, ongoing, completed.")
        };
    }
}