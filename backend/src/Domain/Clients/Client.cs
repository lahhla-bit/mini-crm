using MiniCrm.Domain.Common;

namespace MiniCrm.Domain.Clients;

public sealed class Client
{
    public const int NameMaxLength = 150;
    public const int NotesMaxLength = 2000;

    private Client()
    {
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Email? Email { get; private set; }
    public PhoneNumber? Phone { get; private set; }
    public TaxId? TaxId { get; private set; }
    public ClientStatus Status { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public int Version { get; private set; } = 1;

    public static Client Create(ClientDetails details, Guid userId, DateTime now)
    {
        var client = new Client { Id = Guid.CreateVersion7(), CreatedAt = now, CreatedByUserId = userId };
        client.Apply(details);
        return client;
    }

    public void Update(ClientDetails details, DateTime now)
    {
        EnsureNotDeleted();
        Apply(details);
        UpdatedAt = now;
        Version++;
    }

    public void Delete(DateTime now)
    {
        EnsureNotDeleted();
        DeletedAt = now;
        Version++;
    }

    private void Apply(ClientDetails details)
    {
        var name = details.Name.Trim();

        if (name.Length is 0 or > NameMaxLength)
            throw new DomainException("client.name.invalid", "The client name is required.");

        if (details.Notes?.Length > NotesMaxLength)
            throw new DomainException("client.notes.tooLong", "The notes are too long.");

        if (details.Email is null && details.Phone is null)
            throw new DomainException("client.contact.required", "An e-mail or phone number is required.");

        Name = name;
        Email = details.Email;
        Phone = details.Phone;
        TaxId = details.TaxId;
        Status = details.Status;
        Notes = string.IsNullOrWhiteSpace(details.Notes) ? null : details.Notes.Trim();
    }

    private void EnsureNotDeleted()
    {
        if (DeletedAt is not null)
            throw new DomainException("client.deleted", "The client has been deleted.");
    }
}
