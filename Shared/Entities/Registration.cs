using Shared.Enums;

namespace Shared.Entities;

public class Registration
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Guid ParticipantId { get; set; }
    public string RegistrationCode { get; set; } = string.Empty;
    public DateTimeOffset RegisteredAt { get; set; } = DateTimeOffset.UtcNow;
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Registered;

    public virtual Event Event { get; set; } = null!;
    public virtual Participant Participant { get; set; } = null!;
    public virtual CheckIn? CheckIn { get; set; }
}