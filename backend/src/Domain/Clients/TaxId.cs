using MiniCrm.Domain.Common;

namespace MiniCrm.Domain.Clients;

public sealed record TaxId
{
    private const int CpfLength = 11;
    private const int CnpjLength = 14;

    private TaxId(string value) => Value = value;

    public string Value { get; private set; }

    public static bool IsValid(string? input)
    {
        if (input is null)
            return false;

        var value = Normalize(input);

        if (value.Distinct().Count() == 1)
            return false;

        return value.Length switch
        {
            CpfLength => value.All(char.IsAsciiDigit) && HasValidCheckDigits(value, maxWeight: 11),
            CnpjLength => value.All(char.IsAsciiLetterOrDigit)
                && value[^2..].All(char.IsAsciiDigit)
                && HasValidCheckDigits(value, maxWeight: 9),
            _ => false,
        };
    }

    public static TaxId Create(string input) =>
        IsValid(input)
            ? new TaxId(Normalize(input))
            : throw new DomainException("client.taxId.invalid", "The CPF or CNPJ is invalid.");

    public override string ToString() => Value;

    private static string Normalize(string input) =>
        new([.. input.Where(c => !".-/ ".Contains(c)).Select(char.ToUpperInvariant)]);

    private static bool HasValidCheckDigits(string value, int maxWeight) =>
        CheckDigit(value.AsSpan(0, value.Length - 2), maxWeight) == value[^2] - '0'
        && CheckDigit(value.AsSpan(0, value.Length - 1), maxWeight) == value[^1] - '0';

    private static int CheckDigit(ReadOnlySpan<char> digits, int maxWeight)
    {
        var sum = 0;
        var weight = 2;

        for (var i = digits.Length - 1; i >= 0; i--)
        {
            sum += (digits[i] - '0') * weight;
            weight = weight == maxWeight ? 2 : weight + 1;
        }

        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
