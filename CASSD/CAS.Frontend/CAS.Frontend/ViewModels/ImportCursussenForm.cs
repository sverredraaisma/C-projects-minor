using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Forms;

namespace CAS.Frontend.ViewModels;

public class ImportCursussenForm
{
    [Required(ErrorMessage = "Bestand is verplicht")]
    public IBrowserFile? File { get; set; }
    
    [Required(ErrorMessage = "Startdatum is verplicht")]
    [DataType(DataType.Date, ErrorMessage = "Einddatum moet een datum zijn")]
    public DateOnly StartDate { get; set; }
    
    [Required(ErrorMessage = "Einddatum is verplicht")]
    public DateOnly EndDate { get; set; }
}