using CAS.Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAS.Backend.EFMappings;

public class CursusConfiguration : IEntityTypeConfiguration<Cursus>
{
    public void Configure(EntityTypeBuilder<Cursus> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Titel).HasMaxLength(200);
        builder.Property(c => c.Duur).IsRequired();
        builder.Property(c => c.Code).HasMaxLength(10);
        builder.HasIndex(c => c.Code).IsUnique();
        builder.HasMany(c => c.CursusInstanties).WithOne(c => c.Cursus);
    }
}