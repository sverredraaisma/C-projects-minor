using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.EFMappings;

public class ReceptenContext(DbContextOptions<ReceptenContext> options) : DbContext(options)
{
    public DbSet<Recept> Recepten { get; set; }
    public DbSet<Keuken> Keukens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new ReceptConfiguration());
        modelBuilder.ApplyConfiguration(new KeukenConfiguration());
        modelBuilder.ApplyConfiguration(new IngrediëntConfiguration());
    }
}