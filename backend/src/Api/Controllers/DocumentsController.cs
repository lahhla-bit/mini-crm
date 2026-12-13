using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MiniCrm.Api.Errors;
using MiniCrm.Api.Setup;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Documents;
using MiniCrm.Domain.Documents;

namespace MiniCrm.Api.Controllers;

[ApiController]
[Tags("Documents")]
[Route("api/clients/{clientId:guid}/documents")]
public sealed class DocumentsController : ControllerBase
{
    private const long RequestLimit = Document.MaxSizeBytes + 64 * 1024;

    [HttpGet]
    [EndpointSummary("List the documents of a client")]
    [EndpointDescription("Returns the documents of a client, newest first.")]
    [ProducesResponseType<IReadOnlyList<DocumentDto>>(StatusCodes.Status200OK, Description = "The documents of the client.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, Description = "The client does not exist.")]
    public async Task<ActionResult<IReadOnlyList<DocumentDto>>> List(
        [Description("Client identifier.")] Guid clientId, [FromServices] ListDocuments listDocuments, CancellationToken ct)
    {
        var result = await listDocuments.HandleAsync(clientId, ct);
        return result.IsSuccess ? Ok(result.Value) : result.Error!.ToProblem();
    }

    [HttpPost]
    [EnableRateLimiting(RateLimits.Uploads)]
    [RequestSizeLimit(RequestLimit)]
    [EndpointSummary("Upload a document")]
    [EndpointDescription("Stores a PDF, PNG, JPG, DOCX or XLSX file of up to 10 MB. The content must match the file extension.")]
    [ProducesResponseType<DocumentDto>(StatusCodes.Status201Created, Description = "The document was stored.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, Description = "The file is missing, too large or of a type that is not allowed.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, Description = "The client does not exist.")]
    public async Task<ActionResult<DocumentDto>> Upload(
        [Description("Client identifier.")] Guid clientId, [Description("File to upload.")] IFormFile file, [FromServices] UploadDocument uploadDocument, CancellationToken ct)
    {
        await using var content = file.OpenReadStream();
        var result = await uploadDocument.HandleAsync(clientId, file.FileName, content, ct);

        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : result.Error!.ToProblem();
    }

    [HttpPost("{id:guid}/download-link")]
    [EndpointSummary("Create a download link")]
    [EndpointDescription("Creates a temporary link to download the file directly from the storage. The request is recorded in the audit trail.")]
    [ProducesResponseType<DownloadLink>(StatusCodes.Status200OK, Description = "The temporary link.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, Description = "The document does not exist.")]
    public async Task<ActionResult<DownloadLink>> CreateDownloadLink(
        [Description("Client identifier.")] Guid clientId, [Description("Document identifier.")] Guid id, [FromServices] GetDocumentDownloadLink getLink, CancellationToken ct)
    {
        var result = await getLink.HandleAsync(clientId, id, ct);
        return result.IsSuccess ? result.Value : result.Error!.ToProblem();
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete a document")]
    [EndpointDescription("Soft deletes a document. Restricted to administrators and to the user who uploaded it.")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "The document was deleted.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "The current user is neither the uploader nor an administrator.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, Description = "The document does not exist.")]
    public async Task<ActionResult> Delete(
        [Description("Client identifier.")] Guid clientId, [Description("Document identifier.")] Guid id, [FromServices] DeleteDocument deleteDocument, CancellationToken ct)
    {
        var result = await deleteDocument.HandleAsync(clientId, id, ct);
        return result.IsSuccess ? NoContent() : result.Error!.ToProblem();
    }
}
