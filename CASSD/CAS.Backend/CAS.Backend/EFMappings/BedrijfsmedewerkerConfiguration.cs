using CAS.Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAS.Backend.EFMappings;

public class BedrijfsmedewerkerConfiguration : IEntityTypeConfiguration<Bedrijfsmedewerker>
{
    public void Configure(EntityTypeBuilder<Bedrijfsmedewerker> builder)
    {
        builder.Property(b => b.Bedrijfsnaam).HasMaxLength(200);
        builder.Property(b => b.Afdeling).HasMaxLength(200);
        builder.Property(b => b.Offertenummer).HasMaxLength(30);
    }
}