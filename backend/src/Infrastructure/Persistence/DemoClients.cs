using MiniCrm.Domain.Clients;

namespace MiniCrm.Infrastructure.Persistence;

internal static class DemoClients
{
    public static readonly IReadOnlyList<ClientDetails> All =
    [
        Create("Acme Bakery", "contact@acme-bakery.example.com", "1130000001", ClientStatus.Active, "11222333000181", "Prefers contact in the morning."),
        Create("Alice Martins", "alice.martins@example.com", "11900000002", ClientStatus.Active, "52998224725"),
        Create("Blue Harbor Logistics", "ops@blue-harbor.example.com", "4155550103", ClientStatus.Active, country: PhoneCountry.UnitedStates),
        Create("Bright Dental Clinic", "hello@bright-dental.example.com", "2130000004", ClientStatus.Lead, notes: "Asked for a proposal."),
        Create("Carlos Nunes", "carlos.nunes@example.com", "21900000005", ClientStatus.Lead),
        Create("Cedar Law Office", "office@cedar-law.example.com", "3130000006", ClientStatus.Active),
        Create("Daniel Brooks", "daniel.brooks@example.com", "2125550107", ClientStatus.Inactive, country: PhoneCountry.UnitedStates),
        Create("Evergreen Landscaping", "team@evergreen.example.com", "4130000008", ClientStatus.Active, "12ABC34501DE35", "Uses an alphanumeric CNPJ."),
        Create("Fernanda Rocha", "fernanda.rocha@example.com", null, ClientStatus.Lead),
        Create("Golden Gate Books", "orders@golden-gate-books.example.com", "4155550110", ClientStatus.Active, country: PhoneCountry.UnitedStates),
        Create("Helena Duarte", null, "51900000011", ClientStatus.Inactive, notes: "Contact by phone only."),
        Create("Horizon Architecture", "studio@horizon.example.com", "6130000012", ClientStatus.Lead),
        Create("Marina Azevedo", "marina.azevedo@example.com", "71900000013", ClientStatus.Active),
        Create("Northwind Coffee", "sales@northwind-coffee.example.com", "2065550114", ClientStatus.Active, country: PhoneCountry.UnitedStates),
        Create("Summit Fitness", "info@summit-fitness.example.com", "8130000015", ClientStatus.Inactive),
    ];

    private static ClientDetails Create(
        string name,
        string? email,
        string? phone,
        ClientStatus status,
        string? taxId = null,
        string? notes = null,
        PhoneCountry country = PhoneCountry.Brazil) =>
        new(
            name,
            email is null ? null : Email.Create(email),
            phone is null ? null : PhoneNumber.Create(phone, country),
            taxId is null ? null : TaxId.Create(taxId),
            status,
            notes);
}
