namespace MiniCrm.Domain.Documents;

public sealed record FileType(string ContentType, string[] Extensions, byte[] Signature)
{
    public const int HeaderLength = 8;

    private static readonly byte[] Zip = [0x50, 0x4B, 0x03, 0x04];

    private static readonly FileType[] Allowed =
    [
        new("application/pdf", [".pdf"], [0x25, 0x50, 0x44, 0x46]),
        new("image/png", [".png"], [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]),
        new("image/jpeg", [".jpg", ".jpeg"], [0xFF, 0xD8, 0xFF]),
        new("application/vnd.openxmlformats-officedocument.wordprocessingml.document", [".docx"], Zip),
        new("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", [".xlsx"], Zip),
    ];

    public static FileType? Detect(string fileName, ReadOnlySpan<byte> header)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var type = Array.Find(Allowed, t => t.Extensions.Contains(extension));

        return type is not null && header.StartsWith(type.Signature) ? type : null;
    }
}
