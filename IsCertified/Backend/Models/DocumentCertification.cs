using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class DocumentCertification
{
    [StringLength(7)]
    public required string Id { get; set; }
    [StringLength(255)]
    public required string FullName { get; set; }
    public required DateOnly IssuedOn { get; set; }
    public required DateOnly ExpiresOn { get; set; }
    public required bool IsValid { get; set; }
    [StringLength(100)]
    public required string FileName { get; set; }
}