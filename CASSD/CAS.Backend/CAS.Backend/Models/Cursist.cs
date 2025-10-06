using System.ComponentModel.DataAnnotations;

namespace CAS.Backend.Models;

public abstract class Cursist
{
    public Guid Id { get; set; }
    
    [StringLength(200)]
    public required string Voornaam { get; set; }
    
    [StringLength(200)]
    public required string Achternaam { get; set; }
    
    public virtual IEnumerable<CursusInstantie> CursusInstanties { get; set; } = new List<CursusInstantie>();
}