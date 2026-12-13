using MiniCrm.Domain.Common;

namespace MiniCrm.Domain.Documents;

public sealed class Document
{
    public const int FileNameMaxLength = 200;
    public const long MaxSizeBytes = 10 * 1024 * 1024;

    private Document()
    {
    }

    public Guid Id { get; private set; }
    public Guid ClientId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }
    public string StorageKey { get; private set; } = string.Empty;
    public DateTime UploadedAt { get; private set; }
    public Guid UploadedByUserId { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public static Document Create(
        Guid clientId,
        string fileName,
        long sizeBytes,
        ReadOnlySpan<byte> header,
        Guid userId,
        DateTime now)
    {
        var safeName = fileName.Split('/', '\\')[^1].Trim();

        if (safeName.Length is 0 or > FileNameMaxLength || safeName.Any(char.IsControl))
            throw new DomainException("document.name.invalid", "The file name is invalid.");

        if (sizeBytes is <= 0 or > MaxSizeBytes)
            throw new DomainException("document.size.invalid", "The file must have between 1 byte and 10 MB.");

        var type = FileType.Detect(safeName, header)
            ?? throw new DomainException("document.type.invalid", "The file type is not allowed.");

        var id = Guid.CreateVersion7();

        return new Document
        {
            Id = id,
            ClientId = clientId,
            FileName = safeName,
            ContentType = type.ContentType,
            SizeBytes = sizeBytes,
            StorageKey = $"{clientId:N}/{id:N}",
            UploadedAt = now,
            UploadedByUserId = userId,
        };
    }

    public bool CanBeDeletedBy(Guid userId, bool isAdmin) => isAdmin || UploadedByUserId == userId;

    public void Delete(DateTime now)
    {
        if (DeletedAt is not null)
            throw new DomainException("document.deleted", "The document has been deleted.");

        DeletedAt = now;
    }
}
