using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework_CodeFirst.Models;

// [Table("recepten")]
// [Index(nameof(Naam), IsUnique = true)]
public class Recept
{
    // [Key]
    // [Column(TypeName = "bigint")]
    public long? ReceptNummer { get; set; }
    
    // [Required]
    // [MaxLength(200)]
    public string Naam { get; set; }
    
    // [ForeignKey(nameof(KeukenId))]
    public virtual Keuken? Keuken { get; set; }
    // [Column(name:"keuken_id")]
    public int? KeukenId { get; set; }
    
    public virtual ICollection<Ingrediënt> Ingrediënten { get; set; }
}