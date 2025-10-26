namespace SignatureGeneration;

public class SignatureContent
{
    public required string Id { get; set; }
    public required string FullName { get; set; }
    public required DateOnly IssuedOn { get; set; }
    public required DateOnly ExpiresOn { get; set; }
}