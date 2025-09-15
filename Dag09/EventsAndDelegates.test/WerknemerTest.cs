namespace EventsAndDelegates.test;

public class WerknemerTest
{
    [Fact]
    public void SalarisIsChangedBeforeEventLeeftijdChangedFires()
    {
        Werknemer werknemer = new("Sverre", 20, 1000);
        decimal salarisAtEvent = 1000;
        werknemer.LeeftijdChanged += (sender, args) => salarisAtEvent = werknemer.Salaris;
        
        werknemer.Verjaar();
        
        Assert.Equal(1010m, salarisAtEvent);
    }
    
    [Fact]
    public void LeeftijdChangedEventSenderIsWerknemer()
    {
        Werknemer werknemer = new("Sverre", 20, 1000);
        object? actualSender = null!;
        
        werknemer.LeeftijdChanged += (sender, args) => actualSender = sender;
        werknemer.Verjaar();
        
        Assert.Equal(werknemer, actualSender);
    }

    [Fact]
    public void SalarisIsChangedAsExpectedOnMultipleYearChange()
    {
        Werknemer werknemer = new("Sverre", 20, 1000);

        werknemer.Leeftijd = 23;
        
        Assert.Equal(1030.30m, werknemer.Salaris);
    }
    
    [Fact]
    public void SalarisIsChangedProperlyWhenReducingLeeftijd()
    {
        Werknemer werknemer = new("Sverre", 23, 1030.30m);
        
        werknemer.Leeftijd = 20;
        
        Assert.Equal(1000m, werknemer.Salaris);
    }
}