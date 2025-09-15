namespace EventsAndDelegates;

public class Persoon(string naam, int leeftijd)
{
    public string Naam { get; } = naam;

    private int _leeftijd = leeftijd;
    public int Leeftijd
    {
        get => _leeftijd;
        set
        {
            LeeftijdChangingEventArgs e = new();
            OnLeeftijdChanging(e);
            if (e.IsCanceled) return;
            LeeftijdChangedEventArgs args = new(Leeftijd, value);
            _leeftijd = value;
            OnLeeftijdChanged(args);
        }
    }

    public event EventHandler<LeeftijdChangedEventArgs>? LeeftijdChanged;
    public event EventHandler<LeeftijdChangingEventArgs>? LeeftijdChanging;

    protected virtual void OnLeeftijdChanged(LeeftijdChangedEventArgs e)
    {
        LeeftijdChanged?.Invoke(this, e);
    }
    
    protected virtual void OnLeeftijdChanging(LeeftijdChangingEventArgs e)
    {
        LeeftijdChanging?.Invoke(this, e);
    }
    
    public void Verjaar()
    {
        Leeftijd++;
    }
}

public class LeeftijdChangingEventArgs : EventArgs
{
    public bool IsCanceled { get; private set; }
    
    public void CancelChange()
    {
        IsCanceled = true;
    }
}

public class LeeftijdChangedEventArgs(int oldLeeftijd, int newLeeftijd) : EventArgs
{
    public int OldLeeftijd { get; } = oldLeeftijd;
    public int NewLeeftijd { get; } = newLeeftijd;
}