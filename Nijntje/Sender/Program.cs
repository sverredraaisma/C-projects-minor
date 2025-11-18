using Nijntje.Core.Config;
using Nijntje.Core.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


var builder = Host.CreateDefaultBuilder(args);

builder.AddNijntje(new NijntjeOptions
{
    ExchangeName = "MVM.Eventbus"
});

builder.ConfigureServices(s => s.AddSingleton<Sender.Sender>());

var app = builder.Build();

var sender = ActivatorUtilities.CreateInstance<Sender.Sender>(app.Services);

sender.Send();