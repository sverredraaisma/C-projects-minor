namespace CAS.Backend.Commands;

public record GetCursusInstantiesWithinDateRangeCommand(DateOnly StartDate, DateOnly EndDate);