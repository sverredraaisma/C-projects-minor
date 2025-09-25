using System.ComponentModel.DataAnnotations;

namespace BlazorReceptenPages.Models;

public class Ingrediënt
{
    [Required]
    public string Naam { get; set; }
    public int? Hoeveelheid { get; set; }
    [Required]
    public string Eenheid { get; set; }
}