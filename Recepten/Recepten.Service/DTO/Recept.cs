namespace Recepten.Service.DTO;

public class Recept
{
    public long? ReceptNummer { get; set; }
    public string Naam { get; set; } = null!;
    public Keuken? Keuken { get; set; }
    public ICollection<Ingrediënt> Ingrediënten { get; set; } = null!;
}