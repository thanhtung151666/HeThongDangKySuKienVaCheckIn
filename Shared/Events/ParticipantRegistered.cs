namespace Shared.Events;

public record ParticipantRegistered
{
    public Guid RegistrationId { get; init; }
    public Guid EventId { get; init; }
    public Guid ParticipantId { get; init; }
    public string? Email { get; init; }
    public string? RegistrationCode { get; init; }
    public DateTimeOffset RegisteredAt { get; init; }
}