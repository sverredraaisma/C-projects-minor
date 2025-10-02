using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recepten.Service.Models;

namespace Recepten.Service.EFMappings;

public class ReceptConfiguration : IEntityTypeConfiguration<Recept>
{
    
    public void Configure(EntityTypeBuilder<Recept> builder)
    {
        builder.ToTable("recepten");
        builder.HasKey(r => r.ReceptNummer);
        builder.Property(r => r.ReceptNummer);
        builder.Property(r => r.Naam).IsRequired().HasMaxLength(200);
        builder.Property(r => r.ReceptNummer).IsRequired();
        builder.Property(r => r.KeukenId).IsRequired().HasColumnName("keuken_id");
        
        builder.HasMany(r => r.Ingrediënten)
            .WithOne(i => i.Recept)
            .HasForeignKey(i => i.ReceptNummer)
            .IsRequired();
        
        builder.HasOne(r => r.Keuken)
            .WithMany(k => k.Recepten)
            .HasForeignKey(r => r.KeukenId)
            .IsRequired();
    }
}