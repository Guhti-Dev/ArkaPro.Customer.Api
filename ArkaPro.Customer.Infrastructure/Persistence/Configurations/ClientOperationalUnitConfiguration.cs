using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ArkaPro.Customer.Domain.Entity.Client;

namespace ArkaPro.Customer.Infrastructure.Persistence.Configurations;

public class ClientOperationalUnitConfiguration : IEntityTypeConfiguration<ClientOperationalUnit>
{
    public void Configure(EntityTypeBuilder<ClientOperationalUnit> builder)
    {
        builder.HasKey(cou => new { cou.ClientId, cou.OperationalUnitId });
        builder.Property(cou => cou.CreatedAt).IsRequired();
        builder.HasIndex(cou => new { cou.ClientId, cou.OperationalUnitId }).IsUnique();
        builder.HasOne(cou => cou.Client)
               .WithMany(c => c.OperationalUnits)
               .HasForeignKey(cou => cou.ClientId)
               .OnDelete(DeleteBehavior.Cascade);
        // Unidade vive no ArkaPro.Business.Api: só o código, sem FK
        builder.HasIndex(cou => cou.OperationalUnitId);
    }
}
