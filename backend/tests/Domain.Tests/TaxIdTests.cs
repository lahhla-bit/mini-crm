using MiniCrm.Domain.Clients;
using MiniCrm.Domain.Common;

namespace MiniCrm.Domain.Tests;

public sealed class TaxIdTests
{
    [Theory]
    [InlineData("529.982.247-25", "52998224725")]
    [InlineData("11.222.333/0001-81", "11222333000181")]
    [InlineData("12.ABC.345/01DE-35", "12ABC34501DE35")]
    [InlineData("12.abc.345/01de-35", "12ABC34501DE35")]
    public void Accepts_and_normalizes_valid_documents(string input, string expected) =>
        Assert.Equal(expected, TaxId.Create(input).Value);

    [Theory]
    [InlineData("529.982.247-24")]
    [InlineData("11.222.333/0001-80")]
    [InlineData("111.111.111-11")]
    [InlineData("123")]
    [InlineData("abc.def.ghi-jk")]
    public void Rejects_invalid_documents(string input) =>
        Assert.Throws<DomainException>(() => TaxId.Create(input));
}
