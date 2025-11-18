using Core.Services;

namespace Core.Builder;

internal interface IRuntimeBuilder
{
    IRuntimeBuilder RegisterEventListener(Type eventListenerType);
    IRuntimeBuilder DiscoverAndRegisterAllEventListeners();
    INijntjeRouter Build();
}