using EntityFramework_CodeFirst.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFramework_CodeFirst.ModelMappings;

public class IngrediëntConfiguration : IEntityTypeConfiguration<Ingrediënt>
{
    public void Configure(EntityTypeBuilder<Ingrediënt> builder)
    {
        builder.ToTable("ingrediënten");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnType("bigint");
        builder.Property(i => i.Naam).IsRequired().HasMaxLength(200);
        builder.Property(i => i.Hoeveelheid);
        builder.Property(i => i.Eenheid).IsRequired();
        builder.Property(i => i.ReceptNummer).IsRequired();
        builder.HasOne(i => i.Recept)
            .WithMany(r => r.Ingrediënten)
            .HasForeignKey(i => i.ReceptNummer)
            .IsRequired();
    }
}