namespace BlazorReceptenPages.Models;

public class Keuken
{
    public string Naam { get; set; }
    public virtual ICollection<Recept> Recepten { get; set; }
}