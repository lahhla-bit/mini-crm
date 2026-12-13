using MiniCrm.Domain.Clients;
using MiniCrm.Domain.Common;

namespace MiniCrm.Domain.Tests;

public sealed class PhoneNumberTests
{
    [Theory]
    [InlineData("(11) 98888-7777", PhoneCountry.Brazil, "11988887777")]
    [InlineData("(11) 3888-7777", PhoneCountry.Brazil, "1138887777")]
    [InlineData("(415) 555-0132", PhoneCountry.UnitedStates, "4155550132")]
    public void Stores_only_the_digits(string input, PhoneCountry country, string expected) =>
        Assert.Equal(expected, PhoneNumber.Create(input, country).Value);

    [Theory]
    [InlineData("98888-7777", PhoneCountry.Brazil)]
    [InlineData("(41) 98555-0132", PhoneCountry.UnitedStates)]
    [InlineData("11 98888-777a", PhoneCountry.Brazil)]
    public void Rejects_numbers_that_do_not_fit_the_country(string input, PhoneCountry country) =>
        Assert.Throws<DomainException>(() => PhoneNumber.Create(input, country));
}
