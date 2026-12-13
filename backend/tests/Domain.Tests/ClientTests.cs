using MiniCrm.Domain.Clients;
using MiniCrm.Domain.Common;

namespace MiniCrm.Domain.Tests;

public sealed class ClientTests
{
    private static readonly DateTime Now = new(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc);

    private static ClientDetails Details(string name = "Ana Souza", string? email = "ana@example.com") =>
        new(name, email is null ? null : Email.Create(email), null, null, ClientStatus.Lead, null);

    [Fact]
    public void Requires_at_least_one_contact()
    {
        var error = Assert.Throws<DomainException>(() => Client.Create(Details(email: null), Guid.NewGuid(), Now));

        Assert.Equal("client.contact.required", error.Code);
    }

    [Fact]
    public void Requires_a_name() =>
        Assert.Throws<DomainException>(() => Client.Create(Details(name: "  "), Guid.NewGuid(), Now));

    [Fact]
    public void Normalizes_the_email() =>
        Assert.Equal("ana@example.com", Email.Create("  ANA@Example.com ").Value);

    [Fact]
    public void Each_change_increases_the_version()
    {
        var client = Client.Create(Details(), Guid.NewGuid(), Now);
        client.Update(Details(name: "Ana Lima"), Now);

        Assert.Equal(2, client.Version);
    }

    [Fact]
    public void Cannot_change_after_deletion()
    {
        var client = Client.Create(Details(), Guid.NewGuid(), Now);
        client.Delete(Now);

        Assert.Throws<DomainException>(() => client.Update(Details(), Now));
    }
}
