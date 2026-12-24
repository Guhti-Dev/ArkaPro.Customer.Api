using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ArkaPro.Customer.Domain.Entity.Address;

namespace ArkaPro.Customer.Infrastructure.Persistence.Configurations;

public class PersonAddressConfiguration : IEntityTypeConfiguration<PersonAddress>
{
    public void Configure(EntityTypeBuilder<PersonAddress> builder)
    {
        builder.HasKey(pa => new { pa.PersonId, pa.AddressId });
        builder.Property(pa => pa.CreatedAt).IsRequired();
        builder.HasOne(pa => pa.Person)
               .WithMany(p => p.PersonAddresses)
               .HasForeignKey(pa => pa.PersonId)
               .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(pa => pa.Address)
               .WithMany()
               .HasForeignKey(pa => pa.AddressId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
