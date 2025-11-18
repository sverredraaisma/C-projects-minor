using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Nijntje.Core.Models;

namespace Nijntje.Core.Controllers;

internal class HandlerInvoker(
    Type eventListenerType,
    string topic,
    MethodInfo handlerMethod,
    Type parameterType,
    IServiceProvider serviceProvider ) : IHandlerInvoker
{
    public string Topic { get; } = topic;

    public void Dispatch(EventMessage message)
    {
        using var scope = serviceProvider.CreateScope();
        var eventListener = ActivatorUtilities.GetServiceOrCreateInstance(serviceProvider, eventListenerType);
        var eventBody = JsonSerializer.Deserialize(message.Body, parameterType);
        handlerMethod.Invoke(eventListener, [eventBody]);
    }
}