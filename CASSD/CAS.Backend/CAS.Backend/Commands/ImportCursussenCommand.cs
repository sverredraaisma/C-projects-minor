namespace CAS.Backend.Commands;

public record ImportCursussenCommand(IFormFile File, DateOnly StartDate, DateOnly EndDate);