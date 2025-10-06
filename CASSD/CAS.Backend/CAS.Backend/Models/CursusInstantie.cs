namespace CAS.Backend.Models;

public class CursusInstantie
{
    public Guid Id { get; set; }
    
    public required DateOnly Datum { get; set; }
    
    public virtual required Cursus Cursus { get; set; }
    
    public virtual IEnumerable<Cursist> Cursisten { get; set; } = new List<Cursist>();
}