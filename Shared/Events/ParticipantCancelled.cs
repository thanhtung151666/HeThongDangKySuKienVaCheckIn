namespace Shared.Events;

public record ParticipantCancelled
{
    public Guid RegistrationId { get; init; }
    public Guid EventId { get; init; }
    public Guid ParticipantId { get; init; }
    public string? RegistrationCode { get; init; }
    public DateTimeOffset CancelledAt { get; init; }
}