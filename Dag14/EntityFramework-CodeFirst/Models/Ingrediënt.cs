using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFramework_CodeFirst.Models;

// [Table("ingrediënten")]
public class Ingrediënt
{
    //[Key]
    //[Column(TypeName = "bigint")]
    public long? Id { get; set; }
    
    // [Required]
    // [MaxLength(200)]
    public string Naam { get; set; }
    
    public int? Hoeveelheid { get; set; }
    
    // [Required]
    public string Eenheid { get; set; }
    
    // [ForeignKey(nameof(ReceptNummer))]
    public virtual Recept Recept { get; set; }
    // [Required]
    public long ReceptNummer { get; set; }
}