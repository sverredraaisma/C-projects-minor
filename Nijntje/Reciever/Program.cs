using Core.Config;
using Core.Extensions;
using Core.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Reciever;


var builder = Host.CreateDefaultBuilder(args);

builder.AddNijntje(new NijntjeOptions
{
    ExchangeName = "MVM.Eventbus",
    QueueName = "MVM.BasicReceiverDemo.Queue",
});

builder.ConfigureServices((_, services) =>
{
    services.AddTransient<INijntjeRouter, MyRouter>();
});

var app = builder.Build();

app.Run();