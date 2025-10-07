namespace CAS.Frontend.Models;

public record ImportResult(
    int CursussenAdded, 
    int CursusInstantiesAdded, 
    int Duplicates);