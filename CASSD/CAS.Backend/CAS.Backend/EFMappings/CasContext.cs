using CAS.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace CAS.Backend.EFMappings;

public class CasContext(DbContextOptions<CasContext> options) : DbContext(options)
{
    public DbSet<Bedrijfsmedewerker> Bedrijfsmedewerkers { get; set; }
    public DbSet<Cursus> Cursussen { get; set; }
    public DbSet<CursusInstantie> CursusInstanties { get; set; }
    public DbSet<Particulier> Particulieren { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new BedrijfsmedewerkerConfiguration());
        modelBuilder.ApplyConfiguration(new CursistConfiguration());
        modelBuilder.ApplyConfiguration(new CursusConfiguration());
        modelBuilder.ApplyConfiguration(new CursusInstantieConfiguration());
        modelBuilder.ApplyConfiguration(new ParticulierConfiguration());
    }
}