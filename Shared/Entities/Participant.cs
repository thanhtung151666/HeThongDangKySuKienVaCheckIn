namespace Shared.Entities;

public class Participant
{
    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}