namespace EventsAndDelegates;

public class Werknemer(string naam, int leeftijd, decimal salaris) : Persoon(naam, leeftijd)
{
    public decimal Salaris { get; private set; } = salaris;

    protected override void OnLeeftijdChanged(LeeftijdChangedEventArgs e)
    {
        var differenceLeeftijd = e.NewLeeftijd - e.OldLeeftijd;
        var salarisChangeMultiplier = Math.Pow(1.01, differenceLeeftijd);
        Salaris = Math.Round(Salaris *(decimal)salarisChangeMultiplier, 2);
        base.OnLeeftijdChanged(e);
    }
}