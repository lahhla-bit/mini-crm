using System.ComponentModel.DataAnnotations;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.Extensions.Options;
using MiniCrm.Application.Abstractions;

namespace MiniCrm.Infrastructure.Storage;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    [Required]
    public string ConnectionString { get; set; } = string.Empty;

    [Required]
    public string Container { get; set; } = "documents";

    public Uri? PublicEndpoint { get; set; }

    [Range(1, 15)]
    public int LinkLifetimeMinutes { get; set; } = 5;
}

internal sealed class BlobDocumentStorage(IOptions<StorageOptions> options, TimeProvider clock) : IDocumentStorage
{
    private readonly StorageOptions _options = options.Value;

    private BlobContainerClient Container => new(_options.ConnectionString, _options.Container);

    public async Task UploadAsync(string key, Stream content, string contentType, CancellationToken ct)
    {
        var container = Container;
        await container.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: ct);
        await container.GetBlobClient(key).UploadAsync(
            content,
            new BlobUploadOptions { HttpHeaders = new BlobHttpHeaders { ContentType = contentType } },
            ct);
    }

    public Task<DownloadLink> CreateDownloadLinkAsync(string key, string fileName, CancellationToken ct)
    {
        var expiresAt = clock.GetUtcNow().AddMinutes(_options.LinkLifetimeMinutes);
        var sas = new BlobSasBuilder(BlobSasPermissions.Read, expiresAt)
        {
            BlobContainerName = _options.Container,
            BlobName = key,
            Resource = "b",
            ContentDisposition = $"attachment; filename*=UTF-8''{Uri.EscapeDataString(fileName)}",
        };

        var url = Container.GetBlobClient(key).GenerateSasUri(sas);

        return Task.FromResult(new DownloadLink(ToPublicUrl(url), expiresAt.UtcDateTime));
    }

    private Uri ToPublicUrl(Uri url) =>
        _options.PublicEndpoint is null
            ? url
            : new UriBuilder(url)
            {
                Scheme = _options.PublicEndpoint.Scheme,
                Host = _options.PublicEndpoint.Host,
                Port = _options.PublicEndpoint.Port,
            }.Uri;
}
