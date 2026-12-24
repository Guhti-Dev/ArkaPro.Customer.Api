using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ArkaPro.Customer.Domain.Entity.Document;

namespace ArkaPro.Customer.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Number).IsRequired().HasMaxLength(50);
        builder.Property(d => d.Type).IsRequired().HasConversion<string>().HasMaxLength(50);
        builder.Property(d => d.IsPrimary).IsRequired();
        builder.Property(d => d.CreatedAt).IsRequired();
    }
}
