namespace Nijntje.Config;

public interface IRuntimeBuilder
{
    IRuntimeBuilder RegisterEventListener(Type eventListenerType);
    IRuntimeBuilder DiscoverAndRegisterAllEventListeners();
    INijntjeRouter Build();
}