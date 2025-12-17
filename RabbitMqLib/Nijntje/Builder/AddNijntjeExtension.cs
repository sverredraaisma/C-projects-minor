using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nijntje.Builder;
using Nijntje.EventRouting;
using Nijntje.Services;

namespace Nijntje.Config;

public static class AddNijntjeExtension
{
    public static IHostBuilder AddNijntje(this IHostBuilder builder)
    {
        var options = new NijntjeOptions
        {
            ExchangeName = Environment.GetEnvironmentVariable("Nijntje_ExchangeName") ?? "MVM.DefaultExchange",
            QueueName    = Environment.GetEnvironmentVariable("Nijntje_QueueName") ?? "MVM.DefaultQueue",
            HostName     = Environment.GetEnvironmentVariable("Nijntje_HostName") ?? "localhost",
            Port         = int.TryParse(Environment.GetEnvironmentVariable("Nijntje_Port"), out var port) ? port : 5672,
            UserName     = Environment.GetEnvironmentVariable("Nijntje_UserName") ?? "admin",
            Password     = Environment.GetEnvironmentVariable("Nijntje_Password") ?? "admin"
        };
        
        return AddNijntje(builder, options);
    }
    
    public static IHostBuilder AddNijntje(this IHostBuilder builder, INijntjeOptions options)
    {
        builder.ConfigureServices((hostContext, services) =>
        {
            services.AddSingleton<INijntjeOptions>(options);
            services.AddSingleton<INijntjeContext, NijntjeContext>();
            services.AddTransient<IBasicSender, BasicSender>();
            services.AddTransient<IBasicReceiver, BasicReceiver>();
            services.AddHostedService<NijntjeHostedService>();

            services.AddTransient<INijntjePublisher, NijntjePublisher>();

            services.AddTransient<ITypeFinder, TypeFinder>();
            services.AddTransient<IRuntimeBuilder, RuntimeBuilder>();
            services.AddTransient<INijntjeRouter>(sp =>
                sp.GetRequiredService<IRuntimeBuilder>()
                    .DiscoverAndRegisterAllEventListeners()
                    .Build());
        });

        return builder;
    }
}