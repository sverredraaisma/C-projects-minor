using EntityFramework_CodeFirst.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFramework_CodeFirst.ModelMappings;

public class KeukenConfiguration : IEntityTypeConfiguration<Keuken>
{
    public void Configure(EntityTypeBuilder<Keuken> builder)
    {
        builder.ToTable("keuken");
        builder.HasKey(k => k.Id);
        builder.Property(k => k.Id);
        builder.HasIndex(k => k.Naam).IsUnique();
        builder.Property(k => k.Naam).IsRequired().HasMaxLength(50);
        builder.HasMany(k => k.Recepten)
            .WithOne(r => r.Keuken)
            .HasForeignKey(r => r.KeukenId)
            .IsRequired();
    }
}