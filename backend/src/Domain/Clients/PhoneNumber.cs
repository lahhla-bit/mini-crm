using MiniCrm.Domain.Common;

namespace MiniCrm.Domain.Clients;

public sealed record PhoneNumber
{
    public const int MaxDigits = 11;

    private PhoneNumber(string value, PhoneCountry country)
    {
        Value = value;
        Country = country;
    }

    public string Value { get; private set; }

    public PhoneCountry Country { get; private set; }

    public static bool IsValid(string? input, PhoneCountry country)
    {
        if (input is null || input.Any(c => !char.IsAsciiDigit(c) && !"()- .".Contains(c)))
            return false;

        var digits = input.Count(char.IsAsciiDigit);

        return country switch
        {
            PhoneCountry.Brazil => digits is 10 or MaxDigits,
            PhoneCountry.UnitedStates => digits is 10,
            _ => false,
        };
    }

    public static PhoneNumber Create(string input, PhoneCountry country) =>
        IsValid(input, country)
            ? new PhoneNumber(new string([.. input.Where(char.IsAsciiDigit)]), country)
            : throw new DomainException("client.phone.invalid", "The phone number is invalid.");

    public override string ToString() => Value;
}
