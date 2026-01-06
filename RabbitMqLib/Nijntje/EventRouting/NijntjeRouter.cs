using Microsoft.Extensions.Logging;
using Nijntje.Config;
using Nijntje.Events;

namespace Nijntje.EventRouting;

public class NijntjeRouter: INijntjeRouter
{
    private const string CatchAllTopic = "#";
    private readonly ILogger<NijntjeRouter> _logger = Log.For<NijntjeRouter>();
    private IEnumerable<IHandlerInvoker> Handlers { get; }
    public IEnumerable<string> Topics { get; }

    public NijntjeRouter(IEnumerable<IHandlerInvoker> handlers)
    {
        Handlers = handlers;
        Topics = Handlers.Select(handler => handler.Topic);
        
        _logger.LogDebug("NijntjeRouter has registered {handlerCount} handlers", 
            Topics.Count()
            );
    }
    public void Route(EventMessage eventMessage)
    {
        List<Task> tasks = [];
        
        foreach (var handler in FindHandlers(eventMessage.Topic))
        {
            _logger.LogInformation("Dispatching event with topic {topic} to handler with topic {handlerTopic}"
                , handler.Topic, 
                eventMessage.Topic);
            tasks.Add(handler.Dispatch(eventMessage));
        }
        
        Task.WhenAll(tasks).Wait();
    }

    private IEnumerable<IHandlerInvoker> FindHandlers(string topic)
    {
        var handlers = Handlers.Where(h => h.Topic == topic).ToList();
        return handlers.Any() ? handlers : Handlers.Where(h => h.Topic == CatchAllTopic);
    }
}