using System.ComponentModel.DataAnnotations;

namespace Backend.Commands;

public record AddIngrediëntToReceptCommand(
    [StringLength(200)]
    string Naam,
    string Eenheid,
    int? Hoeveelheid,
    long ReceptNummer
    );