namespace Backend.Models;

public class Institiute
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public virtual ICollection<KeyPair> KeyPairs { get; set; } = [];
    public virtual ICollection<DocumentCertification> Certifications { get; set; } = [];
}