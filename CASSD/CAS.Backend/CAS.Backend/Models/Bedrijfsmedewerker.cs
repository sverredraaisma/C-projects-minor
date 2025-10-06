using System.ComponentModel.DataAnnotations;

namespace CAS.Backend.Models;

public class Bedrijfsmedewerker : Cursist
{
    [StringLength(200)]
    public required string Bedrijfsnaam { get; set; }
    
    [StringLength(200)]
    public required string Afdeling { get; set; }
    
    [StringLength(30)]
    public required string Offertenummer { get; set; }
}