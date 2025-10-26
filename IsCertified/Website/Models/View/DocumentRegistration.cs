using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Forms;

namespace Website.Models.View;

public class DocumentRegistration
{
    [Required(ErrorMessage = "Please enter the full name on the document")]
    public string? FullName { get; set; }
    
    public DateOnly IssuedOn { get; set; }
    
    public DateOnly ExpiresOn { get; set; }
    
    [Required(ErrorMessage = "Please upload a document")]
    public IBrowserFile? Document { get; set; }
}