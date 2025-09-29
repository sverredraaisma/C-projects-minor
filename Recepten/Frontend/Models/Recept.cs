namespace Frontend.Models;

public class Recept
{
    public long Id { get; set; }
    public string Naam { get; set; } = null!;
    public Keuken? Keuken { get; set; }
    
    public ICollection<Ingrediënt>? Ingrediënten { get; set; }
}