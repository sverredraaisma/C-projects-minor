using Core.Controllers;
using Core.Models;

namespace Core.Services;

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