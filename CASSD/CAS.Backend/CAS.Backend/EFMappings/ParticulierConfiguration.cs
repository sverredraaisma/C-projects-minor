using CAS.Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAS.Backend.EFMappings;

public class ParticulierConfiguration: IEntityTypeConfiguration<Particulier>
{
    public void Configure(EntityTypeBuilder<Particulier> builder)
    {
        builder.Property(p => p.Straatnaam).HasMaxLength(200);
        builder.Property(p => p.Huisnummer).HasMaxLength(6);
        builder.Property(p => p.Postcode).HasMaxLength(7);
        builder.Property(p => p.Woonplaats).HasMaxLength(100);
        builder.Property(p => p.Rekeningnummer).HasMaxLength(34);
    }
}