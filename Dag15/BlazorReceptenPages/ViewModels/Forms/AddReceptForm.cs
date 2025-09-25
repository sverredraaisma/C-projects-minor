using System.ComponentModel.DataAnnotations;

namespace BlazorReceptenPages.ViewModels.Forms;

public class AddReceptForm
{
    [Required]
    [MaxLength(100)]
    public string? Naam { get; set; }
    
    [Required]
    [AllowedValues("Italiaans", "Frans", "Hollands")]
    public string? Keuken { get; set; }
}