using Nijntje.Core.Services;

namespace Nijntje.Core.Builder;

internal interface IRuntimeBuilder
{
    IRuntimeBuilder RegisterEventListener(Type eventListenerType);
    IRuntimeBuilder DiscoverAndRegisterAllEventListeners();
    INijntjeRouter Build();
}