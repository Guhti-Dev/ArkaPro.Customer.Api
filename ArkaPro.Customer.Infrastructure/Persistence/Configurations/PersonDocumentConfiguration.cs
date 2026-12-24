using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ArkaPro.Customer.Domain.Entity.Document;

namespace ArkaPro.Customer.Infrastructure.Persistence.Configurations;

public class PersonDocumentConfiguration : IEntityTypeConfiguration<PersonDocument>
{
    public void Configure(EntityTypeBuilder<PersonDocument> builder)
    {
        builder.HasKey(pd => new { pd.PersonId, pd.DocumentId });
        builder.Property(pd => pd.CreatedAt).IsRequired();

        builder.HasOne(pd => pd.Person)
               .WithMany(p => p.PersonDocuments)
               .HasForeignKey(pd => pd.PersonId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pd => pd.Document)
               .WithMany()
               .HasForeignKey(pd => pd.DocumentId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
