using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFramework_CodeFirst.Models;

// [Table("keuken")]
public class Keuken
{
    // [Key]
    public int? Id { get; set; }
    // [MaxLength(50)]
    // [Required]
    public string Naam { get; set; }
    
    public virtual ICollection<Recept> Recepten { get; set; }
}