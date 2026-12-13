using System.Reflection;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Clients;

namespace MiniCrm.ArchitectureTests;

public sealed class DependencyRuleTests
{
    private static IEnumerable<string> References(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name!);

    [Fact]
    public void Domain_depends_only_on_the_base_library() =>
        Assert.All(
            References(typeof(Client).Assembly),
            name => Assert.StartsWith("System", name));

    [Theory]
    [InlineData("MiniCrm.Infrastructure")]
    [InlineData("MiniCrm.Api")]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Microsoft.AspNetCore")]
    [InlineData("Azure")]
    public void Application_does_not_depend_on_outer_concerns(string forbidden) =>
        Assert.DoesNotContain(
            References(typeof(Result).Assembly),
            name => name.StartsWith(forbidden, StringComparison.Ordinal));
}
