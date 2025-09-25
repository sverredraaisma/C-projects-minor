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
            new Recept
            {
                Id = 1001,
                Naam = "Spaghetti Bolognese",
                Keuken = new Keuken { Naam = "Italiaans" },
                Ingrediënten = [
                    new () { Naam="olijfolie", Hoeveelheid=2, Eenheid="eetlepels"},
                    new () { Naam="ui", Hoeveelheid=1, Eenheid="stuk (gesnipperd)"},
                    new () { Naam="knoflook", Hoeveelheid=2, Eenheid="teentjes (fijngehakt)"},
                    new () { Naam="winterwortel", Hoeveelheid=1, Eenheid="stuk (geraspt of fijngesneden)"},
                    new () { Naam="bleekselderij", Hoeveelheid=2, Eenheid="stengels (fijngesneden)"},
                    new () { Naam="rundergehakt", Hoeveelheid=400, Eenheid="gram"},
                    new () { Naam="tomatenblokjes (uit blik)", Hoeveelheid=400, Eenheid="gram"},
                    new () { Naam="tomatenpuree", Hoeveelheid=2, Eenheid="eetlepels"},
                    new () { Naam="rode wijn", Hoeveelheid=125, Eenheid="milliliter"},
                    new () { Naam="runderbouillon", Hoeveelheid=250, Eenheid="milliliter"},
                    new () { Naam="gedroogde oregano", Hoeveelheid=1, Eenheid="theelepel"},
                    new () { Naam="gedroogde basilicum", Hoeveelheid=1, Eenheid="theelepel"},
                    new () { Naam="zout", Hoeveelheid=2, Eenheid="snufjes"},
                    new () { Naam="peper", Hoeveelheid=null, Eenheid="beetje naar smaak"},
                    new () { Naam="spaghetti", Hoeveelheid=400, Eenheid="gram"},
                    new () { Naam="parmezaanse kaas (geraspt)", Hoeveelheid=50, Eenheid="gram"},
                ],
            },
            new Recept
            {
                Id = 1002,
                Naam = "Salade Niçoise",
                Keuken = new Keuken { Naam = "Frans" },
                Ingrediënten = [
                    new () { Naam = "gemengde sla", Hoeveelheid = 150, Eenheid = "gram" },
                    new () { Naam = "tomaat", Hoeveelheid = 2, Eenheid = "stuks (in partjes gesneden)" },
                    new () { Naam = "komkommer", Hoeveelheid = 1, Eenheid = "halve (in plakjes gesneden)" },
                    new () { Naam = "zwarte olijven", Hoeveelheid = 50, Eenheid = "gram" },
                    new () { Naam = "rode ui", Hoeveelheid = 1, Eenheid = "halve (in ringen gesneden)" },
                    new () { Naam = "tonijn", Hoeveelheid = 200, Eenheid = "gram (uit blik, uitgelekt)" },
                    new () { Naam = "hardgekookte eieren", Hoeveelheid = 2, Eenheid = "stuks (gehalveerd)" },
                    new () { Naam = "ansjovisfilets", Hoeveelheid = 4, Eenheid = "stuks" },
                    new () { Naam = "gekookte krieltjes", Hoeveelheid = 200, Eenheid = "gram" },
                    new () { Naam = "groene boontjes", Hoeveelheid = 100, Eenheid = "gram (gebalanceerd)" },
                    new () { Naam = "olijfolie", Hoeveelheid = 3, Eenheid = "eetlepels" },
                    new () { Naam = "rode wijnazijn", Hoeveelheid = 1, Eenheid = "eetlepel" },
                    new () { Naam = "dijonmosterd", Hoeveelheid = 1, Eenheid = "theelepel" },
                    new () { Naam = "zout", Hoeveelheid = 1, Eenheid = "snufje" },
                    new () { Naam = "peper", Hoeveelheid = 1, Eenheid = "snufje naar smaak" },
                ],
            },
        ];
    }

    public IEnumerable<Recept> GetAllRecepten() => _recepten;
    
    public Recept? GetReceptById(long id) => _recepten.FirstOrDefault(r => r.Id == id);
    
    public void AddRecept(Recept recept) => _recepten.Add(recept);
}