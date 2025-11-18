using Nijntje.Core.Services;
using Reciever;

namespace Sender;

public class Sender(INijntjePublisher publisher)
{
    public void Send()
    {
        var eventToSend = new ToBeRecievedEvent(Guid.NewGuid())
        {
            Message = "hello world"
        };

        publisher.Publish("MVM.BasicSenderDemo.WorldGreeted", eventToSend);
    }
}