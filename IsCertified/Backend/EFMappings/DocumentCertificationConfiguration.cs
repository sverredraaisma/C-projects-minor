using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.EFMappings;

public class DocumentCertificationConfiguration : IEntityTypeConfiguration<DocumentCertification>
{
    public void Configure(EntityTypeBuilder<DocumentCertification> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasMaxLength(7);
        builder.Property(d => d.FullName).HasMaxLength(255);
    }
}