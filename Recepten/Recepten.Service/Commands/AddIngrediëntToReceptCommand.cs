using System.ComponentModel.DataAnnotations;

namespace Recepten.Service.Commands;

public record AddIngrediëntToReceptCommand(
    [StringLength(200)]
    string Naam,
    string Eenheid,
    int? Hoeveelheid,
    long ReceptNummer
    );