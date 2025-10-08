using CAS.Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAS.Backend.EFMappings;

public class CursistConfiguration: IEntityTypeConfiguration<Cursist>
{
    public void Configure(EntityTypeBuilder<Cursist> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Voornaam).HasMaxLength(200);
        builder.Property(c => c.Achternaam).HasMaxLength(200);
        builder.HasMany(c => c.CursusInstanties).WithMany(c => c.Cursisten);
    }
}