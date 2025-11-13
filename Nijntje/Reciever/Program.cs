using Core.Config;
using Core.Controllers;
using Microsoft.Extensions.Logging;

var loggerFactory = LoggerFactory.Create(logger =>
{

});

INijntjeOptions options = new NijntjeOptions
{
    ExchangeName = "MVM.Eventbus",
    QueueName = "MVM.BasicReceiverDemo.Queue",
};

await using INijntjeContext context = new NijntjeContext(options);
await using IBasicReceiver receiver = new BasicReceiver(context, loggerFactory.CreateLogger<BasicReceiver>());

string[] topics = { "MVM.BasicSenderDemo.WorldGreeted" };
await receiver.SetupQueueAsync(topics);

await receiver.StartReceivingAsync((eventMessage) =>
{
    Console.WriteLine($"topic = {eventMessage.Topic}");
    Console.WriteLine($"body = {eventMessage.Body}");
});

Console.WriteLine("Listening to incoming events...");
Console.ReadKey();