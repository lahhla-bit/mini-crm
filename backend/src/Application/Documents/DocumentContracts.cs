using System.ComponentModel;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Documents;

namespace MiniCrm.Application.Documents;

[Description("Metadata of a client document.")]
public sealed record DocumentDto(
    [property: Description("Document identifier.")] Guid Id,
    [property: Description("Name of the uploaded file.")] string FileName,
    [property: Description("Media type, detected from the file extension and content.")] string ContentType,
    [property: Description("File size, in bytes.")] long SizeBytes,
    [property: Description("Upload date and time, in UTC.")] DateTime UploadedAt,
    [property: Description("Whether the current user can delete the document.")] bool CanDelete)
{
    public static DocumentDto From(Document document, bool canDelete) => new(
        document.Id,
        document.FileName,
        document.ContentType,
        document.SizeBytes,
        document.UploadedAt,
        canDelete);
}

internal static class DocumentErrors
{
    public static readonly Error NotFound = new(ErrorType.NotFound, "document.notFound", "Document not found.");

    public static readonly Error ClientNotFound = new(ErrorType.NotFound, "client.notFound", "Client not found.");

    public static readonly Error DeleteForbidden =
        new(ErrorType.Forbidden, "document.delete.forbidden", "Only the uploader or an administrator can delete it.");
}
