using Nijntje.Core.Config;
using Nijntje.Core.Builder;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateDefaultBuilder(args);

builder.AddNijntje(new NijntjeOptions
{
    ExchangeName = "MVM.Eventbus",
    QueueName = "MVM.BasicReceiverDemo.Queue",
});

var app = builder.Build();

app.Run();