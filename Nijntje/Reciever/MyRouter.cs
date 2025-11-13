using Core.Models;
using Core.Services;

namespace Reciever;

public class MyRouter : INijntjeRouter
{
    public IEnumerable<string> Topics { get; } = ["MVM.BasicSenderDemo.WorldGreeted"];
    public void Route(EventMessage eventMessage)
    {
        Console.WriteLine($"topic = {eventMessage.Topic}");
        Console.WriteLine($"body = {eventMessage.Body}");
    }
}