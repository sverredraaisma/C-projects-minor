namespace BlazorReceptenPages.Models;

public class Recept
{
    public long Id { get; set; }
    public string Naam { get; set; }
    public Keuken? Keuken { get; set; }
    
    public ICollection<Ingrediënt>? Ingrediënten { get; set; }
}