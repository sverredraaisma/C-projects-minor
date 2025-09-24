namespace BlazorReceptenPages.Models;

public class Recept
{
    public long Id { get; set; }
    public string Naam { get; set; }
    public virtual Keuken? Keuken { get; set; }
    
    public virtual ICollection<Ingrediënt> Ingrediënten { get; set; }
}