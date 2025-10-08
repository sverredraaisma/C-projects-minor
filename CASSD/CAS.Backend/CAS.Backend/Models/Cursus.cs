using System.ComponentModel.DataAnnotations;

namespace CAS.Backend.Models;

public class Cursus
{
    public Guid Id { get; set; }
    
    [Range(1, 5)]
    public int Duur { get; set; }
    
    [StringLength(300)]
    public required string Titel { get; set; }

    [StringLength(10)]
    public required string Code { get; set; }
    
    public virtual IEnumerable<CursusInstantie> CursusInstanties { get; set; } = new List<CursusInstantie>();
}