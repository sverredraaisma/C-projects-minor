using Core.Config;
using Core.Controllers;
using Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Extensions;

public static class BuilderExtensions
{
    public static void AddNijntje(this IHostBuilder builder, INijntjeOptions options)
    {
        builder.ConfigureServices((_, services) =>
        {
            services.AddSingleton(options);
            services.AddSingleton<INijntjeContext, NijntjeContext>();
            services.AddTransient<IBasicSender, BasicSender>();
            services.AddTransient<IBasicReceiver, BasicReceiver>();
            services.AddHostedService<NijntjeHostedService>();
        });
    }
}