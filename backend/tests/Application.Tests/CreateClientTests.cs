using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Clients;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;
using MiniCrm.Domain.Clients;
using NSubstitute;

namespace MiniCrm.Application.Tests;

public sealed class CreateClientTests
{
    private readonly IClientRepository _clients = Substitute.For<IClientRepository>();
    private readonly IAuditRepository _audit = Substitute.For<IAuditRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    private static readonly ClientRequest Request =
        new("Ana Souza", "ana@example.com", null, null, ClientStatus.Lead, null);

    private CreateClient UseCase()
    {
        var user = Substitute.For<ICurrentUser>();
        user.Email.Returns("user@example.com");

        return new CreateClient(
            new ClientRequestValidator(),
            new ClientDuplicateCheck(_clients),
            _clients,
            user,
            new AuditTrail(_audit, user, TimeProvider.System),
            _unitOfWork,
            TimeProvider.System);
    }

    [Fact]
    public async Task Saves_the_client_and_audits_it()
    {
        var result = await UseCase().HandleAsync(Request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        _clients.Received(1).Add(Arg.Is<Client>(c => c.Name == "Ana Souza"));
        _audit.Received(1).Add(Arg.Is<AuditEntry>(a => a.Action == AuditAction.ClientCreated));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Rejects_a_duplicate_email()
    {
        _clients.EmailInUseAsync(Arg.Any<Email>(), null, Arg.Any<CancellationToken>()).Returns(true);

        var result = await UseCase().HandleAsync(Request, CancellationToken.None);

        Assert.Equal("client.email.duplicate", result.Error!.Code);
        _clients.DidNotReceive().Add(Arg.Any<Client>());
    }

    [Fact]
    public async Task Reports_validation_errors_by_field()
    {
        var result = await UseCase().HandleAsync(Request with { Email = "invalid" }, CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
        Assert.Contains("Email", result.Error.Details!.Keys);
    }
}
