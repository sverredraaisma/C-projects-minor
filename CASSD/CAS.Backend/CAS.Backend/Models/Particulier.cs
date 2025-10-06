using System.ComponentModel.DataAnnotations;

namespace CAS.Backend.Models;

public class Particulier : Cursist
{
    [StringLength(200)]
    public required string Straatnaam { get; set; }
    
    [StringLength(6)]
    public required string Huisnummer { get; set; }
    
    [RegularExpression(@"^\d{4} ?(?:[A-Z]{2}|[a-z]{2})$")]
    public required string Postcode { get; set; }
    
    [StringLength(100)]
    public required string Woonplaats { get; set; }
    
    [StringLength(34)]
    public required string Rekeningnummer { get; set; }
}