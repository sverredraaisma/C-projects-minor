namespace Recepten.Service.Models;

public class Keuken
{
    public int? Id { get; set; }
    public string Naam { get; set; } = null!;
    public virtual ICollection<Recept> Recepten { get; set; } = null!;
}