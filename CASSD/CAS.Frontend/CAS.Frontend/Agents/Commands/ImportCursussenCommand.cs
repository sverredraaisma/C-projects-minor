using Microsoft.AspNetCore.Components.Forms;

namespace CAS.Frontend.Agents.Commands;

public record ImportCursussenCommand(
    IBrowserFile File,
    DateOnly StartDate,
    DateOnly EndDate);