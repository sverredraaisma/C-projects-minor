using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Nijntje.Config;

public static class Log
{
    public static IServiceProvider Services { get; set; }

    public static ILogger<T> For<T>()
    {
        return Services?.GetService<ILogger<T>>() 
               ?? LoggerFactory.Create(builder => builder.AddConsole())
                   .CreateLogger<T>();
    }
}
