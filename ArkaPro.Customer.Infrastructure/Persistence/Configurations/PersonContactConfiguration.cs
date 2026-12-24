using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ArkaPro.Customer.Domain.Entity.Contact;

namespace ArkaPro.Customer.Infrastructure.Persistence.Configurations;

public class PersonContactConfiguration : IEntityTypeConfiguration<PersonContact>
{
    public void Configure(EntityTypeBuilder<PersonContact> builder)
    {
        builder.HasKey(pc => new { pc.PersonId, pc.ContactId });
        builder.Property(pc => pc.CreatedAt).IsRequired();

        builder.HasOne(pc => pc.Person)
               .WithMany(p => p.PersonContacts)
               .HasForeignKey(pc => pc.PersonId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pc => pc.Contact)
               .WithMany()
               .HasForeignKey(pc => pc.ContactId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
