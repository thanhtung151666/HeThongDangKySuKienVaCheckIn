using System.ComponentModel.DataAnnotations;

namespace EventApi.DTOs.Requests;

/// <summary>
/// Dữ liệu đầu vào khi cập nhật sự kiện (PUT /events/{id}).
/// PUT thay thế toàn bộ các trường có thể chỉnh sửa của sự kiện.
/// </summary>
public class UpdateEventRequest : IValidatableObject
{
    /// <summary>Tên sự kiện. Bắt buộc, tối đa 256 ký tự.</summary>
    [Required(ErrorMessage = "Tên sự kiện không được để trống.")]
    [StringLength(256, ErrorMessage = "Tên sự kiện không được vượt quá 256 ký tự.")]
    public string? Name { get; set; }

    /// <summary>Mô tả sự kiện (tùy chọn, tối đa 1024 ký tự).</summary>
    [StringLength(1024, ErrorMessage = "Mô tả không được vượt quá 1024 ký tự.")]
    public string? Description { get; set; }

    /// <summary>Địa điểm tổ chức. Bắt buộc, tối đa 256 ký tự.</summary>
    [Required(ErrorMessage = "Địa điểm không được để trống.")]
    [StringLength(256, ErrorMessage = "Địa điểm không được vượt quá 256 ký tự.")]
    public string? Location { get; set; }

    /// <summary>Thời gian bắt đầu sự kiện.</summary>
    public DateTimeOffset StartTime { get; set; }

    /// <summary>Thời gian kết thúc sự kiện. Phải sau StartTime.</summary>
    public DateTimeOffset EndTime { get; set; }

    /// <summary>
    /// Sức chứa tối đa. Phải lớn hơn 0 và không thấp hơn số người
    /// đã đăng ký hợp lệ (trạng thái Registered) của sự kiện.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Sức chứa phải lớn hơn 0.")]
    public int Capacity { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartTime == default)
        {
            yield return new ValidationResult(
                "Thời gian bắt đầu không hợp lệ.",
                [nameof(StartTime)]);
        }

        if (EndTime == default)
        {
            yield return new ValidationResult(
                "Thời gian kết thúc không hợp lệ.",
                [nameof(EndTime)]);
        }

        if (StartTime != default && EndTime != default && EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "Thời gian kết thúc phải sau thời gian bắt đầu.",
                [nameof(EndTime), nameof(StartTime)]);
        }
    }
}