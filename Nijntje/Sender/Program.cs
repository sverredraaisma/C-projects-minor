using Core.Config;
using Core.Controllers;
using Core.Models;

INijntjeOptions options = new NijntjeOptions
{
    ExchangeName = "MVM.Eventbus",
};

await using INijntjeContext context = new NijntjeContext(options);
string topic = "MVM.BasicSenderDemo.WorldGreeted";
string body = "{\"Greeting\": \"Hello, World\"}";
EventMessage message = new EventMessage(topic, body);

await using IBasicSender sender = new BasicSender(context);
    
await sender.SendAsync(message);

Console.WriteLine("Event has been sent.");