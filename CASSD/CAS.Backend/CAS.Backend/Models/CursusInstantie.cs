using System.ComponentModel.DataAnnotations;

namespace CAS.Backend.Models;

public class CursusInstantie
{
    public Guid Id { get; set; }
    
    [RegularExpression(@"^\d{2}/\d{2}/\d{4}$")]
    public required string Datum { get; set; }
    
    public virtual required Cursus Cursus { get; set; }
    
    public virtual IEnumerable<Cursist> Cursisten { get; set; } = new List<Cursist>();
}