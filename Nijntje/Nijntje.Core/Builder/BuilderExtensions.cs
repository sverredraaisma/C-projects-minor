using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nijntje.Core.Config;
using Nijntje.Core.Controllers;
using Nijntje.Core.Services;

namespace Nijntje.Core.Builder;

public static class BuilderExtensions
{
    public static void AddNijntje(this IHostBuilder builder, INijntjeOptions options)
    {
        builder.ConfigureServices((_, services) => services.AddNijntje(options));
    }
    
    public static void AddNijntje(this IHostBuilder builder)
    {
        var success = int.TryParse(Environment.GetEnvironmentVariable("Nijntje_port"), out var port);
        
        var options = new NijntjeOptions
        {
            ExchangeName = Environment.GetEnvironmentVariable("Nijntje_ExchangeName")!,
            QueueName = Environment.GetEnvironmentVariable("Nijntje_QueueName")!,
            HostName = Environment.GetEnvironmentVariable("Nijntje_HostName")!,
            Password = Environment.GetEnvironmentVariable("Nijntje_Password")!,
            UserName = Environment.GetEnvironmentVariable("Nijntje_UserName")!
        };

        if (success) options.Port = port;
        
        AddNijntje(builder, options);
    }
    
    internal static void AddNijntje(this IServiceCollection services, INijntjeOptions options)
    {
        services.AddSingleton(options);
        services.AddSingleton<INijntjeContext, NijntjeContext>();
        services.AddTransient<IBasicReceiver, BasicReceiver>();
        services.AddHostedService<NijntjeHostedService>();

        services.AddTransient<INijntjePublisher, NijntjePublisher>();

        services.AddTransient<ITypeFinder, TypeFinder>();
        services.AddTransient<IRuntimeBuilder, RuntimeBuilder>();
        services.AddTransient<INijntjeRouter>(sp =>
            sp.GetRequiredService<IRuntimeBuilder>()
                .DiscoverAndRegisterAllEventListeners()
                .Build());
    }
}