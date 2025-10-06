using CAS.Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAS.Backend.EFMappings;

public class CursusInstantieConfiguration : IEntityTypeConfiguration<CursusInstantie>
{
    public void Configure(EntityTypeBuilder<CursusInstantie> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Datum).HasMaxLength(10);
        builder.HasMany(c => c.Cursisten).WithMany(c => c.CursusInstanties);
        builder.HasOne(c => c.Cursus).WithMany(c => c.CursusInstanties);
    }
}