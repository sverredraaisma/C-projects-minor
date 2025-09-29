using System.ComponentModel.DataAnnotations;

namespace Frontend.Models;

public class Ingrediënt
{
    [Required] public string Naam { get; set; } = null!;
    public int? Hoeveelheid { get; set; }
    [Required] public string Eenheid { get; set; } = null!;
}