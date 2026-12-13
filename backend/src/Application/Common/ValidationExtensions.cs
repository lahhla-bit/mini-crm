using FluentValidation;

namespace MiniCrm.Application.Common;

internal static class ValidationExtensions
{
    public static IRuleBuilderOptions<T, string?> NoNullCharacters<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(text => text?.Contains('\0') != true).WithMessage("The text contains invalid characters.");

    public static async Task<Error?> CheckAsync<T>(this IValidator<T> validator, T instance, CancellationToken ct)
    {
        var result = await validator.ValidateAsync(instance, ct);

        return result.IsValid
            ? null
            : new Error(ErrorType.Validation, "validation.failed", "One or more fields are invalid.", result.ToDictionary());
    }
}
