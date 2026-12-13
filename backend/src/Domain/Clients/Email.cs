using System.Text.RegularExpressions;
using MiniCrm.Domain.Common;

namespace MiniCrm.Domain.Clients;

public sealed partial record Email
{
    public const int MaxLength = 254;

    private Email(string value) => Value = value;

    public string Value { get; private set; }

    public static bool IsValid(string? input) =>
        input is not null && input.Trim().Length <= MaxLength && Pattern().IsMatch(input.Trim());

    public static Email Create(string input) =>
        IsValid(input)
            ? new Email(input.Trim().ToLowerInvariant())
            : throw new DomainException("client.email.invalid", "The e-mail address is invalid.");

    public override string ToString() => Value;

    [GeneratedRegex(@"^[^@\s\p{Cc}]+@[^@\s\p{Cc}]+\.[^@\s\p{Cc}]+$")]
    private static partial Regex Pattern();
}
