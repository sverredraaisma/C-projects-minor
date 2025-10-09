namespace CAS.Backend.DTO;

public class CursusInstantieDto
{
    public int Duur { get; set; }
    public required string Titel { get; set; }
    public required string Code { get; set; }
    public required DateOnly Datum { get; set; }
}