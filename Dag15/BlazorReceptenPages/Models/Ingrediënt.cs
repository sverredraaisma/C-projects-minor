namespace BlazorReceptenPages.Models;

public class Ingrediënt
{
    public string Naam { get; set; }
    public int? Hoeveelheid { get; set; }
    public string Eenheid { get; set; }
    public virtual Recept Recept { get; set; }
}