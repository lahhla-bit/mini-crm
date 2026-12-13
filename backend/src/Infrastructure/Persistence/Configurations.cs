using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniCrm.Domain.Auditing;
using MiniCrm.Domain.Clients;
using MiniCrm.Domain.Documents;
using MiniCrm.Infrastructure.Identity;

namespace MiniCrm.Infrastructure.Persistence;

internal sealed class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    private const string NotDeleted = "\"DeletedAt\" IS NULL";

    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Name).HasMaxLength(Client.NameMaxLength);
        builder.Property(c => c.Notes).HasMaxLength(Client.NotesMaxLength);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.Version).IsConcurrencyToken();
        builder.HasQueryFilter(c => c.DeletedAt == null);
        builder.HasIndex(c => c.Name);

        builder.OwnsOne(c => c.Email, email =>
        {
            email.Property(e => e.Value).HasColumnName("Email").HasMaxLength(Email.MaxLength);
            email.HasIndex(e => e.Value).IsUnique().HasFilter(NotDeleted);
        });

        builder.OwnsOne(c => c.Phone, phone =>
        {
            phone.Property(p => p.Value).HasColumnName("Phone").HasMaxLength(PhoneNumber.MaxDigits);
            phone.Property(p => p.Country).HasColumnName("PhoneCountry").HasConversion<string>().HasMaxLength(20);
        });

        builder.OwnsOne(c => c.TaxId, taxId =>
        {
            taxId.Property(t => t.Value).HasColumnName("TaxId").HasMaxLength(14);
            taxId.HasIndex(t => t.Value).IsUnique().HasFilter(NotDeleted);
        });
    }
}

internal sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.FileName).HasMaxLength(Document.FileNameMaxLength);
        builder.Property(d => d.ContentType).HasMaxLength(100);
        builder.Property(d => d.StorageKey).HasMaxLength(100);
        builder.HasQueryFilter(d => d.DeletedAt == null);
        builder.HasIndex(d => d.ClientId);
        builder.HasOne<Client>().WithMany().HasForeignKey(d => d.ClientId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(d => d.UploadedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.Action).HasConversion<string>().HasMaxLength(40);
        builder.Property(a => a.UserEmail).HasMaxLength(AuditEntry.UserEmailMaxLength);
        builder.HasIndex(a => a.OccurredAt);
    }
}
