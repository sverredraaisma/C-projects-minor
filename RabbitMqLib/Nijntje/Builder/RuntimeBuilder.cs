using System.Reflection;
using Microsoft.Extensions.Logging;
using Nijntje.Builder;
using Nijntje.EventRouting;

namespace Nijntje.Config;

internal class RuntimeBuilder: IRuntimeBuilder
{
    private readonly ILogger<RuntimeBuilder> _logger = Log.For<RuntimeBuilder>();
    private readonly ITypeFinder _typeFinder;
    private readonly IServiceProvider _serviceProvider;
    private List<IHandlerInvoker> _handlers;

    public RuntimeBuilder(ITypeFinder typeFinder, IServiceProvider serviceProvider)
    {
        _typeFinder = typeFinder;
        _serviceProvider = serviceProvider;
        _handlers = new List<IHandlerInvoker>();
    }
    
    public IRuntimeBuilder RegisterEventListener(Type eventListenerType)
    {
        var methods = eventListenerType
            .GetMethods()
            .Where(method => method.GetCustomAttributes(typeof(HandlerAttribute)).Any())
            .ToList();
        
        _logger.LogInformation("Found {methods} methods for listener {listener}", 
            methods.Count, 
            eventListenerType.Name);
        
        foreach (MethodInfo method in methods)
        {
            var attribute = method.GetCustomAttribute<HandlerAttribute>();
            var parameters = method.GetParameters();
            var parameterType = parameters[0].ParameterType;
            
            _handlers.Add(new HandlerInvoker(
                eventListenerType, 
                attribute!.Topic, 
                method, 
                parameterType, 
                _serviceProvider));
        }
        
        return this;
    }

    public IRuntimeBuilder DiscoverAndRegisterAllEventListeners()
    {
        var eventListenerTypes = _typeFinder
            .FindAllTypes()
            .Where(type => 
                type.GetCustomAttributes<EventListenerAttribute>().Any())
            .ToList();
        
        _logger.LogInformation("Found {} event listeners", eventListenerTypes.Count);
        foreach (var eventListener in eventListenerTypes)
        {
            RegisterEventListener(eventListener);
        }
        
        return this;
    }

    public INijntjeRouter Build()
    {
        return new NijntjeRouter(_handlers);
    }
}