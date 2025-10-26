using System.ComponentModel.DataAnnotations;

namespace Website.Models.View;

public class DocumentCheckModel
{
    [Required]
    public string? Id { get; set; }
    [Required]
    public string? FullName { get; set; }
    public DateOnly IssuedOn { get; set; }
    public DateOnly ExpiresOn { get; set; }
}