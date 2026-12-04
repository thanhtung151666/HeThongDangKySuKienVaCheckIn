namespace Shared.Events;

public record ParticipantCheckedIn
{
    public Guid RegistrationId { get; init; }
    public Guid EventId { get; init; }
    public Guid ParticipantId { get; init; }
    public DateTimeOffset CheckInTime { get; init; }
}