namespace EventsAndDelegates;

public class PersoonWatcher
{
    public PersoonWatcher(Persoon toWatch, Action<int> action)
    {
        toWatch.LeeftijdChanged += (sender, args) => action(args.NewLeeftijd);
    }
}