using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class DocumentCertification
{
    [StringLength(7)]
    public required string Id { get; set; }
    public required string FullName { get; set; }
    public required Institiute Institute { get; set; }
    public required DateTime IssuedOn { get; set; }
    public required DateTime ExpiresOn { get; set; }
    public required bool IsValid { get; set; }
}