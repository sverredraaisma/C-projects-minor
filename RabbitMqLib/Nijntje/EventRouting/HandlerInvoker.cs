using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Nijntje.Events;

namespace Nijntje.EventRouting;

internal class HandlerInvoker: IHandlerInvoker
{
    private Type EventListenerType { get; }
    public string Topic { get; }
    private MethodInfo HandlerMethod { get; }
    private Type ParameterType { get; }
    private readonly IServiceProvider _serviceProvider;
    
    public HandlerInvoker(Type eventListenerType, string topic, MethodInfo handlerMethod,
        Type parameterType, IServiceProvider serviceProvider)
    {
        EventListenerType = eventListenerType;
        Topic = topic;
        HandlerMethod = handlerMethod;
        ParameterType = parameterType;
        _serviceProvider = serviceProvider;
    }
    
    public async Task Dispatch(EventMessage message)
    {
        using var scope = _serviceProvider.CreateScope();
        var scopedProvider = scope.ServiceProvider;
        var listenerInstance = ActivatorUtilities.GetServiceOrCreateInstance(scopedProvider, EventListenerType);
        var eventObj = JsonSerializer.Deserialize(message.Body, ParameterType);

        try
        {
            if (HandlerMethod.GetCustomAttribute<AsyncStateMachineAttribute>() != null)
            {
                await (Task) HandlerMethod.Invoke(listenerInstance, [eventObj])!;
            }
            else
            {
                HandlerMethod.Invoke(listenerInstance, [eventObj]);
            }
        }
        finally
        {
            await DisposeInstance(listenerInstance);
        }
    
    }
    
    private static async Task DisposeInstance(Object listenerInstance)
    {
        switch (listenerInstance)
        {
            case IAsyncDisposable asyncDisposable:
                await asyncDisposable.DisposeAsync();
                break;
            case IDisposable disposable:
                disposable.Dispose();
                break;
        }
    }
}
