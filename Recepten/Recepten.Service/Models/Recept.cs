namespace Recepten.Service.Models;

public class Recept
{
    public long? ReceptNummer { get; set; }
    public string Naam { get; set; } = null!;
    public virtual Keuken? Keuken { get; set; }
    public int? KeukenId { get; set; }
    public virtual ICollection<Ingrediënt> Ingrediënten { get; set; } = null!;
}