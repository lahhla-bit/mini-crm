namespace MiniCrm.Domain.Clients;

public sealed record ClientDetails(
    string Name,
    Email? Email,
    PhoneNumber? Phone,
    TaxId? TaxId,
    ClientStatus Status,
    string? Notes);
