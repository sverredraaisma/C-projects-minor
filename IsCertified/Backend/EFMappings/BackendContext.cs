using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.EFMappings;

public class BackendContext(DbContextOptions<BackendContext> options) : DbContext(options)
{
    public DbSet<DocumentCertification> DocumentCertifications { get; set; }
    public DbSet<KeyPair> KeyPairs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new DocumentCertificationConfiguration());
        modelBuilder.ApplyConfiguration(new KeyPairConfiguration());
    }
}