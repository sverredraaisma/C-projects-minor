using System.Reflection;
using Nijntje.Core.Attributes;
using Nijntje.Core.Controllers;
using Nijntje.Core.Services;

namespace Nijntje.Core.Builder;

internal class RuntimeBuilder(ITypeFinder typeFinder, IServiceProvider serviceProvider) : IRuntimeBuilder
{
    private readonly List<IHandlerInvoker> _handlers = [];
    
    public IRuntimeBuilder RegisterEventListener(Type eventListenerType)
    {
        foreach (var methodInfo in eventListenerType.GetMethods())
        {
            var attributes = methodInfo.GetCustomAttributes<Handler>();
            var parameter = methodInfo.GetParameters().FirstOrDefault();

            if (parameter == null) continue;

            foreach (var attribute in attributes)
            {
                _handlers.Add(new HandlerInvoker(
                    eventListenerType,
                    attribute.Topic,
                    methodInfo,
                    parameter.ParameterType,
                    serviceProvider
                ));
            }
        }
        
        return this;
    }

    public IRuntimeBuilder DiscoverAndRegisterAllEventListeners()
    {
        var eventListeners = typeFinder.FindAllTypes()
            .Where(t => t.GetCustomAttributes<EventListener>().Any());
        
        foreach (var type in eventListeners)
        {
            RegisterEventListener(type);
        }

        return this;
    }

    public INijntjeRouter Build()
    {
        return new NijntjeRouter(_handlers);
    }
}