using Core.Models;

namespace Core.Controllers;

internal interface IHandlerInvoker
{
    string Topic { get; }
    void Dispatch(EventMessage message);
}