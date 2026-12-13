namespace MiniCrm.Domain.Auditing;

public sealed class AuditEntry
{
    public const int UserEmailMaxLength = 254;

    private AuditEntry()
    {
    }

    public Guid Id { get; private set; }
    public DateTime OccurredAt { get; private set; }
    public AuditAction Action { get; private set; }
    public Guid? UserId { get; private set; }
    public string UserEmail { get; private set; } = string.Empty;
    public Guid? EntityId { get; private set; }

    public static AuditEntry Record(AuditAction action, Guid? userId, string userEmail, Guid? entityId, DateTime now) =>
        new()
        {
            Id = Guid.CreateVersion7(),
            OccurredAt = now,
            Action = action,
            UserId = userId,
            UserEmail = userEmail.Length > UserEmailMaxLength ? userEmail[..UserEmailMaxLength] : userEmail,
            EntityId = entityId,
        };
}
