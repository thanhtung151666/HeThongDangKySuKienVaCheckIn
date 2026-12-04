using Shared.Enums;

namespace Shared.Entities;

public class CheckIn
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RegistrationId { get; set; }
    public DateTimeOffset CheckInTime { get; set; } = DateTimeOffset.UtcNow;
    public CheckInStatus CheckInStatus { get; set; } = CheckInStatus.CheckedIn;

    public virtual Registration Registration { get; set; } = null!;
}