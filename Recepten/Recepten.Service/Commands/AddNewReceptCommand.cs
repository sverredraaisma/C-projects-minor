using System.ComponentModel.DataAnnotations;

namespace Recepten.Service.Commands;

public record AddNewReceptCommand(
    [StringLength(200)]
    string Naam,
    [StringLength(50)]
    string Keuken);