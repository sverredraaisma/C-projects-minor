namespace CAS.Backend;

public record ImportCursussenCommand(string File, DateOnly StartDate, DateOnly EndDate);