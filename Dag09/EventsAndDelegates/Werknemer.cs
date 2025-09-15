namespace EventsAndDelegates;

public class Werknemer(string naam, int leeftijd, decimal salaris) : Persoon(naam, leeftijd)
{
    public decimal Salaris { get; private set; } = salaris;

    protected override void OnLeeftijdChanged(LeeftijdChangedEventArgs e)
    {
        var differenceLeeftijd = e.NewLeeftijd - e.OldLeeftijd;
        if (differenceLeeftijd == 0) return;
        
        var salarisChangeMultiplier = 1m;

        if (differenceLeeftijd < 0)
        {
            for (var i = 0; i < -differenceLeeftijd; i++)
            {
                salarisChangeMultiplier /= 1.01m;
            }
        }
        
        else
        {
            for (var i = 0; i < differenceLeeftijd; i++)
            {
                salarisChangeMultiplier *= 1.01m;
            }
        }
        
        
        
        Salaris = Math.Round(Salaris * salarisChangeMultiplier, 2);
        base.OnLeeftijdChanged(e);
    }
}