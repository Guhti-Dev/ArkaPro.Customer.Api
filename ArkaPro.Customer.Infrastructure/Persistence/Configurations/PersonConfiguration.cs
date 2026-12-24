using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ArkaPro.Customer.Domain.Entity.Person;

namespace ArkaPro.Customer.Infrastructure.Persistence.Configurations;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Status).IsRequired().HasConversion<string>().HasMaxLength(50);
        builder.Property(p => p.ProfilePhotoUrl).HasMaxLength(500);
        builder.Property(p => p.CreatedAt).IsRequired();
        builder.Property(p => p.IsDeleted).IsRequired();

        builder.HasOne(p => p.User)
               .WithOne(u => u.Person)
               .HasForeignKey<Domain.Entity.User.User>(u => u.PersonId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
