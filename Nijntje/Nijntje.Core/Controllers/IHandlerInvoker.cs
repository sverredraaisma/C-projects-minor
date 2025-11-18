using Nijntje.Core.Models;

namespace Nijntje.Core.Controllers;

internal interface IHandlerInvoker
{
    string Topic { get; }
    void Dispatch(EventMessage message);
}