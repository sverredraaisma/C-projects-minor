namespace EventsAndDelegates.test;

public class PersoonWatcherTest
{
    [Fact]
    public void PersoonWatcherCallsActionOnLeeftijdChangedWithNewLeeftijd()
    {
        // Arrange
        Persoon evert = new ("Evert 't Reve", 33);
        var callbackHasBeenCalled = false;
        var lastLeeftijd = 0;
        Action<int> callback = leeftijd =>
        {
            callbackHasBeenCalled = true;
            lastLeeftijd = leeftijd;
        };
        PersoonWatcher peter = new (evert, callback);

        // Act
        evert.Verjaar();

        // Assert
        Assert.True(callbackHasBeenCalled);
        Assert.Equal(34, lastLeeftijd);
    }
}