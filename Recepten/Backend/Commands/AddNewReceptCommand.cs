using System.ComponentModel.DataAnnotations;

namespace Backend.Commands;

public record AddNewReceptCommand(
    [StringLength(200)]
    string Naam,
    [StringLength(50)]
    string Keuken);