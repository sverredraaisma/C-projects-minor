using EntityFramework_CodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework_CodeFirst;

public class ReceptenContext(DbContextOptions<ReceptenContext> options) : DbContext(options)
{
    public DbSet<Recept> Recepten { get; set; }
}