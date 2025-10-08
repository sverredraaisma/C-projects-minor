namespace CAS.Backend.DTO;

public record ImportResult(
    int CursussenAdded, 
    int CursusInstantiesAdded, 
    int Duplicates);