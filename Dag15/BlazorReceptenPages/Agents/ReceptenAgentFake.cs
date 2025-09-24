using BlazorReceptenPages.Models;

namespace BlazorReceptenPages.Agents;

public class ReceptenAgentFake : IReceptenAgent
{
    private List<Recept> _recepten;

    public ReceptenAgentFake()
    {
        var italiaans = new Keuken { Naam = "Italiaans" };
        var frans = new Keuken { Naam = "Frans" };
        _recepten = [
            new() { Id = 1001, Naam = "Spaghetti Bolognese",  Keuken = italiaans, Ingrediënten = [] },
            new() { Id = 1002, Naam = "Salade Niçoise", Keuken = frans, Ingrediënten = [] },
        ];
    }

    public IEnumerable<Recept> GetAllRecepten() => _recepten;
}