using System.ComponentModel;

namespace MiniCrm.Application.Abstractions;

public interface ICurrentUser
{
    Guid Id { get; }
    string Email { get; }
    bool IsAdmin { get; }
}

public sealed record UserAccount(Guid Id, string Email, string FullName, string Role, string SecurityStamp);

public interface IIdentityService
{
    Task<UserAccount?> CheckCredentialsAsync(string email, string password);
    Task<UserAccount?> FindAsync(Guid id);
    Task EndSessionsAsync(Guid id);
}

public sealed record IssuedToken(string Value, DateTime ExpiresAt);

public interface ITokenIssuer
{
    IssuedToken Issue(UserAccount user);
}

public interface IDocumentStorage
{
    Task UploadAsync(string key, Stream content, string contentType, CancellationToken ct);
    Task<DownloadLink> CreateDownloadLinkAsync(string key, string fileName, CancellationToken ct);
}

[Description("A temporary link to download a document.")]
public sealed record DownloadLink(
    [property: Description("Address of the file. Anyone with the link can use it until it expires.")] Uri Url,
    [property: Description("When the link expires, in UTC.")] DateTime ExpiresAt);
