namespace Recepten.Service.DTO;

public class Ingrediënt
{
    public long? Id { get; set; }
    public string Naam { get; set; } = null!;
    public int? Hoeveelheid { get; set; }
    public string Eenheid { get; set; } = null!;
    public long ReceptNummer { get; set; }
}