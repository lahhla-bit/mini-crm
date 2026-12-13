using System.ComponentModel;
using FluentValidation;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Clients;

namespace MiniCrm.Application.Clients;

[Description("Data used to create or update a client.")]
public sealed record ClientRequest(
    [property: Description("Full name or company name, up to 150 characters.")] string Name,
    [property: Description("E-mail address. Required when no phone number is given. Unique among clients.")] string? Email,
    [property: Description("Phone number. Required when no e-mail is given. Formatting characters are accepted and removed.")] string? Phone,
    [property: Description("Brazilian CPF or CNPJ, including the alphanumeric CNPJ. Unique among clients.")] string? TaxId,
    [property: Description("Stage of the relationship with the client.")] ClientStatus Status,
    [property: Description("Free text, up to 2000 characters.")] string? Notes,
    [property: Description("Country that defines the phone format. Defaults to Brazil.")] PhoneCountry? PhoneCountry = null,
    [property: Description("Version returned when the client was read. Required on update and ignored on creation.")] int? Version = null)
{
    public ClientDetails ToDetails() => new(
        Name,
        string.IsNullOrWhiteSpace(Email) ? null : Domain.Clients.Email.Create(Email),
        string.IsNullOrWhiteSpace(Phone) ? null : PhoneNumber.Create(Phone, PhoneCountry ?? Domain.Clients.PhoneCountry.Brazil),
        string.IsNullOrWhiteSpace(TaxId) ? null : Domain.Clients.TaxId.Create(TaxId),
        Status,
        Notes);
}

[Description("A client.")]
public sealed record ClientDto(
    [property: Description("Client identifier.")] Guid Id,
    [property: Description("Full name or company name.")] string Name,
    [property: Description("E-mail address, in lower case.")] string? Email,
    [property: Description("Phone number, digits only.")] string? Phone,
    [property: Description("CPF or CNPJ, without formatting characters.")] string? TaxId,
    [property: Description("Stage of the relationship with the client.")] ClientStatus Status,
    [property: Description("Free text.")] string? Notes,
    [property: Description("Creation date and time, in UTC.")] DateTime CreatedAt,
    [property: Description("Date and time of the last update, in UTC. Null when never updated.")] DateTime? UpdatedAt,
    [property: Description("Country of the phone number. Null when there is no phone number.")] PhoneCountry? PhoneCountry,
    [property: Description("Number that increases on every change. Send it back when updating.")] int Version)
{
    public static ClientDto From(Client client) => new(
        client.Id,
        client.Name,
        client.Email?.Value,
        client.Phone?.Value,
        client.TaxId?.Value,
        client.Status,
        client.Notes,
        client.CreatedAt,
        client.UpdatedAt,
        client.Phone?.Country,
        client.Version);
}

public sealed class ClientRequestValidator : AbstractValidator<ClientRequest>
{
    public ClientRequestValidator()
    {
        RuleFor(r => r.Name).NotEmpty().MaximumLength(Client.NameMaxLength).NoNullCharacters();
        RuleFor(r => r.Notes).MaximumLength(Client.NotesMaxLength).NoNullCharacters();
        RuleFor(r => r.Status).IsInEnum();
        RuleFor(r => r.PhoneCountry).IsInEnum();

        RuleFor(r => r.Email)
            .Must(Email.IsValid)
            .WithMessage("The e-mail address is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(r.Email));

        RuleFor(r => r.Email)
            .NotEmpty()
            .WithMessage("An e-mail or phone number is required.")
            .When(r => string.IsNullOrWhiteSpace(r.Phone));

        RuleFor(r => r.Phone)
            .Must((request, phone) => PhoneNumber.IsValid(phone, request.PhoneCountry ?? Domain.Clients.PhoneCountry.Brazil))
            .WithMessage("The phone number is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(r.Phone));

        RuleFor(r => r.TaxId)
            .Must(TaxId.IsValid)
            .WithMessage("The CPF or CNPJ is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(r.TaxId));
    }
}

internal static class ClientErrors
{
    public static readonly Error VersionRequired =
        new(ErrorType.Validation, "client.version.required", "The client version is required.");

    public static readonly Error Changed =
        new(ErrorType.Conflict, "record.changed", "The record was changed by another user.");

    public static readonly Error NotFound =
        new(ErrorType.NotFound, "client.notFound", "Client not found.");

    public static readonly Error EmailInUse =
        new(ErrorType.Conflict, "client.email.duplicate", "Another client already uses this e-mail.");

    public static readonly Error TaxIdInUse =
        new(ErrorType.Conflict, "client.taxId.duplicate", "Another client already uses this CPF or CNPJ.");
}
