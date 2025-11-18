using Nijntje.Core.Controllers;
using Nijntje.Core.Models;

namespace Nijntje.Core.Services;

internal class NijntjeRouter(IEnumerable<IHandlerInvoker> handlers) : INijntjeRouter
{
    public IEnumerable<string> Topics
    {
        get
        {
            return handlers.Select(h => h.Topic);
        }
    }
    
    public void Route(EventMessage eventMessage)
    {
        Parallel.ForEach(handlers, handler =>
        {
            if (handler.Topic == eventMessage.Topic)
            {
                handler.Dispatch(eventMessage);
            }
        });
    }
}