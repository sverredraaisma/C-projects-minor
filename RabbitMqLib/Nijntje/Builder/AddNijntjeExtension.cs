using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nijntje.Builder;
using Nijntje.EventRouting;
using Nijntje.Services;

namespace Nijntje.Config;

public static class AddNijntjeExtension
{
    public static IHostBuilder AddNijntje(this IHostBuilder builder) =>
        AddNijntje(builder, NijntjeOptions.GetFromEnvironment());
    
    public static IHostBuilder AddNijntje(this IHostBuilder builder, bool noHostedService) =>
        AddNijntje(builder, NijntjeOptions.GetFromEnvironment(), noHostedService);
    
    public static IHostBuilder AddNijntje(this IHostBuilder builder, INijntjeOptions options, bool noHostedService = false) =>
        builder.ConfigureServices((_, services) => services.AddNijntjeServices(options, noHostedService));
    
    public static IServiceCollection AddNijntjeServices(this IServiceCollection services, INijntjeOptions options, bool noHostedService = false)
    {
        services.AddSingleton(options);
        services.AddSingleton<INijntjeContext, NijntjeContext>();
        services.AddTransient<IBasicSender, BasicSender>();
        services.AddTransient<IBasicReceiver, BasicReceiver>();
        
        if (!noHostedService)
            services.AddHostedService<NijntjeHostedService>();

        services.AddTransient<INijntjePublisher, NijntjePublisher>();

        services.AddTransient<ITypeFinder, TypeFinder>();
        services.AddTransient<IRuntimeBuilder, RuntimeBuilder>();
        services.AddTransient<INijntjeRouter>(sp =>
            sp.GetRequiredService<IRuntimeBuilder>()
                .DiscoverAndRegisterAllEventListeners()
                .Build());

        return services;
    }
}