using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArkaPro.Customer.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<Domain.Entity.User.User>
{
    public void Configure(EntityTypeBuilder<Domain.Entity.User.User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.IsActive).IsRequired();
        builder.Property(u => u.CreatedAt).IsRequired();
    }
}
