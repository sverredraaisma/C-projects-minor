namespace CAS.Frontend.Models;

public class CursusInstantie
{
    public int Duur { get; set; }
    public required string Titel { get; set; }
    public required string Code { get; set; }
    public required DateOnly Datum { get; set; }
}