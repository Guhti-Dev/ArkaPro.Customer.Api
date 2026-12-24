using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ArkaPro.Customer.Domain.Entity.Client;

namespace ArkaPro.Customer.Infrastructure.Persistence.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Status).IsRequired().HasConversion<string>().HasMaxLength(50);
        builder.Property(c => c.IsActive).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();
        builder.HasIndex(c => c.PersonId);
        builder.HasIndex(c => c.BusinessId);
        builder.HasOne(c => c.Person)
               .WithMany(p => p.Clients)
               .HasForeignKey(c => c.PersonId)
               .OnDelete(DeleteBehavior.Restrict);
        // Empresa vive no ArkaPro.Business.Api: só o código, sem FK
    }
}
