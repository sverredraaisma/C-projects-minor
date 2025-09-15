namespace EventsAndDelegates.test;

public class PersoonTest
{
    [Fact]
    public void LeeftijdChangedIsCalledWithCorrectValuesOnChangeOfLeeftijd()
    {
        Persoon persoon = new("Sverre", 20);
        LeeftijdChangedSubscriber subscriber = new();
        
        persoon.LeeftijdChanged += subscriber.OnLeeftijdChanged;
        persoon.Leeftijd = 25;
        
        Assert.Equal(20, subscriber.LastArgs.OldLeeftijd);
        Assert.Equal(25, subscriber.LastArgs.NewLeeftijd);
        Assert.Equal(persoon, subscriber.Sender);
    }
    
    [Fact]
    public void LeeftijdChangedIsCalledWithCorrectValuesOnVerjaar()
    {
        Persoon persoon = new("Sverre", 20);
        LeeftijdChangedSubscriber subscriber = new();
        
        persoon.LeeftijdChanged += subscriber.OnLeeftijdChanged;
        persoon.Verjaar();
        
        Assert.Equal(20, subscriber.LastArgs.OldLeeftijd);
        Assert.Equal(21, subscriber.LastArgs.NewLeeftijd);
        Assert.Equal(persoon, subscriber.Sender);
    }

    [Fact]
    public void LeeftijdChangingIsCalledBeforeValueHasChanged()
    {
        Persoon persoon = new("Sverre", 20);
        var leeftijdAtEvent = 0;
        
        persoon.LeeftijdChanging += (sender, args) => leeftijdAtEvent = persoon.Leeftijd;
        persoon.Leeftijd = 25;
        
        Assert.Equal(20, leeftijdAtEvent);
    }
    
    [Fact]
    public void LeeftijdChangingCanCancelEventWhichInTurnCancelsValueChange()
    {
        Persoon persoon = new("Sverre", 20);
        persoon.LeeftijdChanging += (sender, args) => args.CancelChange();
        
        persoon.Leeftijd = 25;
        
        Assert.Equal(20, persoon.Leeftijd);
    }
}

file class LeeftijdChangedSubscriber
{
    public LeeftijdChangedEventArgs LastArgs { get; private set; } = null!;
    public object Sender { get; private set; } = null!;
    
    public void OnLeeftijdChanged(object sender, LeeftijdChangedEventArgs e)
    {
        Sender = sender;
        LastArgs = e;
    }
}